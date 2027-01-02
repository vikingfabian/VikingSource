using System;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Delivery;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapProcess;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.DSSWars.GameObject
{
    //AUTO BUILD
    partial class City
    {
        public List2<UshortVector2> trapperLocations = new List2<UshortVector2>(0);
        public bool executeBuildEffectsOnCity(bool build, IntVector2 subPos, ref MapTile1_1 subTile, TerrainMainType mainType, int subType)
        {
            //if (!build)
            //{
            //    lib.DoNothing();
            //}
            switch (mainType)
            {
                case TerrainMainType.Building:
                    {
                        var buildingType = (TerrainBuildingType)subType;
                        switch (buildingType)
                        {
                            case TerrainBuildingType.Logistics:
                                if (build)
                                {
                                    if (buildingStructure.buildingLevel_logistics > 0 ||
                                        buildingStructure.tingshouse)
                                    {
                                        //Already built
                                        return false;
                                    }

                                    if (CanBuildLogistics(2))
                                    {
                                        subTile.terrainAmount = 2;
                                    }
                                    buildingStructure.buildingLevel_logistics = subTile.terrainAmount;
                                }
                                break;

                            case TerrainBuildingType.ManorLord:
                                if (build && buildingStructure.manorLord)
                                {
                                    //Already built
                                    return false;
                                }
                                buildingStructure.manorLord = build;
                                break;
                            case TerrainBuildingType.GreatHall:
                                if (build && buildingStructure.greatHall)
                                {
                                    //Already built
                                    return false;
                                }
                                buildingStructure.greatHall = build;
                                break;

                            case TerrainBuildingType.WorkerTent:
                                onWorkHutBuild(build, DssConst.HousingCount_WorkerTent);
                                break;
                            case TerrainBuildingType.WorkerHut:
                                onWorkHutBuild(build, DssConst.HousingCount_WorkerHut);
                                break;
                            case TerrainBuildingType.WorkerHutLarge:
                                onWorkHutBuild(build, DssConst.HousingCount_WorkerHutLarge);
                                break;

                            case TerrainBuildingType.ServiceMenHouse_Small:
                                onServiceHouseBuild(build, false);
                                break;
                            case TerrainBuildingType.ServiceMenHouse_Large:
                                onServiceHouseBuild(build, true);
                                break;

                            case TerrainBuildingType.GuardHouse_Small:
                                onGuardHouseBuild(build, false);
                                break;
                            case TerrainBuildingType.GuardHouse_Large:
                                onGuardHouseBuild(build, true);
                                break;

                            case TerrainBuildingType.Nobelhouse:
                                onNobelHouseBuild(build, DssConst.NobleHouseMenCount);
                                break;

                            case TerrainBuildingType.MaterialStorage:
                                addStorageBuilding(StorageType.MaterialStorage, build);
                                break;
                            case TerrainBuildingType.FoodStorage:
                                addStorageBuilding(StorageType.FoodStorage, build);
                                break;
                            case TerrainBuildingType.WeaponStorage:
                                addStorageBuilding(StorageType.WeaponStorage, build);
                                break;
                            case TerrainBuildingType.ArmorStorage:
                                addStorageBuilding(StorageType.ArmorStorage, build);
                                break;
                            case TerrainBuildingType.AnimalStorage:
                                addStorageBuilding(StorageType.AnimalStorage, build);
                                break;

                            case TerrainBuildingType.SoldierBarracks:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction2Arg<IntVector2, Build.BuildAndExpandType>(addBarracks, subPos, Build.BuildAndExpandType.SoldierBarracks));
                                }
                                else
                                {
                                    destroyBarracks(subPos);
                                }
                                break;
                            case TerrainBuildingType.ArcherBarracks:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction2Arg<IntVector2, Build.BuildAndExpandType>(addBarracks, subPos, Build.BuildAndExpandType.ArcherBarracks));
                                }
                                else
                                {
                                    destroyBarracks(subPos);
                                }
                                break;
                            case TerrainBuildingType.WarmachineBarracks:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction2Arg<IntVector2, Build.BuildAndExpandType>(addBarracks, subPos, Build.BuildAndExpandType.WarmachineBarracks));
                                }
                                else
                                {
                                    destroyBarracks(subPos);
                                }
                                break;
                            
                            case TerrainBuildingType.GunBarracks:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction2Arg<IntVector2, Build.BuildAndExpandType>(addBarracks, subPos, Build.BuildAndExpandType.GunBarracks));
                                }
                                else
                                {
                                    destroyBarracks(subPos);
                                }
                                break;
                            case TerrainBuildingType.CannonBarracks:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction2Arg<IntVector2, Build.BuildAndExpandType>(addBarracks, subPos, Build.BuildAndExpandType.CannonBarracks));
                                }
                                else
                                {
                                    destroyBarracks(subPos);
                                }
                                break;
                            case TerrainBuildingType.TrappersHut:
                                lock (trapperLocations.array)
                                {
                                    if (build)
                                    {
                                        trapperLocations.Add(new UshortVector2(subPos));
                                    }
                                    else
                                    {
                                        trapperLocations.Remove(new UshortVector2(subPos));
                                    }
                                }
                                break;
                            //case TerrainBuildingType.LocalTransport:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 1, DeliveryStatus.DeliveryType_Resource));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.PostalLevel2:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 2, DeliveryStatus.DeliveryType_Resource));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.PostalLevel3:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 3, DeliveryStatus.DeliveryType_Resource));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;

                            //case TerrainBuildingType.MerchantTransport:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 1, DeliveryStatus.DeliveryType_Men));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.RecruitmentLevel2:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 2, DeliveryStatus.DeliveryType_Men));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.RecruitmentLevel3:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 3, DeliveryStatus.DeliveryType_Men));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;

                            //case TerrainBuildingType.ArmedTransport:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 1, DeliveryStatus.DeliveryType_Gold));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.GoldDeliveryLevel2:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 2, DeliveryStatus.DeliveryType_Gold));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.GoldDeliveryLevel3:
                            //    if (build)
                            //    {
                            //        Ref.update.AddSyncAction(new SyncAction3Arg<IntVector2, int, ItemResourceType>(addDelivery, subPos, 3, DeliveryStatus.DeliveryType_Gold));
                            //    }
                            //    else
                            //    {
                            //        destroyDelivery(subPos);
                            //    }
                            //    break;


                            case TerrainBuildingType.School:
                                if (build)
                                {
                                    Ref.update.AddSyncAction(new SyncAction1Arg<IntVector2>(addSchool, subPos));
                                }
                                else
                                {
                                    destroySchool(subPos);
                                }
                                break;

                            //case TerrainBuildingType.ResearchCenter:
                            //    if (build)
                            //    {
                            //        addResearchBuilding(subPos, true);
                            //    }
                            //    else
                            //    {
                            //        destroyResearchBuilding(subPos);
                            //    }
                            //    break;
                            //case TerrainBuildingType.BookPress:
                            //    if (build)
                            //    {
                            //        addResearchBuilding(subPos, false);
                            //    }
                            //    else
                            //    {
                            //        destroyResearchBuilding(subPos);
                            //    }
                            //    break;

                            

                            case TerrainBuildingType.Cesspit:
                                if (build)
                                {
                                    addCesspit(subPos);
                                }
                                else
                                {
                                    destroyCesspit(subPos);
                                }
                                break;
                            case TerrainBuildingType.ExpansionHall_Lvl1:
                            case TerrainBuildingType.ExpansionHall_Lvl2:
                            case TerrainBuildingType.ExpansionHall_Lvl3:
                                if (build)
                                {
                                    Task.Factory.StartNew(() =>
                                    {
                                        try
                                        {
                                            Core.DSSWars.Map.MapProcess.CityMapClaim2.CityExpansionClaim(this, buildingType, subPos);
                                        }
                                        catch (Exception ex)
                                        {
                                            DebugExtensions.BlueScreen.ThreadException = ex;
                                        }
                                    });
                                }
                                break;
                        }
                    }
                    break;

                case TerrainMainType.AnimalPen:
                    switch ((TerrainSubAnimalPenType)subType)
                    {
                        case TerrainSubAnimalPenType.HenPen:
                        case TerrainSubAnimalPenType.PigPen:
                        case TerrainSubAnimalPenType.OxenPen:
                        case TerrainSubAnimalPenType.KineOxenPen:

                        case TerrainSubAnimalPenType.DogCage:
                        case TerrainSubAnimalPenType.HoundCage:

                        case TerrainSubAnimalPenType.PonyPen:
                        case TerrainSubAnimalPenType.HorsePen:
                        case TerrainSubAnimalPenType.WarHorsePen:
                        case TerrainSubAnimalPenType.DraftHorsePen:
                        case TerrainSubAnimalPenType.WildPigPen:
                        case TerrainSubAnimalPenType.WildHogPen:
                        case TerrainSubAnimalPenType.WarHogPen:
                        case TerrainSubAnimalPenType.StagHogPen:
                        case TerrainSubAnimalPenType.WolfCage:
                        case TerrainSubAnimalPenType.WargCage:
                        case TerrainSubAnimalPenType.AlphaWargCage:
                        case TerrainSubAnimalPenType.WildCatCage:
                        case TerrainSubAnimalPenType.LionCage:
                        case TerrainSubAnimalPenType.WarLionCage:
                        case TerrainSubAnimalPenType.ElephantCage:
                        case TerrainSubAnimalPenType.WarElephantCage:
                        case TerrainSubAnimalPenType.OliphantCage:
                            var upkeep = Build.BuildLib.Get(mainType, subType).upkeep;
                            if (upkeep.type == ItemResourceType.RawFood_G)
                            {
                                PenFoodUpkeep_minute.rawFood += lib.BoolToLeftRight(build) * upkeep.amount;
                            }
                            else if (upkeep.type == ItemResourceType.Meat)
                            {
                                PenFoodUpkeep_minute.meat += lib.BoolToLeftRight(build) * upkeep.amount;
                            }

                            break;
                    }
                    break;

                case TerrainMainType.Wall:
                    if (build)
                    {
                        bool tower = false;
                        switch ((TerrainWallType)subType)
                        {
                            case TerrainWallType.DirtTower:
                            case TerrainWallType.WoodTower:
                            case TerrainWallType.StoneTower:
                                tower = true;
                                break;
                        }
                        addDefenceBuilding_async(subPos, tower);
                    }
                    else
                    {
                        destroyDefenceBuilding_async(subPos);
                    }
                    break;

                case TerrainMainType.Decor:
                    if (build)
                    {
                        var cityPlayer = pfaction.GetPlayer();
                        if (cityPlayer.IsLocalPlayer())
                        {
                            cityPlayer.GetLocalPlayer().statistics.onDecorBuild_async((TerrainDecorType)subType);
                        }
                    }
                    break;
            }

            return true;

        }
        public bool MayAutoBuildHere(IntVector2 subTilePos, BuildingGroundRequirement groundRequirement, out GroundType? mustTerraform)
        {
            if (DssRef.world.subTileGrid.TryGet(subTilePos, out var subtile))
            {
                switch (subtile.mainTerrain)
                {
                    case TerrainMainType.Destroyed:
                    case TerrainMainType.DefaultLand:
                        var tile = DssRef.world.sumtileGrid.Get(WP.MaptileToSumTile(subTilePos));
                        if (tile.pcity.cityIndex == myIndex)
                        {
                            GroundPropertiesLib.MayBuild_GroundCheck(subtile.groundType, groundRequirement, out mustTerraform);
                        }
                        break;
                }
            }
            mustTerraform = null;
            return false;
        }

        
        
        public void refreshWorkerSubtiles()
        {
            //const int HutMaxLevel = 2;
            //const int WorkerHutsPerTile = 4;
        //    const int WorkerHutsPerTile_MaxLevel = WorkerHutsPerTile * HutMaxLevel;
        ///*public*/ const int WorkersPerTile = DssConst.HousingCount_WorkerHut * WorkerHutsPerTile * HutMaxLevel;
        /*public*/ 

        int totalWorkerHutAndLevelCount = 0;

            bool campSite = cityType == CityType.Campsite; 
            int goalDisplayCount = WorkersToModelsCount(campSite, HallSetup().startWorkForceHousing);
            //if (goalDisplayCount > totalWorkerHutAndLevelCount)
            {
                Task.Factory.StartNew(() =>
                {
                    try
                    {
                        ForXYEdgeLoop edgeLoop = new ForXYEdgeLoop(Rectangle2.FromCenterTileAndRadius(WP.MaptileToSumTile(maptilePos), 2));
                        edgeLoop.RandomPosition(true);

                        int maxLoops = 10000;

                        while (goalDisplayCount > totalWorkerHutAndLevelCount)
                        {
                            if (edgeLoop.Next())
                            {

                                if (DssRef.world.sumtileGrid.TryGet(edgeLoop.Position, out SumTile4_4 t) &&
                                        t.pcity.cityIndex == myIndex)
                                {
                                    const int SubStartTrialCount = 4;
                                    IntVector2 topLeft = WP.SumTileToMaptile(edgeLoop.Position);

                                    for (int trialIx = 0; trialIx < SubStartTrialCount; ++trialIx)
                                    {
                                        IntVector2 mapTile = topLeft;
                                        mapTile.X += Ref.peRnd.Int(Map.MapData.MapTile1_1.ModelScale_Inv);
                                        mapTile.Y += Ref.peRnd.Int(Map.MapData.MapTile1_1.ModelScale_Inv);

                                        if (Build.BuildLib.TryMapGenerateBuild(pfaction, mapTile, TerrainMainType.Building, (int)(campSite? TerrainBuildingType.WorkerTent : TerrainBuildingType.WorkerHut), 1))
                                        {
                                            ++totalWorkerHutAndLevelCount;

                                            //Place farm curlutures
                                            int orchardsPerFarm = 0;
                                            if (campSite)
                                            {
                                                orchardsPerFarm = 4;
                                            }
                                            else if (DssRef.storage.ruleset_instance.module_foodAndWater)
                                            {
                                                orchardsPerFarm = 6;
                                            }

                                            int cultureCount = 0;

                                            ForXYEdgeLoop farmLoop = new ForXYEdgeLoop(Rectangle2.FromCenterTileAndRadius(mapTile, 1));
                                            farmLoop.RandomPosition(true);


                                            while (cultureCount < orchardsPerFarm)
                                            {
                                                while (farmLoop.Next())
                                                {
                                                    TerrainMainType terrain;
                                                    int sub;
                                                    int maxAmount;

                                                    terrain = TerrainMainType.Farm;
                                                    sub = (int)TerrainSubFarmType.TreeApple;
                                                    maxAmount = TerrainContent.OrchardReady;

                                                    if (Build.BuildLib.TryMapGenerateBuild(pfaction, farmLoop.Position, terrain, sub, Ref.peRnd.Int(1, maxAmount)))
                                                    {
                                                        ++cultureCount;
                                                        if (cultureCount >= orchardsPerFarm)
                                                        {
                                                            break;
                                                        }
                                                    }
                                                }

                                                farmLoop.ExpandRadius();
                                                farmLoop.RandomPosition(true);

                                                if (--maxLoops < 0)
                                                {
                                                    return;
                                                }
                                            }

                                            if (goalDisplayCount <= totalWorkerHutAndLevelCount)
                                            {
                                                return;
                                            }
                                        }
                                    }
                                }

                            }
                            else
                            {
                                edgeLoop.ExpandRadius();
                                edgeLoop.RandomPosition(true);
                            }


                            if (--maxLoops < 0)
                            {
                                return;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        BlueScreen.ThreadException = ex;
                    }

                });

            }
        }

        static int WorkersToModelsCount(bool campSite, int workers)
        {
            if (campSite)
            {
                return 1;
            }
            return (int)Math.Floor(workers / (double)DssConst.HousingCount_WorkerHut);
        }

        public void onWorkHutBuild(bool build_notDestroy, int size)
        {
            if (build_notDestroy)
            {
                HousingCount_Workers += size;
            }
            else
            {
                HousingCount_Workers -= size;
            }
        }

        public void onServiceHouseBuild(bool build_notDestroy, bool large)
        {
            int count = large ? DssConst.HousingCount_ServiceHouse_Large : DssConst.HousingCount_ServiceHouse_Small;
            if (build_notDestroy)
            {
                freeServiceMen.amount += count;
                workingAndFreeServiceMen += count;
            }
            else
            {
                freeServiceMen.amount -= count;
                workingAndFreeServiceMen -= count;
            }
        }

        public void onGuardHouseBuild(bool build_notDestroy, bool large)
        {
            int count = large ? DssConst.HousingCount_GuardsOffice_Large : DssConst.HousingCount_GuardsOffice_Small;
            if (build_notDestroy)
            {
                HousingCount_Guard += count;
            }
            else
            {
                HousingCount_Guard -= count;
            }
        }

        public void onNobelHouseBuild(bool build_notDestroy, int count)
        {
            if (build_notDestroy)
            {
                HousingCount_NobelMen += count;
            }
            else
            {
                HousingCount_NobelMen -= count;
            }
        }
    }
}
