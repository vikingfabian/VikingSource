using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Delivery;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.HUD.RichBox;
using VikingEngine.LootFest.GO.Gadgets;
using VikingEngine.LootFest.Players;

namespace VikingEngine.DSSWars.GameObject
{
    partial class City
    {


        public TechnologyTemplate technology = new TechnologyTemplate();
        public CityExperienceLevels cityExperienceLevels = new CityExperienceLevels();
      
        public ExperienceOrDistancePrio experenceOrDistance = ExperienceOrDistancePrio.Mix;

        public int selectedSchool = -1;
        public List<SchoolStatus> schoolBuildings = new List<SchoolStatus>();

        //public int selectedResearchBuilding = -1;
        //public List<ResearchBuilding> researchBuildings = null;

        public void onSchoolComplete_async(IntVector2 subPos)
        {
            Ref.update.AddSyncAction(new SyncAction(() =>
            {
                var index = SchoolIxFromSubTile(subPos);
                if (arraylib.InBound(schoolBuildings, index))
                {
                    SchoolStatus currentStatus = schoolBuildings[index];
                    --currentStatus.que;
                   schoolBuildings[index] = currentStatus;
                }
            }));
        }


        public void copySchool(LocalPlayer player)
        {
            copySchool(player, selectedSchool);
        }

        public void copySchool(LocalPlayer player, int index)
        {
            lock (schoolBuildings)
            {
                if (arraylib.InBound(schoolBuildings, index))
                {
                    SchoolStatus currentStatus = schoolBuildings[index];

                    player.schoolCopy = currentStatus;
                }
            }
        }

        public void pasteSchool(LocalPlayer player)
        {
            if (selectedSchool < 0)
            {
                pasteSchoolToAll(player);
            }
            else
            {
                pasteSchool(player, selectedSchool);
            }
        }

        public void pasteSchool(LocalPlayer player, int index)
        {
            lock (schoolBuildings)
            {
                if (arraylib.InBound(schoolBuildings, index))
                {
                    SchoolStatus currentStatus = schoolBuildings[index];

                    currentStatus.copyFrom(player.schoolCopy);

                    schoolBuildings[index] = currentStatus;
                }
            }
        }

        public void pasteSchoolToAll(LocalPlayer player)
        {
            lock (schoolBuildings)
            {
                for (int i = 0; i < schoolBuildings.Count; ++i)
                {
                    SchoolStatus currentStatus = schoolBuildings[i];

                    currentStatus.copyFrom(player.schoolCopy);

                    schoolBuildings[i] = currentStatus;
                }
            }
        }


        public void addSchool(IntVector2 subPos)
        {
            SchoolStatus newBuilding = new SchoolStatus()
            {
                idAndPosition = conv.IntVector2ToInt(subPos),
            };
            newBuilding.defaulSetup();

            lock (schoolBuildings)
            {
                schoolBuildings.Add(newBuilding);
            }
        }
        public void destroySchool(IntVector2 subPos)
        {
            lock (schoolBuildings)
            {
                int index = SchoolIxFromSubTile(subPos);
                schoolBuildings.RemoveAt(index);
            }
        }

        //public void addResearchBuilding(IntVector2 subPos, bool isResearchCenter)
        //{
        //    ResearchBuilding newBuilding = new ResearchBuilding()
        //    {
        //        assignedTech = TechnologyTreeType.NUM_NONE,
        //        idAndPosition = conv.IntVector2ToInt(subPos),
        //        isResearchCenter  = isResearchCenter
        //    };

        //    if (researchBuildings == null)
        //    {
        //        researchBuildings = new List<ResearchBuilding>(4);
        //    }

        //    lock (researchBuildings)
        //    {
        //        researchBuildings.Add(newBuilding);
        //    }
        //}
        //public void destroyResearchBuilding(IntVector2 subPos)
        //{
        //    lock (researchBuildings)
        //    {
        //        int index = ResearchIxFromSubTile(subPos);
        //        researchBuildings.RemoveAt(index);
        //    }
        //}

        public int SchoolIxFromSubTile(IntVector2 subTilePos)
        {
            int id = conv.IntVector2ToInt(subTilePos);
            for (int i = 0; i < schoolBuildings.Count; ++i)
            {
                if (schoolBuildings[i].idAndPosition == id)
                {
                    return i;
                }
            }

            return -1;
        }
        //public int ResearchIxFromSubTile(IntVector2 subTilePos)
        //{
        //    int id = conv.IntVector2ToInt(subTilePos);
        //    for (int i = 0; i < researchBuildings.Count; ++i)
        //    {
        //        if (researchBuildings[i].idAndPosition == id)
        //        {
        //            return i;
        //        }
        //    }

        //    return -1;
        //}
      

        //public void addTechPoints(TechFieldType field, int gain, TechnologyGainReason reason)
        //{
        //    ////old
        //    //TechnologyTreeType techType = technology.ExperienceToTechField(experienceType);
        //    //if (techType != TechnologyTreeType.NUM_NONE)
        //    //{
        //    //    addTechPoints(techType, gain, reason);
        //    //}

        //    //new
        //    //var field = TechTreeStructure.ExperienceToTechField(experienceType);
        //    if (field != TechFieldType.NUM_NONE)
        //    {
        //        addTechPoints2(field, gain, reason);
        //    }
        //}

        public void addTechPoints2(TechFieldType field, int gain, TechnologyGainReason reason)
        {
            if (field != TechFieldType.NUM_NONE)
            {
                if ((int)field == techFocus)
                {
                    gain += buildingStructure.ResearchCenter_count * DssConst.TechnologyGain_ResearchCenter;
                }

                var research = GetFieldResearch(field);
                if (research.parent != TechNodeType.NUM_NONE)
                {
                    ref var progress = ref GetRefProgress(research.parent);
                    int points = progress.points_bUnlocked_non_bComplete.Value12Bit + gain;
                    if (points >= research.pointsNeeded)
                    {
                        progress.points_bUnlocked_non_bComplete.Value12Bit = research.pointsNeeded;
                        progress.points_bUnlocked_non_bComplete.Flag3 = true;

                        //unlock
                        unlockChildNodes(field, research.parent);
                        refreshProgressNode(field);
                    }
                    else
                    {
                        progress.points_bUnlocked_non_bComplete.Value12Bit_int = points;
                    }
                }
            }
        }


        //public void addTechPoints(TechnologyTreeType techType, int gain, TechnologyGainReason reason)
        //{
        //    ref var progress = ref TechnologyTemplate.GetResearchProgressRef(ref technology, techType);

        //    if (reason == TechnologyGainReason.WorkerLevel)
        //    {
        //        int buildingCount = researchBuildingCount(true, techType);
        //        progress.workerLevelUp(buildingCount, ref gain);
        //    }
        //    else
        //    {
        //        progress.points += gain;
        //    }
            
        //    onTechnologyGain(techType, gain, reason, progress);
        //}

        //int researchBuildingCount(bool isResearchCenter, TechnologyTreeType techType)
        //{
        //    int buildingCount = 0;
        //    if (researchBuildings != null)
        //    {
        //        lock (researchBuildings)
        //        {
        //            foreach (var m in researchBuildings)
        //            {
        //                if (m.isResearchCenter == isResearchCenter && m.assignedTech == techType)
        //                {
        //                    buildingCount++;
        //                }
        //            }
        //        }
        //    }

        //    return buildingCount;
        //}

        //public void onTechnologyGain(TechnologyTreeType techType, int gain, TechnologyGainReason reason)
        //{
        //    ResearchProgress progress = TechnologyTemplate.GetResearchProgressRef(ref technology, techType);

        //    onTechnologyGain(techType, gain, reason, progress);
        //}

        //void onTechnologyGain(TechnologyTreeType techType, int gain, TechnologyGainReason reason, ResearchProgress progress)
        //{
        //    if (reason != TechnologyGainReason.BookPress)
        //    {
        //        int buildingCount = researchBuildingCount(false, techType);
        //        if (buildingCount > 0)
        //        {
        //            //Spread 
        //            //var citiesC = GetFaction().cities.counter();
        //            //while (citiesC.Next())
        //            //{
        //            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
        //            while (citiesC.Next(ref pfaction.GetFaction().cities, DssRef.world.cities, out City citySel))
        //            {
        //                if (citySel != this && citySel.researchBuildingCount(true, techType) > 0)
        //                {
        //                    citySel.addTechPoints(techType, gain, TechnologyGainReason.BookPress);
        //                }
        //            }
        //        }
        //    }
        //}

        public bool toggleSchoolStop(int index)
        {
            lock (schoolBuildings)
            {
                if (arraylib.InBound(schoolBuildings, index))
                {
                    var currentStatus = schoolBuildings[index];
                    currentStatus.que++;
                    if (currentStatus.que > 2)
                    {
                        currentStatus.que = 0;
                    }
                   
                    schoolBuildings[index] = currentStatus;
                    return currentStatus.que > 0;
                }
            }
            return false;
        }

        //public void _commitResearchAll(LocalPlayer player, bool researchCenter)
        //{
        //    lock (researchBuildings)
        //    {
        //        for (int i = 0; i < researchBuildings.Count; i++)
        //        {
        //            var building = researchBuildings[i];
        //            if (building.isResearchCenter == researchCenter &&
        //                building.assignedTech == TechnologyTreeType.NUM_NONE)
        //            {
        //                building.assignedTech = player.selectedTech;
        //                researchBuildings[i] = building;
        //            }
        //        }
        //    }
        //}

        //public void _commitResearch(LocalPlayer player)
        //{
        //    commitResearch(player);
        //}

        //public bool commitResearch(LocalPlayer player)
        //{
        //    if ( researchBuildings != null)
        //    {
        //        lock (researchBuildings)
        //        {
        //            if (arraylib.InBound(researchBuildings, selectedResearchBuilding))
        //            {
        //                var building = researchBuildings[selectedResearchBuilding];
        //                if (building.assignedTech == TechnologyTreeType.NUM_NONE)
        //                {
        //                    building.assignedTech = player.selectedTech;
        //                    researchBuildings[selectedResearchBuilding] = building;
        //                    return true;
        //                }
        //            }
        //        }
        //    }
            
        //    return false;
        //}
    }
}
