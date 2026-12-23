using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        public BarracksCategory type = BarracksCategory.NUM;

        public ConscriptOrder(BarracksCategory type)
        {
            if (type == BarracksCategory.All)
            {
                type = BarracksCategory.Soldier;
            }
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

        public void applyBarracks(BarracksCategory type)
        {
            if (type == BarracksCategory.All)
            {
                type = BarracksCategory.Soldier;
            }
            if (this.type != type)
            {
                this.type = type;
                BarracksCategoryLib.Properties(type, out _, out _, out var weapons, out _);
                profile.weapon = weapons.First();
            }
        }

        public void toHud(RichBoxContent content)
        {
            BarracksCategoryLib.Properties(type, out var icon, out _, out _, out _);
            content.Add(new RbImage(que > 0 ? SpriteName.WarsHudIconSpeed_Low : SpriteName.WarsHudIconSpeed_Pause));
            content.space();
            content.Add(new RbImage(icon));
            content.hspace();
            profile.toHud(content, true);
        }

        public void followsRequirements(City city, out bool population, out bool food)
        {
            if (requireMaxPopulation)
            {
                population = city.workForce.amount >= city.workersMax() - 10;
            }
            else
            {
                population = true;
            }

            if (requireMaxFood && DssRef.storage.ruleset_instance.module_foodAndWater)
            {
                var res_food = city.GetRefGroupedResource(VikingEngine.DSSWars.EntityComponent.CityResourceIndex.food);
                food = res_food.amount >= res_food.MaxLimit() - 50;
            }
            else
            {
                food = true;
            }
        }
        public static void returnItems(City city, ConscriptProfile profile)
        {
            PayItems(city, int.MaxValue, profile, CommitOption.Revert, out _, out _, out _);
        }
        public static int PayItems(City city, int barrackCapacity, ConscriptProfile profile, CommitOption commit, out int unitsNeeded, out int totalMen, out bool completed)
        {
            completed = false;
            ConscriptUnitCount perUnitCount = new ConscriptUnitCount(profile);
            unitsNeeded = perUnitCount.groupUnitCount;

            int avaialble = allItems(unitsNeeded, CommitOption.Preview);
            totalMen = perUnitCount.menPerUnit * unitsNeeded;

            if (barrackCapacity < unitsNeeded)
            {
                return 0;
            }

            switch (commit)
            {
                case CommitOption.Commit:
                    if (profile.specialization != SpecializationType.CityGuard || city.AvailableGuardHousing() >= totalMen)
                    {
                        //unitsCollected = avaialble;

                        if (avaialble >= unitsNeeded)
                        {
                            allItems(unitsNeeded, commit);
                            completed = true;
                        }
                        //unitsCollected += avaialble;
                    }
                    break;
                case CommitOption.Revert:
                    allItems(unitsNeeded, commit);
                    completed = true;
                    break;
            }

            return avaialble;

            //--
            int allItems(int unitCount, CommitOption commit)
            {
                FindMin_Int available = new FindMin_Int();
                // ItemResourceType manType = me.profile.man == ItemResourceType.Men? ItemResourceType.ImmigrantsOrWorkers : me.profile.man;
                available.Next(payItem(profile.man, perUnitCount.menPerUnit, unitCount, commit));

                available.Next(payItem(profile.weapon, perUnitCount.weaponsPerUnit, unitCount, commit));
                available.Next(payItem(profile.shield, perUnitCount.menPerUnit, unitCount, commit));
                available.Next(payItem(profile.armorLevel, perUnitCount.menPerUnit, unitCount, commit));

                available.Next(payItem(profile.animal, perUnitCount.animalsPerUnit, unitCount, commit));
                available.Next(payItem(profile.mountArmor, perUnitCount.animalsPerUnit, unitCount, commit));

                available.Next(payItem(profile.vehicle, perUnitCount.vehiclesPerUnit, unitCount, commit));

                return available.minValue;
            }

            //RETURN how many units can be covered
            int payItem(ItemResourceType item, int perUnitCount, int unitCount, CommitOption commit)
            {
                if (item == ItemResourceType.NONE || perUnitCount == 0)
                {
                    return unitCount;
                }

                switch (commit)
                {
                    case CommitOption.Commit:
                        city.AddGroupedResource(item, perUnitCount * -unitCount);
                        return 0;

                    case CommitOption.Revert:
                        city.AddGroupedResource(item, perUnitCount * unitCount);
                        return 0;

                    default:
                        int available = city.GetGroupedResource(item).amount;
                        return available / perUnitCount;

                }
            }
        }

        public bool CountDownQue()
        {
            if (que > 0)
            {
                if (que <= MaxQue)
                {
                    --que;
                }

                return true;
            }

            return false;
        }
    }

    struct ConscriptProcess : ISpottedStructListMember
    {
        bool hasValue = true;
        public bool HasValue => hasValue;

        int version = -1;
        public int Version => version;

        //public int unitsCollected;
        public int unitsNeeded;
        public TimeInGameCountdown countdown;
        public ConscriptProfile inProgress;
        public BarracksCategory type;
        public ConscriptProcess(ConscriptOrder order, int unitsNeeded) 
        {
            this.type = order.type;
            this.unitsNeeded = unitsNeeded;
            version++;
            countdown = new TimeInGameCountdown(new TimeLength(ConscriptProfile.TrainingTime(order.profile.training, order.profile.animal, order.type)));
            inProgress = order.profile;
        }

        public void toHud(RichBoxContent content)
        {
            BarracksCategoryLib.Properties(type, out var icon, out _, out _, out _);
            content.Add(new RbImage(icon));
            content.space();
            inProgress.toHud(content, true);
            content.newLine();
            content.Add(new RbText( countdown.RemainingLength().LongString()));
        }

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

  
}
