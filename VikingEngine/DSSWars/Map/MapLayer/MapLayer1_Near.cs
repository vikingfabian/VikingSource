using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapModels;
using VikingEngine.DSSWars.Players;
using VikingEngine.Engine;
using VikingEngine.EngineSpace.Graphics.DrawProcess;
using VikingEngine.Graphics;
using VikingEngine.LootFest.Players;
using VikingEngine.ToGG.Commander.UnitsData;
using VikingEngine.ToGG.HeroQuest.Data.UnitAction;

namespace VikingEngine.DSSWars.Map.MapLayer
{
    class MapLayer1_Near: AbsMapLayer
    {
        AutoResetEvent pauseEvent = new AutoResetEvent(false);
        ConcurrentStack<DetailModelTile> tilePool = new ConcurrentStack<DetailModelTile>();
        SpottedArray<DetailModelTile> tiles;

        const int MaxRemoveCount = 64;
        const int TileBatchSize = 24;
        const int MaxRecentersPerPass = 4;
        int MaxSychToRenderCount;
        List<IntVector2> missingChunks = new List<IntVector2>(512);
        DetailModelTile[] batchTiles = new DetailModelTile[TileBatchSize];
        Map.MapData.MapChunkData8_8[] batchChunkData = new Map.MapData.MapChunkData8_8[TileBatchSize];
        static readonly ParallelOptions TileGenParallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = Math.Clamp(Environment.ProcessorCount / 2, 2, 6)
        };
        public List<Graphics.PolygonColor> terrainPolygons = new List<Graphics.PolygonColor>(256);
        public List<Graphics.PolygonColor> waterEdgePolygons = new List<Graphics.PolygonColor>(64);

        public static Graphics.CustomEffect_NoColor ModelEffect = new Graphics.CustomEffect_NoColor("FlatVerticeColor", false);

        CrossHeightMap crossHeightMap;
        /// <summary>
        /// Trigger a reload of the map
        /// </summary>
        public bool oneSecondUpdate = false;

        public MapLayer1_Near(CrossHeightMap crossHeightMap)
            : base(DrawGame.NearLayer)
        {
            DssRef.state.mapLayerNear = this;
            tiles = new SpottedArray<DetailModelTile>(1024);

            //WaterModel(DrawGame.UnitDetailLayer);

            refreshLoadSpeed();
            this.crossHeightMap = crossHeightMap;
        }

        //public OceanProcess createOceanProcess()
        //{
        //    return new OceanProcess(waterSurface);
        //}

        public void refreshLoadSpeed()
        {
            switch (Ref.gamesett.MapLoadingSpeed)
            {
                case ThreeOptions.Low:
                    MaxSychToRenderCount = 200;
                    break;
                default:
                    MaxSychToRenderCount = 500;
                    break;
                case ThreeOptions.High:
                    MaxSychToRenderCount = 20000;
                    break;
            }
        }

        public void drawCrossMap(int cameraIndex, LocalPlayer player)
        {
            crossHeightMap.Draw(cameraIndex, player.factionPixelTexture.texture, -MapHeight2.HeightY * 28f);
            //if (DssRef.storage.ruleset_instance.module_fogOfWar)
            //{
            //    //crossHeightMap.Draw(cameraIndex, DssRef.world.fogTexture.texture, 0.08f);
            //}
        }

        public void updateAndDraw(bool depth, Effect shader, LightProjection light, int cameraIndex, LocalPlayer player)
        {
            updateWaterTexture();

            int removedThisFrame = 0;
            var tilesC = tiles.counter();
            while (tilesC.Next())
            {
                if (tilesC.sel.exitRender == DetailMapTileExitState.ExitRender)
                {
                    if (removedThisFrame < MaxRemoveCount)
                    {
                        tilesC.sel.DeleteMe();
                        ++removedThisFrame;
                    }
                }
                else if (!PlatformSettings.LoadResourcesInBackground && tilesC.sel.renderState == DetailMapTileState.AddToRender)
                {
                    tilesC.sel.synchToRender();
                }

                if (tilesC.sel.renderState == DetailMapTileState.InRender)
                {
                    tilesC.sel.model.DrawDepthOnly(depth, shader, light, cameraIndex);
                }
            }

            // Signal the thread (each call resumes the thread *once*)
            pauseEvent.Set();
        }

        public void drawWithShadow(int cameraIndex, AbsCamera camera, Effect shader, LightProjection light)
        {
            shader.CurrentTechnique = shader.Techniques["RenderVertexColorTexture"];
            var spriteSheet = Engine.LoadContent.Texture(LoadedTexture.SpriteSheet);
            shader.Parameters["Texture"]?.SetValue(spriteSheet);
            shader.Parameters["TerrainTexture"]?.SetValue(spriteSheet);

            var tilesC = tiles.counter();
            while (tilesC.Next())
            {
                if (tilesC.sel.renderState == DetailMapTileState.InRender)
                {
                    tilesC.sel.model.DrawWithShadow(cameraIndex, camera, shader, light);
                }
            }
        }

        public void drawWaterEdges(int cameraIndex)
        {
            //LoadContent.Textures[(int)LoadedTexture.waterEdge] = texture;
            WaveXzEffect.GetWaveSingletonSafe().beginDraw();

            //ModelEffect.SetColor(Vector4.One);

            var tilesC = tiles.counter();
            while (tilesC.Next())
            {
                if (tilesC.sel.renderState == DetailMapTileState.InRender)
                {
                    var model = tilesC.sel.waterEdgeModel;
                    if (model != null)
                    {
                        
                        model.Draw(cameraIndex);
                    }
                }
            }
        }

        public void Update_outOfFocus()
        {
            pauseEvent.Set();
        }

        internal static void SortChunksCenterOutward(List<IntVector2> chunks, IntVector2 center)
        {
            chunks.Sort((a, b) =>
            {
                int dxA = a.X - center.X;
                int dyA = a.Y - center.Y;
                int distA = dxA * dxA + dyA * dyA;

                int dxB = b.X - center.X;
                int dyB = b.Y - center.Y;
                int distB = dxB * dxB + dyB * dyB;

                int cmp = distA.CompareTo(distB);
                if (cmp != 0)
                {
                    return cmp;
                }
                cmp = a.Y.CompareTo(b.Y);
                if (cmp != 0)
                {
                    return cmp;
                }
                return a.X.CompareTo(b.X);
            });
        }

        private static Rectangle2 GetClampedTerrainChunkArea(PlayerCulling p, WorldData world_sp)
        {
            var state = DssRef.state.culling.cullingStateA ? p.stateA : p.stateB;
            Rectangle2 targetArea = state.terrainEnterArea.size.X > 0 && state.terrainEnterArea.size.Y > 0
                ? state.terrainEnterArea
                : state.enterArea;
            Rectangle2 loopArea = WP.MaptileAreaToChunkArea(targetArea);
            loopArea.SetBounds(world_sp.chunkGrid.Area);
            return loopArea;
        }

        public void asynchUpdate()
        {
            var world_sp = DssRef.world;
            if (world_sp != null)
            {
                var tileC = tiles.counter();
                while (tileC.Next())
                {
                    if (tileC.sel.renderState == DetailMapTileState.InRender)
                    {
                        ref var chunkData = ref world_sp.chunkGrid.GetRef(tileC.sel.chunkGrindex);
                        byte render = DssRef.state.culling.cullingStateA ? chunkData.bits_renderStateA : chunkData.bits_renderStateB;
                        if (render == Culling.NoRender || (oneSecondUpdate && chunkData.subtileVisualEdits > 0))
                        {
                            chunkData.hasTileInRender = false;
                            chunkData.exitRenderTimeStamp_TotSec = Ref.TotalGameTimeSec;
                            tileC.sel.exitRender = DetailMapTileExitState.Prepare;
                        }
                    }
                    else if (tileC.sel.renderState == DetailMapTileState.None)
                    {
                        tilePool.Push(tileC.sel);
                        tileC.RemoveAtCurrent();
                    }
                }

                int toRenderCount = 0;

                for (int pIx = 0; pIx < DssRef.state.culling.players.Length; ++pIx)
                {
                    if (DssRef.state.localPlayers[pIx].mapLayersManager.DoUpdateDetailLayer())
                    {
                        var p = DssRef.state.culling.players[pIx];
                        int recenterCount = 0;

                        while (recenterCount <= MaxRecentersPerPass)
                        {
                            Rectangle2 loopArea = GetClampedTerrainChunkArea(p, world_sp);
                            if (loopArea.Area <= 0)
                            {
                                break;
                            }

                            missingChunks.Clear();
                            ForXYLoop loop = new ForXYLoop(loopArea);
                            while (loop.Next())
                            {
                                if (!world_sp.chunkGrid.Get(loop.Position).hasTileInRender)
                                {
                                    missingChunks.Add(loop.Position);
                                }
                            }

                            if (missingChunks.Count == 0)
                            {
                                break;
                            }

                            IntVector2 initialCenter = loopArea.Center;
                            SortChunksCenterOutward(missingChunks, initialCenter);

                            int batchCount = 0;
                            bool recenter = false;

                            void flushBatch()
                            {
                                if (batchCount <= 0)
                                {
                                    return;
                                }

                                if (batchCount >= 3)
                                {
                                    Parallel.For(0, batchCount, TileGenParallelOptions, i =>
                                    {
                                        batchTiles[i].generateModel_async(batchTiles[i].chunkGrindex, batchChunkData[i]);
                                    });
                                }
                                else
                                {
                                    for (int i = 0; i < batchCount; ++i)
                                    {
                                        batchTiles[i].generateModel_async(batchTiles[i].chunkGrindex, batchChunkData[i]);
                                    }
                                }

                                if (PlatformSettings.LoadResourcesInBackground)
                                {
                                    using (GpuResourceSync.Acquire())
                                    {
                                        for (int i = 0; i < batchCount; ++i)
                                        {
                                            batchTiles[i].renderState = DetailMapTileState.AddToRender;
                                            batchTiles[i].uploadGpuBuffers();
                                            tiles.Add(batchTiles[i]);
                                        }
                                    }
                                    for (int i = 0; i < batchCount; ++i)
                                    {
                                        batchTiles[i].finishAddToRender();
                                        batchTiles[i] = null;
                                    }
                                }
                                else
                                {
                                    for (int i = 0; i < batchCount; ++i)
                                    {
                                        batchTiles[i].renderState = DetailMapTileState.AddToRender;
                                        tiles.Add(batchTiles[i]);
                                        batchTiles[i] = null;
                                    }
                                }

                                toRenderCount += batchCount;
                                batchCount = 0;
                            }

                            for (int mIx = 0; mIx < missingChunks.Count; ++mIx)
                            {
                                Rectangle2 latestArea = GetClampedTerrainChunkArea(p, world_sp);
                                IntVector2 chunkPos = missingChunks[mIx];
                                if (!latestArea.IntersectTilePoint(chunkPos))
                                {
                                    continue;
                                }

                                var tile = world_sp.chunkGrid.Get(chunkPos);
                                if (tile.hasTileInRender)
                                {
                                    continue;
                                }

                                tile.hasTileInRender = true;
                                tile.subtileVisualEdits = 0;
                                world_sp.chunkGrid.Set(chunkPos, tile);

                                DetailModelTile maptile;
                                if (!tilePool.TryPop(out maptile))
                                {
                                    maptile = new DetailModelTile();
                                }
                                maptile.chunkGrindex = chunkPos;
                                batchTiles[batchCount] = maptile;
                                batchChunkData[batchCount] = tile;
                                batchCount++;

                                if (batchCount == TileBatchSize)
                                {
                                    flushBatch();

                                    Rectangle2 postBatchArea = GetClampedTerrainChunkArea(p, world_sp);
                                    if (recenterCount < MaxRecentersPerPass && (postBatchArea.Center - initialCenter).SideLength() >= 2)
                                    {
                                        recenter = true;
                                        break;
                                    }

                                    if (toRenderCount >= MaxSychToRenderCount)
                                    {
                                        pauseEvent.WaitOne(); // Wait until signaled
                                        toRenderCount = 0;
                                    }
                                }
                            }

                            if (batchCount > 0)
                            {
                                flushBatch();
                                if (toRenderCount >= MaxSychToRenderCount)
                                {
                                    pauseEvent.WaitOne(); // Wait until signaled
                                    toRenderCount = 0;
                                }
                            }

                            if (!recenter)
                            {
                                break;
                            }
                            ++recenterCount;
                        }
                    }
                }

                oneSecondUpdate = false;

                tileC.Reset();
                while (tileC.Next())
                {
                    if (tileC.sel.exitRender == DetailMapTileExitState.Prepare)
                    {
                        tileC.sel.exitRender = DetailMapTileExitState.ExitRender;
                    }
                }
            }
        }

        protected override Texture2D[] WaterTex()
        {
            return DssRef.models.waterTextures;
        }
        
    }
}
