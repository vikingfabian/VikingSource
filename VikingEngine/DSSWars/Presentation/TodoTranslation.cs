using Sentry.Protocol;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.LootFest.GO.Characters.Monsters;
using VikingEngine.ToGG.Commander.UnitsData;

namespace VikingEngine.DSSWars.Presentation
{
    abstract class AbsTranslation
    {
        abstract public string GameSettings_WideScrollbar { get; }
    }


    partial class TodoTranslation
    {
        public string Hud_QuickSave => "Quick save";
        public string Hud_QuickSave_Description => "These saves are recycled. Map saves are huge and could fill up your hard drive";
        public string Hud_SaveAs => "Save As";
        public string Hud_SaveAs_Description => "Name a protected save file";

        public string Hud_TotalIncomePerMinute => "Total income/minute";
        public string Info_SecondsDisplay => "Displayed in seconds.";
        public string Tab_Market => "Market";

        public string Info_ResourcePerMinute => "Displayed in Resource Per Minute.";
        public string Conscript_Parry => "Parry";
        public string Conscript_Parry_Description => "Higher parry will block some melee attacks";

        public string Conscript_Ability_AntiSpear => "Strong against spear";
        public string Conscript_Ability_AntiPlate => "Anti plate armor";
        public string Conscript_Ability_ArrowWeakness => "Weak to projectiles";

        public string PlayX => "Play {0}";
        public string Minigame_BlackBolt_Name => "Black Bolt Industries";
        public string Minigame_BlackBolt_Description => "Factory puzzle minigame. English only.";

        public string Work_LandSurvey => "Land survey";
        public string Work_LandSurveyOutsideBorder => "Wild land survey";
        public string Work_LandSurvey_Description => "Explore points of interest to find natural resources";
        public string Work_OutsideBorder_Description => "Outside your city borders";
        public string Point_PrimitiveExloration => "Primitive exporation complete";
        public string Point_FullExloration => "Exporation complete";


        public string TerrainType_PointOfInterest => "Point of interest";
        public string TerrainType_Explored => "Explored";
        public string TerrainType_NaturalSpring => "Natural spring";

        public string TerrainType_DiscoveredTreasure => "Discovered treasure";
        public string TerrainType_DiscoveredScrolls => "Discovered scrolls";
        public string TerrainType_DiscoveredRuins => "Discovered ruins";

        public string BuildingType_GravelRoad => "Gravel road";
        public string BuildingType_CobblestoneRoad => "Cobbled road";
        public string BuildingType_PavedRoad => "Paved road";
        public string BuildingType_WaterWell => "Water well";
        public string BuildingType_AnimalTrainer => "Water well";
        public string BuildingType_AnimalTrainer_Description => "Will allow soldiers to conscript with animals";

        public string BuildingType_Whitesmith => "Whitesmith";
        public string BuildingType_ExpansionHall => "Lords seat";
        public string ExpandTerritory_Description => "Will expand you city territory";
        public string BuildingType_SoldiersQuarter => "Soldiers quarter";
        public string BuildingType_Economics => "Economics";
        public string BuildingType_TingsHouse => "Tings house";
        public string BuildingType_Stakes => "Stakes";
        public string Terrain_ReducesMovement => "Will reduce movement speed";

        public string BuildingType_ScriberDesk => "Scribers desk";

        public string BuildingType_DigSite => "Dig site";
        public string BuildingType_DigSite_Description => "Place on resource pools to extract them";

        

        public string BuildHud_MustBuildOutsideBorders => "Must build outside city region!";
        public string BuildHud_BadGround => "Bad ground";
        public string BuildHud_RequirementFailed => "Place requirement failed";

        public string Resource_TypeName_FineWood => "Fine wood";
        public string Resource_ConvertTitle => "Convert";
        public string Resource_TypeName_TechScroll => "Tech scroll";
        public string TechField_Build => "Build";
        public string TechField_Farm => "Farm";
        public string TechField_Casting => "Casting";
        public string TechField_MetalWork => "Smith";
        public string TechField_Wood => "Wood";
        public string TechField_Chemistry => "Chemistry";

        public string CityCulture_Research => "Research: {0}";
        public string CityCulture_Research_Desc => "Faster tech research";


        public string ArmySupplyCount => "Army supply count";
        public string ArmySupplyCount_ExpandByX => "Will expand army supply count by {0}";

        public string Modules_Label => "Modules";
        public string Module_FogOfWar => "Fog of war";
        public string Module_FoodUpkeep => "Thirst and Stravation";
        public string Module_LossOfUnits => "Debt and Deserters";
        public string Module_LocalGold => "Physical gold";
        public string Module_NoPause => "No pause and command";
        public string Language_AddXDifficultyPercentage => "+{0}%";
        public string Language_IncludeX => "Include - {0}";
        public string Language_EditX => "Edit {0}";

        public string GroundType => "Ground type";
        public string GroundRequired => "Ground requirement";
        public string GroundRequired_Plant => "Soil";
        public string GroundRequired_Light => "Light";
        public string GroundRequired_Medium => "Solid";
        public string GroundRequired_Heavy => "Rock";

        public string Ground_Fertile => "Fertile ground";
        public string Ground_SaltDesert => "Salt desert";
        public string Ground_Terraform => "Ground terraform";
        public string Ground_NoTerraformToX => "Ground can't be terraformed to {0}";

        public string WaterDepth_Refill => "Ground water refill";
        public string WaterDepth => "Ground water depth";
        public string WaterDepth_Description => "Water collecting time is increased by {0} per depth level";

        public string Resource_TypeName_Lance => "Lance";
        public string Resource_TypeName_Halberd => "Halberd";

        public string Resource_RequestDelivery => "Request delivery";
        public string Resource_RequestDelivery_Description => "Will affect auto delivery from other cities";
        public string Resource_TypeName_LockMechanic => "Lock mechanic";
        public string Resource_TypeName_AdvancedLockMechanic => "Advanced lock mechanic";


        public string Work_CollectWater => "Collect water";
        public string Work_WorkerCount => "Max worker count";
        public string Work_WorkerCount_Description => "Limit how many workers who will do the same task.";
        public string Work_DiminishingReturns => "Diminishing returns. The more you collect, the slower the work will become.";
        public string Editor_StampEmpty => "Stamp empty blocks";

        public string Transport_Title => "Transport";
        public string Local_Transport => "Local transport";
        public string Merchant_Transport => "Merchant transport";
        public string Armed_Transport => "Armed transport";
        public string IncreaseXCapacityWithY => "Increase {0} capacity with {1}";


    }
}