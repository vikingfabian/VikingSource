using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.MapProcess.CityStructure;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.DSSWars.Build
{
    static class AvailableBuildTypes
    {
        public static void Available(List<BuildAndExpandType> list, City city, bool autoBuild)
        {
            bool godPowers = city == null || (DssRef.state.GodPowers() || (StartupSettings.UnlockAllProgress && city.pfaction.TryGetLocalPlayer(out _))) && !autoBuild;

            bool devUnlockAll = StartupSettings.UnlockAllProgress;
            BuildingStructure buildingStructure = new BuildingStructure();
            XP.Unlocks unlocks = new XP.Unlocks();
            if (city != null)
            {
                unlocks = city.technology.GetUnlocks(false);
                buildingStructure = city.buildingStructure;
            }
            if (godPowers)
            {
                unlocks.unlockAll();
            }

            bool logistics1 = godPowers || city.buildingStructure.buildingLevel_logistics >= 1 ||
                 city.buildingStructure.tingshouse;

            bool logistics2 = godPowers || city.buildingStructure.buildingLevel_logistics >= 2 ||
                 city.buildingStructure.tingshouse;

            bool economics = godPowers || city.buildingStructure.economics ||
                 city.buildingStructure.tingshouse;

            bool manor = godPowers || city.buildingStructure.manorLord ||
                 city.buildingStructure.tingshouse;

            bool campSite = city != null && city.cityType == CityType.Campsite;

            if (!campSite && !logistics1)
            {
                add(BuildAndExpandType.Logistics);
            }

            if (!campSite && !economics)
            {
                add(BuildAndExpandType.Economics);
            }
            if (godPowers || (!campSite && !city.buildingStructure.tingshouse))
            {
                add(BuildAndExpandType.TingsHouse);
            }

            //if (logistics1)
            //{
                if (!manor && DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    add(BuildAndExpandType.ManorLord);
                }
                if (godPowers || !city.buildingStructure.greatHall)
                {
                    add(BuildAndExpandType.GreatHall);
                }

                add(BuildAndExpandType.ExpansionHall_Lvl1);
                add(BuildAndExpandType.ExpansionHall_Lvl2);
                add(BuildAndExpandType.ExpansionHall_Lvl3);
                add(BuildAndExpandType.School);
                add(BuildAndExpandType.ResearchCenter);
            add(BuildAndExpandType.ScriberDesk);
            add(BuildAndExpandType.BookPress);
            //}

            //if (campSite)
            //{
            //    add(BuildAndExpandType.WorkerTent);
            //}
            //else
            //{
            //    if (godPowers)
            //    {
            //        add(BuildAndExpandType.WorkerTent);
            //    }
            //    add(BuildAndExpandType.WorkerHut);
            //    if (logistics1)
            //    {
            //        add(BuildAndExpandType.WorkerHutLarge);
            //    }
            //}
            add(BuildAndExpandType.WorkerTent);
            add(BuildAndExpandType.WorkerHut);
            add(BuildAndExpandType.WorkerHutLarge);

            add(BuildAndExpandType.ServiceHouse_Small);
            if (logistics1)
            {
                add(BuildAndExpandType.ServiceHouse_Large);
            }

            add(BuildAndExpandType.SoldiersQuarter_Small);
            if (logistics1)
            {
                add(BuildAndExpandType.SoldiersQuarter_Large);
            }

            add(BuildAndExpandType.GuardHouse_Small);
            if (logistics1)
            {
                add(BuildAndExpandType.GuardHouse_Large);
                add(BuildAndExpandType.ImmigrationTent);

            }

            if (DssRef.storage.ruleset_instance.module_foodAndWater)
            {
                add(BuildAndExpandType.OrchardApple);
            }
            if (manor)
            {
                add(BuildAndExpandType.WheatFarm);
                if (unlocks.building_upgradedFarm || godPowers)
                {
                    add(BuildAndExpandType.WheatFarmUpgraded);
                }
            }

            add(BuildAndExpandType.LinenFarm);
            if (unlocks.building_upgradedFarm)
            {
                add(BuildAndExpandType.LinenFarmUpgraded);
            }

            add(BuildAndExpandType.RapeSeedFarm);
            if (unlocks.building_upgradedFarm)
            {
                add(BuildAndExpandType.RapeSeedFarmUpgraded);
            }

            if (manor)
            {
                if (unlocks.building_mixedFarms)
                {
                    add(BuildAndExpandType.HempFarm);
                    if (unlocks.building_upgradedFarm)
                    {
                        add(BuildAndExpandType.HempFarmUpgraded);
                    }
                }
            }

            
                add(BuildAndExpandType.TrapperHut);

                addAnimalPen(BuildAndExpandType.FowlPen, CityResourceIndex.Fowl, buildingStructure.FowlPen_count);
                addAnimalPen(BuildAndExpandType.HenPen, CityResourceIndex.Hen, buildingStructure.HenPen_count);

                addAnimalPen(BuildAndExpandType.BoarPen, CityResourceIndex.Boar, buildingStructure.BoarPen_count);
                addAnimalPen(BuildAndExpandType.PigPen, CityResourceIndex.Pig, buildingStructure.PigPen_count);

                // --- Wild Pigs / Hogs ---
                if (biomRequirement(CityBiome.Mountain))
                {
                    addAnimalPen(BuildAndExpandType.WildPigPen, CityResourceIndex.WildPig, buildingStructure.WildPigPen_count);
                    addAnimalPen(BuildAndExpandType.WildHogPen, CityResourceIndex.WildHog, buildingStructure.WildHogPen_count);
                    addAnimalPen(BuildAndExpandType.WarHogPen, CityResourceIndex.WarHog, buildingStructure.WarHogPen_count);
                    addAnimalPen(BuildAndExpandType.StagHogPen, CityResourceIndex.StagHog, buildingStructure.StagHogPen_count);
                }

                // --- Oxen ---
                addAnimalPen(BuildAndExpandType.OxenPen, CityResourceIndex.Oxen, buildingStructure.OxenPen_count);
                addAnimalPen(BuildAndExpandType.KineOxenPen, CityResourceIndex.KineOxen, buildingStructure.KineOxenPen_count);

                // --- Dogs ---
                addAnimalPen(BuildAndExpandType.DogCage, CityResourceIndex.Dog, buildingStructure.DogCage_count);
                addAnimalPen(BuildAndExpandType.HoundCage, CityResourceIndex.Hound, buildingStructure.HoundCage_count);

                // --- Horses ---
                addAnimalPen(BuildAndExpandType.PonyPen, CityResourceIndex.Pony, buildingStructure.PonyPen_count);
                addAnimalPen(BuildAndExpandType.HorsePen, CityResourceIndex.Horse, buildingStructure.HorsePen_count);
                addAnimalPen(BuildAndExpandType.WarHorsePen, CityResourceIndex.WarHorse, buildingStructure.WarHorsePen_count);
                addAnimalPen(BuildAndExpandType.DraftHorsePen, CityResourceIndex.DraftHorse, buildingStructure.DraftHorsePen_count);


                // --- Wolves ---
                if (biomRequirement(CityBiome.Desolate))
                {
                    addAnimalPen(BuildAndExpandType.WolfCage, CityResourceIndex.Wolf, buildingStructure.WolfCage_count);
                    addAnimalPen(BuildAndExpandType.WargCage, CityResourceIndex.Warg, buildingStructure.WargCage_count);
                    addAnimalPen(BuildAndExpandType.AlphaWargCage, CityResourceIndex.AlphaWarg, buildingStructure.AlphaWargCage_count);
                }

                // --- Cats ---
                if (biomRequirement(CityBiome.Forest))
                {
                    addAnimalPen(BuildAndExpandType.WildCatCage, CityResourceIndex.WildCat, buildingStructure.WildCatCage_count);
                    addAnimalPen(BuildAndExpandType.LionCage, CityResourceIndex.Lion, buildingStructure.LionCage_count);
                    addAnimalPen(BuildAndExpandType.WarLionCage, CityResourceIndex.WarLion, buildingStructure.WarLionCage_count);
                }
                // --- Elephants ---
                if (biomRequirement(CityBiome.Desert))
                {
                    addAnimalPen(BuildAndExpandType.ElephantCage, CityResourceIndex.Elephant, buildingStructure.ElephantCage_count);
                    addAnimalPen(BuildAndExpandType.WarElephantCage, CityResourceIndex.WarElephant, buildingStructure.WarElephantCage_count);
                    addAnimalPen(BuildAndExpandType.OliphantCage, CityResourceIndex.Oliphant, buildingStructure.OliphantCage_count);
                }
            


            if (buildingStructure.WoodCutter_count > 0 ||
                godPowers)
            {
                add(BuildAndExpandType.TreeSeedlingSoft);
                add(BuildAndExpandType.TreeSeedlingHard);
            }


            //if (economics)
            //{
                add(BuildAndExpandType.LocalTransport);
                //add(BuildAndExpandType.PostalLevel2);
                //add(BuildAndExpandType.PostalLevel3);
                add(BuildAndExpandType.MerchantTransport);
                //add(BuildAndExpandType.RecruitmentLevel2);
                //add(BuildAndExpandType.RecruitmentLevel3);

                //if (!DssRef.storage.ruleset_instance.module_physicalGold)
                //{
                //    add(BuildAndExpandType.ArmedTransport);
                //    add(BuildAndExpandType.GoldDeliveryLvl2);
                //    add(BuildAndExpandType.GoldDeliveryLvl3);
                //}
            //}

            if (logistics1)
            {
                add(BuildAndExpandType.MaterialStorage);
                add(BuildAndExpandType.FoodStorage);
                add(BuildAndExpandType.WeaponStorage);
                add(BuildAndExpandType.ArmorStorage);
                add(BuildAndExpandType.AnimalStorage);
                add(BuildAndExpandType.Cesspit);

                add(BuildAndExpandType.Storehouse);
                add(BuildAndExpandType.Tavern);
                if (manor)
                {
                    add(BuildAndExpandType.Brewery);
                }
                add(BuildAndExpandType.WaterResovoir);

                add(BuildAndExpandType.CoalPit);
            }

            add(BuildAndExpandType.WaterWell);
            //else
            //{
            //    add(BuildAndExpandType.FoodStorage);
            //}

            add(BuildAndExpandType.WorkBench);
            if (manor && DssRef.storage.ruleset_instance.module_foodAndWater)
            {
                add(BuildAndExpandType.Cook);
            }

            if (logistics1)
            {
                add(BuildAndExpandType.Butcher);
                if (DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    add(BuildAndExpandType.Smoker);

                    if (biomRequirement(CityBiome.Desert))
                    {
                        add(BuildAndExpandType.Dryer);
                        add(BuildAndExpandType.DryingPan);
                    }
                }
            }
            //add(BuildAndExpandType.Cook);

            add(BuildAndExpandType.DigSite_Lvl1);
            add(BuildAndExpandType.Smelter);
            add(BuildAndExpandType.Foundry);
            add(BuildAndExpandType.Smith);
            add(BuildAndExpandType.Whitesmith);
            add(BuildAndExpandType.Carpenter);
            add(BuildAndExpandType.Pottery);



            if (logistics1)
            {
                add(BuildAndExpandType.Armory);
                add(BuildAndExpandType.ShieldMaker);
            }
            if (unlocks.building_chemist)
            {
                add(BuildAndExpandType.Chemist);
            }
            if (unlocks.building_gunmaker)
            {
                add(BuildAndExpandType.Gunmaker);
            }

            add(BuildAndExpandType.SoldierBarracks);
            add(BuildAndExpandType.ArcherBarracks);

            if (logistics1)
            {
                add(BuildAndExpandType.WarmachineBarracks);
            }
            if (unlocks.building_gunBarrack || godPowers)
            {
                add(BuildAndExpandType.GunBarracks);
            }
            if (unlocks.building_cannonBarrack ||
                godPowers)
            {
                add(BuildAndExpandType.CannonBarracks);
            }

            add(BuildAndExpandType.AnimalTrainer);

            if (logistics1)
            {
                add(BuildAndExpandType.WoodCutter);
                add(BuildAndExpandType.StoneCutter);
            }

            if (!campSite && unlocks.building_stoneBuildings)
            {
                add(BuildAndExpandType.Noblehouse);

                if (buildingStructure.Noblehouse_count > 0 ||
                    godPowers)
                {
                    add(BuildAndExpandType.Embassy);
                }

                add(BuildAndExpandType.Bank);
                if (buildingStructure.Bank_count > 0 ||
                    godPowers)
                {
                    add(BuildAndExpandType.CoinMinter);
                }
            }

            add(BuildAndExpandType.DirtRoad);
            add(BuildAndExpandType.GravelRoad);
            add(BuildAndExpandType.CobblestoneRoad);
            add(BuildAndExpandType.PavedRoad);

            if (logistics2)
            {
                add(BuildAndExpandType.PavementStreet);
                add(BuildAndExpandType.PavementFlower);
                add(BuildAndExpandType.PavementRectFlower);
                add(BuildAndExpandType.PavementLamp);
                add(BuildAndExpandType.PavementFountain);

                add(BuildAndExpandType.GardenGrass);
                add(BuildAndExpandType.GardenBird);
                add(BuildAndExpandType.GardenFourBushes);
                add(BuildAndExpandType.GardenLongTree);
                add(BuildAndExpandType.GardenWalledBush);

                add(BuildAndExpandType.Statue_Leader);
                add(BuildAndExpandType.Statue_Lion);
                add(BuildAndExpandType.Statue_Horse);
                add(BuildAndExpandType.Statue_Pillar);

            }
            if (unlocks.building_stoneBuildings ||
                godPowers)
            {
                add(BuildAndExpandType.Statue_ThePlayer);
            }

            if (godPowers || city.GetGroupedResource(ItemResourceType.Palisade).amount > 0)
            {
                add(BuildAndExpandType.Palisade);
            }

            add(BuildAndExpandType.DirtWall);
            add(BuildAndExpandType.DirtTower);

            if (logistics1)
            {   
                add(BuildAndExpandType.WoodWall);
                add(BuildAndExpandType.WoodTower);
                add(BuildAndExpandType.StoneWall);
                add(BuildAndExpandType.StoneTower);
                add(BuildAndExpandType.StoneWallGreen);
                add(BuildAndExpandType.StoneWallBlueRoof);
                add(BuildAndExpandType.StoneWallWoodHouse);
                add(BuildAndExpandType.StoneGate);
                add(BuildAndExpandType.StoneHouse);
                add(BuildAndExpandType.Stakes);
                add(BuildAndExpandType.CitySquare);
            }

            //add(BuildAndExpandType.CobbleStones);
            add(BuildAndExpandType.GardenMemoryStone);

            if (logistics1)
            {
                add(BuildAndExpandType.FlagPole_LongBanner);
                add(BuildAndExpandType.FlagPole_Banner);
                add(BuildAndExpandType.FlagPole_SlimBanner);

                add(BuildAndExpandType.FlagPole_Flag);
                add(BuildAndExpandType.FlagPole_FlagRound);
                add(BuildAndExpandType.FlagPole_FlagLarge);
                add(BuildAndExpandType.FlagPole_Streamer);
                add(BuildAndExpandType.FlagPole_Triangle);

                if (DssRef.DlcSupporter.owned)
                {
                    add(BuildAndExpandType.DiplomaticStatue_ThumbsUpWest);
                    add(BuildAndExpandType.DiplomaticStatue_ThumbsUpEast);
                    add(BuildAndExpandType.DiplomaticStatue_InsultWest);
                    add(BuildAndExpandType.DiplomaticStatue_InsultEast);
                    add(BuildAndExpandType.DiplomaticStatue_GoldenPoop);
                }
            }


            if (DssRef.state.GodPowers())
            {
                add(BuildAndExpandType.TreeSoft);
                add(BuildAndExpandType.TreeHard);
                add(BuildAndExpandType.CoalMine);
                add(BuildAndExpandType.IronOreMine);
                add(BuildAndExpandType.TinOreMine);
                add(BuildAndExpandType.CopperOreMine);
                add(BuildAndExpandType.SilverOreMine);
                add(BuildAndExpandType.GoldOreMine);
                add(BuildAndExpandType.LeadOreMine);
                add(BuildAndExpandType.MithrilMine);
                add(BuildAndExpandType.SulfurMine);
            }


            void addAnimalPen(BuildAndExpandType build, int cityResourceType, int buildingCount)
            {
                if (godPowers)
                {
                    add(build);
                }
                else if (
                    (logistics1 && (buildingCount > 0 || city.GetGroupedResource(cityResourceType).amount > 0)) ||
                    StartupSettings.UnlockAllProgress)
                {
                    add(build);
                }
            }

            bool biomRequirement(CityBiome biom)
            {
                return godPowers || biom == CityBiome.Default_Fields || city.cityBiome == biom || StartupSettings.UnlockAllProgress;
            }

            void add(BuildAndExpandType build)
            {
                if (build == BuildAndExpandType.WorkerHut)
                {
                    lib.DoNothing();
                }
                var tech = BuildLib.Get(build).techRequirement;
                if (godPowers ||
                    tech == Core.DSSWars.XP.TechTree.TechNodeType.NUM_NONE ||
                    city.GetProgress(tech).points_bUnlocked_non_bComplete.Flag3)
                {
                    list.Add(build);
                }
            }
        }
    }
}
