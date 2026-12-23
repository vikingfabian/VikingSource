using System;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Work;

namespace VikingEngine.DSSWars.XP
{
    class WorkerSkillCollector
    {
        int[,] WorkType_LevelCount = new int[(int)TechFieldType.NUM_NONE, (int)XpLib.XpLevelCount];

        public void Add(ref WorkerStatus status)
        {
            if (status.work != WorkType.IsDeleted)
            {
                for (TechFieldType type = 0; type < TechFieldType.NUM_NONE; type++)
                {
                    addXp(type, status.getXpFor(type).xp);
                }

                void addXp(TechFieldType type, byte xp)
                {
                    if (xp > 0)
                    {
                        int level = Bound.Max(xp / DssConst.WorkXpToLevel, XpLib.MaxXpLevel);
                        ++WorkType_LevelCount[(int)type, level];
                    }
                }
            }
        }

        public CityExperienceLevels ExportData()
        {
            CityExperienceLevels result = new CityExperienceLevels();
            workType(TechFieldType.Farm, ref result.levels_Farm);
            //workType(WorkExperienceType.AnimalCare, ref result.levels_AnimalCare);
            workType(TechFieldType.Build, ref result.levels_HouseBuilding);
            workType(TechFieldType.Wood, ref result.levels_Wood);
            //workType(WorkExperienceType.StoneCutter, ref result.levels_StoneCutter);
            //workType(WorkExperienceType.Mining, ref result.levels_Mining);
            //workType(WorkExperienceType.Transport, ref result.levels_Transport);
            //workType(WorkExperienceType.Cook, ref result.levels_Cook);
            //workType(WorkExperienceType.Fletcher, ref result.levels_Fletcher);
            //workType(WorkExperienceType.Smelting, ref result.levels_Smelting);
            workType(TechFieldType.Casting, ref result.levels_Casting);
            workType(TechFieldType.MetalWork, ref result.levels_CraftMetal);
            //workType(WorkExperienceType.CraftArmor, ref result.levels_CraftArmor);
            //workType(WorkExperienceType.CraftFuel, ref result.levels_CraftFuel);
            workType(TechFieldType.Chemistry, ref result.levels_Chemistry);

            return result;

            void workType(TechFieldType type, ref WorkExperienceLevels levels)
            {
                int typeIx = (int)type;

                levelCount(0, ref levels, ref levels.Beginner_1_count);
                levelCount(1, ref levels, ref levels.Practitioner_2_count);
                levelCount(2, ref levels, ref levels.Expert_3_count);
                levelCount(3, ref levels, ref levels.Master_4_count);
                levelCount(4, ref levels, ref levels.Legendary_5_count);
                //add all 5 levels

                void levelCount(int level, ref WorkExperienceLevels levels, ref int count)
                {
                    count = WorkType_LevelCount[typeIx, level];
                    WorkType_LevelCount[typeIx, level] = 0;

                    if (count > 0)
                    {
                        levels.maxLevel = level;
                    }
                }
            }
        }
    }

    struct CityExperienceLevels
    {
        public WorkExperienceLevels levels_Farm;
        //public WorkExperienceLevels levels_AnimalCare;
        public WorkExperienceLevels levels_HouseBuilding;
        public WorkExperienceLevels levels_Wood;
        //public WorkExperienceLevels levels_StoneCutter;
        //public WorkExperienceLevels levels_Mining;
        //public WorkExperienceLevels levels_Transport;
        //public WorkExperienceLevels levels_Cook;
        //public WorkExperienceLevels levels_Fletcher;
        //public WorkExperienceLevels levels_Smelting;
        public WorkExperienceLevels levels_Casting;
        public WorkExperienceLevels levels_CraftMetal;
        //public WorkExperienceLevels levels_CraftArmor;
        //public WorkExperienceLevels levels_CraftFuel;
        public WorkExperienceLevels levels_Chemistry;

        public WorkExperienceLevels Get(TechFieldType experienceType)
        {
            switch (experienceType)
            {
                case TechFieldType.Farm: return levels_Farm;
                case TechFieldType.Build: return levels_HouseBuilding;
                case TechFieldType.MetalWork: return levels_CraftMetal;
                case TechFieldType.Chemistry: return levels_Chemistry;
                case TechFieldType.Wood: return levels_Wood;
                case TechFieldType.Casting: return levels_Casting;
                //case WorkExperienceType.Transport: return levels_Transport;
                //case WorkExperienceType.Cook: return levels_Cook;
                //case WorkExperienceType.Fletcher: return levels_Fletcher;
                //case WorkExperienceType.Smelting: return levels_Smelting;
                //case WorkExperienceType.CastMetal: return levels_Casting;
                //case WorkExperienceType.CraftMetal: return levels_CraftMetal;
                //case WorkExperienceType.CraftArmor: return levels_CraftArmor;
                //case WorkExperienceType.CraftFuel: return levels_CraftFuel;
                //case WorkExperienceType.Chemistry: return levels_Chemistry;

                default: throw new NotImplementedException();
            }
        }
    }

    struct WorkExperienceLevels
    {
        public int maxLevel;

        public int Beginner_1_count;
        public int Practitioner_2_count;
        public int Expert_3_count;
        public int Master_4_count;
        public int Legendary_5_count;

        public ExperienceLevel Max()
        {
            return (ExperienceLevel)maxLevel;
        }
    }
    
}
