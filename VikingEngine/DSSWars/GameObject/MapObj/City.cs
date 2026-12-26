
using Microsoft.Xna.Framework;
using Steamworks;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.Data.GameSetup;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.Interface.MapObjMenu;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.Core.DSSWars.Map.MapProcess;
using VikingEngine.Core.DSSWars.Map.MapProcess.CityStructure;
using VikingEngine.Core.DSSWars.Transport;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;

using VikingEngine.DebugExtensions;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Defence;
using VikingEngine.DSSWars.Delivery;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.DSSWars.Map.Generate;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapProcess;
using VikingEngine.DSSWars.Map.Settings;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Players.Orders;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Stockpile;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.EngineSpace.DataStream;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.LootFest;
using VikingEngine.LootFest.Map;
using VikingEngine.Network;
using VikingEngine.SteamWrapping;

namespace VikingEngine.DSSWars.GameObject
{
    partial class City : AbsArmy
    {
        const int MaxWorkerWriteCount = 24;

        public int areaSize = 0;
        public CityType cityType;

        Graphics.AbsVoxelObj overviewModel;
        BoundingBox bound;

        public FloatingInt childrenAge0 = new FloatingInt();
        public int childrenAge1 = 0;

        IntVector2 armySpawnMapTilePos = IntVector2.Zero;
        public GroupedResource workForce = new GroupedResource();
        bool needServiceMenRefresh = true;
        public GroupedResource freeServiceMen = new GroupedResource();
        public int workingAndFreeServiceMen = 0;

        public int HousingCount_Workers = 0;
        public EndlessInt WorkersMaxLimit;
        public int HousingCount_Guard = 0;

        public GroupedResource freeNobelMen = new GroupedResource();
        public int HousingCount_NobelMen = 0;

        public bool PenUpkeep_IsPayed = true;
        public AnimalPenUpkeep PenFoodUpkeep_minute = new AnimalPenUpkeep();

        public int AvailableGuardHousing()
        {
            return HousingCount_Guard - soldiersCount;
        }

        public FloatingInt immigrants = new FloatingInt();
        
        public int workHutStyle = 0;
        public int mercenaries = 0;
        public float ai_armyDefenceValue = 0;

        public BuildingStructure buildingStructure = new BuildingStructure();
        public TerrainStructure terrainStructure = new TerrainStructure();

        Intvector2MinMax guardCullingMinMax;
        public Rectangle2 citySumTileArea;
        public int buildOutsideRegionRadius;
        public CityCulture cityCulture = CityCulture.NUM_NONE;
        public CityBiome cityBiome = CityBiome.Default_Fields;

        public Build.BuildAndExpandType autoExpandFarmType = Build.BuildAndExpandType.OrchardApple;
        bool autoBuild_Work = false;
        bool autoBuild_Farm = false;

        int starvingTimeSeconds = 0;

        public int previousOwner = -1;
        public float capturePoints = 0;

        public int distanceFromPlayer = -1;

        public bool primaryCity = false;
        public FlatArray_Three<int> naturalExpansion = new FlatArray_Three<int>();

        public bool fogExplored = false;

        public bool CanBuildLogistics(int toLevel)
        {
            if (buildingStructure.tingshouse)
            {
                return false;
            }

            if (toLevel == 1)
            {
                return resourceAmount(CityResourceIndex.food) >= DssConst.Logistics1FoodStorage;
            }
            else if (toLevel == 2)
            {
                return pfaction.GetFaction().totalWorkForce > DssConst.Logistics2_PopulationRequirement;
            }

            return false;
        }

        public bool CanBuildSoldierQuarters(out int count, out int maxCount)
        {
            count = buildingStructure.SoldiersQuarter_Small_count + buildingStructure.SoldiersQuarter_Large_count;
            var maxSoldierQuarters = HallSetup().maxSoldierQuarters;
            maxCount = maxSoldierQuarters.Value;
            if (maxSoldierQuarters.HasLimit)
            {
                bool canBuild = count < maxSoldierQuarters.Value;
                return canBuild;
            }
            else
            {
                return true;
            }
        }

        public int MaxBuildPrio()
        { 
            return LevelToMaxBuildPrio(buildingStructure.buildingLevel_logistics);
        }

        public IntVector2 ArmySpawnTilePos()
        {
            
            if (armySpawnMapTilePos.HasValue())
            {
                return armySpawnMapTilePos;
            }

            IntVector2 citySumPos = WP.MaptileToSumTile(maptilePos);
            for (int radius = 2; radius < 4; ++radius)
            {
                ForXYEdgeLoop loop = new ForXYEdgeLoop(Rectangle2.FromCenterTileAndRadius(citySumPos, radius));
                while (loop.Next())
                {
                    SumTile4_4 t = DssRef.world.sumtileGrid.Get(loop.Position);
                    if (t.IsFullTile)
                    {
                        armySpawnMapTilePos = WP.SumTileToMaptile(loop.Position);
                        return armySpawnMapTilePos;
                    }
                }
            }
            
            return maptilePos;
        }

       
        public static int LevelToMaxBuildPrio(int level)
        {
            int max = WorkTemplate.MaxPrio;

            switch (level)
            {
                default: return max;
                case 0: max = DssConst.BuildPrio_Start; break;
                case 1: max = DssConst.BuildPrio_LogisticsLevel1; break;
            }

            return max;
        }

        public void upgradeLogistics()
        {
            Task task = Task.Factory.StartNew(() =>
            {
                try
                {
                    if (CityStructureProcess.Find(this, TerrainMainType.Building, (int)TerrainBuildingType.Logistics, out IntVector2 position))
                    {
                        CraftBuildingLib.CraftLogisticsLevel2.payResources(this);

                        EditSubTile edit = new EditSubTile() { hostedTile = true, netShare = true };
                        edit.position = position;
                        edit.value.terrainAmount = 2;
                        edit.editAmount = true;

                        edit.Submit();

                        buildingStructure.buildingLevel_logistics = 2;
                    }
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                }
               
            });
        }

        public bool autoUpgradeLogistics(IntVector2 freeSubTile, bool commit)
        {
            //commit is main thread

            if (CanBuildLogistics(buildingStructure.buildingLevel_logistics + 1))
            {
                if (buildingStructure.buildingLevel_logistics == 0)
                {
                    if (CraftBuildingLib.CraftLogistics.available(this))
                    {
                        if (commit)
                        {
                            if (pfaction.TryGetLocalPlayer(out var player))
                            {
                                player.orders.addOrder(player.playerData.localPlayerIndex, new BuildOrder(WorkTemplate.MaxPrio, true, this, freeSubTile, null, Build.BuildAndExpandType.Logistics, false), ActionOnConflict.Cancel, ToolAddType.NUM_NONE);
                            }
                        }
                        return true;
                    }
                }
                else if (buildingStructure.buildingLevel_logistics == 1)
                {
                    if (CraftBuildingLib.CraftLogisticsLevel2.available(this))
                    {
                        if (commit)
                        {
                            CraftBuildingLib.CraftLogisticsLevel2.payResources(this);
                            upgradeLogistics();
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        public void haltConscriptAndDelivery()
        {
            lock (conscriptBuildings)
            {
                queueToAllConscripts(0, null);
            }

            for (int i = 0; i < deliveryServices.Count; i++)
            {
                var delivery = deliveryServices[i];
                delivery.halt();
                deliveryServices[i] = delivery;
            }

            if (casualProgress != null)
            {
                casualProgress.clearBuildQueue();
                casualProgress.clearRecruitQueue();
            }
        }

        public bool AutoBuildWorkProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                autoBuild_Work = value;
                (value? SoundLib.click : SoundLib.back).Play();
            }
            return autoBuild_Work;
        }
        public bool AutoBuildFarmProperty(object tag, bool set, bool value)
        {
            if (set)
            {
                autoBuild_Farm = value;
                (value ? SoundLib.click : SoundLib.back).Play();
            }
            return autoBuild_Farm;
        }

        public City(int index, IntVector2 pos, CityType type, WorldData world)
        {
            this.myIndex = index;
            workTemplate = new WorkTemplate(true, index);
            
            world.InitCity(this);
            this.maptilePos = pos;
            citySumTileArea = Rectangle2.FromCenterTileAndRadius(WP.MaptileToSumTile(maptilePos), 1);
            this.cityType = type;

        }

        public City(int index, WorldData world)
        {
            this.myIndex = index;
            workTemplate = new WorkTemplate(true, index);
            world.InitCity(this);
        }

        public City(WorldData world, int index, System.IO.BinaryReader r, int version)
        {
            this.myIndex = index;
            workTemplate = new WorkTemplate(true, index);
            world.InitCity(this);
            readMapFile(world, r, version);
        }

        void refreshPos()
        {
            position = WP.SubtileToWorldPosXZgroundY_Centered(maptilePos);
        }

        public void NewCitySetup(WorldData world, CityCultureCollection cityCultureCollection)
        {
            if (world.CurrentCityComponentCount() <= world.cities.Count)
            {
                world.ExpandCityComponents(world.cities.Count * 2);
            }
            world.unitCollAreaGrid.add(this);
            Task.Factory.StartNew(() =>
            {
                try
                {
                    CityMapClaim2.CityClaim(this);
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                }
            });

            generateCultureAndEconomy(world, world.storyPlacementScale, cityCultureCollection);
            
        }

        public void generateCultureAndEconomy(WorldData world, float storyPlacementScale, CityCultureCollection cityCultureCollection)
        {
            initEconomy(world);

            CityAreaCulture areaCulture = new CityAreaCulture(this, world);

            workHutStyle = areaCulture.percMountain > 0.5 ? 0 : 1;
                       

            if (areaCulture.percDesolate > 0.5)
            {
                cityBiome = CityBiome.Desolate;
            }
            else if (areaCulture.frozenBiom > 0.5)
            {
                cityBiome = CityBiome.Frozen;
            }
            else if (areaCulture.percDry > 0.5)
            {
                cityBiome = CityBiome.Desert;
            }
            else if (areaCulture.percForest > 0.75)
            {
                cityBiome = CityBiome.Forest;
            }
            else if (areaCulture.percMountain > 0.5)
            {
                cityBiome = CityBiome.Mountain;
            }

            if (cityCultureCollection != null)
            {
                if (areaCulture.percForest >= 0.7 && cityType == CityType.Capital)
                {
                    cityCultureCollection.LargeGreen.Add(this);
                }
                else if (areaCulture.percDry >= 0.7 && areaCulture.worldPerc.X >= 0.75)
                {
                    cityCultureCollection.DryEast.Add(this);
                }
                else if (areaCulture.percWater >= 0.25 && areaCulture.worldPerc.Y <= 0.25)
                {
                    cityCultureCollection.NorthSea.Add(this);
                }

                Vector2 percCentered = areaCulture.worldPerc - VectorExt.V2Half;
                percCentered /= storyPlacementScale;
                if (percCentered.Y > 0.5f &&
                    percCentered.Y < 0.9f)
                {
                    if (percCentered.X < 0.3f)
                    {
                        if (percCentered.X > 0.1f)
                        {
                            cityCultureCollection.WestKingdom.Add(this);
                        }
                    }
                    else
                    {
                        if (percCentered.X < 0.7f)
                        {
                            cityCultureCollection.DarkLands.Add(this);
                        }
                    }
                }
            }

            if (world.rnd.Chance(0.3))
            {
                //Area specific culture
                if (areaCulture.percDry > 0.05 && areaCulture.percDry < 0.7 && areaCulture.percPlains >= 0.1)
                {
                    cityCulture = CityCulture.FertileGround;
                }
                else if (areaCulture.percForest >= 0.8)
                {
                    cityCulture = CityCulture.Woodcutters;
                }
                else if (areaCulture.percMountain > 0.5)
                {
                    cityCulture = CityCulture.Miners;
                }
                else if (areaCulture.percMountain > 0.3)
                {
                    cityCulture = CityCulture.Stonemason;
                }
                else if (areaCulture.dryBiom <= 1)
                {
                    cityCulture = CityCulture.DeepWell;
                }
                else if (areaCulture.percForest >= 0.1)
                {
                    cityCulture = CityCulture.PitMasters;
                }
                else if (areaCulture.percWater >= 0.25)
                {
                    cityCulture = CityCulture.Seafaring;
                }
            }

            if (cityCulture == CityCulture.NUM_NONE)
            {
                cityCulture = arraylib.RandomListMember(CityCultureCollection.GeneralCultures, world.rnd);
            }

            casualCityProfile.InitCulture(this, areaCulture);
        }

        void resourcesStartSeed(WorldData world, CityCultureCollection cityCultureCollection, CityAreaCulture areaCulture)
        {
            switch (cityCultureCollection.CitySeedCommoness.GetRandom(world.rnd))
            {
                case CityResurceSeed.HenOrPig:
                    if (cityBiome == CityBiome.Default_Fields && areaCulture.percPlains >= 0.25)
                    {
                        AddGroupedResource(world,CityResourceIndex.Pig, DssConst.PenBreedingStockCount * 2);
                    }
                    else
                    {
                        AddGroupedResource(world, CityResourceIndex.Hen, DssConst.PenBreedingStockCount * 4);
                    }
                    break;
                case CityResurceSeed.Mount:
                    switch (cityBiome)
                    {
                        case CityBiome.Mountain:
                            AddGroupedResource(world, CityResourceIndex.WildPig, DssConst.PenBreedingStockCount * 2);
                            break;

                        case CityBiome.Desert:
                            if (world.rnd.Chance(0.5))
                            {
                                AddGroupedResource(world, CityResourceIndex.Elephant, DssConst.PenBreedingStockCount);
                            }
                            else
                            {
                                AddGroupedResource(world, CityResourceIndex.Horse, DssConst.PenBreedingStockCount);
                            }
                            break;

                        case CityBiome.Forest:
                            AddGroupedResource(world, CityResourceIndex.WildCat, DssConst.PenBreedingStockCount);
                            break;

                        default:
                            AddGroupedResource(world, CityResourceIndex.Pony, DssConst.PenBreedingStockCount * 2);
                            break;

                    }
                    break;
                case CityResurceSeed.DogOrOxen:
                    if (areaCulture.percPlains >= 0.25)
                    {
                        AddGroupedResource(world, CityResourceIndex.Oxen, DssConst.PenBreedingStockCount * 2);
                    }
                    else
                    {
                        AddGroupedResource(world, CityResourceIndex.Dog, DssConst.PenBreedingStockCount * 2);
                    }
                    break;

                case CityResurceSeed.ConservedFood:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 800);
                    break;
                case CityResurceSeed.Brick:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 2000);
                    break;
                case CityResurceSeed.Bronze:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 800);
                    break;
                case CityResurceSeed.Iron:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 400);
                    break;
                case CityResurceSeed.Storage:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 2000);
                    break;
                case CityResurceSeed.Linnen:
                    AddGroupedResource(world, CityResourceIndex.skinLinnen, 1000);
                    break;

                default:
#if DEBUG
                    throw new NotImplementedException();
#endif
                    break;
            }
        }

        public void writeMapFile(System.IO.BinaryWriter w)
        {
            maptilePos.writeUshort(w);

            w.Write(Debug.Byte_OrCrash((int)cityType));
            w.Write(Debug.Ushort_OrCrash(areaSize));
            citySumTileArea.pos.writeUshort(w);
            citySumTileArea.size.writeByte(w);


            w.Write(Debug.Byte_OrCrash(workHutStyle));

            w.Write(Debug.Byte_OrCrash((int)cityCulture));
            w.Write(Debug.Byte_OrCrash((int)cityBiome));


            Debug.WriteCheck(w);
        }

        public bool IsInitialized => maptilePos.X >= 0;

        public void readMapFile(WorldData world, System.IO.BinaryReader r, int saveMapVersion)
        {
            maptilePos.readUshort(r);

            cityType = (CityType)r.ReadByte();
           
            areaSize = r.ReadUInt16();

            
            citySumTileArea.pos.readUshort(r);
            citySumTileArea.size.readByte(r);
           

            workHutStyle = r.ReadByte();

            cityCulture = (CityCulture)r.ReadByte();
            cityBiome = (CityBiome)r.ReadByte();

            Debug.ReadCheck(r);
            
        }

        void writeHousing(System.IO.BinaryWriter w)
        {
            w.Write((byte)cityType);

            w.Write(workForce.amount);
            w.Write(HousingCount_Workers);
            w.Write(Bound.UShort(HousingCount_Guard));
            w.Write(Bound.Short(freeServiceMen.amount));
            w.Write(Bound.Short(workingAndFreeServiceMen));

            w.Write(Bound.UShort(HousingCount_NobelMen));
            w.Write(Bound.Short(freeNobelMen.amount));
            w.Write(Bound.UShort(PenFoodUpkeep_minute.rawFood));
            w.Write(Bound.UShort(PenFoodUpkeep_minute.meat));

            WP.writeSubTilePos(w, maptilePos);
            WP.writeSubTilePos(w, citySquareSubtilePos);

            Debug.WriteCheck(w);

            childrenAge0.write16bit(w);
            w.Write(Bound.UShort(childrenAge1));

            immigrants.write16bit(w);

            Debug.WriteCheck(w);
        }

        void readHousing(System.IO.BinaryReader r, int subversion)
        {
            cityType = (CityType)r.ReadByte();

            workForce.amount = r.ReadInt32();
            HousingCount_Workers = r.ReadInt32();

            HousingCount_Guard = r.ReadUInt16();
            freeServiceMen.amount = r.ReadInt16();

            workingAndFreeServiceMen = r.ReadInt16();

            HousingCount_NobelMen = r.ReadUInt16();
            freeNobelMen.amount = r.ReadInt16();
            PenFoodUpkeep_minute.rawFood = r.ReadUInt16();
            PenFoodUpkeep_minute.meat = r.ReadUInt16();


            maptilePos = WP.readSubTilePos(r);
            citySquareSubtilePos = WP.readSubTilePos(r);
            
            Debug.ReadCheck(r);

            childrenAge0.read16bit(r);
            childrenAge1 = r.ReadUInt16();

            immigrants.read16bit(r);

            Debug.ReadCheck(r);
        }

        public void writeClientState(System.IO.BinaryWriter w)
        {
            workTemplate.writeGameState(w);
            writeClientResources(w);

            writeAutomation(w);

            lock (deliveryServices)
            {
                w.Write((ushort)deliveryServices.Count);
                foreach (var delivery in deliveryServices)
                {
                    delivery.writeClientState(w);
                }
            }
        }

        public void readClientState(System.IO.BinaryReader r, int subversion)
        {
            workTemplate.readGameState(r, subversion, true);
            readClientResources(r, subversion);

            if (subversion >= 138)
            { 
                readAutomation(r);

                lock (deliveryServices)
                {
                    Dictionary<int, int> deliveryIdToIndex = new Dictionary<int, int>();
                    for (int i = 0; i < deliveryServices.Count; ++i)
                    {
                        deliveryIdToIndex.Add(deliveryServices[i].idAndPosition, i);
                    }

                    int deliveryServicesCount = r.ReadUInt16();
                    for (int i = 0; i < deliveryServicesCount; i++)
                    {
                        DeliveryStatus status = new Delivery.DeliveryStatus();
                        status.readClientState(r, subversion);

                        if (deliveryIdToIndex.TryGetValue(status.idAndPosition, out int index))
                        {
                            deliveryServices[index].ApplyClientSetup(status);
                        }
                    } 
                }
            }
        }

        public void writeGameState(System.IO.BinaryWriter w)
        {
            try
            {
                writeHousing(w);

                workTemplate.writeGameState(w);

                Debug.WriteCheck(w);

                writeResources(w);

                DssRef.world.writeCityStorage(w, this);

                writeWorkerStatuses(w, false, -1);

                lock (conscriptBuildings)
                {
                    w.Write((ushort)conscriptBuildings.Count);
                    foreach (var barracks in conscriptBuildings)
                    {
                        barracks.writeGameState(w);
                    }
                }

                lock (deliveryServices)
                {
                    w.Write((ushort)deliveryServices.Count);
                    foreach (var delivery in deliveryServices)
                    {
                        delivery.writeGameState(w);
                    }
                }

                lock (schoolBuildings)
                {
                    w.Write((ushort)schoolBuildings.Count);
                    foreach (var school in schoolBuildings)
                    { school.writeGameState(w); }
                }

                w.Write((byte)experenceOrDistance);

                writeSoldierGroups(w);

                int defenceBuildingsCount = defenceBuildings.Count;
                w.Write((ushort)defenceBuildingsCount);
                if (defenceBuildingsCount > 0)
                {
                    lock (defenceBuildings.array)
                    {
                        for (int i = 0; i < defenceBuildingsCount; ++i)
                        {
                            defenceBuildings.array[i].writeGameState(w);
                        }
                    }
                }

                int cesspitsCount = cesspits.Count;
                w.Write((ushort)cesspitsCount);
                if (cesspitsCount > 0)
                {
                    lock (cesspits.array)
                    {

                        for (int i = 0; i < cesspitsCount; ++i)
                        {
                            cesspits.array[i].writeGameState(w);
                        }
                    }
                }

                writeAutomation(w);


                Tag.write(w);

                w.Write(generalizedResearch);

                technology.writeGameState(w, false);
                money.write(w);



                name.write(w);

                casualCityProfile.writeGameState(w);
                if (casualProgress == null)
                {
                    w.Write(false);
                }
                else
                {
                    w.Write(true);
                    casualProgress.writeGameState(w);
                }

                Debug.WriteCheck(w);

                w.Write((ushort)transportRoutes.Count);
                for (int i = 0; i < transportRoutes.Count; i++)
                {
                    transportRoutes.array[i].write(w);
                }

                Debug.WriteCheck(w);

            }
            catch (Exception e)
            {
                BlueScreen.AttachMessage =
                   $"workforce {workForce.amount}, HousingCount_Workers {HousingCount_Workers}, HousingCount_Guard {HousingCount_Guard}, cityHallSubtilePos {maptilePos}, cityStorageCenter {citySquareSubtilePos}, childrenAge0 {childrenAge0}, childrenAge1 {childrenAge1}, immigrants {immigrants}, ";

                BlueScreen.ThreadException = e;
            }
        }

        

        public void readGameState(System.IO.BinaryReader r, int subversion, ObjectPointerCollection pointers)
        {
            readHousing(r, subversion);

            workTemplate.readGameState(r, subversion, true);

            Debug.ReadCheck(r);

            readResources(r, subversion);

            DssRef.world.readCityStorage(r, this);
            
            readWorkerStatuses(r, false, -1, subversion);

            refreshCitySize();
            conscriptBuildings.Clear();
            int conscriptBuildingsCount = r.ReadUInt16();
            for (int i = 0; i < conscriptBuildingsCount; i++)
            {
                var barrack = new Conscript.BarracksStatus();
                barrack.readGameState(this, r, subversion);
                //check doublette
                if (!hasConscriptId(barrack.idAndPosition))
                {
                    conscriptBuildings.Add(barrack);
                }
            }
            
           
            deliveryServices.Clear();
            int deliveryServicesCount = r.ReadUInt16();
            for (int i = 0; i < deliveryServicesCount; i++)
            {
                DeliveryStatus status = new Delivery.DeliveryStatus();
                status.readGameState(r, subversion);
                deliveryServices.Add(status);
            }


            schoolBuildings.Clear();
            int schoolBuildingsCount = r.ReadUInt16();
            for (int i = 0; i < schoolBuildingsCount; i++)
            {
                XP.SchoolStatus status = new XP.SchoolStatus();
                status.readGameState(r, subversion);
                schoolBuildings.Add(status);
            }
           
            experenceOrDistance = (XP.ExperienceOrDistancePrio)r.ReadByte();
            

            readSoldierGroups(r, subversion, pointers);
     
            defenceBuildings.Clear();
            int defenceBuildingsCount = r.ReadUInt16();
            for (int i = 0; i < defenceBuildingsCount; i++)
            {
                DefenceStatus defence = new DefenceStatus();
                defence.readGameState(r, subversion);
                if (defence.active)
                {
                    defenceBuildings.Add(defence);
                }
            }     
            
            int cesspitCount = r.ReadUInt16();
            if (cesspitCount > 0)
            {
                cesspits.Init(Bound.Min(cesspitCount, 4));
                for (int i = 0; i < cesspitCount; i++)
                { 
                    CesspitStatus cesspit = new CesspitStatus();
                    cesspit.readGameState(r, subversion);
                    cesspits.Add(cesspit);
                }
            }

           readAutomation(r);

            Tag.read(r);
            
            generalizedResearch = r.ReadBoolean();

            technology.readGameState(r, subversion, false);


            money.read(r);

            name.read(r, subversion);

            
            casualCityProfile.readGameState(r, subversion);
            if (r.ReadBoolean())
            {
                GetCasualProgress().readGameState(this, r, subversion);
            }
            
            Debug.ReadCheck(r);

            int transportRoutesCount = r.ReadUInt16();
            transportRoutes.EnsureCapacity(transportRoutesCount);
            for (int i = 0; i < transportRoutesCount; ++i)
            {
                TransportRoute route = new TransportRoute();
                route.read(r, subversion);
                transportRoutes.Add(route);
            }
            Debug.ReadCheck(r);
        }
                

        private void writeAutomation(BinaryWriter w)
        {
            w.Write(autoBuild_Work);
            w.Write(autoBuild_Farm);
            w.Write((byte)autoExpandFarmType);
            w.Write(automateCity);
            w.Write((byte)automationFocus);
            w.Write((byte)warAutoQuality);
            w.Write((byte)warAutoWeaponType);
        }
        private void readAutomation(BinaryReader r)
        {
            autoBuild_Work = r.ReadBoolean();
            autoBuild_Farm = r.ReadBoolean();
            autoExpandFarmType = (Build.BuildAndExpandType)r.ReadByte();
            automateCity = r.ReadBoolean();
            automationFocus = (AutomationFocus)r.ReadByte();
            warAutoQuality = (WarAutoQuality)r.ReadByte();
            warAutoWeaponType = (WarAutoWeaponType)r.ReadByte();
        }


        void writeStatusesStartEnd(int part, int workerStatusesCount, out bool meta, out int start, out int end)
        {
            if (part < 0)
            {
                meta = true;
                start = 0;
                end = workerStatusesCount;
            }
            else
            {
                meta = part == 0;
                start = part * MaxWorkerWriteCount;
                end = Math.Min(workerStatusesCount, start + MaxWorkerWriteCount);
            }
        }

        private void writeWorkerStatuses(BinaryWriter w, bool netPacket, int part)
        {
            Debug.WriteCheck(w);

            lock (WorkerStatusLock)
            {
                w.Write(workerStatuses.Count);
                writeStatusesStartEnd(part, workerStatuses.Count, out bool meta, out int start, out int end);

            if (meta)
            {
                maptilePos.write(w);
            }

                for (int i = start; i < end; i++)
                {
                    workerStatuses[i].writeGameState(this, w, netPacket);
                }
            }

            Debug.WriteCheck(w);
        }

        private void readWorkerStatuses(BinaryReader r, bool netPacket, int part, int subversion)
        {
            Debug.ReadCheck(r);

            IntVector2 startPos = citySquareSubtilePos;

            int workerStatusesCount;
            workerStatusesCount = r.ReadInt32();
            writeStatusesStartEnd(part, workerStatusesCount, out bool meta, out int start, out int end);
            
            if (meta)
            {
                maptilePos.read(r);
                
            }

            lock (WorkerStatusLock)
            {
                for (int i = start; i < end; i++)
                {
                    WorkerStatus readWorker = new WorkerStatus(true)
                    {
                        work = WorkType.Idle,
                        processTimeStartStampSec = Ref.TotalGameTimeSec,
                        subTileEnd = startPos,
                        subTileStart = startPos,
                    };

                    readWorker.readGameState(this, r, netPacket, subversion);

                    if (i >= workerStatuses.Count)
                    {
                        workerStatuses.Add(readWorker);
                    }
                    else
                    {
                        workerStatuses[i] = readWorker;
                    }
                }
            }

            Debug.ReadCheck(r);
        }

        public void writeResources(System.IO.BinaryWriter w)
        {
            w.Write((ushort)waterDepthLevel.Int());
            w.Write(groundWaterRefillPerMinute);

            BoolRegister boolRegister = new BoolRegister(CityResourceIndex.COUNT * 2);
            {
                for (int i = 0; i < CityResourceIndex.COUNT; ++i)
                {
                    DssRef.world.cityResouces[resourceComponentStartIndex + i].writeCity(boolRegister);
                }
            }
            boolRegister.finalizeWrite(w);
        }

        public void readResources(System.IO.BinaryReader r, int subversion)
        {
            waterDepthLevel.value = r.ReadUInt16();
            groundWaterRefillPerMinute = r.ReadSingle();

            BoolRegister boolRegister = new BoolRegister(r);
            for (int i = 0; i < CityResourceIndex.COUNT; ++i)
            {
                DssRef.world.cityResouces[resourceComponentStartIndex + i].readCity(boolRegister, r, subversion);
            }
        }

        public void writeClientResources(System.IO.BinaryWriter w)
        {
            w.Write((ushort)waterDepthLevel.Int());

            BoolRegister boolRegister = new BoolRegister(CityResourceIndex.COUNT * 2);
            {
                for (int i = 0; i < CityResourceIndex.COUNT; ++i)
                {
                    DssRef.world.cityResouces[resourceComponentStartIndex + i].writeFaction(boolRegister);
                }
            }
            boolRegister.finalizeWrite(w);
        }

        public void readClientResources(System.IO.BinaryReader r, int subversion)
        {
            waterDepthLevel.value = r.ReadUInt16();

            BoolRegister boolRegister = new BoolRegister(r);
            for (int i = 0; i < CityResourceIndex.COUNT; ++i)
            {
                DssRef.world.cityResouces[resourceComponentStartIndex + i].readFaction(boolRegister, r, subversion);
            }
        }

        /// <summary>
        /// Sent one time, to each client
        /// </summary>
        public void writeNet_map(System.IO.BinaryWriter w)
        {
        }

        public void readNet_map(WorldData world, System.IO.BinaryReader r)
        {
        }

        public void net_roundtrip_asyncupdate(out int packetCount)
        {
            packetCount = 0;
            if (IsNetHosted && lastNetUpdate.secPassed(10))
            {
                packetCount++;
                lastNetUpdate.setNow();

                int count = MathExt.Div_Ceiling(workerStatuses.Count, MaxWorkerWriteCount) + 1;

                for (int part = 0; part < count; ++part)
                {
                    var w = Ref.netSession.BeginWritingPacket_Asynch(Network.PacketType.DssCityStatus, Network.PacketReliability.Unrelyable, out var packet);
                    {
                        w.Write((ushort)myIndex);
                        w.Write((byte)part);
                        writeNet_update(w, part);                        
                    }
                    packet.CheckPacketLength();
                    packet.EndWrite_Asynch();
                }

                netWriteGroups(Network.PacketReliability.Unrelyable, ref packetCount, false);                
            }           
        }

        public static SteamLargePacketWriter NetWriteHandoverPacket(AbsNetworkPeer peer, City city, bool fullHandover)
        {
            DataStream.MemoryStreamHandler cityData = new DataStream.MemoryStreamHandler();
            var w = cityData.GetWriter();
            City.NetWriteHandover(w, city, fullHandover);
            DssRef.world.cityStorage[city.myIndex].write(w);

            SteamLargePacketWriter largeWriter = new SteamLargePacketWriter(cityData, SendPacketTo.OneSpecific, peer.fullId, PacketType.DssCityHandOver);
            largeWriter.begin();

            if (fullHandover)
            {
                city.IsNetHosted = false;
            }

            return largeWriter;
        }

        public static void NetWriteHandover(System.IO.BinaryWriter w, City city, bool fullHandover)
        {
            w.Write(fullHandover);
            w.Write((ushort)city.myIndex);

            city.writeGameState(w);
            DssRef.world.writeCityStorage(w, city);
        }

        public static City NetReadHandOver(System.IO.BinaryReader r)
        {
            bool fullHandover = r.ReadBoolean();
            int cityIx = r.ReadUInt16();
            var city = DssRef.world.cities[cityIx];

            city.readGameState(r, int.MaxValue, null);
            DssRef.world.readCityStorage(r, city);

            if (fullHandover)
            {
                city.IsNetHosted = true;
            }
            return city;
        }
        public void writeNet_update(System.IO.BinaryWriter w, int part)
        {
            switch (part)
            {
                case 0:
                    writeHousing(w);
                    break;

                default:
                    writeWorkerStatuses(w, true, part -1);
                    break;
            }
        }
       
        public void readNet_update(System.IO.BinaryReader r, int part)
        {
            if (IsNetHosted)
            {
                lib.DoNothing();
            }
            switch (part)
            {
                case 0:
                    readHousing(r, int.MaxValue);
                    break;

                default:
                    readWorkerStatuses(r, true, part - 1, int.MaxValue);
                    break;
            }
        }

        public int expandWorkForceCost()
        {
            return 40000 + HousingCount_Workers * 10;
        }
      
        const int WorkerHutsPerTile = 4;
        const int WorkerHutsPerTile_MaxLevel = WorkerHutsPerTile * HutMaxLevel;
        public const int WorkersPerTile = DssConst.HousingCount_WorkerHut * WorkerHutsPerTile * HutMaxLevel;
        public const int HutMaxLevel = 2;
        int totalWorkerHutAndLevelCount = 0;
        public void refreshWorkerSubtiles()
        {
           
            int goalDisplayCount = WorkersToModelsCount(HallSetup().startWorkForceHousing);
            if (goalDisplayCount > totalWorkerHutAndLevelCount)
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

                                        if (Build.BuildLib.TryMapGenerateBuild(pfaction, mapTile, TerrainMainType.Building, (int)TerrainBuildingType.WorkerHut, 1))
                                        {
                                            ++totalWorkerHutAndLevelCount;

                                            //Place farm curlutures
                                            int CulturesPerFarm = DssRef.storage.ruleset_instance.module_foodAndWater? 10 : 0;
                                            int cultureCount = 0;

                                            ForXYEdgeLoop farmLoop = new ForXYEdgeLoop(Rectangle2.FromCenterTileAndRadius(mapTile, 1));
                                            farmLoop.RandomPosition(true);


                                            while (cultureCount < CulturesPerFarm)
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
                                                        if (cultureCount >= CulturesPerFarm)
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

        static int WorkersToModelsCount(int workers)
        {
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

        public double MaxDamages()
        {
            return HousingCount_Workers * 0.75;
        }
        public void onEditorStart()
        {
            refreshPos();
            refreshCitySize();
            if (!name.custom)
            {
                name.name = Data.NameGenerator.CityName(maptilePos);
            }
        }
        public void onGameStart(bool newGame)
        {            
            groupRadius = 0.6f;


            for (StorageType storageType = 0; storageType < StorageType.NUM_NONE; storageType++)
            {
                refreshStorageSize(storageType);
            }

            CalcRecruitToTile();
            armyGoalRotation = rotation.radians;

            refreshPos();
            refreshCitySize();

            {
               
                int maxGuards = Bound.Max(HousingCount_Guard, 6);

                assign(false);
                if (maxGuards > 0)
                {
                    assign(true);
                }
                void assign(bool ignoreWallAssign)
                {
                    for (int i = 0; i < defenceBuildings.Count; i++)
                    {
                        var post = defenceBuildings[i];
                        if (ignoreWallAssign || post.autoAssign)
                        {
                            newGamePlaceGuard(post.idAndPosition, i);
                            if (--maxGuards <= 0)
                            {
                                break;
                            }
                        }
                    }
                }
                setAllDefenceAutoAssign(true, false, false);
            }
            
            if (!name.custom)
            {
                name.name = Data.NameGenerator.CityName(maptilePos);
            }
            setTimeOnAllWorkers();

            fogExplored |= DssRef.storage.ruleset_instance.module_fogOfWar == false;

            if (newGame)
            {
                for (TechFieldType fieldType = 0; fieldType < TechFieldType.NUM_NONE; fieldType++)
                {
                    autoSelectNextProgressNode(fieldType);
                }
                onCommitCulture();
            }
        }
        void onCommitCulture()
        {
            switch (cityCulture)
            {
                case CityCulture.Research_Build:
                    autoProgressInField(TechFieldType.Build, Culture.ResearchBonus);
                    break;
                case CityCulture.Research_Casting:
                    autoProgressInField(TechFieldType.Casting, Culture.ResearchBonus);
                    break;
                case CityCulture.Research_Chemistry:
                    autoProgressInField(TechFieldType.Chemistry, Culture.ResearchBonus);
                    break;
                case CityCulture.Research_Farm:
                    autoProgressInField(TechFieldType.Farm, Culture.ResearchBonus);
                    break;
                case CityCulture.Research_MetalWork:
                    autoProgressInField(TechFieldType.MetalWork, Culture.ResearchBonus);
                    break;
                case CityCulture.Research_Wood:
                    autoProgressInField(TechFieldType.Wood, Culture.ResearchBonus);
                    break;

                case CityCulture.DeepWell:
                    groundWaterRefillPerMinute *= 2;
                    break;

            }
        }

        void initEconomy(WorldData world)
        {
            {
                money.AddCopper(500);

                var setup = HallSetup();
                HousingCount_Workers = setup.startWorkForceHousing;
                workForce.amount = (int)(HousingCount_Workers * 0.75);
                HousingCount_Guard += setup.defaultGuardHousing;

                casualCityProfile.maxHuts = MathExt.MultiplyInt(groundWaterRefillPerMinute, 2.5);

                defaultResourceBuffer(world);
            }            
        }        

        public void onFoundCity()
        {
            workForce.amount = DssConst.HousingCount_WorkerTent;
            HousingCount_Workers = DssConst.HousingCount_WorkerTent;
            HousingCount_Guard = CityHallSetup.CampHall_GuardHousing;
        }

        public static void NetReadClaim(System.IO.BinaryReader r)
        {
        }

        void refreshCitySize()
        {
            WorkersMaxLimit = HallSetup().maxWorkForce;

            float iconScale = IconScale();

            VectorVolumeC volume = new VectorVolumeC(position,
                new Vector3(iconScale * 0.5f, 0.1f, iconScale * 0.5f));
            bound = volume.boundingBox();

            refreshVisualSize();
        }

        void refreshVisualSize()
        {
            if (overviewModel != null)
            {
                overviewModel.scale = VectorExt.V3(IconScale() * overviewModel.OneBlockScale);
            }
        }

        public bool canEverGetNobelHouse()
        {
            return true;
        }

     
        public bool hasNeededAreaSize()
        {
            int maxFit = WorkersPerTile * HutMaxLevel * areaSize;
            return HousingCount_Workers + 2 <= maxFit;
        }

        void createOverViewModel()
        {
            var faction = pfaction.GetFaction();
            if (faction == null || faction.player == null)
            {
                setModel(new Graphics.VoxelModelInstance(DssRef.models.voxelModels[LootFest.VoxelModelName.unclaimed_icon], false) { scale = new Vector3(0.06f) });
            }
            else if (faction.player.profile.flag != null)
            {
                setModel(faction.AutoLoadModelInstance(
                   LootFest.VoxelModelName.cityicon, IconScale()));                
            }

            void setModel(Graphics.AbsVoxelObj model)
            {
                overviewModel?.DeleteMe();

                overviewModel = model;
                overviewModel.AddToRender(DrawGame.MidLayer);
                overviewModel.position = position;
            }
        }

        float IconScale()
        {
            switch (cityType)
            {
                case CityType.Campsite:
                    return 0.64f;
                case CityType.Village:
                    return 0.7f;
                case CityType.Town:
                    return 1f;
                default:
                    return 1.3f;
            }
        }

        public void onNewModel(LootFest.VoxelModelName name, Graphics.VoxelModel master)
        {
            DSSWars.Faction.SetNewMaster(name, VoxelModelName.cityicon, overviewModel, master);
        }

        public void update()
        {
            updateDetailLevel();
            if (pfaction.TryGetPlayer(out _))
            {
                
                if (inRender_detailLayer)
                {
                    updateArmyMembers(Ref.DeltaGameTimeMs, true);
                }

                updateWorkerUnits();
            }
        }

        

        public override void asynchCullingUpdate(float time, bool bStateA)
        {
            if (fogExplored)
            {
                Intvector2MinMax minMax = (citySumTileArea * SumTile4_4.TileWidth).MinMax;
                minMax.Combine(guardCullingMinMax);

                DssRef.state.culling.InRender_Asynch(ref enterRender_overviewLayer_async, ref enterRender_detailLayer_async, bStateA, ref minMax.min, ref minMax.max);
            }
        }

        public double childAddPerMin()
        {
            bool requirements = !inBattle;

            if (GetCasual())
            {
                requirements &= workForce.amount < HousingCount_Workers;
            }
            else
            {
                requirements &= homeUsers() < workersMax();
                if (DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    requirements &= resourceAmount(CityResourceIndex.food) > DssConst.ChildFoodRequirement;
                }
            }

            if (requirements)
            {
                var result = Bound.Min( workForce.amount / 10.0 * pfaction.GetFaction().growthMultiplier, 5);
                if (cityCulture == CityCulture.LargeFamilies)
                {
                    result *= 2;
                }
                return result * DssRef.storage.ruleset_instance.setting_childMulti;
            }
            return 0;
        }

        public bool isMaxHomeUsers()
        {
            return homeUsers() >= HousingCount_Workers;
        }

        public int homesUnused()
        {
            return HousingCount_Workers - homeUsers();
        }

        public int workersMax()
        {
            return Bound.Max( HousingCount_Workers, WorkersMaxLimit.Value);
        }

        public int homeUsers()
        {
            return workForce.amount + children();
        }

        public int children()
        {
            return childrenAge0.Int() + childrenAge1;
        }

        public void oneSecUpdate(bool minute)
        {
            if (starving)
            {
                starvingTimeSeconds++;

                if (starvingTimeSeconds > 15)
                {
                    starvingTimeSeconds = -30;
                    starving = false;

                    var faction = pfaction.GetFaction();
                    if (faction.player.IsLocalPlayer())
                    {
                        faction.player.GetLocalPlayer().hud.messages.cityLowFoodMessage(this);
                    }
                }
            }
            else
            {
                starvingTimeSeconds = 0;
            }

            oneSecondCaptureCheck();

            casualProgress?.oneSecondUpdate(this);

            if (minute)
            {
                const int MinWorkforce = 8;

                int addWorkers = 0;
                childrenAge0.value += childAddPerMin();

                addWorkers = childrenAge1;
                childrenAge1 = childrenAge0.pull();

                if (workForce.amount < MinWorkforce)
                {
                    addWorkers += MinWorkforce - workForce.amount;
                }

                if (!inBattle)
                {
                    if (immigrants.HasValue())
                    {
                        if (workForce.amount + addWorkers < HousingCount_Workers)
                        {
                            var immigrantsToWork = immigrants.pull(DssConst.ImmigrantsTransfereSpeed + DssConst.ImmigrantionTent_TransfereSpeedBonus * buildingStructure.ImmigrationTent_count);
                            addWorkers += immigrantsToWork;
                        }

                        immigrants.reduceTowardsMinValue(DssConst.ImmigrantsRemovePerMin, DssConst.ImmigrantionTent_Capacity * buildingStructure.ImmigrationTent_count);
                    }
                }

                workForce.amount = Bound.Max(workForce.amount + addWorkers, HousingCount_Workers);


                float addNobel = HousingCount_NobelMen * DssConst.NobelHouseMenAddSpeed_PerManHouse;
                freeNobelMen.amount = Bound.Max(freeNobelMen.amount + Convert.ToInt32(addNobel), HousingCount_NobelMen);

                PenUpkeep_IsPayed = PenFoodUpkeep_minute.rawFood <= 0 || payResource(CityResourceIndex.rawFood, PenFoodUpkeep_minute.rawFood, false);
                PenUpkeep_IsPayed &= PenFoodUpkeep_minute.meat <= 0 || payResource(CityResourceIndex.Meat, PenFoodUpkeep_minute.meat, false);

                waterDepthLevel.reduceTowardsZero(groundWaterRefillPerMinute);
            }
        }

        public void oneSecondCaptureCheck()
        {
            if (strengthValue == 0 || capturePoints < 0)
            {
                capturePoints += 10;
            }

            if (capturePoints >= 100)
            {
                //Power check
                cityCaptureCheck();
                capturePoints = -100;
            }
        }

        void cityCaptureCheck()
        {
            Task.Run(() =>
            {
                try
                {
                    
                    PFaction newPOwner =  DssRef.world.unitCollAreaGrid.cityCaptureCheck(this, strengthValue > 0 ? 0 : 16);
                    if (newPOwner != pfaction && newPOwner.TryGetFaction(out var newOwner))                    
                    {
                        Ref.update.AddSyncAction(new SyncAction(() =>
                        {
                            if (newOwner.isAlive)
                            {
                                Faction faction = pfaction.GetFaction();

                                if (faction != null && faction.player.IsLocalPlayer())
                                {
                                    ++faction.player.GetLocalPlayer().statistics.CitiesLost;
                                }
                                if (newOwner.player.IsLocalPlayer())
                                {
                                    ++newOwner.player.GetLocalPlayer().statistics.CitiesCaptured;
                                }

                                setFaction(newOwner, false, false, ConvertReason.WarCapture, true);
                            }
                        }));
                    }
                }
                catch (Exception ex)
                {
                    BlueScreen.ThreadException = ex;
                }
                
            });
        }

        public void addWorkers(int add)
        {
            if (workForce.amount + add > HousingCount_Workers)
            {
                //Add rest to immigration
                int rest = workForce.amount + add - HousingCount_Workers;
                workForce.amount = HousingCount_Workers;
                immigrants.value += rest;
            }
            else
            {
                workForce.amount += add;
            }
        }

        public void asynchGameObjectsUpdate(bool minute)
        {
            async_SoldiersUpdate(minute);

            if (minute)
            {
                blackMarketCosts_food.minuteUpdate();
                soldResources.minuteUpdate();
            }
        }

        static Dictionary<int, float> CityDominationStrength = new Dictionary<int, float>(4);


        public override void asyncNearObjectsUpdate()
        {
            base.asyncNearObjectsUpdate();
       
            float armyDefence = 0;
            const int DominanceTileRadius = 4;

            DssRef.world.unitCollAreaGrid.collectArmies(pfaction, maptilePos, 2,
                DssRef.world.unitCollAreaGrid.armies_nearUpdate);

            foreach (var p in DssRef.world.unitCollAreaGrid.armies_nearUpdate)
            {
                var m = p.GetArmy();
                if (m.maptilePos.SideLength(maptilePos) <= DominanceTileRadius)
                {
                    armyDefence += m.strengthValue;
                }
            }

            ai_armyDefenceValue = armyDefence;
        }

        public override void setInRenderState()
        {
            if (inRender_overviewLayer)
            {
                if (overviewModel == null)
                {
                    createOverViewModel();
                }
            }
            else
            {
                if (overviewModel != null)
                {
                    overviewModel.DeleteMe();
                    overviewModel = null;
                }
            }

            if (myIndex == 30)
            {
                lib.DoNothing();
            }
            setWorkersInRenderState();


            var groupsCounter = groups.counter();
            while (groupsCounter.Next())
            {
                groupsCounter.sel.setDetailLevel(inRender_detailLayer);
            }
        }

        override public bool rayCollision(Ray ray)
        {
            float? distance = ray.Intersects(bound);
            return distance.HasValue;
        }

        public override void selectionFrame(LocalPlayer player, bool hover, Selection selection)
        {
            Vector3 pos = position;
            pos.Y += 0.1f;
            Vector3 scale;

            switch (cityType)
            {
                case CityType.Campsite:
                    scale = new Vector3(0.6f);
                    break;
                case CityType.Village:
                    scale = new Vector3(0.7f);
                    break;
                case CityType.Town:
                    scale = new Vector3(0.96f);
                    break;
                default:
                    scale = new Vector3(1.2f);
                    break;
            }

            selection.groupModels_terrian.OneFrameModel(pos, scale, hover, true);
        }
       
        public override bool Equals(object obj)
        {
            return obj is City && ((City)obj).myIndex == myIndex;
        }

        public override string ToString()
        {
            return "City" + myIndex.ToString() + " \"" + Name(out _) + "\"";
        }

        public override string Name(out bool mayEdit)
        {
            if (DssRef.state.GodPowers())
            {
                mayEdit = true;
            }
            else
            {
                Faction faction = pfaction.GetFaction();
                if (faction == null)
                {
                    mayEdit = false;
                    return TextLib.Error;
                }
                mayEdit = faction != null && faction.player != null && faction.player.IsLocalPlayer();
            }
            return name.GetName();
        }

        public override string TypeName()
        {
            return DssRef.lang.UnitType_City + " (" + myIndex + ")";
        }

        public override void TypeIcon(RichBoxContent content)
        {
            content.Add(new RbImage( SpriteName.WarsCityHall));
            Tag.tagToHud(content);
        }

        public void CityPresentationHud(ObjectHudArgs args, bool tooltip)
        {
            Faction faction = pfaction.GetFaction();

            if (faction == null)
            {
                args.content.Add(new RbBeginTitle(tooltip ? 2 : 1));
                args.content.Add(new RbImage(SpriteName.WarsRelationFlag));
                args.content.space(0.5f);
                args.content.Add(new RbText(DssRef.lang.UnitType_UnclaimedLand, tooltip ? HudLib.TitleColor_TypeName : HudLib.TitleColor_Head));

                args.content.space(1);
                IndexToHud(args.content);
            }
            else if (faction.player != null)
            {
                nameToHud(args.content, !tooltip);

                args.content.Add(new RbBeginTitle(tooltip ? 2 : 1));
                if (!Tag.tagToHud(args.content))
                {
                    args.content.Add(faction.FlagTextureToHud());
                }
                args.content.space(0.5f);
                args.content.Add(new RbImage(SpriteName.WarsCityHall));
                args.content.space(0.5f);
                args.content.Add(new RbText(DssRef.lang.UnitType_City, tooltip ? HudLib.TitleColor_TypeName : HudLib.TitleColor_Head));

                args.content.space(1);

                IndexToHud(args.content);
                args.content.newLine();  
                ownerToHud(args, !tooltip);
            }
        }

        public void tooltip(RichBoxContent content, object tag)
        {
            toTooltip(new ObjectHudArgs() { content = content });
        }


        public override void toTooltip(ObjectHudArgs args)
        {
            CityPresentationHud(args, true);

            if (pfaction.TryGetFaction(out _))
            {
                const int LowAmount = 10;

                args.content.newLine();
                args.content.Add(new RbImage(SpriteName.WarsStrengthIcon));
                 args.content.hspace();
                args.content.Add(new RbText(TextLib.OneDecimal(strengthValue)));

                args.content.newLine();
                HudLib.CityResource(args.content, this, ItemResourceType.Food_G);

                if (DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    if (resourceAmount(CityResourceIndex.food) <= LowAmount)
                    {
                        if (resourceAmount(CityResourceIndex.water) <= 2)
                        {
                            HudLib.CityResource(args.content, this, ItemResourceType.Water_G);
                        }
                        if (resourceAmount(CityResourceIndex.rawFood) <= LowAmount)
                        {
                            HudLib.CityResource(args.content, this, ItemResourceType.RawFood_G);
                        }
                        if (resourceAmount(CityResourceIndex.fuel) <= LowAmount)
                        {
                            HudLib.CityResource(args.content, this, ItemResourceType.Fuel_G);
                        }
                    }
                }
            }
        }

        public override void toHud(ObjectHudArgs args, out RichBoxContent secondMenuContent)
        {
            secondMenuContent = null;
            CityPresentationHud(args, false);
            
            args.content.newLine();
            {
                if (pfaction == args.player.pfaction ||
                    DssRef.state.GodPowers())
                {
                   if (pfaction == args.player.pfaction ||
                    DssRef.state.GodPowers())
                {
                        CityDetailsHud(true, args.player, args.menu, args.content);
                        new MapObjMenu(args.player, this, args.menu, args.content, out secondMenuContent);
                    }
                    else
                    {
                        CityDetailsHud(false, args.player, args.menu, args.content);
                    }
                }
            }
        }

        public void waterToHud(RichBoxContent content, bool canInteract)
        {
            content.Add(new RbImage(SpriteName.WarsBuild_WaterWell));
            content.Add(new RbText(waterDepthLevel.Int().ToString()));
           

            if (canInteract)
            {
                content.hspace();
                HudLib.InfoButton(content,
                   new RbTooltip((RichBoxContent content, object tag) =>
                   {
                       content.h2(TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Water), HudLib.TitleColor_Head2);
                       content.newLine();
                       HudLib.BulletPoint(content);
                       content.Add(new RbText(DssRef.todoLang.Work_DiminishingReturns, HudLib.InfoYellow_Light));
                       content.newParagraph();
                       
                       HudLib.LabelAndText(content, SpriteName.WarsBuild_WaterWell, ".Water depth level", waterDepthLevel.Int().ToString());
                       HudLib.LabelAndText(content, SpriteName.NO_IMAGE, string.Format(DssRef.lang.Language_CatergoryDashUndercategory, ".Depth per collect", DssRef.todoLang.BuildingType_WaterWell), TextLib.PlusMinusOneDecimal(DssConst.GroundWaterDepthAddPerCollect));
                       HudLib.LabelAndText(content, SpriteName.NO_IMAGE, string.Format(DssRef.lang.Language_CatergoryDashUndercategory, ".Depth per collect", DssRef.todoLang.TerrainType_NaturalSpring), TextLib.PlusMinusOneDecimal(DssConst.GroundWaterDepthAddPerCollect_Spring));

                       HudLib.LabelAndText(content, SpriteName.NO_IMAGE, ".Collect time per depth", TextLib.PlusMinus(DssConst.GroundWaterCollectTimePerDepthSec));
                       content.space();
                       content.Add(new RbText(DssRef.todoLang.Info_SecondsDisplay, HudLib.InfoYellow_Light));

                       HudLib.LabelAndText(content, SpriteName.WarsBuild_WaterWell, ".Depth refill speed", TextLib.OneDecimal(groundWaterRefillPerMinute));
                       content.space();
                       content.Add(new RbText(DssRef.lang.Hud_Time_ValuePerMinute, HudLib.InfoYellow_Light));

                   }));
            }
        }

        public bool ToPinHud(ObjectHudArgs args)
        {
            if (pfaction == args.player.pfaction)
            {
                RichBoxContent buttonContent = new RichBoxContent();
                TypeIcon(buttonContent);
                args.content.Add(new ArtButton(RbButtonStyle.Outline, buttonContent,
                    new RbAction1Arg<City>(args.player.gameControls.nextCity, this),
                    new RbTooltip(this.tooltip)));
                
                return true;
            }
            return false;
        }

        int TotalServiceMen()
        {
            return workingAndFreeServiceMen;
        }

        public void CityDetailsHud(bool minimal, LocalPlayer player, RichMenu menu, RichBoxContent content)
        {
            Faction faction = pfaction.GetFaction();
            bool interactive = player.pfaction == pfaction;

            if (faction == null)
            {
                //Unclaimed view

                if (!player.profile.casualControls)
                {
                    content.Add(new RbSeperationLine());

                    content.h2(DssRef.lang.Action_PlaceSettlement, HudLib.TitleColor_Head2);

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsCityHall));
                    content.hspace();
                    content.Add(new RbText(DssRef.lang.Tutorial_SelectACity));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsHudTabSelected));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Tutorial_SelectTabX, DssRef.lang.Conscription_Title)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsSettlerAdd));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Tutorial_ClickButton, DssRef.lang.UnitType_Settler)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsMobilityIcon));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Tutorial_MoveXToY, DssRef.lang.UnitType_Settler, DssRef.lang.UnitType_UnclaimedLand)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Tutorial_ClickButton, DssRef.lang.Action_PlaceSettlement)));

                    content.newParagraph();
                    content.Add(new RbSeperationLine());
                    waterToHud(content, false);
                    terrainStructure.miningOverviewHud(player, content);
                }
            }
            else if (minimal)
            {
                content.Add(new RbImage(SpriteName.WarsWorker));
                content.space(0.5f);
                content.Add(new RbText(TextLib.LargeNumber(workForce.amount)));

                if (interactive)
                {
                    content.Add(new RbText("/" + HousingCount_Workers.ToString(), HudLib.SecondaryTextColor));
                    if (children() == 0)
                    {
                        content.Add(new RbText("!", HudLib.NotAvailableColor));
                    }
                    int warningCount = 0;

                    if (WorkerStats_IdleCount >= 10)
                    {
                        HudLib.BulletSeperationPoint(content);
                        content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueIdle));
                        content.hspace();
                        content.Add(new RbText(WorkerStats_IdleCount.ToString()));
                        warningCount++;
                    }


                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsStrengthIcon));
                    content.space(0.5f);
                    content.Add(new RbText(TextLib.OneDecimal(strengthValue)));

                    content.Add(new RbLockLine(true));
                    {
                        if (DssRef.storage.ruleset_instance.module_foodAndWater)
                        {
                            lowResource(ItemResourceType.Water_G, 1);
                            lowResource(ItemResourceType.Food_G);
                        }
                        lowResource(ItemResourceType.Wood_G);
                        lowResource(ItemResourceType.FineWood_G);
                        lowResource(ItemResourceType.Stone_G);
                        lowResource(ItemResourceType.SkinLinen_G);
                        lowResource(ItemResourceType.Fuel_G);
                        lowResource(ItemResourceType.Iron_G);
                        lowResource(ItemResourceType.ServiceMen, 5);
                    }
                    content.Add(new RbLockLine(false));

                    void lowResource(ItemResourceType resourceType, int low = 10)
                    {
                        var res = GetGroupedResource(resourceType);
                        if (res.amount <= low && warningCount < 3)
                        {
                            HudLib.BulletSeperationPoint(content);
                            IconName.Item(resourceType, out var icon, out _);
                            content.Add(new RbImage(icon));
                            content.space(0.5f);
                            content.Add(new RbText(res.amount.ToString(), res.amount <= 0 ? HudLib.NotAvailableColor : null));
                            warningCount++;
                        }
                    }
                }
            }
            else
            {
                

                if (interactive && !player.profile.casualControls)
                {
                    if (automateCity)
                    {
                        content.newParagraph();
                    }
                    else
                    {
                        content.newLine();
                    }

                    if (automateCity || player.tutorial == null || player.tutorial.AdvisorMode())
                    {
                        content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsHudIconCityProfile),
                               new RbSpace(0.5f),
                            new RbText("City profile")
                            }, new RbAction2Arg<string, StackOption>(menu.OpenMenu, CityProfileMenu.ProfilesMenu, StackOption.Stack),

                            new RbTooltip_Text("Premade city settings")));
                    }

                    if (automateCity)
                    {
                        content.newLine();
                        HudLib.Label(content, DssRef.lang.Automation_AutomationFocus);

                        content.newLine();
                        foreach (var focus in MapObjMenu.AvailableAutomationFocuses)
                        {
                            SpriteName sprite = SpriteName.NO_IMAGE;
                            string caption = null;
                            switch (focus)
                            {
                                case AutomationFocus.NoFocus:
                                    caption = DssRef.lang.Hud_None;
                                    break;
                                case AutomationFocus.Food:
                                    sprite = SpriteName.WarsResource_Food;
                                    caption = TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Food);
                                    break;
                                case AutomationFocus.Grow:
                                    sprite = SpriteName.WarsBuild_WorkerHuts;
                                    caption = DssRef.lang.Automation_AutomationFocus_Grow;
                                    break;
                                case AutomationFocus.Export:
                                    sprite = SpriteName.WarsBuild_Postal;
                                    caption = DssRef.lang.Automation_AutomationFocus_Export;
                                    break;
                                case AutomationFocus.Military:
                                    sprite = SpriteName.WarsBuild_Barracks;
                                    caption = DssRef.lang.Automation_AutomationFocus_War;
                                    break;
                            }

                            var buttonContent = new List<AbsRichBoxMember>(3);
                            if (sprite != SpriteName.NO_IMAGE)
                            {
                                buttonContent.Add(new RbImage(sprite));
                                buttonContent.Add(new RbSpace(0.5f));
                            }
                            buttonContent.Add(new RbText(caption));

                            var button = new ArtOption(automationFocus == focus,
                                buttonContent,
                                new RbAction(() =>
                                {
                                    automationFocus = focus;
                                    nextAutoConscriptTime.setTimeFromNow(DssConst.TrainingTimeSec_Basic);
                                }, RbSoundType.Option),
                                new RbTooltip(automationToolTip, focus));

                            content.Add(button);
                        }

                        switch (automationFocus)
                        {
                            case AutomationFocus.Export:
                                content.newParagraph();
                                HudLib.Label(content, DssRef.lang.Automation_AutomationFocus_Export);
                                content.newLine();
                                for (ExportAutoType type = 0; type < ExportAutoType.NUM; type++)
                                {

                                    var optionContent = new List<AbsRichBoxMember>(4);
                                    if (type == ExportAutoType.Resources)
                                    {
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_RawFood));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Wood));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Stone));
                                        optionContent.Add(new RbSpace());
                                        optionContent.Add(new RbText(DssRef.lang.WarsResourceGroup_Resources, HudLib.SubOptionTextColor));
                                    }
                                    else
                                    {
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Bow));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Sword));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_PaddedArmor));
                                        optionContent.Add(new RbSpace());
                                        optionContent.Add(new RbText(DssRef.lang.WarsResourceGroup_Weapons, HudLib.SubOptionTextColor));
                                    }

                                    var button = new ArtOption(type == exportAutoType,
                                       optionContent,
                                       new RbAction1Arg<ExportAutoType>((ExportAutoType type) =>
                                       {
                                           exportAutoType = type;
                                       }, type, RbSoundType.Option), null);

                                    content.Add(button);
                                }
                                break;
                            case AutomationFocus.Military:
                                content.newParagraph();

                                armyTypeOption(SpriteName.WarsSoldierMan, DssRef.lang.Hud_Mixed, ArmyType.Mix);
                                armyTypeOption(SpriteName.WarsArmy, DssRef.lang.Conscript_Soldiers_ArmyType, ArmyType.ArmyMen);
                                armyTypeOption(SpriteName.WarsGuard, DssRef.lang.Conscript_Soldiers_GuardType, ArmyType.CityGuard);


                                void armyTypeOption(SpriteName sprite, string caption, ArmyType armyType)
                                {
                                    content.Add(new ArtOption(warAutoArmyType == armyType,
                                        new List<AbsRichBoxMember> {
                                        new RbImage(sprite),
                                        new RbSpace(0.5f),
                                        new RbText(caption) },
                                        new RbAction1Arg<ArmyType>((ArmyType selected)=> { warAutoArmyType = selected; }, armyType, RbSoundType.Option)));
                                }
                                

                                HudLib.Label(content, DssRef.lang.CityAutomation_SoldierQuality);
                                content.newLine();
                                for (WarAutoQuality quality = 0; quality < WarAutoQuality.NUM; quality++)
                                {
                                    string caption;
                                    switch (quality)
                                    {
                                        default:
                                            caption = DssRef.lang.Hud_Low;
                                            break;
                                        case WarAutoQuality.Medium:
                                            caption = DssRef.lang.Hud_Medium;
                                            break;
                                        case WarAutoQuality.High:
                                            caption = DssRef.lang.Hud_High;
                                            break;
                                    }

                                    var button = new ArtOption(quality == warAutoQuality,
                                       new List<AbsRichBoxMember>
                                       {
                                            new RbText(caption, HudLib.SubOptionTextColor),
                                       },
                                       new RbAction1Arg<WarAutoQuality>((WarAutoQuality quality) =>
                                       {
                                           warAutoQuality = quality;
                                       }, quality, RbSoundType.Option), new RbTooltip(AutoConscriptLib.autoWarQualityToolTip, quality));

                                    content.Add(button);
                                }
                                content.newParagraph();
                                HudLib.Label(content, DssRef.lang.CityAutomation_SoldierWeaponType);
                                content.newLine();
                                for (WarAutoWeaponType weaponType = 0; weaponType < WarAutoWeaponType.NUM; weaponType++)
                                {
                                    string caption;
                                    SpriteName icon;
                                    switch (weaponType)
                                    {
                                        default:
                                            icon = SpriteName.NO_IMAGE;
                                            caption = DssRef.lang.WarsResourceGroup_AllWeaponTypes;
                                            break;
                                        case WarAutoWeaponType.Melee:
                                            icon = SpriteName.WarsResource_Sword;
                                            caption = DssRef.lang.WarsResourceGroup_MeleeHandWeapons;
                                            break;
                                        case WarAutoWeaponType.Ranged:
                                            icon = SpriteName.WarsResource_Bow;
                                            caption = DssRef.lang.WarsResourceGroup_RangedHandWeapons;
                                            break;
                                        case WarAutoWeaponType.Warmachine:
                                            icon = SpriteName.WarsResource_Ballista;
                                            caption = DssRef.lang.WarsResourceGroup_Warmachines;
                                            break;
                                    }

                                    List<AbsRichBoxMember> buttonContent = new List<AbsRichBoxMember>(3);
                                    if (icon != SpriteName.NO_IMAGE)
                                    {
                                        buttonContent.Add(new RbImage(icon));
                                        buttonContent.Add(new RbSpace(0.5f));
                                    }
                                    buttonContent.Add(new RbText(caption, HudLib.SubOptionTextColor));

                                    var button = new ArtOption(weaponType == warAutoWeaponType,
                                       buttonContent,
                                       new RbAction1Arg<WarAutoWeaponType>((WarAutoWeaponType weaponType) =>
                                       {
                                           warAutoWeaponType = weaponType;
                                       }, weaponType, RbSoundType.Option));

                                    content.Add(button);
                                }

                                break;
                        }

                        content.Add(new RbSeperationLine());

                    }
                }

                if (interactive)
                {

                    HudLib.LabelAndText(content, SpriteName.WarsWorkerAdd, DssRef.lang.ResourceType_Children, children().ToString());
                    content.space();
                    if (interactive)
                    {
                        HudLib.InfoButton(content, new RbTooltip(childrenTooltip, this));
                    }

                    HudLib.LabelAndText(content, SpriteName.WarsUnitIcon_Immigrant, DssRef.lang.Hud_Immigrants, immigrants.Int().ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_Tent));
                    content.space();
                    content.Add(new RbText(buildingStructure.ImmigrationTent_count.ToString()));
                    content.space();
                    if (interactive)
                    {
                        HudLib.InfoButton(content, new RbTooltip(immigrantsTooltip, this));
                    }
                }

                HudLib.LabelAndText(content, SpriteName.WarsWorker, DssRef.lang.ResourceType_Workers, workForce.amount.ToString());
                content.Add(new RbTab(0.4f));
                content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                content.space();
                content.Add(new RbImage(SpriteName.WarsBuild_WorkerHuts));
                content.space();
                content.Add(new RbText(HousingCount_Workers.ToString()));
                content.space();
                HudLib.InfoButton(content, new RbTooltip(workerTooltip));


                HudLib.LabelAndText(content, SpriteName.WarsGuard, DssRef.lang.Hud_GuardCount, soldiersCount.ToString());

                if (!player.profile.casualControls)
                {
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_GuardOffice));
                    content.space();
                    content.Add(new RbText(HousingCount_Guard.ToString()));
                }

                if (!player.profile.casualControls)
                {
                    HudLib.LabelAndText(content, SpriteName.WarsServiceMen, DssRef.lang.ResourceType_ServiceMen, freeServiceMen.amount.ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsServiceMenTotal));
                    content.space();
                    content.Add(new RbText(TotalServiceMen().ToString()));


                    HudLib.LabelAndText(content, SpriteName.WarsNobelman, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_NobelMen), freeNobelMen.amount.ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_Nobelhouse));
                    content.space();
                    content.Add(new RbText(HousingCount_NobelMen.ToString()));
                }

                CityEconomyData cityEconomy = new CityEconomyData(this);
                HudLib.LabelAndText(content, SpriteName.WarsStrengthIcon, DssRef.lang.Hud_StrengthRating, TextLib.OneDecimal(strengthValue));


                if (!interactive)
                {
                    content.newLine();
                    ResourceLib.ResourceIconCountDisplay(this, ItemResourceType.Food_G, content);

                }
                //content.newLine();
                //content.Add(new RbImage(SpriteName.rtsIncomeTime));
                //content.space();
                //content.Add(new RbText(DssRef.todoLang.Hud_TotalIncomePerMinute + ":", HudLib.TitleColor_Label));
                //content.hspace();
                //content.Add(new RbText(Money.CopperToGoldString_Large(cityEconomy.IncomeAndUpkeep_Total())));

                //{
                //    content.newLine();
                //    content.Add(new RbImage(SpriteName.rtsIncomeTime));
                //    content.space();
                //    content.Add(new RbImage(SpriteName.WarsWorker));
                //    content.space();
                //    content.Add(new RbText(DssRef.lang.Economy_TaxIncome + ":", HudLib.TitleColor_Label));
                //    content.hspace();
                //    content.Add(new RbText(Money.CopperToGoldString_Large(cityEconomy.taxIncome_copp)));
                    
                //    if (interactive)
                //    {
                //        content.space();
                //        HudLib.InfoButton(content, new RbTooltip(HudLib.taxInfo, this));
                //    }
                //}
                //if (!player.profile.casualControls)
                //{
                //    content.newLine();
                //    content.Add(new RbImage(SpriteName.rtsUpkeepTime));
                //    content.space();
                //    content.Add(new RbImage(SpriteName.WarsServiceMen));
                //    content.space();
                //    content.Add(new RbText(DssRef.lang.Economy_ServicemenUpkeep + ":", HudLib.TitleColor_Label));
                //    content.hspace();
                //    content.Add(new RbText(Money.CopperToGoldString_Dynamic(cityEconomy.servicemenUpkeep_copp)));
                    
                //    if (interactive)
                //    {
                //        content.space();
                //        HudLib.InfoButton(content, new RbTooltip(HudLib.servicemenUpkeepInfo));
                //    }
                //}
                //{
                //    content.newLine();
                //    content.Add(new RbImage(SpriteName.rtsUpkeepTime));
                //    content.space();
                //    content.Add(new RbImage(SpriteName.WarsGuard));
                //    content.space();
                //    content.Add(new RbText(DssRef.lang.Economy_GuardUpkeep + ":", HudLib.TitleColor_Label));
                //    content.hspace();
                //    content.Add(new RbText(Money.CopperToGoldString_Dynamic(cityEconomy.cityGuardUpkeep_copp)));
                //    if (interactive)
                //    {
                //        content.space();
                //        HudLib.InfoButton(content, new RbTooltip(HudLib.guardUpkeepInfo));
                //    }
                //}

                if (interactive && !player.profile.casualControls)
                {
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsResource_RawFoodRemove));
                    content.space();                    
                    content.Add(new RbImage(SpriteName.WarsBuild_PigPen));
                    content.space();
                    content.Add(new RbText(DssRef.lang.Economy_AnimalPenUpkeep + ":", HudLib.TitleColor_Label));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsResource_RawFood));
                    content.hspace();
                    content.Add(new RbText(cityEconomy.animalPenUpkeep.rawFood.ToString()));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsResource_RawMeat));
                    content.hspace();
                    content.Add(new RbText(cityEconomy.animalPenUpkeep.meat.ToString()));

                    if (!PenUpkeep_IsPayed)
                    {
                        content.space(2);
                        content.Add(new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsResource_FoodEmpty) },
                            null, new RbTooltip((RichBoxContent content, object tag) => {
                                content.h2(DssRef.lang.Message_CannotPayUpkeep, HudLib.NotAvailableColor);
                                content.text(DssRef.lang.Animals_ProductionStop);

                                content.Add(new RbSeperationLine() { thick = true });
                                content.newParagraph();
                                ResourceLib.FullResourceInfo(pfaction.GetFaction(), this, ItemResourceType.RawFood_G, content);
                                content.Add(new RbSeperationLine() { thick = true });
                                content.newParagraph();
                                ResourceLib.FullResourceInfo(pfaction.GetFaction(), this, ItemResourceType.Meat, content);
                            })));
                    }
                }

                {
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsHammerAdd));
                    content.space();
                    content.Add(new RbText(DssRef.lang.WorkQueue_Title + ":", HudLib.TitleColor_Label));
                    content.hspace();
                    content.Add(new RbText(WorkerStats_WorkQueueLength.ToString()));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsWorker));
                    content.hspace();
                    content.Add(new RbText((WorkerStats_TotalUnits - WorkerStats_IdleCount).ToString()));

                    content.space();

                    content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueIdle));
                    content.hspace();
                    content.Add(new RbText(WorkerStats_IdleCount.ToString()));

                    content.space();
                    HudLib.InfoButton(content, new RbTooltip(workQueueInfo));
                }

                if (!player.profile.casualControls && cityType > CityType.Campsite)
                {
                    cultureToHud(player, content, interactive);
                    Data.Biome.biomeToHud(cityBiome, player, content, interactive);
                }

                if (!player.profile.casualControls)
                {
                    terrainStructure.miningOverviewHud(player, content);
                    new XP.TechnologyHud(player, this).technologyOverviewHud(content, faction);
                }

                if (!player.profile.casualControls)
                {
                    content.Add(new RbSeperationLine());
                    content.newParagraph();
                    content.h2(DssRef.lang.MenuTab_Economy, HudLib.TitleColor_Head2);                    
                    new EconomyDisplay(player, this).ToHud(player, content);
                    
                }

                tradeBetweenPlayers_toHud(player, content);
            }


            void automationToolTip(RichBoxContent content, object tag)
            {
                AutomationFocus focus = (AutomationFocus)tag;
                switch (focus)
                {
                    case AutomationFocus.NoFocus:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_NoFocus_Description, HudLib.InfoYellow_Light));
                        break;

                    case AutomationFocus.Food:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WheatFarms));
                        content.space();
                        content.Add(new RbText(string.Format(DssRef.lang.BuildingType_ResourceFarm, DssRef.lang.Resource_TypeName_Wheat)));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Cook));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Cook));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_CoalPit));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_CoalPit));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsResource_Food));
                        content.space();
                        content.Add(new RbText(DssRef.lang.Resource_TypeName_Food));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Postal));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Postal));
                        break;

                    case AutomationFocus.Export:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Postal));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Postal));
                        
                        break;

                    case AutomationFocus.Military:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_SoldierBarracks));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_SoldierBarracks));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsSoldierIcon));
                        content.space();
                        content.Add(new RbText(DssRef.lang.UnitType_Soldier));

                        break;

                    case AutomationFocus.Grow:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WorkerHuts));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_WorkerHut));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WheatFarms));
                        content.space();
                        content.Add(new RbText(DssRef.lang.Resource_TypeName_Wheat));

                        break;
                }
            }
        }

        public void workQueueInfo(RichBoxContent content, object tag)
        {
            content.h1(DssRef.lang.WorkQueue_Title, HudLib.TitleColor_Head);
            HudLib.Label(content, DssRef.lang.WorkQueue_Length);
            content.hspace();
            content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueTotal));
            content.hspace();
            content.Add(new RbText(WorkerStats_WorkQueueLength.ToString()));

            content.newParagraph();

            HudLib.Label(content, DssRef.lang.WorkQueue_ActiveWorkers);
            content.hspace();
            content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueActive));
            content.hspace();
            content.Add(new RbText((WorkerStats_TotalUnits - WorkerStats_IdleCount).ToString()));

            content.newLine();

            HudLib.Label(content, DssRef.lang.WorkQueue_IdleWorkers);
            content.hspace();
            content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueIdle));
            content.hspace();
            content.Add(new RbText(WorkerStats_IdleCount.ToString()));

            content.newLine();
            content.text(string.Format(DssRef.lang.WorkTeam_Size, WorkTeamSize), HudLib.InfoYellow_Light);
        }

        public void immigrantsTooltip(RichBoxContent content, object tag)
        {
            content.h2(DssRef.lang.Hud_Immigrants, HudLib.TitleColor_Head);

            content.newLine();
            HudLib.BulletPoint(content);
            content.space();
            content.Add(new RbImage(SpriteName.WarsSoldierMan));
            content.space();
            content.Add(new RbText(DssRef.lang.Immigrants_DisbandedSoldiers));

            content.newLine();
            HudLib.BulletPoint(content);
            content.space();
            content.Add(new RbImage(SpriteName.WarsWorkerAdd));
            content.space();
            content.Add(new RbText(DssRef.lang.Immigrants_RefillWorkers));

            content.newLine();
            HudLib.BulletPoint(content);
            content.space();
            content.Add(new RbImage(SpriteName.WarsUnitIcon_Immigrant_RemoveTime));
            content.space();
            content.Add(new RbText(DssRef.lang.Immigrants_UnhousedAreLost));

            content.newParagraph();
            content.Add(new RbImage(SpriteName.WarsBuild_Tent));
            content.space();
            content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.BuildingType_ImmigrationTent, buildingStructure.ImmigrationTent_count), HudLib.TitleColor_TypeName));
            content.newLine();
            content.Add(new RbText(string.Format(DssRef.lang.BuildingType_ImmigrationTent_Description, DssConst.ImmigrantionTent_Capacity), HudLib.InfoYellow_Light));

        }
        public void childrenTooltip(RichBoxContent content, object tag)
        {
            City city = (City)tag;
            content.text(string.Format(DssRef.lang.WorkForce_ChildToManTime, 2));

            content.newParagraph();
            content.h2(DssRef.lang.WorkForce_ChildBirthRequirements, HudLib.TitleColor_Head);

            {
                bool available = inBattle == false;
                content.newLine();
                HudLib.BulletPoint(content);
                content.Add(new RbImage(available ? HudLib.AvailableIcon : HudLib.NotAvailableIcon));
                content.hspace();
                content.Add(new RbImage(SpriteName.WarsRelationPeace));
                content.hspace();
                content.Add(new RbText(DssRef.lang.WorkForce_Peace, HudLib.ResourceCostColor(available)));

            }
            {
                bool available = city.homesUnused() > 0;
                content.newLine();
                HudLib.BulletPoint(content);
                content.Add(new RbImage(available ? HudLib.AvailableIcon : HudLib.NotAvailableIcon));
                content.hspace();
                content.Add(new RbImage(SpriteName.WarsBuild_WorkerHuts));
                content.hspace();
                content.Add(new RbText(string.Format(DssRef.lang.WorkForce_AvailableHomes, city.homesUnused()), HudLib.ResourceCostColor(available)));

            }

            if (!city.GetCasual())
            {
                if (DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    bool available = city.resourceAmount(CityResourceIndex.food) > DssConst.ChildFoodRequirement;
                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(available ? HudLib.AvailableIcon : HudLib.NotAvailableIcon));
                    content.hspace();
                    content.Add(new RbImage(SpriteName.WarsResource_Food));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Resource_TypeName_Food, DssConst.ChildFoodRequirement), HudLib.ResourceCostColor(available)));
                }
                if (cityType < CityType.Capital)
                {
                    bool available = homeUsers() < WorkersMaxLimit;
                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(available ? HudLib.AvailableIcon : HudLib.NotAvailableIcon));
                    content.hspace();
                    content.Add(new RbImage(SpriteName.WarsCityHall));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.CityHall_MaxSupportedWorkers, WorkersMaxLimit), HudLib.ResourceCostColor(available)));
                }

            }
        }

        void workerTooltip(RichBoxContent content, object tag)
        {
            content.h1(DssRef.lang.ResourceType_Workers, HudLib.TitleColor_Head);

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsHammer));
            content.hspace();
            content.Add(new RbText(DssRef.lang.Workers_Description1_work));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.rtsIncome));
            content.hspace();
            content.Add(new RbText(DssRef.lang.Workers_Description2_income));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsSoldierMan));
            content.hspace();
            content.Add(new RbText(DssRef.lang.Workers_Description3_soldiers));

            content.newParagraph();
            content.Add(new RbSeperationLine() { thick = true });

            Resource.ResourceLib.FullResourceInfo(pfaction.GetFaction(), this, ItemResourceType.Men, content);
        }
       
        public void cultureToHud(LocalPlayer player, RichBoxContent content, bool interactive)
        {
            IconName.CityCulture(cityCulture, out string title, out string description);
            HudLib.LabelAndText(content, SpriteName.WarsCultureIcon, DssRef.lang.CityCulture_Culture, title);
            if (interactive)
            {
                content.space();
                HudLib.InfoButton(content, new RbTooltip(cultureToolTip));
            }
            else
            {
                content.newLine();
                HudLib.Description(content, description);
            }
        }

       

        void cultureToolTip(RichBoxContent content, object tag)
        {
            Data.Culture.CultureToolTip(content, cityCulture);
        }
                     
        public static City Get(int index)
        {
            return DssRef.world.cities[index];
        }

        static ConcurrentStack<CityCollection> CityCollection_Pool = new ConcurrentStack<CityCollection>();

        /// <remarks>
        /// Remember return to pool!
        /// </remarks>
        public CityCollection Neighbors()
        {
            CityCollection result;
            if (!CityCollection_Pool.TryPop(out result))
            {
                result = new CityCollection();
            }
            DssRef.world.unitCollAreaGrid.CollectNeighborCities(this, result);
            return result;
        }

        public static void ReturnToPool(CityCollection cityCollection)
        {
            if (CityCollection_Pool.Count < 4)
            {
                CityCollection_Pool.Push(cityCollection);
            }
        }


        public void SetNeighborToPlayer()
        {
            CityCollection ncoll = Neighbors();
            {
                foreach (var pnCity in ncoll.list)
                {
                    City nCity = pnCity.City();
                    if (pfaction != nCity.pfaction && nCity.pfaction.TryGetAiPlayer(out var ncPlayer))
                    {
                        ncPlayer.IsPlayerNeighbor = true;
                    }
                }
            }
            ReturnToPool(ncoll);
        }

        public bool HasPlayerNeighbor()
        {
            CityCollection ncoll = Neighbors();

            foreach (var pnCity in ncoll.list)
            {
                City nCity = pnCity.City();
                if (nCity.pfaction != pfaction && nCity.pfaction.TryGetHumanPlayer(out _))
                {
                    ReturnToPool(ncoll);
                    return true;
                }
            }

            ReturnToPool(ncoll);
            return false;
        }

       

        public override void setFaction(Faction newFaction, bool duringStartup, bool convert, ConvertReason convertReason, bool netShare)
        {
            if (newFaction == null)
                return;

            Faction owner = pfaction.GetFaction();
            if (owner != newFaction)
            {
                if (owner != null)
                {
                    previousOwner = owner.myIndex;
                    owner.lostCity_Time1 = owner.lostCity_Time0;
                    owner.lostCity_Time0 = this.myIndex;
                    owner.remove(this);
                    technology.destroyTechOnTakeOver();
                }

                pfaction = newFaction.pfaction;
                
                if (!duringStartup)
                {
                    
                    newFaction.AddCity(this, false);
                    EditSubTile.OntileChange(maptilePos);
                }

                OnNewOwner(newFaction, convert || duringStartup, convertReason);

                if (IsNetHosted && !duringStartup && !newFaction.IsNetHosted())
                {
                    //City handover
                    NetWriteHandoverPacket(newFaction.HostingPeer(), this, true);
                    IsNetHosted = false;
                }

                if (netShare)
                {
                    var w = Ref.netSession.BeginWritingPacket_Asynch(Network.PacketType.DssSetCityFaction, Network.PacketReliability.Reliable, out var packet);
                    {
                        Net.ObjectId.WriteCity(w, this);
                        w.Write(convert);
                        w.Write((byte)convertReason);
                        Net.ObjectId.WriteFaction(w, newFaction);
                    }
                    packet.EndWrite_Asynch();
                }
            }
        }

        public static void NetReadSetFaction(RemotePlayer remotePlayer, System.IO.BinaryReader r)
        {
            var city = Net.ObjectId.ReadCity(r);
            if (city != null)
            {
                bool hosted = city.IsNetHosted;
                
                bool convert = r.ReadBoolean();
                ConvertReason convertReason = (ConvertReason)r.ReadByte();

                var newPFaction = new PFaction(r); 

                if (newPFaction.TryGetFaction(out var newFaction))
                {
                    city.setFaction(newFaction, false, convert, convertReason, false);                    
                }

                if (convertReason == ConvertReason.Gift && newPFaction.TryGetPlayer(out var p) && p.IsLocalPlayer())
                {
                    p.GetLocalPlayer().hud.messages.giftMessage(city, remotePlayer); 
                }
            }            
        }

        override public void OnNewOwner(Faction newFaction, bool convert, ConvertReason convertReason)
        {

            if (DssRef.world != null)
            {
                DssRef.world.CrossMapTextureNeedsUpdate = true;

                if (!convert)
                {
                    haltConscriptAndDelivery();
                    workTemplate.setAllToFollowFactionAndUpdate(this, newFaction.workTemplate);
                }

                Ref.update.AddSyncAction(new SyncAction(() =>
                {
                    if (overviewModel != null)
                    {
                        createOverViewModel();
                    }

                    if (convert)
                    {
                        convertSoldiersToFaction(newFaction.pfaction);
                    }
                    else
                    {
                        var first = groups.First();
                        if (first != null && first.pfaction != newFaction.pfaction)
                        {
                            var counter = groups.counter();

                            while (counter.Next())
                            {

                                counter.sel.DeleteMe(DeleteReason.Disband, false);

                            }
                            groups.Clear();
                        }
                    }
                    
                }));

                if (overviewModel != null)
                {
                    Ref.update.AddSyncAction(new SyncAction(createOverViewModel));
                }

                nextAutoConscriptTime.setTimeFromNow(DssConst.TrainingTimeSec_Basic);
                
                technology.addFactionUnlocked(newFaction.technology, true, false);

                if (!convert && newFaction.player != null && newFaction.player.IsLocalPlayer())
                {
                    DssRef.world.copyStockPile(null, newFaction, this, CopyPasteOption.FactionToCity, ResourceGroupType.NUM);
                }

                CheckCasual(newFaction.player);
            }
        }

        public void upgradeCityHallTooltip(RichBoxContent content, object tag)
        {
            bool available = canUpgradeCityHall(out CraftBlueprint blueprint, out int currentStaff, out int serviceHouses_required, out int serviceHouses_available);

            if (blueprint == null)
            {
                content.text(TextLib.Error);
                return;
            }

            content.h2(DssRef.lang.Hud_PurchaseTitle_Cost, HudLib.TitleColor_Label);
            blueprint.toMenu(content, this);

            content.newParagraph();

            content.h2(DssRef.lang.Hud_PurchaseTitle_Gain, HudLib.TitleColor_Label);

            content.newLine();
            string supportedWorkersString;
            int addGuardHousing;
            CityType toSize = cityType + 1;

            CityHallSetup currentSetup = DssRef.world.CitySizeSetup[(int)cityType];
            CityHallSetup nextSetup = DssRef.world.CitySizeSetup[(int)toSize];

            supportedWorkersString = nextSetup.maxWorkForce.ValueString(false, false, DssRef.lang.Hud_NoLimit, null);
            addGuardHousing = nextSetup.defaultGuardHousing - currentSetup.defaultGuardHousing;
           
            HudLib.BulletPoint(content);
            content.Add(new RbText(string.Format(DssRef.lang.CityHall_MaxSupportedWorkers, supportedWorkersString)));
            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, ".Lords seat limit", nextSetup.maxExpansions)));
            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, ".Soldier quarters limit", nextSetup.maxSoldierQuarters.ValueString(false, false, null, DssRef.lang.Hud_NoLimit))));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.GuardHousingCount, TextLib.PlusMinus(addGuardHousing))));
            

            content.newParagraph();

            content.h2(DssRef.lang.Hud_PurchaseTitle_CurrentlyOwn, HudLib.TitleColor_Label);
            blueprint.listResources(content, this);
        }

        public bool CanUpgradeCityHall()
        {
            return canUpgradeCityHall(out _, out _, out _, out _);
        }

        public CityHallSetup HallSetup()
        {
            return DssRef.world.CitySizeSetup[(int)cityType];
        }

        bool canUpgradeCityHall(out CraftBlueprint blueprint, out int currentStaff, out int serviceHouses_required, out int serviceHouses_available)
        {
            CityType toSize = cityType + 1;

            CityHallSetup currentSetup = DssRef.world.CitySizeSetup[(int)cityType];
            CityHallSetup nextSetup = DssRef.world.CitySizeSetup[(int)toSize];

            currentStaff = currentSetup.requiredStaff;
            serviceHouses_available = freeServiceMen.amount + currentSetup.requiredStaff;
            serviceHouses_required = nextSetup.requiredStaff - currentSetup.requiredStaff;

            switch (toSize)
            {
                case CityType.Campsite:
                    blueprint = null;
                    return false;

                case CityType.Village:
                    blueprint = CraftBuildingLib.CityHall_Village;
                    break;
                
                case CityType.Town:
                    blueprint = CraftBuildingLib.CityHall_Town;
                    break;
                
                case CityType.Capital:
                    blueprint = CraftBuildingLib.CityHall_Capital;
                    break;

                default:
                    throw new ArgumentOutOfRangeException("canUpgradeCityHall " + toSize);
            }
            

            return serviceHouses_available >= serviceHouses_required &&
                blueprint.available(this);
        }
        public void upgradeCityHall()
        {
            bool available = canUpgradeCityHall(out CraftBlueprint blueprint, out int currentStaff, out int serviceHouses_required, out int serviceHouses_available);

            if (available)
            {
                blueprint.payResources(this);
                cityType++;
                TerrainBuildingType hall;

                switch (cityType)
                {
                    default:
                    case CityType.Village:
                        onCommitCulture();
                        hall = TerrainBuildingType.CityHall_Village;
                        break;
                    case CityType.Town:
                        hall = TerrainBuildingType.CityHall_Town;
                        break;
                    case CityType.Capital:
                        hall = TerrainBuildingType.CityHall_Capital;
                        break;

                }

                MapTile1_1 subTile = new MapTile1_1();
                subTile.SetType(TerrainMainType.Building, (int)hall, 1);
                new EditSubTile(pfaction, true, maptilePos, subTile, true, false, false, false, false).Submit();

                refreshCitySize();
            }
        }

        public Army recruitToClosestArmy()
        {
            return pfaction.GetFaction().ClosestFriendlyArmy(position, 3.6f);
        }
        public PCity Pointer()
        {
            return new PCity(myIndex);
        }
        public override City GetCity()
        {
            return this;
        }

        public override bool defeatedBy(PFaction attackerFaction)
        {
            return pfaction == attackerFaction;
        }

        public override bool CanMenuFocus()
        {
            return true;
        }

        public override bool aliveAndBelongTo(PFaction pfaction)
        {
           return this.pfaction == pfaction;
        }

        public override GameObjectType gameobjectType()
        {
            return GameObject.GameObjectType.City;
        }

        public override PGameObject goPointer()
        {
            return new PGameObject(GameObjectType.NONE, GameObjectType.City, pfaction, myIndex);
        }

        public override bool IsArmy()
        {
            return false;
        }
        public override bool IsCity()
        {
            return true;
        }
    }

    //struct BorderTile
    //{
    //    public IntVector2 Position;
    //    public int BorderToCityIndex;

    //    public BorderTile(IntVector2 position, int borderToCityIndex)
    //    {
    //        this.Position = position;
    //        this.BorderToCityIndex = borderToCityIndex;
    //    }
    //}

    //class CityPurchaseOption
    //{
    //    public UnitBuildType unitType;
    //    public bool available = true;
    //    public int goldCost;
    //    //TODO lägg till culture bonus för elit versioner

    //    public void write(System.IO.BinaryWriter w)
    //    {
    //        w.Write(Debug.Byte_OrCrash((int)unitType));
    //        w.Write(available);
    //        w.Write(Debug.Ushort_OrCrash(goldCost));
    //    }

    //    public void read(System.IO.BinaryReader r)
    //    {
    //        this.unitType = (UnitBuildType)r.ReadByte();
    //        available=r.ReadBoolean();
    //        goldCost = r.ReadUInt16();
    //    }
    //}

    enum CityType
    {
        MilitaryCamp,
        Campsite,
        Village,
        Town,
        Capital,
        
        NUM
    }
}
