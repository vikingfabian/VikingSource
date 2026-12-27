using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.Settings;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.Graphics;
using VikingEngine.LootFest.GO;
using VikingEngine.PJ.GameState;


namespace VikingEngine.DSSWars.Presentation
{
    static class LangLib
    {

        public static string CanvasSize(string x, string y)
        {
            string xdim = string.Format(DssRef.lang.Language_LabelAndText_Colon, DssRef.lang.Editor_Canvas_Dimension_X, x);
            string ydim = string.Format(DssRef.lang.Language_LabelAndText_Colon, DssRef.lang.Editor_Canvas_Dimension_Y, y);
            return string.Format( DssRef.lang.Language_CatergoryDashUndercategory, DssRef.lang.Editor_Canvas_Size, xdim + ", " + ydim);
        }
        public static string Biome(CityBiome biom)
        {
            switch (biom)
            {
                case CityBiome.Default_Fields:
                    return DssRef.lang.CityBiome_Fields;
                case CityBiome.Frozen:
                    return DssRef.lang.CityBiome_Frozen;
                case CityBiome.Forest:
                    return DssRef.lang.CityBiome_Forest;
                case CityBiome.Mountain:
                    return DssRef.lang.CityBiome_Mountain;
                case CityBiome.Desolate:
                    return DssRef.lang.CityBiome_Desolate;
                case CityBiome.Desert:
                    return DssRef.lang.CityBiome_Desert;
                default:
                    return TextLib.Error;
            }
        }

        public static string FactionStartSizeName(FactionStartSize size)
        {
            switch (size)
            {
                default:
                    return DssRef.lang.FactionStartSize_Full;
                case FactionStartSize.OneCity:
                    return DssRef.lang.FactionStartSize_OneCity;
                case FactionStartSize.Settler:
                    return DssRef.lang.FactionStartSize_Settler;
            }
        }

        public static void GameModeText(GameModeMainType mode, out string caption, out string desc)
        {
            caption = null;
            desc = null;
            switch (mode)
            {
                case GameModeMainType.FullStory:
                    caption = DssRef.lang.Settings_Mode_Story;
                    desc = DssRef.lang.Settings_Mode_IncludeBoss + " " + DssRef.lang.Settings_Mode_IncludeAttacks;
                    break;

                case GameModeMainType.QuickBoss:
                    caption = DssRef.lang.Settings_Mode_QuickBoss;
                    desc = DssRef.lang.Settings_Mode_QuickBoss_Description + ". " + DssRef.lang.Settings_Mode_IncludeAttacks;
                    break;

                case GameModeMainType.QuickMatch:
                    caption = DssRef.lang.GameMode_QuickMatch;
                    desc = DssRef.lang.GameMode_QuickMatch_Description;
                    break;

                case GameModeMainType.Sandbox:
                    caption = DssRef.lang.Settings_Mode_Sandbox;
                    desc = DssRef.lang.Settings_Mode_IncludeAttacks;
                    break;

                case GameModeMainType.Peaceful:
                    caption = DssRef.lang.Settings_Mode_Peaceful;
                    desc = DssRef.lang.Settings_Mode_Peaceful_Description + ". " + Ref.langOpt.Settings_Mode_No_Achivements;
                    break;

                case GameModeMainType.Spectator:
                    caption = DssRef.lang.Settings_Mode_Spectator;
                    desc = DssRef.lang.Settings_Mode_Spectator_Description + " " + Ref.langOpt.Settings_Mode_No_Achivements;
                    break;
            }
        }
        /*
        public static void WorkNameIcon(WorkPriorityType type, out string name, out SpriteName workIcon, out SpriteName typeIcon)
        {
            switch (type)
            {
                case WorkPriorityType.move:
                    name = DssRef.lang.Work_Move;
                    workIcon = SpriteName.WarsWorkMove;
                    typeIcon = SpriteName.WarsBuild_Storehouse;
                    break;

                case WorkPriorityType.wood:
                    name = string.Format(DssRef.lang.Work_GatherXResource, DssRef.lang.Resource_TypeName_Wood);
                    workIcon = SpriteName.WarsWorkCollect;
                    typeIcon = SpriteName.WarsResource_Wood;
                    break;

                case WorkPriorityType.stone:
                    name = string.Format(DssRef.lang.Work_GatherXResource, DssRef.lang.Resource_TypeName_Stone);
                    workIcon = SpriteName.WarsWorkCollect;
                    typeIcon = SpriteName.WarsResource_Stone;
                    break;

                case WorkPriorityType.craftFuel:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Fuel);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Fuel;
                    break;

                case WorkPriorityType.craftFood:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Food);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Food;
                    break;

                case WorkPriorityType.craftBeer:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Beer);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Beer;
                    break;

                case WorkPriorityType.craftCoolingFluid:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_CoolingFluid);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_CoolingFluid;
                    break;

                case WorkPriorityType.craftToolkit:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Toolkit);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Toolkit;
                    break;

                case WorkPriorityType.craftWagon2Wheel:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Wagon2Wheel);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Wagon2Wheel;
                    break;

                case WorkPriorityType.craftWagon4Wheel:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Wagon4Wheel);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Wagon4Wheel;
                    break;

                case WorkPriorityType.craftBlackPowder:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_BlackPowder);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BlackPowder;
                    break;

                case WorkPriorityType.craftGunPowder:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_GunPowder);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_GunPowder;
                    break;

                case WorkPriorityType.craftBullet:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_LedBullet);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Bullets;
                    break;

                case WorkPriorityType.smeltIron:
                    name = string.Format(DssRef.lang.Work_SmeltX, DssRef.lang.Resource_TypeName_Iron);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Iron;
                    break;

                case WorkPriorityType.smeltTin:
                    name = string.Format(DssRef.lang.Work_SmeltX, DssRef.lang.Resource_TypeName_Tin);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Tin;
                    break;

                case WorkPriorityType.smeltCopper:
                    name = string.Format(DssRef.lang.Work_SmeltX, DssRef.lang.Resource_TypeName_Copper);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Copper;
                    break;

                case WorkPriorityType.smeltLead:
                    name = string.Format(DssRef.lang.Work_SmeltX, DssRef.lang.Resource_TypeName_Lead);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Lead;
                    break;

                case WorkPriorityType.smeltSilver:
                    name = string.Format(DssRef.lang.Work_SmeltX, DssRef.lang.Resource_TypeName_Silver);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Silver;
                    break;

                case WorkPriorityType.craftBronze:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Bronze);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Bronze;
                    break;

                case WorkPriorityType.craftCastIron:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_CastIron);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_CastIron;
                    break;

                case WorkPriorityType.craftBloomeryIron:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_BloomIron);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BloomeryIron;
                    break;

                case WorkPriorityType.craftSteel:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Steel);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Steel;
                    break;

                case WorkPriorityType.craftMithril:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Mithril);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_MithrilAlloy;
                    break;

                case WorkPriorityType.farmFood:
                    name = DssRef.lang.Work_Farming + ": " + DssRef.lang.BuildingType_Orchard;
                    workIcon = SpriteName.WarsWorkFarm;
                    typeIcon = SpriteName.WarsResource_Food;
                    break;

                case WorkPriorityType.farmRawFood:
                    name = DssRef.lang.Work_Farming + ": " + DssRef.lang.Resource_TypeName_RawFood;
                    workIcon = SpriteName.WarsWorkFarm;
                    typeIcon = SpriteName.WarsResource_RawFood;
                    break;

                case WorkPriorityType.farmfuel:
                    name = DssRef.lang.Work_Farming + ": " + DssRef.lang.Resource_TypeName_Fuel;
                    workIcon = SpriteName.WarsWorkFarm;
                    typeIcon = SpriteName.WarsResource_Fuel;
                    break;

                case WorkPriorityType.farmlinen:
                    name = DssRef.lang.Work_Farming + ": " + DssRef.lang.Resource_TypeName_Linen;
                    workIcon = SpriteName.WarsWorkFarm;
                    typeIcon = SpriteName.WarsResource_LinenCloth;
                    break;

                case WorkPriorityType.bogiron:
                    name = DssRef.lang.Resource_TypeName_BogIron;
                    workIcon = SpriteName.WarsWorkCollect;
                    typeIcon = SpriteName.WarsResource_IronOre;
                    break;

                case WorkPriorityType.miningIron:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Iron);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Iron;
                    break;

                case WorkPriorityType.miningTin:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Tin);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Tin;
                    break;

                case WorkPriorityType.miningCopper:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Copper);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Copper;
                    break;

                case WorkPriorityType.miningLead:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Lead);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Lead;
                    break;

                case WorkPriorityType.miningSilver:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Silver);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Silver;
                    break;

                case WorkPriorityType.miningGold:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.ResourceType_Gold);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Gold;
                    break;
                case WorkPriorityType.miningSulfur:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_Sulfur);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Sulfur;
                    break;
                case WorkPriorityType.miningMithril:
                    name = string.Format(DssRef.lang.Work_MiningResource, DssRef.lang.Resource_TypeName_RawMithril);
                    workIcon = SpriteName.WarsWorkMine;
                    typeIcon = SpriteName.WarsResource_Mithril;
                    break;

                case WorkPriorityType.craftSharpStick:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_SharpStick);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Sharpstick;
                    break;

                case WorkPriorityType.craftBronzeSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_BronzeSword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeSword;
                    break;

                case WorkPriorityType.craftShortSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_ShortSword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_ShortSword;
                    break;

                case WorkPriorityType.craftSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Sword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Sword;
                    break;

                case WorkPriorityType.craftLongSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_LongSword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Longsword;
                    break;

                case WorkPriorityType.craftHandSpear:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_HandSpear);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_HandSpear;
                    break;

                case WorkPriorityType.craftWarhammer:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Warhammer);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Warhammer;
                    break;

                case WorkPriorityType.craftTwoHandSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_TwoHandSword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_TwoHandSword;
                    break;

                case WorkPriorityType.craftMithrilSword:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_MithrilSword);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_MithrilSword;
                    break;

                case WorkPriorityType.craftSlingshot:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_SlingShot);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Slingshot;
                    break;

                case WorkPriorityType.craftThrowingspear:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_ThrowingSpear);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_ThrowSpear;
                    break;

                case WorkPriorityType.craftBow:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Bow);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Bow;
                    break;

                case WorkPriorityType.craftLongbow:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Longbow);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Longbow;
                    break;

                case WorkPriorityType.craftCrossbow:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Crossbow);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Crossbow;
                    break;

                case WorkPriorityType.craftMithrilbow:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_MithrilBow);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Mithrilbow;
                    break;

                case WorkPriorityType.craftHandCannon:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_HandCannon);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeRifle;
                    break;

                case WorkPriorityType.craftHandCulverin:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_HandCulverin);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeShotgun;
                    break;

                case WorkPriorityType.craftRifle:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Rifle);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_IronRifle;
                    break;

                case WorkPriorityType.craftBlunderbuss:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Blunderbuss);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_IronShotgun;
                    break;

                case WorkPriorityType.craftBallista:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.UnitType_Ballista);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Ballista;
                    break;

                case WorkPriorityType.craftManuBallista:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Manuballista);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Manuballista;
                    break;

                case WorkPriorityType.craftCatapult:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_Catapult);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_Catapult;
                    break;

                case WorkPriorityType.craftBatteringRam:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_BatteringRam);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.MissingImage;
                    break;

                case WorkPriorityType.craftSiegeCannonBronze:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_SiegeCannonBronze);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeSiegeCannon;
                    break;

                case WorkPriorityType.craftManCannonBronze:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_ManCannonBronze);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeManCannon;
                    break;

                case WorkPriorityType.craftSiegeCannonIron:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_SiegeCannonIron);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_IronSiegeCannon;
                    break;

                case WorkPriorityType.craftManCannonIron:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_ManCannonIron);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_IronManCannon;
                    break;

                case WorkPriorityType.craftPaddedArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_PaddedArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_PaddedArmor;
                    break;

                case WorkPriorityType.craftHeavyPaddedArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_HeavyPaddedArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_HeavyPaddedArmor;
                    break;

                case WorkPriorityType.craftBronzeArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_BronzeArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_BronzeArmor;
                    break;

                case WorkPriorityType.craftMailArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_IronArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_IronArmor;
                    break;

                case WorkPriorityType.craftHeavyMailArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_HeavyIronArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_HeavyIronArmor;
                    break;

                case WorkPriorityType.craftPlateArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_LightPlateArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_LightPlateArmor;
                    break;

                case WorkPriorityType.craftFullPlateArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_FullPlateArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_FullPlateArmor;
                    break;

                case WorkPriorityType.craftMithrilArmor:
                    name = string.Format(DssRef.lang.Work_CraftX, DssRef.lang.Resource_TypeName_MithrilArmor);
                    workIcon = SpriteName.WarsHammer;
                    typeIcon = SpriteName.WarsResource_MithrilArmor;
                    break;

                default:
                    name = "Unknown Work Type";
                    workIcon = SpriteName.NO_IMAGE;
                    typeIcon = SpriteName.NO_IMAGE;
                    break;
            }
        }
        */
        public static string ExperienceLevel(ExperienceLevel level)
        {
            switch (level)
            {
                case XP.ExperienceLevel.Beginner_1:
                    return DssRef.lang.ExperienceLevel_1;
                case XP.ExperienceLevel.Practitioner_2:
                    return DssRef.lang.ExperienceLevel_2;
                case XP.ExperienceLevel.Expert_3:
                    return DssRef.lang.ExperienceLevel_3;
                case XP.ExperienceLevel.Master_4:
                    return DssRef.lang.ExperienceLevel_4;
                case XP.ExperienceLevel.Legendary_5:
                    return DssRef.lang.ExperienceLevel_5;
            }

            return TextLib.Error;
        }
        public static void ResearchType(bool isResearchCenter ,out string name, out SpriteName icon)
        {
            if (isResearchCenter)
            {
                icon = SpriteName.WarsBuild_ResearchCenter;
                name = DssRef.lang.BuildingType_ReseachCenter;
            }
            else
            {
                icon = SpriteName.WarsBuild_Bookpress;
                name = DssRef.lang.BuildingType_Bookpress;
            }
        }
        public static void ExperienceType(TechFieldType type, out string name, out SpriteName icon)
        {
            switch (type)
            {
                case TechFieldType.NUM_NONE:
                    name = DssRef.lang.Hud_None;
                    icon = SpriteName.BluePrintSquareFull;
                    break;

                case TechFieldType.Farm:
                    name = DssRef.lang.ExperienceType_Farm;
                    icon = SpriteName.WarsWorkFarm;
                    break;
                //case WorkExperienceType.AnimalCare:
                //    name = DssRef.lang.ExperienceType_AnimalCare;
                //    icon = SpriteName.WarsBuild_HenPen;
                //    break;
                case TechFieldType.Build:
                    name = DssRef.lang.ExperienceType_HouseBuilding;
                    icon = SpriteName.WarsHammer;
                    break;
                case TechFieldType.Wood:
                    name = DssRef.lang.ExperienceType_WoodWork;
                    icon = SpriteName.WarsResource_Wood;
                    break;
                //case WorkExperienceType.StoneCutter:
                //    name = DssRef.lang.ExperienceType_StoneCutter;
                //    icon = SpriteName.WarsResource_Stone;
                //    break;
                case TechFieldType.MetalWork:
                    name = DssRef.lang.ExperienceType_CraftMetal;
                    icon = SpriteName.WarsBuild_Smith;
                    break;
                //case WorkExperienceType.Transport:
                //    name = DssRef.lang.ExperienceType_Transport;
                //    icon = SpriteName.WarsWorkMove;
                //    break;
                //case WorkExperienceType.Cook:
                //    name = DssRef.lang.ExperienceType_Cook;
                //    icon = SpriteName.WarsResource_Food;
                //    break;
                //case WorkExperienceType.Fletcher:
                //    name = DssRef.lang.ExperienceType_Fletcher;
                //    icon = SpriteName.WarsFletcherArrowIcon;
                //    break;
                //case WorkExperienceType.Smelting:
                //    name = DssRef.lang.ExperienceType_RefineOre;
                //    icon = SpriteName.WarsWorkSmelting;
                //    break;
                case TechFieldType.Casting:
                    name = DssRef.lang.ExperienceType_Casting;
                    icon = SpriteName.WarsResource_Bronze;
                    break;
                //case WorkExperienceType.CraftMetal:
                //    name = DssRef.lang.ExperienceType_CraftMetal;
                //    icon = SpriteName.WarsBuild_Smith;
                //    break;
                //case WorkExperienceType.CraftArmor:
                //    name = DssRef.lang.ExperienceType_CraftArmor;
                //    icon = SpriteName.WarsResource_IronArmor;
                //    break;
                //case WorkExperienceType.CraftWeapon:
                //    name = DssRef.lang.ExperienceType_CraftWeapon;
                //    icon = SpriteName.WarsResource_Sword;
                //    break;
                //case WorkExperienceType.CraftFuel:
                //    name = DssRef.lang.ExperienceType_CraftFuel;
                //    icon = SpriteName.WarsResource_Fuel;
                //    break;
                case TechFieldType.Chemistry:
                    name = DssRef.lang.BuildingType_Chemist;
                    icon = SpriteName.WarsBuild_Chemist;
                    break;

                default:
                    name = TextLib.Error;
                    icon = SpriteName.NO_IMAGE;
                    break;
            }
        }

        public static string ValueSymbol(int value, bool plusMinus)
        {
            string result;
            var abs = Math.Abs(value);
            switch (abs)
            {
                case 100:
                    result = DssRef.lang.Language_SymbolFor100;
                    break;
                case 1000:
                    result = DssRef.lang.Language_SymbolFor1000;
                    break;
                case 10_000:
                    result = DssRef.lang.Language_SymbolFor10000;
                    break;
                case 1_000_000:
                    result = DssRef.lang.Language_SymbolForMillion;
                    break;
                default:
                    result = abs.ToString();
                    break;
            }

            if (plusMinus)
            {
                if (value >= 0)
                {
                    return "+" + result;
                }
                else
                {
                    return "-" + result;
                }
            }
            return result;
        }
        public static SpriteName ExperienceLevelIcon(ExperienceLevel level)
        {
            if (level >= XP.ExperienceLevel.Legendary_5)
            {
                return SpriteName.WarsUnitLevelLegend;
            }
            return  (SpriteName)((int)SpriteName.WarsUnitLevelMinimal + (int)level);
        }

        //public static string Armor(ArmorLevel level)
        //{
        //    switch (level)
        //    {
        //        case ArmorLevel.None:
        //            return "None";
        //        case ArmorLevel.PaddedArmor: return DssRef.lang.Resource_TypeName_LightArmor;
        //        case ArmorLevel.Mail: return DssRef.lang.Resource_TypeName_MediumArmor;
        //        case ArmorLevel.FullPlate: return DssRef.lang.Resource_TypeName_HeavyArmor;

        //        default:
        //            throw new NotImplementedException();
        //    }
        //}

        //public static string Weapon(MainWeapon weapon)
        //{
        //    switch (weapon)
        //    {
        //        case MainWeapon.SharpStick: return DssRef.lang.Resource_TypeName_SharpStick;
        //        case MainWeapon.Sword: return DssRef.lang.Resource_TypeName_Sword;
        //        case MainWeapon.TwoHandSword: return DssRef.lang.Resource_TypeName_TwoHandSword;
        //        case MainWeapon.KnightsLance: return DssRef.lang.Resource_TypeName_KnightsLance;
        //        case MainWeapon.Bow: return DssRef.lang.Resource_TypeName_Bow;
        //        case MainWeapon.Longbow: return DssRef.lang.Resource_TypeName_Longbow;
        //        case MainWeapon.Ballista: return DssRef.lang.UnitType_Ballista;

        //        default:
        //            return TextLib.Error;
        //    }
        //}

        public static string InputActionName(InputActionType action)
        {
            switch (action)
            {
                case InputActionType.StopStart:
                    return DssRef.lang.InputActionName_StopStart;
                case InputActionType.ToggleHudDetail:
                    return DssRef.lang.InputActionName_ToggleHudDetail;
                case InputActionType.ToggleMiniMap:
                    return DssRef.lang.InputActionName_MiniMap;
                case InputActionType.GameSpeed:
                    return DssRef.lang.Input_GameSpeed;
                case InputActionType.PauseGame:
                    return DssRef.lang.Input_Pause;
                case InputActionType.NextCity:
                    return DssRef.lang.InputActionName_NextCity;
                case InputActionType.NextArmy:
                    return DssRef.lang.InputActionName_NextArmy;
                case InputActionType.NextWar:
                    return DssRef.lang.InputActionName_NextWar;
                case InputActionType.Build:
                    return DssRef.lang.InputActionName_Build;
                case InputActionType.Copy:
                    return DssRef.lang.InputActionName_Copy;
                case InputActionType.Paste:
                    return DssRef.lang.InputActionName_Paste;
                case InputActionType.Menu:
                    return DssRef.lang.InputActionName_Menu;
                case InputActionType.FlagDesign_ToggleColor_Prev:
                    return DssRef.lang.InputActionName_FlagDesign_ToggleColor_Prev;
                case InputActionType.FlagDesign_ToggleColor_Next:
                    return DssRef.lang.InputActionName_FlagDesign_ToggleColor_Next;
                case InputActionType.FlagDesign_PaintBucket:
                    return DssRef.lang.InputActionName_FlagDesign_PaintBucket;
                case InputActionType.Controller_FlagDesign_Colorpicker:
                    return DssRef.lang.InputActionName_Controller_FlagDesign_Colorpicker;
                case InputActionType.ControllerFocus:
                    return DssRef.lang.InputActionName_ControllerFocus;
                case InputActionType.ControllerCancel:
                    return DssRef.lang.InputActionName_ControllerCancel;
                case InputActionType.ControllerMessageClick:
                    return DssRef.lang.InputActionName_ControllerMessageClick;
                //case InputActionType.ControllerSelect:
                //    return DssRef.lang.InputActionName_ControllerSelect;
                case InputActionType.WASD_UP:
                    return DssRef.lang.InputActionName_WASD_UP;
                case InputActionType.WASD_DOWN:
                    return DssRef.lang.InputActionName_WASD_DOWN;
                case InputActionType.WASD_LEFT:
                    return DssRef.lang.InputActionName_WASD_LEFT;
                case InputActionType.WASD_RIGHT:
                    return DssRef.lang.InputActionName_WASD_RIGHT;
                case InputActionType.CameraTiltLeft:
                    return DssRef.lang.InputActionName_CameraTiltLeft;
                case InputActionType.CameraTiltRight:
                    return DssRef.lang.InputActionName_CameraTiltRight;
                case InputActionType.CameraTiltUp:
                    return DssRef.lang.InputActionName_CameraTiltUp;
                case InputActionType.ZoomInKey:
                    return DssRef.lang.InputActionName_ZoomInKey;
                case InputActionType.ZoomOutKey:
                    return DssRef.lang.InputActionName_ZoomOutKey;

                case InputActionType.NextPin:
                    return DssRef.lang.InputActionName_NextPin;
                case InputActionType.PinAndPing:
                    return DssRef.lang.ObjectType_LocationPin;
                case InputActionType.TextChat:
                    return DssRef.lang.InputActionName_TextChat;
                case InputActionType.VoiceChat:
                    return DssRef.lang.InputActionName_VoiceChat;


                default:

#if DEBUG
                    throw new NotImplementedException($"InputActionName not implemented for {action}");
#else
        return TextLib.Error;
#endif       
            }
        }
      
        public static SpriteName Training_Icon(TrainingLevel training)
        {
            return (SpriteName)((int)SpriteName.WarsUnitLevelMinimal + (int)training);
        }

        public static string Training(TrainingLevel training)
        {
            switch (training)
            {
                case TrainingLevel.Minimal: return DssRef.lang.Conscript_Training_Minimal;
                case TrainingLevel.Basic: return DssRef.lang.Conscript_Training_Basic;
                case TrainingLevel.Skillful: return DssRef.lang.Conscript_Training_Skillful;
                case TrainingLevel.Professional: return DssRef.lang.Conscript_Training_Professional;
                case TrainingLevel.Champion: return DssRef.lang.Conscript_Training_Champion;
                case TrainingLevel.Legendary: return DssRef.lang.Conscript_Training_Legendary;

                default:
                    throw new NotImplementedException();
            }
        }

        public static string Tab(MenuTab tab, out string description, out Color? color)
        {
            color = null;

            switch (tab)
            {
                case MenuTab.Info:
                    description = null;
                    return DssRef.lang.MenuTab_Info;
                case MenuTab.Statistics:
                    description = null;
                    return DssRef.lang.Statistics_Title;
                case MenuTab.Tag:
                    description = null;
                    return DssRef.lang.MenuTab_Tag;

                case MenuTab.Build:
                    description = DssRef.lang.MenuTab_Build_Description;
                    return DssRef.lang.MenuTab_Build;
                case MenuTab.Conscript:
                    description = DssRef.lang.BuildingType_Barracks_Description;
                    return DssRef.lang.Conscription_Title;
                case MenuTab.Defence:
                    description = null;
                    return DssRef.lang.Defence_Title;
                case MenuTab.Trade:
                    description = null;
                    return DssRef.lang.MenuTab_Trade;
                case MenuTab.BlackMarket:
                    description = DssRef.lang.MenuTab_BlackMarket_Description;
                    return DssRef.todoLang.Tab_Market;//lang.Hud_BlackMarket;
                case MenuTab.Economy:
                    description = null;
                    return DssRef.lang.MenuTab_Economy;
                case MenuTab.Delivery:
                    description = DssRef.lang.BuildingType_Postal_Description;
                    return DssRef.lang.MenuTab_Delivery;
                case MenuTab.Resources:
                    description = DssRef.lang.MenuTab_Resources_Description;
                    return DssRef.lang.MenuTab_Resources;
                case MenuTab.Work:
                    description = DssRef.lang.MenuTab_Work_Description;
                    return DssRef.lang.MenuTab_Work;
                case MenuTab.Automation:
                    description = DssRef.lang.MenuTab_Automation_Description;
                    return DssRef.lang.Automation_Title;
                case MenuTab.Divide:
                    description = null;
                    return DssRef.lang.ArmyOption_Divide;
                case MenuTab.Reassign:
                    description = null;
                    return DssRef.lang.MenuTab_Reassign;
                case MenuTab.Disband:
                    description = null;
                    return DssRef.lang.ArmyOption_Disband;
                case MenuTab.Progress:
                    description= null;
                    return DssRef.lang.MenuTab_Progress;
                case MenuTab.Mix:
                    description = "All info compressed to one place";
                    return DssRef.todoLang.MenuTab_Mix;

                case MenuTab.Help:
                    description = null;
                    return DssRef.lang.Help_Title;

                case MenuTab.God_Recruit:
                    color = HudLib.GodPower_ColorBg;
                    description = null;
                    return DssRef.lang.MenuTab_Recruit;

                case MenuTab.Casual_Recruit:
                    description = null;
                    return DssRef.lang.MenuTab_Recruit;

                case MenuTab.Casual_Build:
                    description = DssRef.lang.MenuTab_Build_Description;
                    return DssRef.lang.MenuTab_Build;
                case MenuTab.StockPile:
                    description = DssRef.lang.Resource_StockPile_Info;
                    return DssRef.lang.Resource_Tab_Stockpile;
                default:
                    throw new NotImplementedException();
            }
        }

        //public static string BuildingDescription(TerrainBuildingType buildingType)
        //{
        //    switch (buildingType)
        //    {
        //        case TerrainBuildingType.Logistics:
        //            return DssRef.lang.BuildingType_Logistics_Description;
        //        case TerrainBuildingType.ManorLord:
        //            return DssRef.lang.BuildingType_ManorLord_Description;
        //        case TerrainBuildingType.GreatHall:
        //            return DssRef.lang.BuildingType_GreatHall_Description;
        //        case TerrainBuildingType.Tavern:
        //            return DssRef.lang.BuildingType_Tavern_Description;
        //        case TerrainBuildingType.Storehouse:
        //            return DssRef.lang.BuildingType_Storehouse_Description;

        //        case TerrainBuildingType.TrappersHut:
        //            return DssRef.lang.BuildingType_TrapperHut_Description;
               
        //        case TerrainBuildingType.WorkerTent:
        //            return string.Format(DssRef.lang.BuildingType_WorkerHut_DescriptionLimitX, DssConst.HousingCount_WorkerTent);
        //        case TerrainBuildingType.WorkerHut:
        //            return string.Format(DssRef.lang.BuildingType_WorkerHut_DescriptionLimitX, DssConst.HousingCount_WorkerHut);
        //        case TerrainBuildingType.WorkerHutLarge:
        //            return string.Format(DssRef.lang.BuildingType_WorkerHut_DescriptionLimitX, DssConst.HousingCount_WorkerHutLarge);

        //        case TerrainBuildingType.ServiceMenHouse_Small:
        //            return string.Format(DssRef.lang.BuildingType_ServiceHouse_DescriptionAddX, DssConst.HousingCount_ServiceHouse_Small);
        //        case TerrainBuildingType.ServiceMenHouse_Large:
        //            return string.Format(DssRef.lang.BuildingType_ServiceHouse_DescriptionAddX, DssConst.HousingCount_ServiceHouse_Large);

        //        case TerrainBuildingType.GuardHouse_Small:
        //            return string.Format(DssRef.lang.BuildingType_GuardOffice_DescriptionAddX, DssConst.HousingCount_GuardsOffice_Small);
        //        case TerrainBuildingType.GuardHouse_Large:
        //            return string.Format(DssRef.lang.BuildingType_GuardOffice_DescriptionAddX, DssConst.HousingCount_GuardsOffice_Large);


        //        case TerrainBuildingType.Postal:
        //        case TerrainBuildingType.PostalLevel2:
        //        case TerrainBuildingType.PostalLevel3:
        //            return DssRef.lang.BuildingType_Postal_Description;

        //        case TerrainBuildingType.Recruitment:
        //        case TerrainBuildingType.RecruitmentLevel2:
        //        case TerrainBuildingType.RecruitmentLevel3:
        //            return DssRef.lang.BuildingType_Recruitment_Description;

        //        case TerrainBuildingType.SoldierBarracks:
        //        case TerrainBuildingType.ArcherBarracks:
        //        case TerrainBuildingType.WarmachineBarracks:
        //        case TerrainBuildingType.GunBarracks:
        //        case TerrainBuildingType.CannonBarracks:
        //            return DssRef.lang.BuildingType_Barracks_Description;
        //        case TerrainBuildingType.AnimalTrainer:
        //            return DssRef.todoLang.BuildingType_AnimalTrainer_Description;
        //        case TerrainBuildingType.Work_Cook:
        //            return DssRef.lang.BuildingType_Cook_Description;
        //        case TerrainBuildingType.Work_Bench:
        //            return DssRef.lang.BuildingType_Bench_Description;
        //        case TerrainBuildingType.Work_Smith:
        //            return DssRef.lang.BuildingType_Smith_Description;
        //        case TerrainBuildingType.Smelter:
        //            return DssRef.lang.BuildingType_SmeltingFurnace_Description;
        //        case TerrainBuildingType.Foundry:
        //            return DssRef.lang.BuildingType_Foundry_Description;
        //        case TerrainBuildingType.Carpenter:
        //            return DssRef.lang.BuildingType_Carpenter_Description;
        //        case TerrainBuildingType.Armory:
        //            return DssRef.lang.BuildingType_Armory_Description;
        //        case TerrainBuildingType.Gunmaker:
        //            return DssRef.lang.BuildingType_Gunmaker_Description;
        //        case TerrainBuildingType.Chemist:
        //            return DssRef.lang.BuildingType_Chemist_Description;

        //        case TerrainBuildingType.Nobelhouse:
        //            return DssRef.lang.BuildingType_Nobelhouse_Description;
        //        case TerrainBuildingType.Embassy:
        //            return DssRef.lang.BuildingType_Embassy_Description;
        //        case TerrainBuildingType.Brewery:
        //            return DssRef.lang.BuildingType_Tavern_Brewery;
        //        case TerrainBuildingType.Work_CoalPit:
        //            return DssRef.lang.BuildingType_CoalPit_Description;
        //        case TerrainBuildingType.Bank:
        //            return DssRef.lang.BuildingType_Bank_Description;
        //        case TerrainBuildingType.CoinMinter:
        //            return DssRef.lang.BuildingType_CoinMaker_Description;

        //        case TerrainBuildingType.GoldDeliveryLevel1:
        //        case TerrainBuildingType.GoldDeliveryLevel2:
        //        case TerrainBuildingType.GoldDeliveryLevel3:
        //            return DssRef.lang.BuildingType_GoldDelivery_Description;

        //        case TerrainBuildingType.WoodCutter:
        //        case TerrainBuildingType.StoneCutter:
        //            return DssRef.lang.BuildingType_Workshop_Description;

        //        case TerrainBuildingType.WaterResovoir:
        //            return DssRef.lang.BuildingType_WaterResovoir_Description;

        //        case TerrainBuildingType.School:
        //            return DssRef.lang.BuildingType_School_Description;

        //        case TerrainBuildingType.BookPress:
        //        case TerrainBuildingType.ResearchCenter:
        //            return DssRef.lang.BuildingType_Research_BaseDescription;

        //        case TerrainBuildingType.ImmigrationTent:
        //            return string.Format(DssRef.lang.BuildingType_ImmigrationTent_Description, DssConst.ImmigrantionTent_Capacity);

        //        case TerrainBuildingType.Cesspit:
        //            return DssRef.lang.BuildingType_Cesspit_Description;

        //        case TerrainBuildingType.Butcher:
        //            return DssRef.lang.BuildingType_Butcher_Description;
        //        case TerrainBuildingType.Pottery:
        //            return TextLib.LargeFirstLetter(string.Format(DssRef.lang.BuildingType_CraftX_Description, DssRef.lang.Resource_TypeName_Clay));

        //        case TerrainBuildingType.ShieldMaker:
        //            return TextLib.LargeFirstLetter(string.Format(DssRef.lang.BuildingType_CraftX_Description, DssRef.lang.Resource_TypeName_Shield));

        //        case TerrainBuildingType.Smoker:
        //        case TerrainBuildingType.Dryer:
        //            return TextLib.LargeFirstLetter( string.Format(DssRef.lang.BuildingType_CraftX_Description, DssRef.lang.Resource_TypeName_ConservedFood));

        //        case TerrainBuildingType.DryingPan:
        //            return TextLib.LargeFirstLetter(string.Format(DssRef.lang.BuildingType_GatherX_Description, DssRef.lang.Resource_TypeName_Salt));

        //        case TerrainBuildingType.AnimalStorage:
        //        case TerrainBuildingType.ArmorStorage:
        //        case TerrainBuildingType.FoodStorage:
        //        case TerrainBuildingType.MaterialStorage:
        //        case TerrainBuildingType.WeaponStorage:
        //            return string.Format(DssRef.lang.BuildingType_Storage_Description, DssConst.StorageBuildingSizeAdd);

        //        default:
        //            return TextLib.Error;
        //    }
        //}

        public static string Filter(BuildFilterTag tag)
        {
            switch (tag)
            {
                case BuildFilterTag.Workers: return DssRef.lang.ResourceType_Workers;
                case BuildFilterTag.Farm: return DssRef.lang.Work_Farming;
                case BuildFilterTag.Gold: return DssRef.lang.ResourceType_Gold;
                case BuildFilterTag.Resources: return DssRef.lang.Resource;
                case BuildFilterTag.Metals: return DssRef.lang.WarsResourceGroup_Metal;
                case BuildFilterTag.Water: return TextLib.LargeFirstLetter( DssRef.lang.Resource_TypeName_Water);
                case BuildFilterTag.Food: return TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Food);
                case BuildFilterTag.Fuel: return TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Fuel);
                case BuildFilterTag.Craft: return DssRef.lang.Work_Craft;
                case BuildFilterTag.Transport: return DssRef.lang.ExperienceType_Transport;
                case BuildFilterTag.Weapons: return DssRef.lang.WarsResourceGroup_Weapons;
                case BuildFilterTag.Military: return DssRef.lang.BuildCategory_Military;
                case BuildFilterTag.Soldiers: return DssRef.lang.UnitType_Soldier;
                case BuildFilterTag.Guards: return DssRef.lang.Conscript_Soldiers_GuardType;
                case BuildFilterTag.Walls: return DssRef.lang.BuildingType_Wall;
                case BuildFilterTag.Optimize: return DssRef.lang.Category_Optimize;
                case BuildFilterTag.Upgrade: return DssRef.lang.BuildCategory_Upgrade;
                case BuildFilterTag.Research: return DssRef.lang.Research_Tab;
                case BuildFilterTag.Road: return DssRef.lang.BuildCategory_Road;
                case BuildFilterTag.Garden: return DssRef.lang.DecorType_Garden;
                case BuildFilterTag.Statue: return DssRef.lang.DecorType_Statue;
                case BuildFilterTag.Flag: return DssRef.lang.DecorType_Flag;
                default: return tag.ToString(); // fallback, or you can return a specific string like DssRef.lang.Unknown
            }
        }


        public static string TechnologyExample()
        {
            // 0: beer, 1: chemistry, 2: gun powder
            return string.Format(DssRef.lang.Technology_ReseachExample,
                DssRef.lang.Resource_TypeName_Beer,
                DssRef.lang.ExperienceType_Chemist,
                XpLib.TechnologyName_BlackPowder());
        }

        //public static void Technology(TechnologyTreeType type, out SpriteName icon, out string name)
        //{
        //    switch (type)
        //    {
        //        case TechnologyTreeType.advancedBuilding:
        //            icon = SpriteName.WarsBuild_Nobelhouse;
        //            name = DssRef.lang.Technology_AdvancedBuildings;
        //            break;
        //        case TechnologyTreeType.advancedCasting:
        //            icon = SpriteName.WarsResource_IronManCannon;
        //            name = DssRef.lang.Technology_AdvancedCasting;
        //            break;
        //        case TechnologyTreeType.advancedFarming:
        //            icon = SpriteName.WarsWorkFarm;
        //            name = DssRef.lang.Technology_AdvancedFarming;
        //            break;
        //        case TechnologyTreeType.iron:
        //            icon = SpriteName.WarsResource_Iron;
        //            name = DssRef.lang.Resource_TypeName_Iron;
        //            break;
        //        case TechnologyTreeType.steel:
        //            icon = SpriteName.WarsResource_Steel;
        //            name = DssRef.lang.Resource_TypeName_Steel;
        //            break;
        //        case TechnologyTreeType.blackPowder:
        //            icon = SpriteName.WarsResource_BlackPowder;
        //            name = XpLib.TechnologyName_BlackPowder();
        //            break;
        //        case TechnologyTreeType.gunPowder:
        //            icon = SpriteName.WarsResource_GunPowder;
        //            name = DssRef.lang.Resource_TypeName_GunPowder;
        //            break;
        //        case TechnologyTreeType.catapult:
        //            icon = SpriteName.WarsResource_Catapult;
        //            name = DssRef.lang.Resource_TypeName_Catapult;
        //            break;

        //        default:
        //            name = TextLib.Error;
        //            icon = SpriteName.MissingImage;
        //            break;
        //    }

        //}
        
                
        public static string UnitFilterName(UnitNameType filterType)
        {
            switch (filterType)
            {
                case UnitNameType.Settler:
                    return DssRef.lang.UnitType_Settler;
                case UnitNameType.SharpStick:
                    return DssRef.lang.UnitType_Folkman;

                case UnitNameType.Sword:
                case UnitNameType.LongSword:
                    return DssRef.lang.UnitType_Soldier;
                case UnitNameType.Pike:
                case UnitNameType.Spear:
                    return DssRef.lang.UnitType_Spearman;

                case UnitNameType.Skirmisher:
                    return DssRef.lang.UnitType_Skirmisher;
                case UnitNameType.Bow:
                    return DssRef.lang.UnitType_Archer;

                case UnitNameType.CrossBow:
                    return DssRef.lang.UnitType_Crossbow;
                case UnitNameType.Rifle:
                    return DssRef.lang.UnitType_LongRangeRifle;
                case UnitNameType.Shotgun:
                    return DssRef.lang.UnitType_CloseRangeRifle;


                case UnitNameType.Ballista:
                    return DssRef.lang.UnitType_Ballista;
                case UnitNameType.ManuBallista:
                    return DssRef.lang.Resource_TypeName_Manuballista;
                case UnitNameType.Catapult:
                    return DssRef.lang.Resource_TypeName_Catapult;

                case UnitNameType.ManCannonBronze:
                    return DssRef.lang.Resource_TypeName_ManCannonBronze;
                case UnitNameType.SiegeCannonBronze:
                    return DssRef.lang.Resource_TypeName_SiegeCannonBronze;
                case UnitNameType.ManCannonIron:
                    return DssRef.lang.Resource_TypeName_ManCannonIron;
                case UnitNameType.SiegeCannonIron:
                    return DssRef.lang.Resource_TypeName_SiegeCannonIron;

                case UnitNameType.TwohandSword:
                case UnitNameType.Warhammer:
                    return DssRef.lang.UnitType_FootKnight;
                //case UnitFilterType.Knight:
                //    return DssRef.lang.UnitType_CavalryKnight;
                case UnitNameType.MithrilBow:
                    return DssRef.lang.UnitType_MithrilArcher;
                case UnitNameType.MithrilKnight:
                    return DssRef.lang.UnitType_MithrilSwordsman;

                case UnitNameType.GreenSoldier:
                    return DssRef.lang.FactionName_Greenwood;
                case UnitNameType.HonourGuard:
                    return DssRef.lang.UnitType_HonorGuard;
                case UnitNameType.Viking:
                    return DssRef.lang.UnitType_Viking;

                default:
                    return TextLib.Error;
            }
        }
    }
}
