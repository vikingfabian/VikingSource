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

        public string Editor_ClearFrame => "Clear frame";
        public string Editor_CopyFrame => "Copy frame content";
        public string Editor_PasteFrame => "Paste frame content";
        public string Editor_LayerOnly => "Layer only";


        public string Transport_Title => "Transport";
        public string Local_Transport => "Local transport";
        public string Merchant_Transport => "Merchant transport";
        public string Armed_Transport => "Armed transport";
        public string IncreaseXCapacityWithY => "Increase {0} capacity with {1}";
        public string Transport_MoveTotalWeight => "Move total weight";

        public string Build_AllMines => "All mines";
        public string Build_PlaceOnMineLocations => "Place on mine locations";
        public string Build_WillReplace => "Will replace";
        public string BuildingType_ScriberDesk_Description => "Export knowledge to other cities";

        public string WaterDepth_Level => "Water depth level";
        public string WaterDepth_PerCollect => "Depth per collect";
        public string WaterDepth_CollectTimePerDepth => "Collect time per depth";
        public string WaterDepth_RefillSpeed => "Depth refill speed";

        public string CityHall_LordsSeatLimit => "Lords seat limit";
        public string CityHall_SoldierQuartersLimit => "Soldier quarters limit";

        public string LocationPin_TypeName => "Location Pin";

        public string Lobby_BrowseFlags => "Browse flags";
        public string Lobby_CustomFactions => "Custom factions";
        public string Lobby_CustomFactions_Description => "Design your opponents";
        public string ContentSource_Retail => "Retail";
        public string ContentSource_User => "User";
        public string ContentSource_Workshop => "Workshop";

        public string Editor_JointUp => "Joint up";
        public string Editor_JointForward => "Joint forward";
        public string Editor_BgGradient => "Gradient";
        public string Editor_ReplaceAll => "Replace all";

        public string Hud_RepeatCount => "Repeat count";
        public string Work_SelectResourceManagement => "Select resource management";
        public string Work_WorkerCountTitle => "Worker count";
        public string Work_LandDiscovery => "Land discovery";
        public string Work_WriteScrolls => "Write scrolls";

        public string Economy_GoldAndCoinMinting => "Gold and coin minting";
        public string Economy_TradeSalesDebug => "Trade sales (debug)";
        public string Economy_ArmyTrade => "Army trade";

        public string Mine_PlaceDigSiteToExtract => "Place Dig site to extract";
        public string Mine_ExtractionLevel => "Extraction level: {0} ({1}%)";
        public string Mine_ExpectedExtractions => "Expected extractions: {0}";
        public string Mine_ResourcesTotal => "(Resources total: {0})";

        public string Ground_TerraformType => "Terraform ground type";
        public string Ground_FertileShort => "Fertile";
        public string Ground_Frost => "Frost";
        public string Ground_Hardpan => "Hardpan";
        public string Ground_MadeField => "Man made field";
        public string Ground_MadeSolid => "Man made solid";
        public string Ground_Marsh => "Marsh";
        public string Ground_Mud => "Mud";
        public string Ground_Rock => "Rock";
        public string Ground_Rootmat => "Rootmat";
        public string Ground_Rubble => "Rubble";
        public string Ground_Sand => "Sand";

        public string CityCulture_Notarius => "Notarius";
        public string WarsResourceGroup_Equipment => "Equipment";
        public string MenuTab_Mix => "Mix";

        public string Conscript_Ability_SlaughterCavalry => "Slaughter Cavalry";
        public string Conscript_Ability_MountedBonus => "Mounted bonus damage";
        public string Conscript_Ability_SwordWeakness => "Sword Weakness";
        public string Resource_Weight => "Weight";

        public string Tech_GeneralizedResearch_Description => "Will research the low level tech first";
        public string Settings_ShadowDistance => "Shadow distance";
        public string Settings_FilmGrain => "Film grain";

        public string Workshop_PreparingFiles => "Preparing files...";
        public string Workshop_UploadingProgress => "Uploading: {0}% ({1}/{2} bytes)";
        public string Workshop_SteamWorkshop => "Steam Workshop";
        public string Workshop_Upload => "Upload";
        public string Workshop_UploadToSteam => "Upload to Steam workshop";

        public string Hud_EditOptions => "Edit options";
        public string Hud_EditAsCopy => "Edit as copy";
        public string Hud_CreateNew => "Create new";
        public string Hud_Reload => "Reload";

        public string Lobby_Editor_MapEditorIcon => "Map editor - icon";
        public string Lobby_Editor_MapEditorIcon_Description => "Fast generating of worlds. Load heightmaps. Paint terrain.";
        public string Lobby_Editor_MapEditorDetail => "Map editor - detail";
        public string Lobby_Editor_MapEditorDetail_Description => "Edit a complete map. Place cities and buildings.";

        public string Hud_Play => "Play";
        public string Hud_Storage => "Storage";
        public string Hud_Load => "Load";
        public string Hud_Saving => "Saving...";
        public string Hud_Setup => "Setup";
        public string Workshop_Browse => "Browse";
        public string Workshop_ListSubscriptions => "List subscriptions";

        public string MapEditor_SpaceBetween => "Space between";
        public string MapEditor_PercentageFill => "Percentage fill";
        public string MapEditor_PostProcessMap => "Post process map";
        public string MapEditor_RevertToIcon => "Revert to icon";
        public string MapEditor_OpenDetailEditor => "Open: Map editor - detail";
        public string MapEditor_NewMap => "New map";
        public string MapEditor_Tab_Paint => "Paint";
        public string MapEditor_Tab_HeightMap => "Height map";
        public string MapEditor_Tab_Processing => "Processing";
        public string MapEditor_AdjustPlane => "Adjust plane";
        public string MapEditor_FromHeight => "From height";
        public string MapEditor_ToHeight => "To height";
        public string MapEditor_AdjustHeight => "Adjust height";
        public string MapEditor_LoadHeightMapTexture => "Load a height map texture";
        public string MapEditor_SupportedFiles => "Supported files: {0}.";
        public string MapEditor_SelectHeightMap => "Select height map";
        public string MapEditor_OffsetX => "Offset X";
        public string MapEditor_OffsetY => "Offset Y";
        public string MapEditor_FitCanvasToHeightMap => "Fit canvas to heightmap";
        public string MapEditor_TopHeight => "Top height";
        public string MapEditor_BottomHeight => "Bottom height";
        public string MapEditor_Fill => "Fill";
        public string MapEditor_Connect => "Connect";
        public string MapEditor_PaintTools => "Paint tools";
        public string MapEditor_Canvas => "Canvas";
        public string MapEditor_Clear => "Clear";
        public string MapEditor_PenSize => "Pen size";
        public string MapEditor_Height => "Height";
        public string MapEditor_SetHeight => "Set height";
        public string MapEditor_Flatness => "Flatness";
        public string MapEditor_PenShape => "Pen shape";
        public string MapEditor_Noise => "Noise";
        public string MapEditor_EditHeight => "Edit height";
        public string MapEditor_Set => "Set";
        public string MapEditor_EditGroundType => "Edit ground type";
        public string MapEditor_IncludeBuildings => "Include buildings";
        public string MapEditor_CitySize => "City size";

        public string PickStart_Title => "Pick start location";
        public string PickStart_PickRandom => "Pick random";
        public string PickStart_RevealMap => "Reveal map";


    }
}