using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;

namespace VikingEngine.DSSWars
{

    partial class WorldData
    {
        

        public const byte FogOfWarView_None = 0;
        public const byte FogOfWarView_TerrainOnly = 1;
        public const byte FogOfWarView_Full = FogOfWarView_TerrainOnly + 6;
        public const byte FogOfWarView_LockedFull = byte.MaxValue;

        const int FogOfWarTimePerLevelSec = 20;
        GameTimeStamp lastFogCountDown = GameTimeStamp.None;


        public void async_fog_update()
        {
            if (DssRef.storage.ruleset_instance.module_fogOfWar)
            {
                bool fullRefresh = false;
                if (lastFogCountDown.IsEmpty())
                {
                    lastFogCountDown = GameTimeStamp.Now();
                }
                else if (lastFogCountDown.hasSecPassed(FogOfWarTimePerLevelSec))
                {
                    fullRefresh = true;
                    lastFogCountDown = GameTimeStamp.Now();
                    var loop = sumtileGrid.LoopInstance();
                    while (loop.Next())
                    {
                        var tile = DssRef.world.sumtileGrid.Get(loop.Position);
                        if (tile.fogExploreLevel > FogOfWarView_TerrainOnly && tile.fogExploreLevel < FogOfWarView_LockedFull)
                        {
                            tile.fogExploreLevel--;
                            sumtileGrid.Set(loop.Position, tile);
                        }
                    }
                }

                //bool hasCrossMap = false;
                foreach (var p in DssRef.state.localPlayers)
                {
                    armiesView(p.pfaction);

                    lock (p.alliedFactions)
                    {
                        foreach (var ally in p.alliedFactions)
                        {
                            armiesView(ally);
                        }
                    }

                    void armiesView(PFaction pfaction)
                    {
                        var armiesC = pfaction.GetFaction().armies.counter();
                        while (armiesC.Next())
                        {
                            async_fog_addViewPoint(WP.ToSumTilePos(armiesC.sel.position), armiesC.sel.fogViewRadius(), FogOfWarView_Full, 0.75f, 0.9f, !fullRefresh && p.cullingTileArea.IntersectPoint(armiesC.sel.maptilePos));
                        }
                    }
                }

                if (fullRefresh)
                {
                    fogTexture.refreshWorld();
                }
                fogTexture.Update_async();
                DssRef.world.CrossMapTextureNeedsUpdate = true;
            }
            else if (lastFogCountDown.IsEmpty())
            {
                //Revieal full map
                lastFogCountDown = GameTimeStamp.Now();

                ForXYLoop loop = DssRef.world.sumtileGrid.LoopInstance();
                while (loop.Next())
                {
                    DssRef.world.sumtileGrid.GetRef(loop.Position).fogExploreLevel = FogOfWarView_LockedFull;
                }

                var factionsC = factions.counter();
                while (factionsC.Next())
                {
                    factionsC.sel.fogExplored = true;
                }

                DssRef.world.CrossMapTextureNeedsUpdate = true;
            }
        }

        public void async_fog_addCityView(City city, bool fullReveal)
        {
            if (DssRef.storage.ruleset_instance.module_fogOfWar)
            {
                city.fogExplored = true;
                async_fog_addViewPoint(WP.MaptileToSumTile(city.maptilePos), city.HallSetup().claimRadius_sum * 5, FogOfWarView_LockedFull, 0.6f, fullReveal? 0.8f : 0f, true);
            }
        }

        public void async_fog_addDiscoveredCity(City city)
        {
            if (DssRef.storage.ruleset_instance.module_fogOfWar)
            {
                city.fogExplored = true;
                city.pfaction.GetFaction().fogExplored = true;
                async_fog_addViewPoint(WP.MaptileToSumTile(city.maptilePos), 3, FogOfWarView_TerrainOnly, 1f, 0f, true);
            }
        }

        void async_fog_addViewPoint(IntVector2 sumTilePos, int viewRadius, byte viewLevel, float unhinderedViewPercent, float fullViewPercent, bool inPlayerView)
        {
            PCity prevCity = PCity.Empty;
            int centerHeight = DssRef.world.sumtileGrid.Get(sumTilePos).biomColorHeight +1;
            float unhinderedViewR = viewRadius * unhinderedViewPercent;
            float fullViewR = viewRadius * fullViewPercent;
            Rectangle2 area = Rectangle2.FromCenterTileAndRadius(sumTilePos, viewRadius);
            area.SetBounds(DssRef.world.sumtileGrid.Area);
            ForXYLoop loop = new ForXYLoop(area);
            while (loop.Next())
            {
                var tile = DssRef.world.sumtileGrid.Get(loop.Position);
                float dist = (loop.Position - sumTilePos).Length();

                if (dist < viewRadius /*&& (dist <= unhinderedViewPercent || tile.biomColorHeight <= centerHeight)*/)
                {
                    if (tile.pcity.HasValue() && tile.pcity != prevCity)
                    {
                        prevCity = tile.pcity;
                        if (!tile.pcity.City().fogExplored)
                        {
                            async_fog_addDiscoveredCity(tile.pcity.City());
                        }
                    }

                    byte explore =  dist < fullViewR ? viewLevel : FogOfWarView_TerrainOnly;
                    if (explore > tile.fogExploreLevel)
                    {
                        tile.fogExploreLevel = explore;
                        DssRef.world.sumtileGrid.Set(loop.Position, tile);
                    }
                }
            }

            if (inPlayerView)
            {
                fogTexture.refreshArea(area);
            }
        }
    }
}
