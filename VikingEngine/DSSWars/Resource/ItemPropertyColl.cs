using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.DetailObj.Data;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Work;


namespace VikingEngine.DSSWars.Resource
{
    static class ItemPropertyColl
    {
        public const int MountRowWidth = 4;
        public const int MountColumnDepth = 3;

        public const int ElephantRowWidth = 3;
        public const int ElephantCumnDepth = 2;

        public const int WagonRowWidth = 2;
        public const int WagonColumnDepth = 1;



        public const int CarryStones = 5;
        public const int CarryBricks = 10;
        public const int CarryFood = 20;
        public const int CarryConservedFood = CarryFood * 2;
        public static ItemProperties[] items;

        public const int DefaultCarry = 30;
        static float DefaultWeight = 1f / DefaultCarry;

        public static float ArmyFoodOrderSize;

        public static void Init()
        {
            ArmyFoodOrderSize = ItemPropertyColl.CarryFood * DssConst.Worker_TrossWorkerCarryWeight;
            const int NoCityResource = -1;

            items = new ItemProperties[(int)ItemResourceType.NUM];
            new ItemProperties(ItemResourceType.NONE, CityResourceIndex.COUNT, -1, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.Water_G, CityResourceIndex.water, DefaultWeight, WorkPriorityType.collectWater, null, null, StorageType.WaterStorage).AddItemSource(new ItemSource(ItemSourceType.Building, Build.BuildAndExpandType.WaterWell));

            //men
            float menWeight = 1f / 6;
            new ItemProperties(ItemResourceType.Men, NoCityResource, menWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE).AddItemSource(new ItemSource(ItemSourceType.Building, Build.BuildAndExpandType.WorkerHut));
            new ItemProperties(ItemResourceType.NobleMen, NoCityResource, menWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE).AddItemSource(new ItemSource(ItemSourceType.Building, Build.BuildAndExpandType.Noblehouse));
            new ItemProperties(ItemResourceType.ServiceMen, NoCityResource, menWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE).AddItemSource(new ItemSource(ItemSourceType.Building, Build.BuildAndExpandType.ServiceHouse_Small));

            // wood variants
            new ItemProperties(ItemResourceType.HardWood, CityResourceIndex.wood, 1f / 20, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SoftWood, CityResourceIndex.wood, 1f / 30, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.DryWood, CityResourceIndex.wood, 1f / 60, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.Wood_G, CityResourceIndex.wood, DefaultWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainSubFoilType.TreeSoft));
            new ItemProperties(ItemResourceType.FineWood_G, CityResourceIndex.FineWood, DefaultWeight * 1.2f, WorkPriorityType.NUM_NONE, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainSubFoilType.TreeHard));
            new ItemProperties(ItemResourceType.Clay, CityResourceIndex.Clay, 1f / CarryStones, WorkPriorityType.collectClay, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.ClayPit));

            // basic resources
            new ItemProperties(ItemResourceType.Stone_G, CityResourceIndex.stone, 1f / CarryStones, WorkPriorityType.stone, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainSubFoilType.SmallStones));
            new ItemProperties(ItemResourceType.Brick, CityResourceIndex.Brick, 1f / CarryBricks, WorkPriorityType.craftBrick, CraftResourceLib.Brick, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.StoneBlock));
            new ItemProperties(ItemResourceType.Egg, CityResourceIndex.rawFood, 1f / 60, WorkPriorityType.craftFood, null, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.Wheat, CityResourceIndex.rawFood, 1f / 10, WorkPriorityType.craftFood, null, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.Meat, CityResourceIndex.Meat, DefaultWeight, WorkPriorityType.craftFood, null, null, StorageType.FoodStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.Butcher));

            new ItemProperties(ItemResourceType.RawFood_G, CityResourceIndex.rawFood, DefaultWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.FoodStorage).AddItemSource(
            new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WheatFarm), new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.HenPen), new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.PigPen));

            new ItemProperties(ItemResourceType.Linen, CityResourceIndex.skinLinnen, DefaultWeight * 0.5f, WorkPriorityType.farmlinen, null, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.SkinLinen_G, CityResourceIndex.skinLinnen, DefaultWeight * 0.5f, WorkPriorityType.farmlinen, null, null, StorageType.MaterialStorage).AddItemSource(
            new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.LinenFarm), new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.PigPen));
            new ItemProperties(ItemResourceType.WoodContainer, CityResourceIndex.Container, DefaultWeight, WorkPriorityType.craftContainer, CraftResourceLib.Container_wood, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.PotContainer, CityResourceIndex.Container, DefaultWeight, WorkPriorityType.craftContainer, CraftResourceLib.Container_clay, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.Container, CityResourceIndex.Container, DefaultWeight, WorkPriorityType.craftContainer, CraftResourceLib.Container_wood, CraftResourceLib.Container_clay, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.Carpenter));

            // fuel & food
            new ItemProperties(ItemResourceType.Fuel_G, CityResourceIndex.fuel, DefaultWeight, WorkPriorityType.craftFuel, CraftResourceLib.Fuel1, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(ItemSourceType.Crafting, Build.BuildAndExpandType.CoalPit), new ItemSource(TerrainMineType.Coal));
            new ItemProperties(ItemResourceType.Coal, CityResourceIndex.fuel, DefaultWeight, WorkPriorityType.miningCoal, CraftResourceLib.Charcoal, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Salt, CityResourceIndex.Salt, DefaultWeight, WorkPriorityType.miningSalt, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.Salt), new ItemSource(ItemSourceType.Crafting, Build.BuildAndExpandType.DryingPan));
            new ItemProperties(ItemResourceType.Food_G, CityResourceIndex.food, 1f / CarryFood, WorkPriorityType.farmFood, CraftResourceLib.Food1, CraftResourceLib.Food2, StorageType.FoodStorage) { work2 = WorkPriorityType.craftFood }.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.OrchardApple));
            new ItemProperties(ItemResourceType.ConservedFood, CityResourceIndex.ConservedFood, 1f / CarryConservedFood, WorkPriorityType.craftConservedFood, CraftResourceLib.ConservedFood_Barrel, CraftResourceLib.ConservedFood_Smoked, StorageType.FoodStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.Cook), new ItemSource(Build.BuildAndExpandType.Smoker), new ItemSource(Build.BuildAndExpandType.Dryer));
            new ItemProperties(ItemResourceType.Beer, CityResourceIndex.beer, DefaultWeight, WorkPriorityType.craftBeer, CraftResourceLib.Beer, null, StorageType.FoodStorage);
            new ItemProperties(ItemResourceType.CoolingFluid, CityResourceIndex.coolingfluid, DefaultWeight, WorkPriorityType.craftCoolingFluid, CraftResourceLib.CoolingFluid, null, StorageType.MaterialStorage);

            // metals & alloys
            new ItemProperties(ItemResourceType.IronOre_G, CityResourceIndex.ironore, 1f / 10, WorkPriorityType.miningIron, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.IronOre));
            new ItemProperties(ItemResourceType.TinOre, CityResourceIndex.TinOre, 1f / 10, WorkPriorityType.miningTin, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.TinOre));
            new ItemProperties(ItemResourceType.CopperOre, CityResourceIndex.CopperOre, 1f / 10, WorkPriorityType.miningCopper, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.CopperOre));
            new ItemProperties(ItemResourceType.LeadOre, CityResourceIndex.LeadOre, 1f / 10, WorkPriorityType.miningLead, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.LeadOre));
            new ItemProperties(ItemResourceType.SilverOre, CityResourceIndex.SilverOre, 1f / 10, WorkPriorityType.miningSilver, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.SilverOre));
            new ItemProperties(ItemResourceType.GoldOre, CityResourceIndex.GoldOre, 1f / 10, WorkPriorityType.miningGold, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.GoldOre));

            new ItemProperties(ItemResourceType.Iron_G, CityResourceIndex.iron, DefaultWeight, WorkPriorityType.smeltIron, CraftResourceLib.Iron, CraftResourceLib.Iron_AndCooling, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Tin, CityResourceIndex.Tin, DefaultWeight, WorkPriorityType.smeltTin, CraftResourceLib.Tin, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Copper, CityResourceIndex.Copper, DefaultWeight, WorkPriorityType.smeltCopper, CraftResourceLib.Copper, CraftResourceLib.Cupper_AndCooling, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Lead, CityResourceIndex.Lead, DefaultWeight, WorkPriorityType.smeltLead, CraftResourceLib.Lead, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.RawMithril, CityResourceIndex.RawMithril, DefaultWeight, WorkPriorityType.miningMithril, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.Mithril));
            new ItemProperties(ItemResourceType.Sulfur, CityResourceIndex.Sulfur, DefaultWeight, WorkPriorityType.miningSulfur, null, null, StorageType.MaterialStorage).AddItemSource(new ItemSource(TerrainMineType.Sulfur));

            new ItemProperties(ItemResourceType.Silver, CityResourceIndex.Silver, DefaultWeight, WorkPriorityType.smeltSilver, CraftResourceLib.Silver, CraftResourceLib.Silver_AndCooling, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Gold, NoCityResource, 1f/1000f, WorkPriorityType.smeltGold, Minting.ConvertGoldOre, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Bronze, CityResourceIndex.Bronze, DefaultWeight, WorkPriorityType.craftBronze, CraftResourceLib.Bronze, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.CastIron, CityResourceIndex.CastIron, DefaultWeight, WorkPriorityType.craftCastIron, CraftResourceLib.CastIron, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.BloomeryIron, CityResourceIndex.BloomeryIron, DefaultWeight, WorkPriorityType.craftBloomeryIron, CraftResourceLib.BloomeryIron, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Steel, CityResourceIndex.Steel, DefaultWeight, WorkPriorityType.craftSteel, CraftResourceLib.Steel, CraftResourceLib.Steel_AndCooling, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Mithril, CityResourceIndex.Mithril, DefaultWeight, WorkPriorityType.craftMithril, CraftResourceLib.Mithril, null, StorageType.MaterialStorage);

            float scrollWeight = 0.1f;
            new ItemProperties(ItemResourceType.TechScroll, 0, -1, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage) { canBeProduced = false, }.AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.DiscoveredTechScroll, 0, scrollWeight, WorkPriorityType.NUM_NONE, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage) { canBeProduced = false, };

            new ItemProperties(ItemResourceType.TechScroll_Build, CityResourceIndex.TechScoll_Build, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.TechScroll_Farm, CityResourceIndex.TechScoll_Farm, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.TechScroll_Casting, CityResourceIndex.TechScoll_Casting, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.TechScroll_MetalWork, CityResourceIndex.TechScoll_MetalWork, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.TechScroll_Wood, CityResourceIndex.TechScoll_Wood, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
            new ItemProperties(ItemResourceType.TechScroll_Chemistry, CityResourceIndex.TechScoll_Chemistry, scrollWeight, WorkPriorityType.WriteTechScrolls, CraftResourceLib.TechScroll, CraftResourceLib.BookPrint, StorageType.MaterialStorage).AddItemSource(new ItemSource(Build.BuildAndExpandType.ScriberDesk), new ItemSource(Build.BuildAndExpandType.BookPress));
           
            // --- Human Armor ---
            // None
            {
                var armor = new ItemProperties(ItemResourceType.NONE, 0, 0, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);//Get(ItemResourceType.NONE);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_None;
                soldier.modelData.armor = ArmorLevel.None;
            }

            // Padded Armor → Leather
            {
                var armor = new ItemProperties(ItemResourceType.PaddedArmor, CityResourceIndex.paddedArmor, DefaultWeight, WorkPriorityType.craftPaddedArmor, CraftResourceLib.PaddedArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_Padded;
                soldier.modelData.armor = ArmorLevel.Leather;
            }

            // Heavy Padded Armor → Leather
            {
                var armor = new ItemProperties(ItemResourceType.HeavyPaddedArmor, CityResourceIndex.HeavyPaddedArmor, DefaultWeight, WorkPriorityType.craftHeavyPaddedArmor, CraftResourceLib.HeavyPaddedArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_HeavyPadded;
                soldier.modelData.armor = ArmorLevel.Leather;
            }

            // Bronze Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.BronzeArmor, CityResourceIndex.BronzeArmor, DefaultWeight, WorkPriorityType.craftBronzeArmor, CraftResourceLib.BronzeArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_Bronze;
                soldier.modelData.armor = ArmorLevel.Iron;
                soldier.parry = 1;
            }

            // Iron Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.IronArmor, CityResourceIndex.mailArmor, DefaultWeight, WorkPriorityType.craftMailArmor, CraftResourceLib.MailArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_Mail;
                soldier.modelData.armor = ArmorLevel.Iron;
                soldier.parry = 2;
            }

            // Heavy Iron Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.HeavyIronArmor, CityResourceIndex.heavyMailArmor, DefaultWeight, WorkPriorityType.craftHeavyMailArmor, CraftResourceLib.HeavyMailArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_HeavyMail;
                soldier.modelData.armor = ArmorLevel.Iron;
                soldier.parry = 4;
            }

            // Light Plate Armor → Steel
            {
                var armor = new ItemProperties(ItemResourceType.LightPlateArmor, CityResourceIndex.LightPlateArmor, DefaultWeight, WorkPriorityType.craftPlateArmor, CraftResourceLib.PlateArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_Plate;
                soldier.modelData.armor = ArmorLevel.Steel;
                soldier.parry = 6;
            }

            // Full Plate Armor → Steel
            {
                var armor = new ItemProperties(ItemResourceType.FullPlateArmor, CityResourceIndex.FullPlateArmor, DefaultWeight, WorkPriorityType.craftFullPlateArmor, CraftResourceLib.FullPlateArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_FullPlate;
                soldier.modelData.armor = ArmorLevel.Steel;
                soldier.parry = 10;
            }

            // Mithril Armor → Masterful
            {
                var armor = new ItemProperties(ItemResourceType.MithrilArmor, CityResourceIndex.MithrilArmor, DefaultWeight, WorkPriorityType.craftMithrilArmor, CraftResourceLib.MithrilArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = DssConst.ArmorHealth_Mithril;
                soldier.modelData.armor = ArmorLevel.Masterful;
                soldier.parry = 15;
            }

            // --- Mount Armor ---
            // Padded Armor → Leather
            {
                var armor = new ItemProperties(ItemResourceType.MountPaddedArmor, CityResourceIndex.MountPaddedArmor, DefaultWeight, WorkPriorityType.craftMountPaddedArmor, CraftResourceLib.MountPaddedArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_Padded, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Leather;
            }

            // Heavy Padded Armor → Leather
            {
                var armor = new ItemProperties(ItemResourceType.MountHeavyPaddedArmor, CityResourceIndex.MountHeavyPaddedArmor, DefaultWeight, WorkPriorityType.craftMountHeavyPaddedArmor, CraftResourceLib.MountHeavyPaddedArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_HeavyPadded, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Leather;
            }

            // Bronze Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.MountBronzeArmor, CityResourceIndex.MountBronzeArmor, DefaultWeight, WorkPriorityType.craftMountBronzeArmor, CraftResourceLib.MountBronzeArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_Bronze, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Iron;
            }

            // Iron Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.MountIronArmor, CityResourceIndex.MountIronArmor, DefaultWeight, WorkPriorityType.craftMountMailArmor, CraftResourceLib.MountIronArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_Mail, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Iron;
            }

            // Heavy Iron Armor → Iron
            {
                var armor = new ItemProperties(ItemResourceType.MountHeavyIronArmor, CityResourceIndex.MountHeavyIronArmor, DefaultWeight, WorkPriorityType.craftMountHeavyMailArmor, CraftResourceLib.MountHeavyIronArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_HeavyMail, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Iron;
            }

            // Light Plate Armor → Steel
            {
                var armor = new ItemProperties(ItemResourceType.MountLightPlateArmor, CityResourceIndex.MountLightPlateArmor, DefaultWeight, WorkPriorityType.craftMountPlateArmor, CraftResourceLib.MountLightPlateArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_Plate, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Steel;
            }

            // Full Plate Armor → Steel
            {
                var armor = new ItemProperties(ItemResourceType.MountFullPlateArmor, CityResourceIndex.MountFullPlateArmor, DefaultWeight, WorkPriorityType.craftMountFullPlateArmor, CraftResourceLib.MountFullPlateArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_FullPlate, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Steel;
            }

            // Mithril Armor → Masterful
            {
                var armor = new ItemProperties(ItemResourceType.MountMithrilArmor, CityResourceIndex.MountMithrilArmor, DefaultWeight, WorkPriorityType.craftMountMithrilArmor, CraftResourceLib.MountMithrilArmor, null, StorageType.ArmorStorage);
                ref var soldier = ref armor.soldierData;
                soldier.basehealth = MathExt.MultiplyInt(DssConst.ArmorHealth_Mithril, DssConst.ArmorHealthMulti_Mounts);
                soldier.modelData.armor = ArmorLevel.Masterful;
            }

            // --- Shields ---
            {
                var shield = new ItemProperties(ItemResourceType.BucklerShield, CityResourceIndex.BucklerShield, DefaultWeight, WorkPriorityType.craftBucklerShield, CraftResourceLib.BucklerShield, null, StorageType.WeaponStorage);
                shield.soldierData.parry = 25;
            }
            {
                var shield = new ItemProperties(ItemResourceType.RoundShield, CityResourceIndex.RoundShield, DefaultWeight, WorkPriorityType.craftRoundShield, CraftResourceLib.RoundShield, null, StorageType.WeaponStorage);
                shield.soldierData.parry = 20;
            }
            {
                var shield = new ItemProperties(ItemResourceType.HeaterShield, CityResourceIndex.HeaterShield, DefaultWeight, WorkPriorityType.craftHeaterShield, CraftResourceLib.HeaterShield, null, StorageType.WeaponStorage);
                shield.soldierData.parry = 10;
            }
            {
                var shield = new ItemProperties(ItemResourceType.TowerShield, CityResourceIndex.TowerShield, DefaultWeight, WorkPriorityType.craftTowerShield, CraftResourceLib.TowerShield, null, StorageType.WeaponStorage);
                shield.soldierData.parry = 5;
                shield.soldierData.abilities.Set((int)SoldierAbility.AntiSpear, true);
            }

            // --- Buildings & Tools ---
            new ItemProperties(ItemResourceType.Palisade, CityResourceIndex.Palisade, DefaultWeight, WorkPriorityType.craftPalisade, CraftResourceLib.Palisade, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.Toolkit, CityResourceIndex.Toolkit, DefaultWeight, WorkPriorityType.craftToolkit, CraftResourceLib.Toolkit, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.LockMechanic, CityResourceIndex.LockMechanic, DefaultWeight, WorkPriorityType.craftLockMechanic, CraftResourceLib.LockMechanic, null, StorageType.MaterialStorage);
            new ItemProperties(ItemResourceType.AdvancedLockMechanic, CityResourceIndex.AdvancedLockMechanic, DefaultWeight, WorkPriorityType.craftAdvancedLockMechanic, CraftResourceLib.AdvancedLockMechanic, null, StorageType.MaterialStorage);
            //new ItemProperties(ItemResourceType.FineLockMechanic, CityResourceIndex.FineLockMechanic, DefaultWeight, WorkPriorityType.craftFineLockMechanic, CraftResourceLib.FineLockMechanic, null, StorageType.MaterialStorage);

            {
                var wagon = new ItemProperties(ItemResourceType.Wagon2Wheel, CityResourceIndex.Wagon2Wheel, DefaultWeight, WorkPriorityType.craftWagon2Wheel, CraftResourceLib.Wagon2Wheel, null, StorageType.MaterialStorage);
                wagon.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 2);
                wagon.soldierData.weightClass = 0;
            }
            {
                var wagon = new ItemProperties(ItemResourceType.Wagon4Wheel, CityResourceIndex.Wagon4Wheel, DefaultWeight, WorkPriorityType.craftWagon4Wheel, CraftResourceLib.Wagon4Wheel, null, StorageType.MaterialStorage);
                wagon.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 3);
                wagon.soldierData.weightClass = 0.3f;
            }
            {
                var wagon = new ItemProperties(ItemResourceType.WagonClosed, CityResourceIndex.WagonClosed, DefaultWeight, WorkPriorityType.craftWagonClosed, CraftResourceLib.WagonClosed, null, StorageType.MaterialStorage);
                wagon.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 5);
                wagon.soldierData.weightClass = 0.6f;
            }
            {
                var wagon = new ItemProperties(ItemResourceType.WagonIron, CityResourceIndex.WagonIron, DefaultWeight, WorkPriorityType.craftWagonIron, CraftResourceLib.WagonIron, null, StorageType.MaterialStorage);
                wagon.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 10);
                wagon.soldierData.weightClass = 0.9f;
            }
            {
                var wagon = new ItemProperties(ItemResourceType.WagonSteel, CityResourceIndex.WagonSteel, DefaultWeight, WorkPriorityType.craftWagonSteel, CraftResourceLib.WagonSteel, null, StorageType.MaterialStorage);
                wagon.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 30);
                wagon.soldierData.weightClass = 1;
            }

            // --- Gunpowder & Ballistics ---
            new ItemProperties(ItemResourceType.BlackPowder, CityResourceIndex.BlackPowder, DefaultWeight, WorkPriorityType.craftBlackPowder, CraftResourceLib.BlackPowder, null, StorageType.WeaponStorage);
            new ItemProperties(ItemResourceType.GunPowder, CityResourceIndex.GunPowder, DefaultWeight, WorkPriorityType.craftGunPowder, CraftResourceLib.GunPowder, null, StorageType.WeaponStorage);
            new ItemProperties(ItemResourceType.LedBullet, CityResourceIndex.LedBullet, DefaultWeight, WorkPriorityType.craftBullet, CraftResourceLib.LedBullets, null, StorageType.WeaponStorage);

            // --- Melee Weapons ---
            {
                var weapon = new ItemProperties(ItemResourceType.Settler, 0, 0, 0, null, null, StorageType.NUM_NONE);
                    //Get(ItemResourceType.Settler);
                ref var soldier = ref weapon.soldierData;
                soldier.attackDamage = DssConst.WeaponDamage_SharpStick;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.modelName = LootFest.VoxelModelName.war_folkman;
                soldier.icon = SpriteName.WarsUnitIcon_Folkman;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;

                soldier.modelData.weapon = ItemResourceType.Settler;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.SharpStick, CityResourceIndex.sharpstick, DefaultWeight, WorkPriorityType.craftSharpStick, CraftResourceLib.SharpStick, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;
                soldier.attackDamage = DssConst.WeaponDamage_SharpStick;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.modelName = LootFest.VoxelModelName.war_folkman;
                soldier.icon = SpriteName.WarsUnitIcon_Folkman;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;

                soldier.modelData.weapon = ItemResourceType.SharpStick;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 4;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.BronzeSword, CityResourceIndex.BronzeSword, DefaultWeight, WorkPriorityType.craftBronzeSword, CraftResourceLib.BronzeSword, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.abilities.Set((int)SoldierAbility.AntiSpear, true);
                soldier.attackDamage = DssConst.WeaponDamage_BronzeSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.modelName = LootFest.VoxelModelName.wars_soldier;
                soldier.modelVariationCount = 3;
                soldier.icon = SpriteName.WarsUnitIcon_Soldier;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.BronzeSword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 8;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.ShortSword, CityResourceIndex.shortsword, DefaultWeight, WorkPriorityType.craftShortSword, CraftResourceLib.ShortSword, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.abilities.Set((int)SoldierAbility.AntiSpear, true);
                soldier.attackDamage = DssConst.WeaponDamage_ShortSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.modelName = LootFest.VoxelModelName.wars_soldier;
                soldier.modelVariationCount = 3;
                soldier.icon = SpriteName.WarsUnitIcon_Soldier;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.ShortSword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 15;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Sword, CityResourceIndex.Sword, DefaultWeight, WorkPriorityType.craftSword, CraftResourceLib.Sword, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Sword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = DssConst.SwordAttackRange;
                soldier.modelName = LootFest.VoxelModelName.wars_soldier;
                soldier.modelVariationCount = 3;
                soldier.icon = SpriteName.WarsUnitIcon_Soldier;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Sword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 25;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.LongSword, CityResourceIndex.LongSword, DefaultWeight, WorkPriorityType.craftLongSword, CraftResourceLib.LongSword, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_LongSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_longsword;
                soldier.icon = SpriteName.WarsUnitIcon_Longsword;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.LongSword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 22;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.HandSpear, CityResourceIndex.HandSpear, DefaultWeight, WorkPriorityType.craftHandSpear, CraftResourceLib.HandSpearIron, CraftResourceLib.HandSpearBronze, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Handspear;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.abilities.Set((int)SoldierAbility.AntiCavalry, true);
                //soldier.abilities.Set((int)SoldierAbility.ArrowWeakness, true);
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_spearman;
                soldier.modelVariationCount = 1;
                //soldier.modelScale *= 1.0f;
                soldier.icon = SpriteName.LittleUnitIconSpearman;
                soldier.basehealth += DssConst.WeaponHealthAdd_Handspear;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.HandSpear;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 2;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Pike, CityResourceIndex.Pike, DefaultWeight, WorkPriorityType.craftPike, CraftResourceLib.PikeIron, CraftResourceLib.PikeBronze, StorageType.WeaponStorage);

                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Pike;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.abilities.Set((int)SoldierAbility.SlaughterCavalry, true);
                soldier.abilities.Set((int)SoldierAbility.SwordWeakness, true);
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.055f;
                soldier.modelName = LootFest.VoxelModelName.wars_piker;
                soldier.modelVariationCount = 1;
                //soldier.modelScale *= 1.6f;
                soldier.icon = SpriteName.WarsUnitIcon_Pikeman;
                //soldier.specialization = SpecializationType.AntiCavalry;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 2;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Pike;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 0;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Lance, CityResourceIndex.Lance, DefaultWeight, WorkPriorityType.craftLance, CraftResourceLib.Lance, null, StorageType.WeaponStorage);

                weapon.Filter_IsTwoHandWeapon = false;

                ref var soldier = ref weapon.soldierData;

                soldier.abilities.Set((int)SoldierAbility.MountedBonus, true);
                soldier.attackDamage = DssConst.WeaponDamage_Lance;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.abilities.Set((int)SoldierAbility.AntiCavalry, true);
                //soldier.abilities.Set((int)SoldierAbility.ArrowWeakness, true);
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_spearman;
                soldier.modelVariationCount = 1;
                //soldier.modelScale *= 1.0f;
                soldier.icon = SpriteName.LittleUnitIconSpearman;
                soldier.basehealth += DssConst.WeaponHealthAdd_Handspear;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.HandSpear;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 0;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Halberd, CityResourceIndex.Halberd, DefaultWeight, WorkPriorityType.craftHalberd, CraftResourceLib.Halberd, null, StorageType.WeaponStorage);

                weapon.Filter_IsTwoHandWeapon = true;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Halberd;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.abilities.Set((int)SoldierAbility.AntiCavalry, true);
                soldier.abilities.Set((int)SoldierAbility.ArrowWeakness, true);
                //soldier.abilities.Set((int)SoldierAbility.ArrowWeakness, true);
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_spearman;
                soldier.modelVariationCount = 1;
                //soldier.modelScale *= 1.0f;
                soldier.icon = SpriteName.LittleUnitIconSpearman;
                soldier.basehealth += DssConst.WeaponHealthAdd_Handspear;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 1.6f;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.HandSpear;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 6;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Warhammer, CityResourceIndex.Warhammer, DefaultWeight, WorkPriorityType.craftWarhammer, CraftResourceLib.WarhammerIron, CraftResourceLib.WarhammerBronze, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.abilities.Set((int)SoldierAbility.AntiPlateArmor, true);
                soldier.attackDamage = DssConst.WeaponDamage_Warhammer;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.04f;
                soldier.modelName = LootFest.VoxelModelName.wars_hammer;
                soldier.modelScale *= 1.14f;
                soldier.icon = SpriteName.WarsUnitIcon_Hammerknight;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 0.6f;

                soldier.blockReducingAttack_Inv = DssConst.SmallBlockReduceAttack_Inv;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Warhammer;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 4;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.TwoHandSword, CityResourceIndex.twohandsword, DefaultWeight, WorkPriorityType.craftTwoHandSword, CraftResourceLib.TwoHandSword, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_TwoHandSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.abilities.Set((int)SoldierAbility.ArrowWeakness, true);
                soldier.abilities.Set((int)SoldierAbility.AntiCavalry, true);
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.08f;
                soldier.modelName = LootFest.VoxelModelName.wars_twohand;
                soldier.modelVariationCount = 1;
                soldier.modelScale *= 1.1f;
                soldier.icon = SpriteName.WarsUnitIcon_TwoHand;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;

                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.TwoHandSword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 20;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.MithrilSword, CityResourceIndex.MithrilSword, DefaultWeight, WorkPriorityType.craftMithrilSword, CraftResourceLib.MithrilSword, null, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_MithrilSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.055f;
                soldier.modelScale *= 1.1f;
                soldier.modelName = LootFest.VoxelModelName.wars_mithrilman;
                soldier.icon = SpriteName.WarsUnitIcon_MithrilMan;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 0.8f;

                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.MithrilSword;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.parry = 22;
            }

            // --- Ranged Weapons ---
            {
                var weapon = new ItemProperties(ItemResourceType.SlingShot, CityResourceIndex.SlingShot, DefaultWeight, WorkPriorityType.craftSlingshot, CraftResourceLib.Slingshot, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Slingshot;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                soldier.mainAttack = AttackType.SlingShot;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.8f;
                soldier.modelName = LootFest.VoxelModelName.wars_slingman;
                soldier.icon = SpriteName.WarsUnitIcon_Slingshot;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 10f;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.SlingShot;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.ThrowingSpear, CityResourceIndex.ThrowingSpear, DefaultWeight, WorkPriorityType.craftThrowingspear, CraftResourceLib.ThrowingSpear1, CraftResourceLib.ThrowingSpear2, StorageType.WeaponStorage);
                weapon.Filter_IsTwoHandWeapon = false;
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Throwingspear;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.3f;
                soldier.mainAttack = AttackType.Javelin;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 0.4f;
                soldier.modelName = LootFest.VoxelModelName.wars_javelin;
                soldier.icon = SpriteName.WarsUnitIcon_Javelin;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 9f;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.ThrowingSpear;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Bow, CityResourceIndex.bow, DefaultWeight, WorkPriorityType.craftBow, CraftResourceLib.Bow, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Bow;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Arrow;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.3f;
                soldier.modelName = LootFest.VoxelModelName.war_archer;
                soldier.modelVariationCount = 2;
                soldier.icon = SpriteName.WarsUnitIcon_Archer;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 10f;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Bow;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.LongBow, CityResourceIndex.longbow, DefaultWeight, WorkPriorityType.craftLongbow, CraftResourceLib.LongBow, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Longbow;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Arrow;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.7f;
                soldier.modelName = LootFest.VoxelModelName.war_archer;
                soldier.modelVariationCount = 2;
                soldier.icon = SpriteName.WarsUnitIcon_Archer;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 10f;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.LongBow;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Crossbow, CityResourceIndex.crossbow, DefaultWeight, WorkPriorityType.craftCrossbow, CraftResourceLib.CrossBow, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_CrossBow;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Bolt;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.7f;
                soldier.modelName = LootFest.VoxelModelName.wars_crossbow;
                soldier.modelVariationCount = 1;
                soldier.icon = SpriteName.LittleUnitIconCrossBowman;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 15f;

                soldier.blockReducingAttack_Inv = DssConst.SmallBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Crossbow;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.MithrilBow, CityResourceIndex.MithrilBow, DefaultWeight, WorkPriorityType.craftMithrilbow, CraftResourceLib.MithrilBow, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_MithrilBow;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Arrow;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 2.5f;
                soldier.modelName = LootFest.VoxelModelName.wars_mithrilarcher;
                soldier.modelScale *= 1.08f;
                soldier.icon = SpriteName.WarsUnitIcon_MithrilArcher;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 8f;

                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.MithrilBow;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            // --- Firearms ---
            {
                var weapon = new ItemProperties(ItemResourceType.HandCannon, CityResourceIndex.HandCannon, DefaultWeight, WorkPriorityType.craftHandCannon, CraftResourceLib.BronzeHandCannon, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Handcannon;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.GunShot;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.2f;
                soldier.modelName = LootFest.VoxelModelName.wars_handcannon;
                soldier.modelVariationCount = 1;
                soldier.icon = SpriteName.WarsUnitIcon_BronzeRifle;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 12f;

                soldier.blockReducingAttack_Inv = DssConst.SmallBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.HandCannon;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.HandCulverin, CityResourceIndex.HandCulvertin, DefaultWeight, WorkPriorityType.craftHandCulverin, CraftResourceLib.BronzeHandCulverin, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Handculvetin;
                soldier.attackSplashCount = 7;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.GunBlast;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 0.4f;
                soldier.modelName = LootFest.VoxelModelName.wars_culvertin;
                soldier.modelVariationCount = 1;
                soldier.icon = SpriteName.WarsUnitIcon_BronzeRifle;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 12f;

                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.HandCulverin;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Rifle, CityResourceIndex.Rifle, DefaultWeight, WorkPriorityType.craftRifle, CraftResourceLib.Rifle, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Rifle;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.GunShot;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 1.5f;
                soldier.modelName = LootFest.VoxelModelName.wars_handcannon;
                soldier.modelVariationCount = 1;
                soldier.icon = SpriteName.WarsUnitIcon_BronzeRifle;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 12f;

                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Rifle;
                soldier.modelData.modelType = ModelType.Soldier;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Blunderbuss, CityResourceIndex.Blunderbuss, DefaultWeight, WorkPriorityType.craftBlunderbuss, CraftResourceLib.Blunderbuss, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Blunderbus;
                soldier.attackSplashCount = 8;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.GunBlast;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.attackRange = 0.5f;
                soldier.modelName = LootFest.VoxelModelName.wars_culvertin;
                soldier.modelVariationCount = 1;
                soldier.icon = SpriteName.WarsUnitIcon_BronzeRifle;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 12f;

                soldier.blocksRefillTimeSec = DssConst.LowBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Blunderbuss;
                soldier.modelData.modelType = ModelType.Soldier;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            // --- Siege Engines ---
            {
                var weapon = new ItemProperties(ItemResourceType.Ballista, CityResourceIndex.ballista, DefaultWeight, WorkPriorityType.craftBallista, CraftResourceLib.Ballista_Iron, CraftResourceLib.Ballista_Bronze, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Ballista;
                soldier.attackSplashCount = 1;
                soldier.attackDamageStructure = Convert.ToInt32(1500); //* skillBonus);
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = WarmachineProfile.BallistaRange;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Ballista;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 32f;
                soldier.modelName = LootFest.VoxelModelName.war_ballista;
                soldier.modelVariationCount = 2;
                soldier.modelScale = DssConst.Men_StandardModelScale * 2f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Second;
                soldier.icon = SpriteName.WarsUnitIcon_Ballista;
                soldier.upkeepMultiplier = 2;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.2f;
                soldier.hasBannerMan = false;
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_NoWheels;
                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Ballista;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Manuballista, CityResourceIndex.Manuballista, DefaultWeight, WorkPriorityType.craftManuBallista, CraftResourceLib.ManuBallista, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_ManuBallista;
                soldier.attackSplashCount = 1;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = 1.7f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Ballista;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 32f;
                soldier.modelName = LootFest.VoxelModelName.wars_manuballista;
                soldier.modelScale = DssConst.Men_StandardModelScale * 1.5f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.icon = SpriteName.WarsResource_Manuballista;
                soldier.upkeepMultiplier = 2;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.2f;
                soldier.hasBannerMan = false;
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_NoWheels;
                soldier.blockReducingAttack_Inv = DssConst.HeavyBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Manuballista;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.Catapult, CityResourceIndex.Catapult, DefaultWeight, WorkPriorityType.craftCatapult, CraftResourceLib.Catapult, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Catapult;
                soldier.attackSplashCount = 3;
                soldier.attackDamageStructure = Convert.ToInt32(2000); //* skillBonus);
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = 2.6f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Catapult;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 32f;
                soldier.modelName = LootFest.VoxelModelName.wars_catapult;
                soldier.modelScale = DssConst.Men_StandardModelScale * 2.3f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Second;
                soldier.icon = SpriteName.WarsUnitIcon_Catapult;
                soldier.upkeepMultiplier = 2;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 2;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.5f;
                soldier.hasBannerMan = false;
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_NoWheels;
                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.Catapult;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.SiegeCannonBronze, CityResourceIndex.SiegeCannonBronze, DefaultWeight, WorkPriorityType.craftSiegeCannonBronze, CraftResourceLib.SiegeCannonBronze, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_SiegeCannonBronze;
                soldier.attackSplashCount = 12;
                soldier.attackDamageStructure = Convert.ToInt32(2000); // * skillBonus);
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.3f;
                soldier.attackRange = 2.4f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.MassiveCannonball;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 100f;
                soldier.modelName = LootFest.VoxelModelName.wars_bronzesiegecannon;
                soldier.modelScale = DssConst.Men_StandardModelScale * 5f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Second;
                soldier.icon = SpriteName.WarsUnitIcon_Catapult;
                soldier.upkeepMultiplier = 2;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 1;
                soldier.columnsDepth = 1;
                soldier.workForcePerUnit = 6;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.5f;
                soldier.hasBannerMan = false;
                soldier.attackStart = new Vector3(0, DssConst.Men_StandardModelScale * 0.4f, DssConst.Men_StandardModelScale * 2.4f);
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_NoWheels;
                soldier.blockReducingAttack_Inv = DssConst.HeavyBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.SiegeCannonBronze;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.ManCannonBronze, CityResourceIndex.ManCannonBronze, DefaultWeight, WorkPriorityType.craftManCannonBronze, CraftResourceLib.ManCannonBronze, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_ManCannonBronze;
                soldier.attackSplashCount = 5;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = 2f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Cannonball;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 40f;
                soldier.modelName = LootFest.VoxelModelName.wars_bronzemancannon;
                soldier.modelScale = DssConst.Men_StandardModelScale * 2f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.icon = SpriteName.WarsResource_BronzeManCannon;
                soldier.upkeepMultiplier = 2;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.5f;
                soldier.hasBannerMan = false;
                soldier.attackStart = new Vector3(0, DssConst.Men_StandardModelScale * 0.4f, DssConst.Men_StandardModelScale * 1.1f);
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_Wheels;
                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.ManCannonBronze;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.SiegeCannonIron, CityResourceIndex.SiegeCannonIron, DefaultWeight, WorkPriorityType.craftSiegeCannonIron, CraftResourceLib.SiegeCannonIron, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_SiegeCannonIron;
                soldier.attackSplashCount = 2;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = 2.2f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Haubitz;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 40f;
                soldier.modelName = LootFest.VoxelModelName.wars_ironsiegecannon;
                soldier.modelScale = DssConst.Men_StandardModelScale * 1f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Second;
                soldier.icon = SpriteName.WarsResource_IronSiegeCannon;
                soldier.upkeepMultiplier = 4;//DssLib.SoldierDefaultEnergyUpkeep * 4;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepMultiplier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.2f;
                soldier.hasBannerMan = false;
                soldier.attackStart = new Vector3(0, DssConst.Men_StandardModelScale * 0.4f, DssConst.Men_StandardModelScale * 0.3f);
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_NoWheels;
                soldier.blockReducingAttack_Inv = DssConst.HeavyBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.SiegeCannonIron;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }

            {
                var weapon = new ItemProperties(ItemResourceType.ManCannonIron, CityResourceIndex.ManCannonIron, DefaultWeight, WorkPriorityType.craftManCannonIron, CraftResourceLib.ManCannonIron, null, StorageType.WeaponStorage);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_ManCannonIron;
                soldier.attackSplashCount = 6;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                soldier.attackRange = 2.4f;
                soldier.basehealth = MathExt.MultiplyInt(0.5, soldier.basehealth);
                soldier.mainAttack = AttackType.Cannonball;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime * 40;
                soldier.modelName = LootFest.VoxelModelName.wars_ironmancannon;
                soldier.modelScale = DssConst.Men_StandardModelScale * 1.7f;
                soldier.defaultArmyPlacement = ArmyPlacementGrid.Row_Behind;
                soldier.icon = SpriteName.WarsUnitIcon_IronManCannon;
                soldier.upkeepMultiplier = 4;//DssLib.SoldierDefaultEnergyUpkeep * 2;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.workForcePerUnit = 2;
                //soldier.upkeepPerSoldier = DssLib.SoldierDefaultUpkeep * 2;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.2f;
                soldier.hasBannerMan = false;
                soldier.attackStart = new Vector3(0, DssConst.Men_StandardModelScale * 0.4f, DssConst.Men_StandardModelScale * 1f);
                soldier.rotationSpeed = DssConst.WarmachineRotatingSpeed_Wheels;
                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.blocksRefillTimeSec = DssConst.BadBlockRefillTimeSec;
                soldier.factionColoredModel = true;
                soldier.modelData.weapon = ItemResourceType.ManCannonIron;
                soldier.modelData.modelType = ModelType.Warmachine;
                weapon.Filter_IsWarMachine = true;
                soldier.boundRadius = DssVar.StandardBoundRadius * 2.2f;
            }
            /*
            // --- Custom / Faction Units ---
            {
                var weapon = Get(ItemResourceType.RoseWarrior_soldier);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_LongSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_rosewarrior;
                soldier.factionColoredModel = false;
                soldier.icon = SpriteName.MissingImage;
                soldier.modelScale = DssConst.Men_StandardModelScale * 1.4f;
                soldier.hasBannerMan = false;
                soldier.rowWidth = 5;
                soldier.columnsDepth = 4;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 1.2f;
                soldier.groupSpacingRndOffset = DssVar.StandardBoundRadius * 1f;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.modelData.weapon = ItemResourceType.RoseWarrior_soldier;
                soldier.modelData.modelType = ModelType.Custom;
            }

            {
                var weapon = Get(ItemResourceType.RoseWarrior_dog);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_Sword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_rosedog;
                soldier.factionColoredModel = false;
                soldier.icon = SpriteName.MissingImage;
                soldier.modelScale = DssConst.Men_StandardModelScale * 1f;
                soldier.hasBannerMan = false;
                soldier.rowWidth = 5;
                soldier.columnsDepth = 4;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 1.2f;
                soldier.groupSpacingRndOffset = DssVar.StandardBoundRadius * 1f;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.modelData.weapon = ItemResourceType.RoseWarrior_dog;
                soldier.modelData.modelType = ModelType.Custom;
            }

            {
                var weapon = Get(ItemResourceType.RoseWarrior_tank);
                ref var soldier = ref weapon.soldierData;

                soldier.attackDamage = DssConst.WeaponDamage_MithrilSword;
                soldier.attackSplashCount = 0;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;

                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.05f;
                soldier.modelName = LootFest.VoxelModelName.wars_rosetank;
                soldier.factionColoredModel = false;
                soldier.icon = SpriteName.MissingImage;
                soldier.modelScale = DssConst.Men_StandardModelScale * 2f;
                soldier.groupSpacing = DssVar.DefaultGroupSpacing * 2.2f;
                soldier.hasBannerMan = false;
                soldier.rowWidth = 3;
                soldier.columnsDepth = 2;
                soldier.groupSpacingRndOffset = DssVar.StandardBoundRadius * 1f;
                soldier.blockReducingAttack_Inv = DssConst.MediumBlockReduceAttack_Inv;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.modelData.weapon = ItemResourceType.RoseWarrior_tank;
                soldier.modelData.modelType = ModelType.Custom;
            }
            */
            // --- Coins ---
            new ItemProperties(ItemResourceType.CopperCoin, NoCityResource, DefaultWeight, WorkPriorityType.coinmaker_copper, Minting.CopperCoin, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.BronzeCoin, NoCityResource, DefaultWeight, WorkPriorityType.coinmaker_bronze, Minting.BronzeCoin, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SilverCoin, NoCityResource, DefaultWeight, WorkPriorityType.coinmaker_silver, Minting.SilverCoin, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.ElfCoin, NoCityResource, DefaultWeight, WorkPriorityType.coinmaker_mithril, Minting.ElfCoin, null, StorageType.NUM_NONE);

            // --- Animals & Slaughter ---
            new ItemProperties(ItemResourceType.Boar, CityResourceIndex.Boar, DefaultWeight, WorkPriorityType.SlaughterBoar, null, null, StorageType.AnimalStorage)
                .AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.BoarPen));

            new ItemProperties(ItemResourceType.Fowl, CityResourceIndex.Fowl, DefaultWeight, WorkPriorityType.SlaughterFowl, null, null, StorageType.AnimalStorage)
                .AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.FowlPen));

            {
                var animal = new ItemProperties(ItemResourceType.Pig, CityResourceIndex.Pig, DefaultWeight, WorkPriorityType.SlaughterPig, null, null, StorageType.AnimalStorage);
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.PigPen));
                ref var soldier = ref animal.soldierData;
                soldier.attackDamage = DssConst.WeaponDamage_Pig;
                soldier.attackDamageStructure = soldier.attackDamage;
                soldier.attackDamageSea = soldier.attackDamage;
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.02f;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = false;
                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.2f;
                soldier.basehealth = DssConst.Soldier_DefaultHealth;
                soldier.animalFoodMultiplier = 0.8f;
            }

            new ItemProperties(ItemResourceType.Hen, CityResourceIndex.Hen, DefaultWeight, WorkPriorityType.SlaughterHen, null, null, StorageType.AnimalStorage)
                .AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.HenPen));

            // --- Oxen ---
            {
                var animal = new ItemProperties(ItemResourceType.Oxen, CityResourceIndex.Oxen, DefaultWeight, WorkPriorityType.SlaughterOxen, null, null, StorageType.AnimalStorage);
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.OxenPen));
                animal.Filter_IsRidingAnimal = true;
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.7f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.5f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.8);
                animal.soldierData.attackDamage = 0;

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1f;
            }
            {
                var animal = new ItemProperties(ItemResourceType.KineOxen, CityResourceIndex.KineOxen, DefaultWeight, WorkPriorityType.SlaughterKineOxen, null, null, StorageType.AnimalStorage);
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.KineOxenPen));
                animal.Filter_IsRidingAnimal = true;
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.8f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.7f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.6f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 2);
                animal.soldierData.attackDamage = 0;

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.2f;
            }
            // --- Dogs ---
            {
                var animal = new ItemProperties(ItemResourceType.Dog, CityResourceIndex.Dog, DefaultWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.AnimalStorage);
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.DogCage));
                ref var soldier = ref animal.soldierData;
                soldier.attackDamage = DssConst.WeaponDamage_Dog;
                soldier.attackDamageStructure = soldier.attackDamage / 4;
                soldier.attackDamageSea = soldier.attackDamage / 2;
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = false;
                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 2f;
                soldier.basehealth = DssConst.DogHealth;
                animal.soldierData.animalFoodMultiplier = 0.25f;
            }
            {
                var animal = new ItemProperties(ItemResourceType.Hound, CityResourceIndex.Hound, DefaultWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.AnimalStorage);
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.HoundCage));
                ref var soldier = ref animal.soldierData;
                soldier.attackDamage = DssConst.WeaponDamage_Hound;
                soldier.attackDamageStructure = soldier.attackDamage / 4;
                soldier.attackDamageSea = soldier.attackDamage / 2;
                soldier.mainAttack = AttackType.Melee;
                soldier.attackRange = 0.03f;
                soldier.attackTimePlusCoolDown = DssConst.Soldier_StandardAttackAndCoolDownTime;
                soldier.factionColoredModel = false;
                soldier.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.7f;
                soldier.basehealth = DssConst.HoundHealth;
                animal.soldierData.animalFoodMultiplier = 0.3f;
            }
            // --- Horses ---
            {
                var animal = new ItemProperties(ItemResourceType.Pony, CityResourceIndex.Pony, DefaultWeight, WorkPriorityType.SlaughterPony, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.PonyPen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.LightOnly;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.3f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.2f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 1.0);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.5);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 0.5f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.Horse, CityResourceIndex.Horse, DefaultWeight, WorkPriorityType.SlaughterHorse, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.HorsePen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.5f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 1.5);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.8);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.WarHorse, CityResourceIndex.WarHorse, DefaultWeight, WorkPriorityType.SlaughterWarHorse, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WarHorsePen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.6f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 1.6);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 1.2);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.2f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.DraftHorse, CityResourceIndex.DraftHorse, DefaultWeight, WorkPriorityType.SlaughterDraftHorse, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.DraftHorsePen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.2f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 1.5);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.4);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.2f;
            }

            // --- Pigs / Hogs ---
            {
                var animal = new ItemProperties(ItemResourceType.WildPig, CityResourceIndex.WildPig, DefaultWeight, WorkPriorityType.SlaughterWildPig, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Mountain,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WildPigPen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.3f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.2f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 2);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.4);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.1f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.WildHog, CityResourceIndex.WildHog, DefaultWeight, WorkPriorityType.SlaughterWildHog, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Mountain,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WildHogPen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.6f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 2.5);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.5);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.25f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.WarHog, CityResourceIndex.WarHog, DefaultWeight, WorkPriorityType.SlaughterWarHog, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Mountain,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WarHogPen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.6f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 3);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 1);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.4f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.StagHog, CityResourceIndex.StagHog, DefaultWeight, WorkPriorityType.SlaughterStagHog, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Mountain,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.StagHogPen));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.All;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 1.2f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 3);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 0.4);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1.4f;
            }

            // --- Wolves ---
            {
                var animal = new ItemProperties(ItemResourceType.Wolf, CityResourceIndex.Wolf, DefaultWeight, WorkPriorityType.SlaughterWolf, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desolate,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WolfCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.LightOnly;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.25);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 2);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 0.6f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.Warg, CityResourceIndex.Warg, DefaultWeight, WorkPriorityType.SlaughterWarg, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desolate,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WargCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.5f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.4);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 3);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 0.8f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.AlphaWarg, CityResourceIndex.AlphaWarg, DefaultWeight, WorkPriorityType.SlaughterAlphaWarg, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desolate,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.AlphaWargCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.6f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.5);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 5);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1f;
            }

            // --- Cats ---
            {
                var animal = new ItemProperties(ItemResourceType.WildCat, CityResourceIndex.WildCat, DefaultWeight, WorkPriorityType.SlaughterWildCat, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Forest,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WildCatCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.LightOnly;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.4f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.25);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 2);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 0.6f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.Lion, CityResourceIndex.Lion, DefaultWeight, WorkPriorityType.SlaughterLion, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Forest,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.LionCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.5f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.4);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 3);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 0.8f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.WarLion, CityResourceIndex.WarLion, DefaultWeight, WorkPriorityType.SlaughterWarLion, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Forest,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WarLionCage));
                animal.soldierData.CavalrySetup();
                animal.wagonPull = WagonPull.LightOnly;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 1.6f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.heavyWagonSpeed = 0;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 0.3);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 4);

                animal.soldierData.rowWidth = MountRowWidth;
                animal.soldierData.columnsDepth = MountColumnDepth;
                animal.soldierData.animalFoodMultiplier = 1f;
            }

            // --- Elephants ---
            {
                var animal = new ItemProperties(ItemResourceType.Elephant, CityResourceIndex.Elephant, 1f / 2, WorkPriorityType.SlaughterElephant, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desert,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.ElephantCage));
                //animal.soldierData.ElephantSetup();
                animal.soldierData.groupSpacing = DssVar.DefaultGroupSpacing * 2.6f;
                animal.soldierData.boundRadius = DssVar.StandardBoundRadius * 2.1f;
                animal.soldierData.rowWidth = ElephantRowWidth;
                animal.soldierData.columnsDepth = ElephantCumnDepth;
                animal.wagonPull = WagonPull.Balcon;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.85f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.8f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 10);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 10);

                animal.soldierData.animalFoodMultiplier = 4f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.WarElephant, CityResourceIndex.WarElephant, 1f / 2, WorkPriorityType.SlaughterWarElephant, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desert,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.WarElephantCage));
                animal.soldierData.groupSpacing = DssVar.DefaultGroupSpacing * 2.6f;
                animal.soldierData.boundRadius = DssVar.StandardBoundRadius * 2.3f;
                animal.soldierData.rowWidth = ElephantRowWidth;
                animal.soldierData.columnsDepth = ElephantCumnDepth;
                animal.wagonPull = WagonPull.Balcon;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.85f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.8f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 15);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 15);

                animal.soldierData.animalFoodMultiplier = 5f;
            }

            {
                var animal = new ItemProperties(ItemResourceType.Oliphant, CityResourceIndex.Oliphant, 1f, WorkPriorityType.SlaughterOliphant, null, null, StorageType.AnimalStorage)
                {
                    Filter_IsRidingAnimal = true,
                    restrictedToBiom = Data.CityBiome.Desert,
                };
                animal.AddItemSource(new ItemSource(ItemSourceType.Farm, Build.BuildAndExpandType.OliphantCage));
                animal.soldierData.groupSpacing = DssVar.DefaultGroupSpacing * 2.8f;
                animal.soldierData.boundRadius = DssVar.StandardBoundRadius * 2.5f;
                animal.soldierData.rowWidth = 3;
                animal.soldierData.columnsDepth = 1;
                animal.wagonPull = WagonPull.Balcon;
                animal.armorCarry = ArmorCarry.All;

                animal.soldierData.walkingSpeed = DssConst.Men_StandardWalkingSpeed * 0.9f;
                animal.soldierData.lightWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.85f;
                animal.soldierData.heavyWagonSpeed = DssConst.Men_StandardWalkingSpeed * 0.8f;

                //Add health and attack
                animal.soldierData.basehealth = MathExt.MultiplyInt(DssConst.Soldier_DefaultHealth, 40);
                animal.soldierData.attackDamage = MathExt.MultiplyInt(DssConst.WeaponDamage_Sword, 30);

                animal.soldierData.animalFoodMultiplier = 8f;
            }

            new ItemProperties(ItemResourceType.SlaughterFowl, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterFowl, CraftResourceLib.SlaughterFowl, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterHen, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterHen, CraftResourceLib.SlaughterHen, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterBoar, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterBoar, CraftResourceLib.SlaughterBoar, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterPig, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterPig, CraftResourceLib.SlaughterPig, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterOxen, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterOxen, CraftResourceLib.SlaughterOxen, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterKineOxen, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterKineOxen, CraftResourceLib.SlaughterKineOxen, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.SlaughterPony, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterPony, CraftResourceLib.SlaughterPony, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterHorse, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterHorse, CraftResourceLib.SlaughterHorse, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWarHorse, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWarHorse, CraftResourceLib.SlaughterWarHorse, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterDraftHorse, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterDraftHorse, CraftResourceLib.SlaughterDraftHorse, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.SlaughterWildPig, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWildPig, CraftResourceLib.SlaughterWildPig, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWildHog, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWildHog, CraftResourceLib.SlaughterWildHog, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWarHog, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWarHog, CraftResourceLib.SlaughterWarHog, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterStagHog, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterStagHog, CraftResourceLib.SlaughterStagHog, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.SlaughterWolf, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWolf, CraftResourceLib.SlaughterWolf, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWarg, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWarg, CraftResourceLib.SlaughterWarg, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterAlphaWarg, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterAlphaWarg, CraftResourceLib.SlaughterAlphaWarg, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.SlaughterWildCat, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWildCat, CraftResourceLib.SlaughterWildCat, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterLion, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterLion, CraftResourceLib.SlaughterLion, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWarLion, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWarLion, CraftResourceLib.SlaughterWarLion, null, StorageType.NUM_NONE);

            new ItemProperties(ItemResourceType.SlaughterElephant, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterElephant, CraftResourceLib.SlaughterElephant, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterWarElephant, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterWarElephant, CraftResourceLib.SlaughterWarElephant, null, StorageType.NUM_NONE);
            new ItemProperties(ItemResourceType.SlaughterOliphant, NoCityResource, DefaultWeight, WorkPriorityType.SlaughterOliphant, CraftResourceLib.SlaughterOliphant, null, StorageType.NUM_NONE);

            var craftList = CraftList.AllBuidings();
            foreach (var building_craftItems in craftList)
            {
                foreach (var item in building_craftItems.Value)
                {
                    items[(int)item].AddItemSource(new ItemSource(building_craftItems.Key));//AddCraftSource(building_craftItems.Key);
                }
            }

            for (int i = 0; i < items.Length; ++i)
            {
                if (items[i] == null)
                {
                    new ItemProperties((ItemResourceType)i, NoCityResource, DefaultWeight, WorkPriorityType.NUM_NONE, null, null, StorageType.NUM_NONE);
                }
            }
            UnitFilterLib.Init();
        }

        public static ItemProperties Get(ItemResourceType type)
        {
            return items[(int)type];
        }

        public static int CityIndex(ItemResourceType type)
        {
            return items[(int)type].cityResourceIndex;
        }

        public static int CarryAmount(ItemResourceType item, float maxWeight = 1f)
        {
            int carry = Convert.ToInt32(maxWeight / items[(int)item].weight);
            return carry;
        }

        public static void Blueprint(ItemResourceType item, out CraftBlueprint bp1, out CraftBlueprint bp2)
        {
            var properties = items[(int)item];
            bp1 = properties.bp1;
            bp2 = properties.bp2;
        }
    }
}
