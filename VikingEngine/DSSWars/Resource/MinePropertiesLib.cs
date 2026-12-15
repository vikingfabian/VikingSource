using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.MapProcess;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.XP;
using VikingEngine.ToGG;

namespace VikingEngine.Core.DSSWars.Resource
{
    struct MineProperties
    {
        public TechFieldType xp;
        public ItemResourceType resourceType;
        public int mineAmount;

        public bool needDigSite;

        public bool hasExtractLimit;

        public MineProperties(
        TechFieldType xp,
        ItemResourceType resourceType,
        int mineAmount,
        bool needDigSite,
        bool hasExtractLimit)
        {
            this.xp = xp;
            this.resourceType = resourceType;
            this.mineAmount = mineAmount;
            this.needDigSite = needDigSite;
            this.hasExtractLimit = hasExtractLimit;
        }
    }

    static class MinePropertiesLib
    {
        static MineProperties[] mines;

        public static void Init()
        {
            mines = new MineProperties[(int)TerrainMineType.NUM_NONE];

            mines[(int)TerrainMineType.BogIron] = new MineProperties(TechFieldType.Casting, ItemResourceType.IronOre_G,
                TerrainContent.DefaultMineAmount, true, true);
            // Non-mine / water / exploration sub-terrains (needDigSite = false, hasExtractLimit = false)
            mines[(int)TerrainMineType.PointOfInterest] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
            mines[(int)TerrainMineType.Explored1] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
            mines[(int)TerrainMineType.Explored2] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
            mines[(int)TerrainMineType.ExploredFully] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
           // mines[(int)TerrainMineType.ClosedMine] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
            mines[(int)TerrainMineType.WaterNaturalSpring] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);
            mines[(int)TerrainMineType.WaterWell] = new MineProperties(TechFieldType.Casting, ItemResourceType.NONE, 0, false, false);

            // Extractable mine / resource nodes (needDigSite = true, hasExtractLimit = true)
            mines[(int)TerrainMineType.BogIron] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.IronOre_G,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.ClayPit] = new MineProperties(
                TechFieldType.Build,
                ItemResourceType.Clay,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.Salt] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.Salt,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.Sulfur] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.Sulfur,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.Coal] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.Coal,
                TerrainContent.MineAmount_Coal,
                true,
                true);

            mines[(int)TerrainMineType.StoneBlock] = new MineProperties(
                TechFieldType.Build,
                ItemResourceType.Brick,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.IronOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.IronOre_G,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.TinOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.TinOre,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.CopperOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.CopperOre,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.SilverOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.SilverOre,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.GoldOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.GoldOre,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.LeadOre] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.LeadOre,
                TerrainContent.DefaultMineAmount,
                true,
                true);

            mines[(int)TerrainMineType.Mithril] = new MineProperties(
                TechFieldType.Casting,
                ItemResourceType.RawMithril,
                TerrainContent.DefaultMineAmount,
                true,
                true);
        }

        public static MineProperties Get(TerrainMineType type)
        {
            return mines[(int)type];
        }

        public static void GetExtractionLevel(int terrainAmount, out ExtractionLevel level, out float extractionLevelPerc, out int expectedExtractCount)
        {
            if (terrainAmount <= DssConst.ExtractionSpeedDying_Value)
            {
                level = ExtractionLevel.Very_low;
                extractionLevelPerc = DssConst.ExtractionSpeedDying_Percentage;
            }
            if (terrainAmount <= DssConst.ExtractionSpeedLow_Value)
            {
                level = ExtractionLevel.Low;
                extractionLevelPerc = DssConst.ExtractionSpeedLow_Percentage;
            }
            else
            {
                level = ExtractionLevel.High;
                extractionLevelPerc = DssConst.ExtractionSpeedHigh_Percentage;
            }

            expectedExtractCount = terrainAmount * DssConst.MineDecay_DepositsPerTick;
        }
    }

    enum ExtractionLevel
    {
        Very_low,
        Low,
        High,
        NUM
    }
}
