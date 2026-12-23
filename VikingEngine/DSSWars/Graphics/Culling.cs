using Microsoft.Xna.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using VikingEngine.DSSWars.Data;
using VikingEngine.Engine;
using VikingEngine.LootFest.Data;
using static VikingEngine.PJ.Bagatelle.BagatellePlayState;
using VikingEngine.PJ.Moba.GO;
using VikingEngine.DSSWars.Map.MapLayer;
using VikingEngine.DSSWars.Map.MapData;

namespace VikingEngine.DSSWars
{
    class Culling
    {
        public const byte NoRender = 0;
        //public const byte EnterRender = 2;
        //public const byte Render = 1;

        public PlayerCulling[] players;
        public bool cullingStateA = true;
        public bool playerInDetailView = false;

        public Culling()
        {
            players = new PlayerCulling[Ref.draw.ActivePlayerScreens.Count];

            for (int cameraIndex = 0; cameraIndex < Ref.draw.ActivePlayerScreens.Count; ++cameraIndex)
            {
                players[cameraIndex] = new PlayerCulling(cameraIndex);
            }
        }

        public bool outsidePlayerAttension(IntVector2 tilePos)
        {
            foreach (var p in players)
            {
                if (p.insidePlayerAttension(cullingStateA, tilePos))
                { 
                    return false;
                }
            }

            return true;
        }

        public bool insidePlayerAttension_sub(IntVector2 subtilePos)
        {
            foreach (var p in players)
            {
                if (p.insidePlayerAttension(cullingStateA, subtilePos))
                {
                    return false;
                }
            }

            return true;
        }

        public void asynch_update(float time)
        {
            
            asynch_updateTiles();
            
            foreach (var p in DssRef.state.localPlayers)
            {
                p.unitsPixelTexture.asynch_Begin();
            }

            var factions = DssRef.world.factions.counter();
            while (factions.Next())
            {
                factions.sel.asynchCullingUpdate(time, cullingStateA);
            }
            var citiesC = DssRef.world.cities.counter();
            while (citiesC.Next()) //foreach (var m in DssRef.world.cities)
            {
                citiesC.sel.asynchCullingUpdate(time, cullingStateA);
            }

            foreach (var lp in DssRef.state.localPlayers)
            {
                lp.asynchCullingUpdate(time, cullingStateA);
            }

            var remoteC = DssRef.state.remotePlayers.counter();
            while (remoteC.Next())
            {
                remoteC.sel.asynchCullingUpdate(time, cullingStateA);
            }

            foreach (var p in DssRef.state.localPlayers)
            {
                p.unitsPixelTexture.complete();
            }
            
        }

        void asynch_updateTiles()
        {
            foreach (var p in players)
            {
                p.asynch_clearupdate(!cullingStateA);
            }

            bool detailview = false;
            foreach (var p in players)
            {
                p.asynch_update(!cullingStateA, ref detailview);
                
            }
            playerInDetailView = detailview;

            cullingStateA = !cullingStateA;
            DssRef.state?.detailLayerThread?.WakeUp();
        }

        public void InRender_Asynch(ref bool enterRender_overviewLayer, ref bool enterRender_detailLayer, IntVector2 mapTilePos)
        {
            if (DssRef.world.chunkGrid.TryGet(WP.MaptileToChunk(mapTilePos), out Map.MapData.MapChunkData8_8 tile))
            {
                if (cullingStateA)
                { GetRenderState_enter(ref tile.bits_renderStateA, ref enterRender_overviewLayer, ref enterRender_detailLayer); }
                else
                { GetRenderState_enter(ref tile.bits_renderStateB, ref enterRender_overviewLayer, ref enterRender_detailLayer); }
               
            }
        }

        public void InRender_Asynch(ref bool enterRender_overviewLayer, ref bool enterRender_detailLayer, bool bStateA, IntVector2 mapTilePos, int cameraIx)
        {
          
            var state = bStateA ? players[cameraIx].stateA : players[cameraIx].stateB;
            if (state.enterArea.IntersectPoint(mapTilePos))
            {
                enterRender_overviewLayer = state.midLayer;
                enterRender_detailLayer = state.detailLayer;
            }
            else
            {
                enterRender_overviewLayer = false;
                enterRender_detailLayer = false;
            }
        }

        public bool InRender_Asynch(int playerIx, bool bStateA, ref IntVector2 mapTilePos)
        {           
            var state = bStateA ? players[playerIx].stateA : players[playerIx].stateB;
            return state.enterArea.IntersectPoint(mapTilePos);
        }

        public void InRender_Asynch(ref bool enterRender_overviewLayer, ref bool enterRender_detailLayer, bool bStateA, ref IntVector2 minpos, ref IntVector2 maxpos)
        {
            
            bool overviewLayer = false;
            bool detailLayer = false;

            for (int cameraIndex = 0; cameraIndex < Ref.draw.ActivePlayerScreens.Count; ++cameraIndex)
            {
                var state = bStateA ? players[cameraIndex].stateA : players[cameraIndex].stateB;
                if (state.enterArea.IntersectRect(minpos, maxpos))
                {
                    overviewLayer |= state.midLayer;
                    detailLayer |= state.detailLayer;
                }
            }

            enterRender_overviewLayer = overviewLayer;
            enterRender_detailLayer = detailLayer;
        }

        public void InRender_Asynch(ref bool enterRender_overviewLayer, ref bool enterRender_detailLayer, bool bStateA, bool inFogView, ref Vector2 minWp, ref Vector2 maxWp)
        {
            bool enterOverview = false;
            bool enterDetail = false;

            if (inFogView)
            {
                for (int cameraIndex = 0; cameraIndex < Ref.draw.ActivePlayerScreens.Count; ++cameraIndex)
                {
                    var state = bStateA ? players[cameraIndex].stateA : players[cameraIndex].stateB;
                    if (state.enterArea.IntersectRect(minWp * MapTile1_1.ModelScale_Inv, maxWp * MapTile1_1.ModelScale_Inv))
                    {
                        enterOverview |= state.midLayer;
                        enterDetail |= state.detailLayer;
                    }
                }
            }
            enterRender_overviewLayer = enterOverview;
            enterRender_detailLayer = enterDetail;
           
        }

        const byte TerrainOverview_EnterRenderBit = 1, TerrainOverview_InRenderBit = 2, UnitDetail_EnterRenderBit = 4, UnitDetail_InRenderBit = 8;

        public static void SetRenderState(ref byte renderState, 
            bool terrainOverviewLayer_enterRender, bool terrainOverviewLayer_inRender, 
            bool unitDetailLayer_enterRender, bool unitDetailLayer_inRender)
        {
            if (terrainOverviewLayer_enterRender)
            {
                renderState |= TerrainOverview_EnterRenderBit;
            }
            if (terrainOverviewLayer_inRender)
            {
                renderState |= TerrainOverview_InRenderBit;
            }
            if (unitDetailLayer_enterRender)
            {
                renderState |= UnitDetail_EnterRenderBit;
            }
            if (unitDetailLayer_inRender)
            {
                renderState |= UnitDetail_InRenderBit;
            }
        }

        public static void GetRenderState(ref byte renderState, 
            out bool terrainOverviewLayer_enterRender, out bool terrainOverviewLayer_inRender, 
            out bool unitDetailLayer_enterRender, out bool unitDetailLayer_inRender)
        {
            terrainOverviewLayer_enterRender = (renderState & TerrainOverview_EnterRenderBit) != 0;
            terrainOverviewLayer_inRender = (renderState & TerrainOverview_InRenderBit) != 0;
            unitDetailLayer_enterRender = (renderState & UnitDetail_EnterRenderBit) != 0;
            unitDetailLayer_inRender = (renderState & UnitDetail_InRenderBit) != 0;
        }

        public static void GetRenderState_enter(ref byte renderState, ref bool terrainOverviewLayer_enterRender, ref bool unitDetailLayer_enterRender)
        {
            terrainOverviewLayer_enterRender |= (renderState & TerrainOverview_EnterRenderBit) != 0;
            unitDetailLayer_enterRender |= (renderState & UnitDetail_EnterRenderBit) != 0;
        }

    }
    class PlayerCulling
    {
        public Vector3 MapCenter;
        PlayerData playerData;

        Plane mapPlane = new Plane(Vector3.UnitY, 0);
        int index;

        public PlayerCullingState stateA = new PlayerCullingState();
        public PlayerCullingState stateB = new PlayerCullingState();

        public PlayerCulling()
        { }

        public PlayerCulling(int ix)
        {
            this.index = ix;
            playerData = Ref.draw.ActivePlayerScreens[index];
        }

        public PlayerCullingState GetState()
        { 
            return DssRef.state.culling.cullingStateA ? stateA : stateB;
        }

        public bool insidePlayerAttension(bool bStateA, IntVector2 tilePos)
        {
            PlayerCullingState state = bStateA ? stateA : stateB;
            return state.attensionArea.IntersectTilePoint(tilePos);
        }

        public bool insidePlayerAttension_subtile(bool bStateA, IntVector2 subtilePos)
        {
            PlayerCullingState state = bStateA ? stateA : stateB;
            return state.attensionArea_subTile.IntersectTilePoint(subtilePos);
        }

        public void asynch_clearupdate(bool bStateA)
        {
            //Clear out previous render state
            PlayerCullingState state = bStateA ? stateA : stateB;
            state.asynch_clearupdate(bStateA);
        }

        public void asynch_update(bool bStateA, ref bool detailView)
        {
            MapLayerManager detailLayer = MapLayerManager.CameraIndexToView[index];
            bool hasValue1, hasValue2, hasValue3, hasValue4;
            Vector3 topleft = playerData.view.Camera.CastRayInto3DPlane(playerData.view.DrawAreaF.Position, playerData.view.Viewport, mapPlane, out hasValue1);
            Vector3 topright = playerData.view.Camera.CastRayInto3DPlane(playerData.view.DrawAreaF.RightTop, playerData.view.Viewport, mapPlane, out hasValue2);

            Vector3 bottomleft = playerData.view.Camera.CastRayInto3DPlane(playerData.view.DrawAreaF.LeftBottom, playerData.view.Viewport, mapPlane, out hasValue3);
            Vector3 bottomright = playerData.view.Camera.CastRayInto3DPlane(playerData.view.DrawAreaF.RightBottom, playerData.view.Viewport, mapPlane, out hasValue4);


            if (hasValue1 && hasValue2 && hasValue3 && hasValue4)
            {
                var  center = (topleft + topright + bottomleft + bottomright)/4;
                DssRef.world.WorldBound(ref center.X, ref center.Z);
                MapCenter = center;

                float left = lib.SmallestValue(topleft.X, bottomleft.X);
                float right = lib.LargestValue(topright.X, bottomright.X);
                float top = lib.SmallestValue(topleft.Z, topright.Z);
                float bottom = lib.LargestValue(bottomleft.Z, bottomright.Z);

                Rectangle2 screenArea = Rectangle2.FromTwoTilePoints(new IntVector2(left * MapTile1_1.ModelScale_Inv, top * MapTile1_1.ModelScale_Inv), 
                    new IntVector2(right * MapTile1_1.ModelScale_Inv, bottom * MapTile1_1.ModelScale_Inv));
                Rectangle2 screenAreaRaw = screenArea;
                DssRef.state.localPlayers[index].cullingTileArea = screenArea;

                if (detailLayer.current.DrawFarLayer)
                {
                    //screenArea.SetMaxRadius(120, 100);
                    MaxUpdateArea(ref screenArea);
                }
               
                PlayerCullingState state = bStateA ? stateA : stateB;
                state.detailLayer = detailLayer.current.DrawNearLayer;
                detailView |= state.detailLayer;
                state.midLayer = detailLayer.current.DrawMidLayer;
                state.farLayer = detailLayer.current.DrawFarLayer;
                if (detailLayer.prevLayer != null)
                {
                    state.midLayer |= detailLayer.prevLayer.DrawMidLayer;
                }
                state.async_playerViewToRenderState(bStateA, screenArea, screenAreaRaw, detailLayer.current);
            }

        }

        public static void MaxUpdateArea(ref Rectangle2 area)
        {
            area.SetMaxRadius(120, 100);
        }
    }

    class PlayerCullingState
    {
        public Rectangle2 screenAreaRaw = Rectangle2.Zero;
        public Rectangle2 enterArea = Rectangle2.Zero;
        public Rectangle2 terrainEnterArea = Rectangle2.Zero;
        public Rectangle2 exitArea = Rectangle2.Zero;
        public Rectangle2 attensionArea = Rectangle2.Zero;
        public Rectangle2 attensionArea_subTile = Rectangle2.Zero;

        public bool detailLayer = false;
        public bool midLayer = false;
        public bool farLayer = false;

        public void writeNet(System.IO.BinaryWriter w)
        {
            //enterArea.writeUshort(w);
            screenAreaRaw.pos.writeShort(w);
            screenAreaRaw.size.writeUshort(w);
            new EightBit(detailLayer, midLayer, farLayer).write(w);
            w.Write(midLayer);
        }
        public void readNet(System.IO.BinaryReader r)
        {
            //enterArea.readUshort(r);
            Rectangle2 area = Rectangle2.Zero;
            area.pos.readShort(r);
            area.size.readUshort(r);

            Rectangle2 enter = area;
            PlayerCulling.MaxUpdateArea(ref enter);

            area.SetBounds(DssRef.world.maptileBounds);
            enter.SetBounds(DssRef.world.maptileBounds);

            screenAreaRaw = area;
            enterArea = enter;
            terrainEnterArea = enter;
            
            EightBit bools = EightBit.FromStream(r);
            bools.Get(out detailLayer, out midLayer, out farLayer);
            midLayer = r.ReadBoolean();
        }

        public void async_playerViewToRenderState(bool bStateA, Rectangle2 screenArea, Rectangle2 screenAreaRaw, MapLayer layer)
        {
            this.screenAreaRaw = screenAreaRaw;
            enterArea = screenArea;
            enterArea.size.Y += Map.MapData.MapChunkData8_8.TileWidth;

            if (enterArea.Width / Map.MapData.MapChunkData8_8.TileWidth <= 4)
            {
                enterArea.AddRadius(2 * Map.MapData.MapChunkData8_8.TileWidth);
            }
            else if (enterArea.Width / Map.MapData.MapChunkData8_8.TileWidth <= 8)
            {
                enterArea.AddWidthRadius(1 * Map.MapData.MapChunkData8_8.TileWidth);
            }
            else if (enterArea.Width / Map.MapData.MapChunkData8_8.TileWidth > 14)
            {
                enterArea.AddWidthRadius(-1 * Map.MapData.MapChunkData8_8.TileWidth);
            }

            enterArea.SetBounds(DssRef.world.maptileBounds);
            terrainEnterArea = enterArea;
            terrainEnterArea.AddRadius(1 * Map.MapData.MapChunkData8_8.TileWidth);

            exitArea = terrainEnterArea;
            exitArea.AddRadius(1 * Map.MapData.MapChunkData8_8.TileWidth);
            attensionArea = enterArea;
            attensionArea.AddRadius(20 * Map.MapData.MapChunkData8_8.TileWidth);

            //attensionArea_subTile = new Rectangle2(attensionArea.pos, attensionArea.size + 1 * Map.MapData.MapChunkData8_8.TileWidth);

            //Debug.Log(DebugLogType.MSG, "state " + (bStateA ? "A " : "B ") + screenArea.ToString());

            Rectangle2 loopArea = WP.MaptileAreaToChunkArea(exitArea);
            loopArea.SetBounds(DssRef.world.chunkGrid.Area);
            Rectangle2 enterChunkArea = WP.MaptileAreaToChunkArea(enterArea);

            if (loopArea.size.X > 0 && loopArea.size.Y > 0)
            {

                ForXYLoop loop = new ForXYLoop(loopArea);

                while (loop.Next())
                {
                    bool enterRender = false;
                    if (enterChunkArea.IntersectTilePoint(loop.Position))
                    {
                        enterRender = true;
                    }

                    var tile = DssRef.world.chunkGrid.Get(loop.Position);
                    //Debug.Log("Tile Get(A) " + loop.Position.ToString() + ", " + tile.ToString());
                    if (bStateA)
                    {
                        Culling.SetRenderState(ref tile.bits_renderStateA, !enterRender, enterRender, layer.DrawVeryFarLayer, layer.DrawNearLayer);
                        //if (value > tile.renderStateA) { tile.renderStateA = value; }
                    }
                    else
                    {
                        Culling.SetRenderState(ref tile.bits_renderStateB, !enterRender, enterRender, layer.DrawVeryFarLayer, layer.DrawNearLayer);
                        //if (value > tile.renderStateB) { tile.renderStateB = value; }
                    }
                    DssRef.world.chunkGrid.Set(loop.Position, tile);
                    //Debug.Log("Tile Set(A) " + loop.Position.ToString() + ", " + tile.ToString());

                }
            }
        }

        public void asynch_clearupdate(bool bStateA)
        {
            //Clear out previous render state
            Rectangle2 loopArea = WP.MaptileAreaToChunkArea(exitArea);
            loopArea.SetBounds(DssRef.world.chunkGrid.Area);

            ForXYLoop loop = new ForXYLoop(loopArea);
            if (loopArea.Width > 0 && loopArea.Height > 0)
            {

                while (loop.Next())
                {
                    var tile = DssRef.world.chunkGrid.Get(loop.Position);
                    if (bStateA)
                    {
                        tile.bits_renderStateA = Culling.NoRender;
                    }
                    else
                    {
                        tile.bits_renderStateB = Culling.NoRender;
                    }
                    DssRef.world.chunkGrid.Set(loop.Position, tile);
                }
            }
        }
    }
}
