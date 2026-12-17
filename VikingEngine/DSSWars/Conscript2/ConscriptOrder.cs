using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Resource;
using static System.Net.Mime.MediaTypeNames;

namespace VikingEngine.Core.DSSWars.Conscript2
{
    struct ConscriptOrder
    {


        public const int CategoryCOUNT = (int)BarracksCategory.NUM;
        public const int MaxQue = 20;
        public ConscriptProfile profile = new ConscriptProfile();
        public int que;
        public bool requireMaxPopulation;
        public bool requireMaxFood;

        public BarracksCategory type;

        public ConscriptOrder(BarracksCategory type)
        {
            this.type = type;

            //switch (type)
            //{
            //    case BuildAndExpandType.SoldierBarracks:
            //        profile.weapon = ItemResourceType.SharpStick;
            //        break;
            //    case BuildAndExpandType.ArcherBarracks:
            //        profile.weapon = ItemResourceType.SlingShot;
            //        break;
            //    case BuildAndExpandType.WarmachineBarracks:
            //        profile.weapon = ItemResourceType.Ballista;
            //        break;
            //    case BuildAndExpandType.GunBarracks:
            //        profile.weapon = ItemResourceType.HandCannon;
            //        break;
            //    case BuildAndExpandType.CannonBarracks:
            //        profile.weapon = ItemResourceType.ManCannonBronze;
            //        break;

            //}
            profile.man = ItemResourceType.Men;
            profile.training = TrainingLevel.Basic;
            // maxTrainingLevel = TrainingLevel.Skillful;
        }
    }

    struct ConscriptProcess : ISpottedStructListMember
    {
        bool hasValue = true;
        public bool HasValue => hasValue;

        int version = -1;
        public int Version => version;

        public int unitsCollected;
        public int unitsNeeded;
        public TimeInGameCountdown countdown;
        public ConscriptProfile inProgress = new ConscriptProfile();
        public BarracksCategory type;
        public ConscriptProcess() { }

        public StructListId NextLinkId()
        {
            throw new NotImplementedException();
        }
        public void SetNextLinkId(StructListId next)
        {
            throw new NotImplementedException();
        }

        public void DeleteStruct()
        {
            version++;
            hasValue = false;
        }
    }

    enum BarracksCategory : byte
    { 
        Soldier,
        Archer,
        Warmashine,
        Gun,
        Cannon,
        AnimalTrainer,
        NUM
    }
}
