using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Work;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{
    struct WorkProfile
    {
        public WorkPriorityType workType;
        public WorkPriority workPriority;

        public bool bPriority, bWorkerCount;

        public WorkProfile(WorkPriorityType workType)
        {
            this.workType = workType;
            //workPriority.unlocked = true;
            bPriority = true;
        }

        public WorkProfile(System.IO.BinaryReader r, int subversion)
        {
            read(r, subversion);
        }

        public void applyToCity(City city)
        {
            ref var citywork = ref city.workTemplate.GetRefWorkPriority(workType);
            if (bPriority)
            {
                citywork.value = workPriority.value;
                citywork.waitForStockpile = workPriority.waitForStockpile;
            }
            if (bWorkerCount)
            {
                citywork.useWorkerCountLimit = workPriority.useWorkerCountLimit;
                citywork.workerCountLimit = workPriority.workerCountLimit;
            }
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write((byte)workType);
            workPriority.writeGameState(w, false);
            w.Write(bPriority);
            w.Write(bWorkerCount);
        }
        public void read(System.IO.BinaryReader r, int subversion)
        {
            workType = (WorkPriorityType)r.ReadByte();
            workPriority.readGameState(r, subversion, false);
            bPriority = r.ReadBoolean();
            bWorkerCount = r.ReadBoolean();
        }
    }
}
