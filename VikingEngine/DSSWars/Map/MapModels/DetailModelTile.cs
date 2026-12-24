using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using VikingEngine.Core.BlackBolts.Map;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DSSWars.GameObject.Animal;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLayer;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapProcess;
using VikingEngine.DSSWars.Map.Settings;
using VikingEngine.DSSWars.Resource;
using VikingEngine.EngineSpace;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.LootFest.Map.Terrain;
using VikingEngine.ToGG.HeroQuest.GO;

namespace VikingEngine.DSSWars.Map.MapModels
{
   
    class DetailModelTile
    {
        static readonly IntervalF FoliageCenterRange = 
            IntervalF.FromCenter(0.5f * Map.MapData.MapTile1_1.ModelScale, 0.2f * Map.MapData.MapTile1_1.ModelScale);

        static readonly Vector2 GrassSize = new Vector2(0.03f, 0.11f) * Map.MapData.MapTile1_1.ModelScale;
        static readonly Vector2 TuftSize = new Vector2(0.08f, 0.25f) * Map.MapData.MapTile1_1.ModelScale;

        static readonly Vector2 SandSize = new Vector2(0.03f) * Map.MapData.MapTile1_1.ModelScale;

        static readonly IntervalF GrassCenterRange =
            IntervalF.FromCenter(0.5f * Map.MapData.MapTile1_1.ModelScale, 0.45f * Map.MapData.MapTile1_1.ModelScale);
        static readonly IntervalF GrassTuftCenterRange =
                    IntervalF.FromCenter(0.4f * Map.MapData.MapTile1_1.ModelScale, 0.35f * Map.MapData.MapTile1_1.ModelScale);
        const float WallSize = 1.6f;
        public static List<LootFest.VoxelModelName> LoadModel()
        {
            return new List<LootFest.VoxelModelName>
            {
                LootFest.VoxelModelName.fol_tree_hard,
                LootFest.VoxelModelName.fol_tree_soft,
                LootFest.VoxelModelName.fol_tree_dry,
                LootFest.VoxelModelName.tree_apple,
                LootFest.VoxelModelName.tree_banana,
                LootFest.VoxelModelName.fol_tree_hard_lava,
                LootFest.VoxelModelName.fol_tree_soft_lava,
                LootFest.VoxelModelName.fol_tree_hard_snow,
                LootFest.VoxelModelName.fol_tree_soft_snow,

                LootFest.VoxelModelName.fo_stone1,
                LootFest.VoxelModelName.fol_sprout,
                LootFest.VoxelModelName.fol_tallgrass,
                LootFest.VoxelModelName.fol_herbs,
                LootFest.VoxelModelName.fol_bush1,
                LootFest.VoxelModelName.fol_stoneblock,
                LootFest.VoxelModelName.fol_farmculture,
                LootFest.VoxelModelName.fol_farmculture2,
                LootFest.VoxelModelName.fol_greenfoliage,

                LootFest.VoxelModelName.resource_tree,
                LootFest.VoxelModelName.resource_rubble,

            };
        }

        const LoadedTexture Texture = LoadedTexture.SpriteSheet;
        
           
        public IntVector2 chunkGrindex;
        private int generation;
        VerticeDataColorTexture verticeData;
        VerticeDataColorTexture waterEdgeVerticeData;
        public Graphics.VoxelModel model = new Graphics.VoxelModel(false);
        public Graphics.VoxelModel waterEdgeModel = new Graphics.VoxelModel(false) { colorAndAlpha = new Vector4(1, 1, 1, WaterEdgeBuilder.Opacity) };
        StructList<FoliageModel> foliageModels = new StructList<FoliageModel>(32);
        List<AnimalData> animalData;
        List<Graphics.PolygonColor> terrainPolygons = new List<Graphics.PolygonColor>(1024);
        bool hasPolygons;

        PcgRandom rnd = new PcgRandom();

        public DetailMapTileState renderState = DetailMapTileState.None;
        public DetailMapTileExitState exitRender =  DetailMapTileExitState.None;
        public DetailModelTile()
        {            
            model.Effect = MapLayer1_Near.ModelEffect;
            model.Visible = false;

            waterEdgeModel.Effect = WaveXzEffect.GetWaveSingletonSafe();
            waterEdgeModel.Visible = false;
        }

        static readonly Vector2 TopQuadScale = new Vector2(MapTile1_1.ModelScale / 24 * 30);
        static readonly Vector2 TopQuadOffset = new Vector2((TopQuadScale.X- MapTile1_1.ModelScale)*0.5f);

        public void generateModel_async(IntVector2 chunkGrindex, MapChunkData8_8 chunk)
        {
            const int ChunkSumTilesW = Map.MapData.MapChunkData8_8.TileWidth / Map.MapData.SumTile4_4.TileWidth;

            this.chunkGrindex = chunkGrindex;
            hasPolygons = true;//tile.heightLevel != ColorHeight.DeepWaterHeight;

            if (hasPolygons)
            {
                model.position = WP.ChunkToWorldPos(chunkGrindex);
                waterEdgeModel.position = model.position;
                waterEdgeModel.PositionY = MapHeight2.WaterFoamY;

#if DEBUG
                model.DebugName = "Detail map tile " + chunkGrindex.ToString();
                waterEdgeModel.DebugName = "Detail map - water edge" + chunkGrindex.ToString();
#endif

                terrainPolygons.Clear();
                foliageModels.Clear();
                animalData?.Clear();

                Vector2 topLeft = new Vector2(-MapTile1_1.ModelScaleHalf);// VectorExt.V2NegHalf * MapChunkData8_8.ModelScale;
                

                for (int sumy = 0; sumy < ChunkSumTilesW; ++sumy)
                {
                    for (int sumx = 0; sumx < ChunkSumTilesW; ++sumx)
                    {
                        if (sumx == 0 && sumy == 0)
                        {
                            lib.DoNothing();
                        }
                        CombinedTile comTile = new CombinedTile()
                        {
                            sumTile = DssRef.world.sumtileGrid.Get(
                                chunkGrindex.X * ChunkSumTilesW + sumx,
                                chunkGrindex.Y * ChunkSumTilesW + sumy),
                        };

                        Biom biom = DssRef.map.bioms.bioms[(int)comTile.sumTile.biom1];
                        var col = biom.colors_height[comTile.sumTile.biomColorHeight];

                        if (DssRef.storage.ruleset_instance.module_fogOfWar && 
                            comTile.sumTile.fogExploreLevel == WorldData.FogOfWarView_None)
                        {
                            continue;
                        }

                        for (int y = 0; y < Map.MapData.SumTile4_4.TileWidth; ++y)
                        {
                            int mapY = chunkGrindex.Y * Map.MapData.MapChunkData8_8.TileWidth +
                                sumy * SumTile4_4.TileWidth + y;

                            for (int x = 0; x < Map.MapData.SumTile4_4.TileWidth; ++x)
                            {
                                int mapX = chunkGrindex.X * Map.MapData.MapChunkData8_8.TileWidth +
                                    sumx * SumTile4_4.TileWidth + x;
                                //MapTile1_1 mapTile = DssRef.world.subTileGrid.Get(mapX, mapY);
                                comTile.mapTile = DssRef.world.subTileGrid.Get(mapX, mapY);

                                rnd.SetSeed(mapX * 3 + mapY * 11);

                                Vector2 subTopLeft = new Vector2(
                                    topLeft.X + (x + sumx * SumTile4_4.TileWidth) * Map.MapData.MapTile1_1.ModelScale,
                                    topLeft.Y + (y + sumy * SumTile4_4.TileWidth) * Map.MapData.MapTile1_1.ModelScale);
                                //Vector2 subTopLeft = new Vector2(mapX * Map.MapData.MapTile1_1.ModelScale, mapY * Map.MapData.MapTile1_1.ModelScale);
                                bool bSurfacePolygonTexture = true;
                                SurfaceTextureType surfacePolygonTexture = col.Texture;
                                SpriteName surfaceSprite = SpriteName.NO_IMAGE;
                               

                                int leanY;
                                if (mapY + 1 < DssRef.world.subTileGrid.Size.Y)
                                {
                                    leanY = comTile.mapTile.heightValue - DssRef.world.subTileGrid.Get(mapX, mapY + 1).heightValue;
                                }
                                else
                                {
                                    leanY = 0;
                                }

                                Color surfaceColor = TileColor.TerrainColor(comTile, leanY);//comTile.mapTile.color;
                                if (DssRef.storage.ruleset_instance.module_fogOfWar && 
                                    comTile.sumTile.fogExploreLevel == WorldData.FogOfWarView_TerrainOnly)
                                {
                                    surfaceColor = ColorExt.ChangeBrighness(surfaceColor, -70);
                                }

                                switch (comTile.mapTile.mainTerrain)
                                {
                                    case TerrainMainType.Destroyed:
                                        surfacePolygonTexture = SurfaceTextureType.Sand;
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.2f);
                                        break;

                                    case TerrainMainType.Foil:
                                        {
                                            bSurfacePolygonTexture = false;

                                            createFoliage((TerrainSubFoilType)comTile.mapTile.subTerrain, comTile.mapTile.terrainAmount,
                                                topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceSprite, biom, out bool manMade);
                                            if (manMade)
                                            {
                                                surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.2f);
                                            }
                                        }
                                        break;
                                    case TerrainMainType.Farm:
                                        {
                                            bSurfacePolygonTexture = false;

                                            createFarm((TerrainSubFarmType)comTile.mapTile.subTerrain, comTile.mapTile.terrainAmount,
                                                topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceSprite, biom, out bool manMade);
                                        }
                                        break;
                                    case TerrainMainType.Resourses:
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.2f);
                                        createResoursePile((TerrainResourcesType)comTile.mapTile.subTerrain,
                                            topCenter(ref comTile.mapTile, ref subTopLeft));
                                        break;
                                    case TerrainMainType.Building:
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.3f);
                                        bSurfacePolygonTexture = false;
                                        createBuilding(chunk, comTile.sumTile, ref comTile.mapTile, (TerrainBuildingType)comTile.mapTile.subTerrain,
                                            topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceSprite, ref surfaceColor);
                                        break;
                                    case TerrainMainType.AnimalPen:
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.3f);
                                        bSurfacePolygonTexture = false;
                                        createAnimalPen(chunk, ref comTile.mapTile, (TerrainSubAnimalPenType)comTile.mapTile.subTerrain,
                                            topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceColor);
                                        break;
                                    case TerrainMainType.Wall:
                                        bSurfacePolygonTexture = false;
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.1f);
                                        createWall(ref comTile.mapTile, (TerrainWallType)comTile.mapTile.subTerrain,
                                            topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceColor);
                                        break;
                                    case TerrainMainType.Mine:
                                        bSurfacePolygonTexture = false;
                                        createMine((TerrainMineType)comTile.mapTile.subTerrain, comTile.mapTile.orient_variantOrLvl.Value2,
                                            topCenter(ref comTile.mapTile, ref subTopLeft));
                                        break;
                                    case TerrainMainType.Road:
                                        bSurfacePolygonTexture = false;
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.3f);
                                        createRoad((TerrainRoadType)comTile.mapTile.subTerrain, 
                                            topCenter(ref comTile.mapTile, ref subTopLeft), ref surfaceSprite, ref surfaceColor);
                                        break;
                                    case TerrainMainType.Decor:
                                        surfaceColor = ColorExt.Mix(biom.mudColor, surfaceColor, 0.2f);
                                        bSurfacePolygonTexture = false;
                                        createDecor(chunk, comTile.sumTile, ref comTile.mapTile, (TerrainDecorType)comTile.mapTile.subTerrain,
                                            topCenter(ref comTile.mapTile, ref subTopLeft), ref bSurfacePolygonTexture, ref surfacePolygonTexture, ref surfaceColor);
                                        break;
                                }
#if DEBUG
                                //if (surfaceColor == ColorExt.Empty)
                                //{
                                //    throw new Exception("Empty col");
                                //}
#endif
                                block(subTopLeft, surfaceSprite, surfaceColor, ref comTile.mapTile);

                                if (bSurfacePolygonTexture)
                                {
                                    surfaceTexture(comTile.mapTile, subTopLeft, surfaceColor, surfacePolygonTexture);
                                }

                                //DssRef.world.subTileGrid.Set(
                                //    subTileStart.X + x, subTileStart.Y + y,
                                //    subTile);
                            }
                        }
                    }
                }


                verticeData = PolygonLib.BuildVDFromPolygons(
                    new Graphics.PolygonsAndTrianglesColor(terrainPolygons, null));

                //if (tile.IsLand())
                //{
                //    generateWaterEdge_async(chunkGrindex, tile);
                //}
                
               

                void block(Vector2 subTopLeft, SpriteName texture, Color color, ref MapTile1_1 subTile)
                {
                    SpriteName sideTexture = SpriteName.WhiteArea_LFtiles;
                    if (texture == SpriteName.NO_IMAGE)
                    {
                        var ground = GroundPropertiesLib.GroundProperties[(int)subTile.groundType];
                        texture = ground.texture.GetRandom(rnd);
                        sideTexture = ground.sidetexture.GetRandom(rnd);
                    }
                    //int tileIx = Ref.rnd.Int_HighToLowProbability1(3);
                    //switch (tileIx)
                    //{
                    //    case 0:
                    //        texture = SpriteName.DssMapTextureGrass1; break;
                    //    case 1:
                    //        texture = SpriteName.DssMapTextureGrass2; break;
                    //    case 2:
                    //        texture = SpriteName.DssMapTextureGrass3; break;
                    //}

                    //SpriteName sideTexture = SpriteName.WhiteArea_LFtiles;
                    //SpriteName foilTexture = SpriteName.DssMapTextureRockFoil1;

                    //if (subTile.heightValue > MapHeight2.MountainStarHeight)
                    //{
                    //    switch (tileIx)
                    //    {
                    //        case 0:
                    //            texture = SpriteName.DssMapTextureRock1; break;
                    //        case 1:
                    //            texture = SpriteName.DssMapTextureRock2; break;
                    //        case 2:
                    //            texture = SpriteName.DssMapTextureRock3; break;

                    //    }
                    //    sideTexture = SpriteName.DssMapTextureRockSide;
                    //}

                    var topQuad = Graphics.PolygonColor.QuadXZ(
                        subTopLeft - TopQuadOffset,
                        TopQuadScale, false, subTile.groundY,
                        texture,
                        rnd.Bool() ? Dir4.N : Dir4.S,
                        color);

                    var topShape = Graphics.PolygonColor.QuadXZ(
                        subTopLeft,
                        MapTile1_1.ModelScaleV2, false, subTile.groundY,
                        texture,
                        Dir4.N,
                        color);

                    var bottom = topShape;
                    Color bottomCol;

                    bottom.Move(VectorExt.V3FromY(-0.4f));
                    bottomCol = ColorExt.VeryDarkGray;



                    Graphics.PolygonColor left = new Graphics.PolygonColor(
                        bottom.V1nw.Position, bottom.V3ne.Position,
                        topShape.V1nw.Position, topShape.V3ne.Position,
                        sideTexture, Dir4.N,
                        ColorExt.ChangeBrighness(color, -5));
                    left.V1nw.Color = bottomCol;
                    left.V3ne.Color = bottomCol;

                    Graphics.PolygonColor right = new Graphics.PolygonColor(
                        topShape.V0sw.Position, topShape.V2se.Position,
                        bottom.V0sw.Position, bottom.V2se.Position,
                        sideTexture, Dir4.N,
                        ColorExt.ChangeBrighness(color, -5));
                    right.V0sw.Color = bottomCol;
                    right.V2se.Color = bottomCol;

                    Graphics.PolygonColor front = new Graphics.PolygonColor(
                        bottom.V0sw.Position, bottom.V1nw.Position,
                        topShape.V0sw.Position, topShape.V1nw.Position,
                        sideTexture, rnd.Dir4(),
                        ColorExt.ChangeBrighness(color, -10));
                    front.V1nw.Color = bottomCol;
                    front.V3ne.Color = bottomCol;


                    terrainPolygons.Add(topQuad);
                    terrainPolygons.Add(front);
                    terrainPolygons.Add(left);
                    terrainPolygons.Add(right);

                    /*
                    topQuad.Move(VectorExt.V3FromY(-TopQuadOffset.Y));
                    var foilTop = topQuad;
                    foilTop.Move(VectorExt.V3FromY(TopQuadScale.Y));

                    if (Ref.peRnd.ChanceF(0.25f))
                    {
                        int foilCount = Ref.peRnd.Int(6);
                        for (int i = 0; i < foilCount; ++i)
                        {

                            switch (Ref.rnd.Int(3))
                            {

                                case 0:
                                    foilTexture = SpriteName.DssMapTextureGrassFoil1; break;
                                case 1:
                                    foilTexture = SpriteName.DssMapTextureGrassFoil2; break;
                                case 2:
                                    foilTexture = SpriteName.DssMapTextureGrassFoil3; break;
                            }

                            float z1 = -Ref.peRnd.Float(0.2f, 0.8f) * TopQuadScale.X;
                            float z2 = -Ref.peRnd.Float(0.2f, 0.8f) * TopQuadScale.X;

                            Graphics.PolygonColor foil = new Graphics.PolygonColor(
                                topQuad.V0sw.Position, topQuad.V1nw.Position,
                                foilTop.V0sw.Position, foilTop.V1nw.Position,
                                foilTexture, Dir4.S, ColorExt.ChangeBrighness(color, Ref.peRnd.Int(25, 35)));
                            foil.V1nw.Position.Z += z1;
                            foil.V2se.Position.Z += z1;
                            foil.V3ne.Position.Z += z2;
                            foil.V0sw.Position.Z += z2;

                            bottomCol = ColorExt.ChangeBrighness(color, 5);
                            foil.V1nw.Color = bottomCol;
                            foil.V3ne.Color = bottomCol;

                            DssRef.state.detailMap.terrainPolygons.Add(foil);
                        }
                    }
                
*/
                }

            }
        }

        public void generateWaterEdge_async(IntVector2 pos, SumTile4_4 tile)
        {
           /*
            DssRef.state.detailMap.waterEdgePolygons.Clear();

            for (Dir4 dir = 0; dir < Dir4.NUM_NON; ++dir)
            {
                
                if (DssRef.world.tileGrid.TryGet(pos + IntVector2.Dir4Array[(int)dir], out var nTile) && nTile.IsWater())
                {   
                    DssRef.state.detailMap.waterEdgePolygons.AddRange(WaterEdgeBuilder.Get(dir));
                }
            }

            if (DssRef.state.detailMap.waterEdgePolygons.Count > 0)
            {
                waterEdgeVerticeData = PolygonLib.BuildVDFromPolygons(
                   new Graphics.PolygonsAndTrianglesColor(DssRef.state.detailMap.waterEdgePolygons, null));
            }
           */
        }

        Vector3 topCenter(ref MapTile1_1 subTile, ref Vector2 subTopLeft)
        {
            return new Vector3(
                 chunkGrindex.X * MapChunkData8_8.ModelScale + subTopLeft.X,
                 subTile.groundY,
                 chunkGrindex.Y * MapChunkData8_8.ModelScale + subTopLeft.Y);
        }

        void surfaceTexture(MapTile1_1 subTile, Vector2 subTopLeft, Color tileColor, SurfaceTextureType textureType)
        {
            
            Vector3 center = new Vector3(
                subTopLeft.X,
                subTile.groundY,
                subTopLeft.Y);

            
          
            switch (textureType)
            {
                case SurfaceTextureType.Grass:
                    {
                        bool tuft = rnd.Chance(0.06);
                        IntervalF centerRange;
                        Vector2 sz;
                        if (tuft)
                        {
                            centerRange = GrassTuftCenterRange;
                            sz = TuftSize;
                        }
                        else
                        {
                            centerRange = GrassCenterRange;
                            sz = GrassSize;

                            if (rnd.Chance(0.01))
                            {
                                foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_greenfoliage, rnd, VectorExt.AddXZ(center, chunkGrindex.X + MapTile1_1.SubTileHalfWidth, chunkGrindex.Y + MapTile1_1.SubTileHalfWidth), 0.12f));
                            }
                        }


                        int count = rnd.Int(5, 20);
                        for (int i = 0; i < count; ++i)
                        {
                            Vector3 pos = center;
                            pos.X += GrassCenterRange.GetRandom(rnd);
                            pos.Z += GrassCenterRange.GetRandom(rnd);

                            Color bottomCol = ColorExt.ChangeBrighness(tileColor, 4);
                            Color topCol = bottomCol;

                            double rndCol = rnd.Double();
                            if (rndCol < 0.7)
                            {
                                topCol = ColorExt.ChangeBrighness(topCol, 6);
                            }
                            else if (rndCol < 0.9)
                            {//Red tint
                                topCol.R = Bound.Byte(topCol.R + 10);
                            }
                            else
                            {//Yellow tint
                                topCol.G = Bound.Byte(topCol.G + 8);
                                topCol.B = Bound.Byte(topCol.B + 8);
                            }

                            Graphics.PolygonColor straw = new PolygonColor();
                            //Bottom left
                            straw.V2se.Position = pos;
                            straw.V2se.Position.X -= sz.X * 0.5f;
                            straw.V3ne.Color = bottomCol;

                            //Bottom right
                            straw.V3ne.Position = straw.V2se.Position;
                            straw.V3ne.Position.X += sz.X;
                            straw.V2se.Color = bottomCol;

                            //Top left
                            straw.V0sw.Position = straw.V2se.Position;
                            straw.V0sw.Position.Y += sz.Y;
                            straw.V1nw.Color = topCol;

                            //Top right
                            straw.V1nw.Position = straw.V3ne.Position;
                            straw.V1nw.Position.Y += sz.Y;
                            straw.V0sw.Color = topCol;

                            straw.setSprite(SpriteName.WhiteArea_LFtiles, Dir4.N);

                            terrainPolygons.Add(straw);
                        }
                    }
                    break;
                //case SurfaceTextureType.Sand:
                //    {
                //        int count = rnd.Int(24, 30);
                //        for (int i = 0; i < count; ++i)
                //        {
                //            Vector2 pos = Vector2.Zero;
                //            pos.X = center.X + GrassCenterRange.GetRandom(rnd);
                //            pos.Y = center.Z + GrassCenterRange.GetRandom(rnd);
                                
                //            Color color = ColorExt.ChangeBrighness(tileColor, rnd.Int(-6, 20));

                //            DssRef.state.mapLayerNear.terrainPolygons.Add(
                //                PolygonColor.QuadXZ(pos, SandSize, true,
                //                center.Y + 0.001f, SpriteName.WhiteArea_LFtiles, Dir4.N,
                //                color));
                //        }
                //    }
                //    break;
            }
            
        }


        //FoliageModel newFoliage()
        //{
        //    FoliageModel result;
        //    if (!foliagePool.TryPop(out result))
        //    {
        //        result = new FoliageModel();
        //    }
        //    foliageModels.Add(result);
        //    return result;
        //}

        void createRoad(TerrainRoadType type, Vector3 wp, ref SpriteName surfaceSprite, ref Color surfaceColor)
        {
            //surfaceColor.Deconstruct(out byte r, out byte g, out byte b);
            //surfaceColor = new Color(r + 30, g + 30, b + 20);

            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;

            
            switch (type)
            {
                case TerrainRoadType.DirtRoad:
                    surfaceSprite = SpriteName.warsFoliageDirtRoad;
                    break;
                case TerrainRoadType.GravelRoad:
                    surfaceColor = ColorExt.ChangeBrighness(surfaceColor, 20);
                    surfaceSprite = SpriteName.DssMapTextureGravelRoad1;
                    break;
                case TerrainRoadType.CobblestoneRoad:
                    surfaceColor = ColorExt.ChangeBrighness(surfaceColor, 20);
                    surfaceSprite = SpriteName.DssMapTextureCobbleRoad1;
                    break;
                case TerrainRoadType.PavedRoad:
                    surfaceColor = ColorExt.ChangeBrighness(surfaceColor, 20);
                    surfaceSprite = SpriteName.DssMapTexturePavedRoad1;
                    break;

                case TerrainRoadType.Square:
                    surfaceColor = SquareGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_square, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainRoadType.PavementStreet:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pavement, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainRoadType.PavementFlower:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pavement, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainRoadType.PavementRectFlower:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pavement, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainRoadType.PavementLamp:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pavement, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainRoadType.PavemenFountain:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pavement, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;

            }
        }

        void createFoliage(TerrainSubFoilType type, int sizeValue, Vector3 wp, ref SpriteName surfaceSprite, Biom biom, out bool manMade)
        {
            wp.X += FoliageCenterRange.GetRandom(rnd);
            wp.Z += FoliageCenterRange.GetRandom(rnd);

            switch (type)
            {
                case TerrainSubFoilType.TallGrass:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_tallgrass, rnd, wp, 0.12f));
                    break;
                case TerrainSubFoilType.LargeStones:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_stoneblock, rnd, wp, 0.12f));
                    break;
                case TerrainSubFoilType.Bush:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_bush1, rnd, wp, 0.12f));
                    break;
                case TerrainSubFoilType.Herbs:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_herbs, rnd, wp, 0.12f));
                    break;
                case TerrainSubFoilType.SmallStones:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fo_stone1, rnd, wp, 0.12f));
                    break;
                case TerrainSubFoilType.TreeHard:
                    manMade = false;
                    //surfaceSprite = SpriteName.warsFoliageRoundShadow;
                    foliageModels.Add(new FoliageModel(biom.treeHard, rnd, wp, 0.03f + 0.0012f * sizeValue));
                    break;
                case TerrainSubFoilType.TreeSoft:
                    manMade = false;
                    //surfaceSprite = SpriteName.warsFoliageRoundShadow;
                    foliageModels.Add(new FoliageModel(biom.treeHard, rnd, wp, 0.03f + 0.0012f * sizeValue));
                    break;

                case TerrainSubFoilType.DryWood:
                    manMade = false;
                    //surfaceSprite = SpriteName.warsFoliageRoundShadow;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_tree_dry, rnd, wp, 0.12f));
                    break;

                case TerrainSubFoilType.TreeSoftSprout:
                case TerrainSubFoilType.TreeHardSprout:
                    manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.fol_sprout, rnd, wp, 0.05f + 0.01f * sizeValue));
                    break;

                default:
                    throw new NotImplementedException();
            }

        }

        void createFarm(TerrainSubFarmType type, int sizeValue, Vector3 wp, ref SpriteName surfaceSprite, Biom biom, out bool manMade)
        {
            wp.X += FoliageCenterRange.GetRandom(rnd);
            wp.Z += FoliageCenterRange.GetRandom(rnd);

            switch (type)
            {

                case TerrainSubFarmType.TreeApple:
                    manMade = true;
                    orchid(LootFest.VoxelModelName.tree_apple);
                    break;
                case TerrainSubFarmType.TreeBanana:
                    manMade = false;
                    orchid(LootFest.VoxelModelName.tree_banana);
                    break;


                case TerrainSubFarmType.WheatFarm:
                    manMade = true;
                    farm(3, false);
                    break;
                case TerrainSubFarmType.LinenFarm:
                    manMade = true;
                    farm(4, false);
                    break;
                case TerrainSubFarmType.HempFarm:
                    manMade = true;
                    farm(6, false);
                    break;
                case TerrainSubFarmType.RapeSeedFarm:
                    manMade = true;
                    farm(5, false);
                    break;

                case TerrainSubFarmType.WheatFarmUpgraded:
                    manMade = true;
                    farm(3, true);
                    break;
                case TerrainSubFarmType.LinenFarmUpgraded:
                    manMade = true;
                    farm(4, true);
                    break;
                case TerrainSubFarmType.HempFarmUpgraded:
                    manMade = true;
                    farm(6, true);
                    break;
                case TerrainSubFarmType.RapeSeedFarmUpgraded:
                    manMade = true;
                    farm(5, true);
                    break;
                default:
                    throw new NotImplementedException();
            }

            void orchid(LootFest.VoxelModelName model)
            {
                int frame = 0;

                if (sizeValue >= TerrainContent.OrchardReady)
                {
                    frame = 5;
                }
                else if (sizeValue == TerrainContent.OrchardPlucked)
                {
                    frame = 3;
                }
                else if (sizeValue < TerrainContent.OrchardPlucked)
                {
                    frame = MathExt.MultiplyInt((double)sizeValue / TerrainContent.OrchardPlucked, 3.0);
                }
                else
                {
                    frame = 4;
                }
                foliageModels.Add(new FoliageModel(model, frame, wp, 0.1f));
            }

            void farm(int readyFrame, bool upgraded)
            {
                int frame = TerrainContent.FarmCulture_Empty;
                if (sizeValue >= TerrainContent.FarmCulture_ReadySize)
                {
                    frame = readyFrame;
                }
                else if (sizeValue >= TerrainContent.FarmCulture_HalfSize)
                {
                    frame = 2;
                }
                else if (sizeValue > TerrainContent.FarmCulture_Empty)
                {
                    frame = 1;
                }
                foliageModels.Add(new FoliageModel(upgraded ? LootFest.VoxelModelName.fol_farmculture2 : LootFest.VoxelModelName.fol_farmculture, frame, wp, 0.1f));
            }

        }

        void createWall(ref MapTile1_1 subTile, TerrainWallType buildingType, Vector3 wp, ref Color surfaceColor)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;

            
            surfaceColor = ColorExt.ChangeBrighness(surfaceColor, -30);

            switch (buildingType)
            {
                
                case TerrainWallType.Palisade:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_palisade, 0, wp, Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.DirtWall:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_dirtwall, 0, VectorExt.AddY(wp, -0.02f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.DirtTower:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_dirttower, 0, VectorExt.AddY(wp, -0.02f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.WoodWall:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_woodwall, 0, VectorExt.AddY(wp, -0.02f), Map.MapData.MapTile1_1.ModelScale * 1.5f));
                    break;
                case TerrainWallType.WoodTower:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_woodtower, 0, VectorExt.AddY(wp, -0.02f), Map.MapData.MapTile1_1.ModelScale * 1.5f));
                    break;
                case TerrainWallType.StoneWall:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 0, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.StoneTower:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonetower, 0, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.StoneWallGreen:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 1, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.StoneWallBlueRoof:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 2, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.StoneWallWoodHouse:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 3, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;
                case TerrainWallType.StoneGate:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 5, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * 1.5f));
                    break;
                

                default:
                    throw new NotImplementedException();

            }

        }

        void createAnimalPen(MapChunkData8_8 tile, ref MapTile1_1 subTile, TerrainSubAnimalPenType buildingType, Vector3 wp, ref Color surfaceColor)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;

            switch (buildingType)
            {
                case TerrainSubAnimalPenType.BoarHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Boar, TerrainContent.BoarGrowth);
                    break;

                case TerrainSubAnimalPenType.BoarPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Boar, TerrainContent.BoarGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.PigPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Pig, TerrainContent.PigGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.FowlHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Fowl, TerrainContent.FowlGrowth);
                    break;
                case TerrainSubAnimalPenType.FowlPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Fowl, TerrainContent.FowlGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.HenPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Hen, TerrainContent.HenGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.OxHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Oxen, TerrainContent.OxenGrowth);
                    break;
                case TerrainSubAnimalPenType.OxenPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Oxen, TerrainContent.OxenGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.KineOxenPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.KineOxen, TerrainContent.KineOxenGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.DogHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Dog, TerrainContent.DogGrowth);
                    break;
                case TerrainSubAnimalPenType.DogCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Dog, TerrainContent.DogGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.HoundCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Hound, TerrainContent.HoundGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.PonyHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Pony, TerrainContent.PonyGrowth);
                    break;
                case TerrainSubAnimalPenType.PonyPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Pony, TerrainContent.PonyGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.HorsePen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Horse, TerrainContent.HorseGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WarHorsePen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WarHorse, TerrainContent.WarHorseGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.DraftHorsePen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.DraftHorse, TerrainContent.DraftHorseGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;


                case TerrainSubAnimalPenType.WildPigPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WildPig, TerrainContent.WildPigGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WildHogPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WildHog, TerrainContent.WildHogGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WarHogPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WarHog, TerrainContent.WarHogGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.StagHogPen:
                    animals(tile, ref subTile, ref wp, ItemResourceType.StagHog, TerrainContent.StagHogGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.WolfHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Wolf, TerrainContent.WolfGrowth);
                    break;
                case TerrainSubAnimalPenType.WolfCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Wolf, TerrainContent.WolfGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WargCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Warg, TerrainContent.WargGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.AlphaWargCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.AlphaWarg, TerrainContent.AlphaWargGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.CatHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WildCat, TerrainContent.WildCatGrowth);
                    break;
                case TerrainSubAnimalPenType.WildCatCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WildCat, TerrainContent.WildCatGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.LionCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Lion, TerrainContent.LionGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WarLionCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WarLion, TerrainContent.WarLionGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainSubAnimalPenType.ElephantHabitat:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Elephant, TerrainContent.ElephantGrowth);
                    break;
                case TerrainSubAnimalPenType.ElephantCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Elephant, TerrainContent.ElephantGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.WarElephantCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.WarElephant, TerrainContent.WarElephantGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainSubAnimalPenType.OliphantCage:
                    animals(tile, ref subTile, ref wp, ItemResourceType.Oliphant, TerrainContent.OliphantGrowth);
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_pen, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                default:
                    throw new NotImplementedException(buildingType.ToString());
            }
        }
        
        static readonly Color SquareGroundCol = new Color(102,102,115);
        void createBuilding(MapChunkData8_8 tile, SumTile4_4 sumTile, ref MapTile1_1 subTile, TerrainBuildingType buildingType, Vector3 wp, ref SpriteName surfaceSprite, ref Color surfaceColor)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;

            switch (buildingType)
            {
                

                case TerrainBuildingType.WorkerTent:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_tenthut, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.WorkerHut:
                    surfaceSprite = SpriteName.DssMapTextureStructureGroundCirkular;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workerhut, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;
                case TerrainBuildingType.WorkerHutLarge:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workerhut_long, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
               
                case TerrainBuildingType.GuardHouse_Small:
                    {

                        surfaceSprite = SpriteName.DssMapTextureStructureGroundCirkular;
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_guard_house, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(faction, 7, wp + new Vector3(Map.MapData.MapTile1_1.ModelScale * 0.22f, 0.002f, -0.004f), Map.MapData.MapTile1_1.ModelScale * 0.8f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                case TerrainBuildingType.GuardHouse_Large:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_guard_house, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 7, wp + new Vector3(Map.MapData.MapTile1_1.ModelScale * 0.22f, 0.002f, -0.004f), Map.MapData.MapTile1_1.ModelScale * 0.8f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainBuildingType.SoldiersQuarter_Small:
                    surfaceSprite = SpriteName.DssMapTextureStructureGroundCirkular;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_quarters, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.2f));
                    break;

                case TerrainBuildingType.SoldiersQuarter_Large:
                    surfaceSprite = SpriteName.DssMapTextureStructureGroundCirkular;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_quarters, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.2f));
                    break;

                case TerrainBuildingType.Stakes:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_palisade, 0, VectorExt.AddY(wp, -0.01f), Map.MapData.MapTile1_1.ModelScale * 0.8f));
                    break;

                case TerrainBuildingType.Tavern:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_tavern, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.Storehouse:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storehouse, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.LocalTransport:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 0, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                //case TerrainBuildingType.PostalLevel2:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 1, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                //case TerrainBuildingType.PostalLevel3:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 2, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                case TerrainBuildingType.MerchantTransport:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 3, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                //case TerrainBuildingType.RecruitmentLevel2:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 4, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                //case TerrainBuildingType.RecruitmentLevel3:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 5, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                case TerrainBuildingType.ArmedTransport:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 6, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                //case TerrainBuildingType.GoldDeliveryLevel2:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 7, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                //case TerrainBuildingType.GoldDeliveryLevel3:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_postal, 8, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                //    break;
                case TerrainBuildingType.SoldierBarracks:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.ArcherBarracks:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.WarmachineBarracks:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                //case TerrainBuildingType.KnightsBarracks:
                //    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                //    break;
                case TerrainBuildingType.GunBarracks:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 5, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.CannonBarracks:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 6, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.AnimalTrainer:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_barracks, 6, wp, Map.MapData.MapTile1_1.ModelScale * 0.4f));
                    break;

                case TerrainBuildingType.CityHall_Unclaimed:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonehall, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    }
                    break;
                case TerrainBuildingType.CityHall_Tent:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonehall, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 8, wp + new Vector3(0.013f, -0.008f, 0.07f), Map.MapData.MapTile1_1.ModelScale * 1.1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                case TerrainBuildingType.ExpansionHall_Lvl1:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_expansionhall, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    }
                    break;
                case TerrainBuildingType.ExpansionHall_Lvl2:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_expansionhall, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    }
                    break;
                case TerrainBuildingType.ExpansionHall_Lvl3:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_expansionhall, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    }
                    break;
                case TerrainBuildingType.CityHall_Village:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonehall, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    
                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 8, wp + new Vector3(0.013f, -0.020f, 0.07f), Map.MapData.MapTile1_1.ModelScale * 1.1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                case TerrainBuildingType.CityHall_Town:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonehall, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 8, wp + new Vector3(0.013f, -0.025f, 0.07f), Map.MapData.MapTile1_1.ModelScale * 1.2f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                case TerrainBuildingType.CityHall_Capital:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonehall, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 8, wp + new Vector3(0.012f, 0.002f, 0.07f), Map.MapData.MapTile1_1.ModelScale * 1.2f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                case TerrainBuildingType.ServiceMenHouse_Small:
                    surfaceSprite = SpriteName.DssMapTextureStructureGroundCirkular;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_smallhouse, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.ServiceMenHouse_Large:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_bighouse, rnd, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                
                case TerrainBuildingType.Work_Cook:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.Work_Bench:
                    surfaceSprite = SpriteName.DssMapTextureGeneralWithStones1;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainBuildingType.Work_CoalPit:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 4, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;

                case TerrainBuildingType.Work_Smith:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.2f));
                    break;
                case TerrainBuildingType.Work_Whitesmith:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 10, wp, Map.MapData.MapTile1_1.ModelScale * 1.2f));
                    break;
                case TerrainBuildingType.Smelter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 5, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;
                case TerrainBuildingType.Foundry:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 6, wp, Map.MapData.MapTile1_1.ModelScale * 1.2f) );
                    break;
                case TerrainBuildingType.Armory:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 8, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainBuildingType.Chemist:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 7, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;
                case TerrainBuildingType.Gunmaker:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 9, wp, Map.MapData.MapTile1_1.ModelScale * 1.4f));
                    break;

                case TerrainBuildingType.Brewery:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
               
                case TerrainBuildingType.WaterResovoir:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_water, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;

                case TerrainBuildingType.Carpenter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_carpenter, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.WoodCutter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_quarry, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.StoneCutter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_quarry, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.TrappersHut:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_trapper, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;

                case TerrainBuildingType.Nobelhouse:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_nobelhouse, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainBuildingType.Embassy:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_nobelhouse, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainBuildingType.Logistics:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, subTile.terrainAmount - 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;
                case TerrainBuildingType.Economics:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, 5, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.TingsHouse:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, 6, wp, Map.MapData.MapTile1_1.ModelScale * 1.1f));
                    break;
                case TerrainBuildingType.ManorLord:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.GreatHall:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1.1f));
                    break;
                case TerrainBuildingType.Bank:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_bank, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;
                case TerrainBuildingType.CoinMinter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_bank, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;
                case TerrainBuildingType.School:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_logistic, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1.0f));
                    break;

               

                case TerrainBuildingType.ImmigrationTent:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_tent, 0, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.ResearchCenter:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_research, 1, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.BookPress:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_research, 0, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;

                case TerrainBuildingType.Smoker:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_meatstation, 2, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.Pottery:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 10, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.Butcher:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_meatstation, 0, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.ShieldMaker:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workstation, 11, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainBuildingType.Dryer:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_meatstation, 3, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.DryingPan:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 12, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.MaterialStorage:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 0, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.FoodStorage:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 2, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.WeaponStorage:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 3, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.ArmorStorage:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 1, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                case TerrainBuildingType.AnimalStorage:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 4, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;

                case TerrainBuildingType.Cesspit:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_storage, 5, wp, Map.MapData.MapTile1_1.ModelScale * 0.9f));
                    break;
                default:
                    throw new NotImplementedException(buildingType.ToString());
            }
        }

        static readonly Color GardenGrassCol = new Color(104, 146, 70);
        static readonly Color GardenGrassColShadow = new Color(90, 135, 60);
        static readonly Color PavementGroundCol = new Color(92, 92, 136);

        void createDecor(MapChunkData8_8 tile, SumTile4_4 sumTile, ref MapTile1_1 subTile, TerrainDecorType decorType, Vector3 wp, ref bool bSurfacePolygonTexture, ref SurfaceTextureType surfacePolygonTexture, ref Color surfaceColor)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;

            switch (decorType) 
            {
                case TerrainDecorType.Statue_ThePlayer:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_statue, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;

                case TerrainDecorType.GardenFourBushes:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassColShadow;
                    surfacePolygonTexture = SurfaceTextureType.Grass;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_garden, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainDecorType.GardenLongTree:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassColShadow;
                    surfacePolygonTexture = SurfaceTextureType.Grass;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_garden, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainDecorType.GardenWalledBush:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassCol;
                    surfacePolygonTexture = SurfaceTextureType.Grass;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_garden, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;
                case TerrainDecorType.GardenGrass:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassCol;
                    surfacePolygonTexture = SurfaceTextureType.Grass;                    
                    break;
                case TerrainDecorType.GardenBird:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassCol;
                    surfacePolygonTexture = SurfaceTextureType.Grass;
                    animals(tile, ref subTile, ref wp, ItemResourceType.Pheasant, TerrainContent.Pheasant);//1);
                    break;

                case TerrainDecorType.GardenMemoryStone:
                    bSurfacePolygonTexture = true;
                    surfaceColor = GardenGrassCol;
                    surfacePolygonTexture = SurfaceTextureType.Grass;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_garden, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1.3f));
                    break;

                case TerrainDecorType.Statue_Leader:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_statue, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.Statue_Lion:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_statue, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.Statue_Horse:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_statue, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.Statue_Pillar:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_statue, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;

                case TerrainDecorType.DiplomaticStatue_ThumbsUpWest:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_netstatue, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.DiplomaticStatue_ThumbsUpEast:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_netstatue, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.DiplomaticStatue_InsultWest:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_netstatue, 2, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.DiplomaticStatue_InsultEast:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_netstatue, 3, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;
                case TerrainDecorType.DiplomaticStatue_GoldenPoop:
                    surfaceColor = PavementGroundCol;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.decor_netstatue, 4, wp, Map.MapData.MapTile1_1.ModelScale * 1f));
                    break;

                case TerrainDecorType.FlagPole_LongBanner:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 0, wp + new Vector3(0.011f, 0.009f, -0.032f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        } 
                    }
                    break;

                case TerrainDecorType.FlagPole_Banner:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel( faction, 1, wp + new Vector3(0.011f, 0.009f, -0.032f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_SlimBanner:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 0, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 2, wp + new Vector3(0.011f, 0.009f, -0.032f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_Flag:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 3, wp + new Vector3(0.001f, 0.009f, -0.038f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_FlagRound:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 4, wp + new Vector3(0.001f, 0.009f, -0.038f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_FlagLarge:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 5, wp + new Vector3(0.001f, 0.009f, -0.038f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_Streamer:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 6, wp + new Vector3(0.001f, 0.009f, -0.038f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;

                case TerrainDecorType.FlagPole_Triangle:
                    {
                        foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_flagpole, 1, wp, Map.MapData.MapTile1_1.ModelScale * 1f));

                        var faction = sumTile.pcity.Faction();
                        if (faction != null)
                        {
                            var flag = new FoliageModel(
                            faction, 7, wp + new Vector3(0.001f, 0.009f, -0.038f), Map.MapData.MapTile1_1.ModelScale * 1f);
                            foliageModels.Add(flag);
                        }
                    }
                    break;
                     
                case TerrainDecorType.StoneHouse:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_stonewall, 6, VectorExt.AddY(wp, -0.03f), Map.MapData.MapTile1_1.ModelScale * WallSize));
                    break;

                default:
                    throw new NotImplementedException();
            }
        }

        void animals(MapChunkData8_8 chunk, ref MapTile1_1 subTile, ref Vector3 wp, ItemResourceType animalType, AnimalPenGrowth penGrowth)
        {
            if (chunk.OutOfRenderTimeOut())
            {
                if (animalData == null)
                {
                    animalData = new List<AnimalData>(8);
                }

                int count = penGrowth.visualCount(subTile.terrainAmount);
                var animal = new AnimalData(wp, animalType);
                for (int i = 0; i < count; i++)
                {
                    animalData.Add(animal);
                }
            }
        }

        void createMine(TerrainMineType mineType, int level, Vector3 wp)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;
            
            float scale = Map.MapData.MapTile1_1.ModelScale * 1.4f;

            switch (mineType)
            {
                case TerrainMineType.PointOfInterest:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.interest_treasure, 0, wp, scale * 0.8f));
                    break;
                case TerrainMineType.Explored1:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 10, wp, scale * 0.3f));

                    break;
                case TerrainMineType.Explored2:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 3, wp, scale * 0.5f));

                    break;
                case TerrainMineType.ExploredFully:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 3, wp, scale * 0.5f));

                    break;

                case TerrainMineType.WaterWell:
                case TerrainMineType.WaterNaturalSpring:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_water, 1, wp, Map.MapData.MapTile1_1.ModelScale * 0.7f));
                    break;
                case TerrainMineType.BogIron:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 3, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.ClayPit:
                    //manMade = false;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 10, wp, scale));
                    digSite();
                    break;
                
                case TerrainMineType.IronOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 0, wp, scale) );
                    digSite();
                    break;
                case TerrainMineType.Coal:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 2, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.TinOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 6, wp, scale));
                    digSite();
                    break;                
                case TerrainMineType.CopperOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 9, wp, scale));
                    digSite();
                    break;                
                case TerrainMineType.LeadOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 7, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.SilverOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 4, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.GoldOre:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 1, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.Mithril:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 8, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.Salt:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 11, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.StoneBlock:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 13, wp, scale));
                    digSite();
                    break;
                case TerrainMineType.Sulfur:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_mine, 5, wp, scale));
                    digSite();
                    break;

                default:
                    throw new NotImplementedException();
            }  
            
            void digSite()
            {
                if (level > 0)
                {
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.city_workerhut, 0, VectorExt.AddY( wp, 0.03f), Map.MapData.MapTile1_1.ModelScale * 0.6f));
                }
            }
        }

        void createResoursePile(TerrainResourcesType resourceType, Vector3 wp)
        {
            wp.X += MapTile1_1.SubTileHalfWidth;
            wp.Z += MapTile1_1.SubTileHalfWidth;
            //LootFest.VoxelModelName modelName;
            float scale = Map.MapData.MapTile1_1.ModelScale * 1.4f;

            switch (resourceType)
            {
               
                case TerrainResourcesType.Wood:
                    scale = 0.1f;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.resource_tree, rnd, wp, scale));
                    break;
                case TerrainResourcesType.Rubble:
                    scale = 0.1f;
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.resource_rubble, rnd, wp, scale));
                    break;

                case TerrainResourcesType.TreasureRuins:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.interest_treasure, 3, wp, scale * 0.6f));
                    break;

                case TerrainResourcesType.TreasureChest:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.interest_treasure, 2, wp, scale * 0.6f));
                    break;

                case TerrainResourcesType.TreasureScrolls:
                    foliageModels.Add(new FoliageModel(LootFest.VoxelModelName.interest_treasure, 1, wp, scale * 0.8f));
                    break;

                default:
                    throw new NotImplementedException();
            }

            

        }

        public void uploadGpuBuffers()
        {
            model.Visible = false;
            if (verticeData != null)
            {
                model.BuildFromVerticeData(verticeData,
                    new List<int> { verticeData.DrawData.numTriangles / 2 },
                    Texture);
                
                PolygonLib.VerticeDataPool.Push(verticeData);
                verticeData = null;

                if (waterEdgeVerticeData != null && waterEdgeVerticeData.Vertices.count > 0)
                {
                    waterEdgeModel.BuildFromVerticeData(waterEdgeVerticeData,
                    new List<int> { waterEdgeVerticeData.DrawData.numTriangles / 2 },
                     LoadedTexture.waterEdge);

                    PolygonLib.VerticeDataPool.Push(waterEdgeVerticeData);
                    waterEdgeVerticeData = null;

                    waterEdgeModel.Visible = true;
                    //waterEdgeModel.Color = Color.DarkGray;
                }

                model.Visible = true;
            }
        }

        public void finishAddToRender()
        {
            for (int i = 0; i < foliageModels.Count; ++i)
            {
                ref var m = ref foliageModels.array[i];
                m.addToRender();
            }
           
            if (!PlatformSettings.LoadResourcesInBackground && animalData != null)
            {
                foreach (var m in animalData)
                {
                    m.create(chunkGrindex);
                }
            }


            renderState = DetailMapTileState.InRender;

            if (PlatformSettings.LoadResourcesInBackground && animalData != null && animalData.Count > 0)
            {
                AnimalData[] animals = animalData.ToArray();
                int gen = generation;
                IntVector2 chunkPos = chunkGrindex;
                var world = DssRef.world;
                Ref.update.AddSyncAction(() =>
                {
                    if (generation == gen &&
                        exitRender == DetailMapTileExitState.None &&
                        DssRef.world == world &&
                        DssRef.state != null && !DssRef.state.exitThreads)
                    {
                        foreach (var m in animals)
                        {
                            m.create(chunkPos);
                        }
                    }
                });
            }
        }

        public void synchToRender()
        {
            uploadGpuBuffers();
            finishAddToRender();
        }
        public void recycle()
        {
            //add = false;
            DeleteMe();
        }

        public void DeleteMe()
        {
            generation++;
            model.Visible = false;
            if (waterEdgeModel != null)
            {
                waterEdgeModel.Visible = false;
            }

            for (int i = 0; i < foliageModels.Count; ++i)
            {
                foliageModels[i].DeleteMe();
            }
            foliageModels.Clear();

            animalData?.Clear();

            exitRender =  DetailMapTileExitState.None;
            renderState = DetailMapTileState.None;
        }
    }

    enum DetailMapTileState
    { 
        None,
        AddToRender,
        InRender,
        //ExitRender,
    }

    enum DetailMapTileExitState
    { 
        None,
        Prepare,
        ExitRender,
    }
}
