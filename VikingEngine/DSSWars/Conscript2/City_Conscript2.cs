using Microsoft.VisualBasic.FileIO;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Conscript2;
using VikingEngine.Core.DSSWars.Data.GameClient;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Resource;
using VikingEngine.EngineSpace;

namespace VikingEngine.DSSWars.GameObject
{
    //CONSCRIPT 2
    partial class City
    {
        public StructList<ConscriptOrder> conscriptOrders = new StructList<ConscriptOrder>(4);
        public SpottedStructList<ConscriptProcess> conscriptProcesses = new SpottedStructList<ConscriptProcess>(8);

        public ushort GetUsedBarracks(BarracksCategory category)
        {
            return DssRef.world.city_barracksCategoryUsage[myIndex * ConscriptOrder.CategoryCOUNT + (int)category];
        }
        public void SetUsedBarracks(BarracksCategory category, int value)
        {
            DssRef.world.city_barracksCategoryUsage[myIndex * ConscriptOrder.CategoryCOUNT + (int)category] = (ushort)value;
        }

        public void async_conscriptUpdate2(float time)
        {
            Span<int> barracksInUse = stackalloc int[ConscriptOrder.CategoryCOUNT];
            //for (BarracksCategory type = BarracksCategory.All + 1; type < BarracksCategory.NUM; type++)
            //{
                var processC = conscriptProcesses.counter();
                while (processC.Next())
                {
                    if (processC.sel.countdown.TimeOut())
                    {
                        Vector3 startPos = WP.SubtileToWorldPosXZgroundY_Centered(maptilePos);
                        Ref.update.AddSyncAction(new SyncAction3Arg<ConscriptProfile, Vector3, int>(conscriptArmyLink, processC.sel.inProgress, startPos, 1));

                        processC.RemoveAtCurrent();
                        //resetActive(ref status);

                        if (pfaction.TryGetLocalPlayer(out _))//.GetPlayer().IsLocalPlayer())
                        {
                            if (processC.sel.inProgress.specialization == SpecializationType.CityGuard)
                            {
                                DssRef.stats.guardsRecruited++;
                            }

                            if (processC.sel.inProgress.man == ItemResourceType.NobleMen && processC.sel.inProgress.animal == ItemResourceType.WarHorse)
                            {
                                DssRef.achieve.UnlockAchievement_async(AchievementIndex.knights);
                            }

                            switch (processC.sel.inProgress.weapon)
                            {
                                case ItemResourceType.LongSword:
                                    if (processC.sel.inProgress.armorLevel == ItemResourceType.LightPlateArmor ||
                                        processC.sel.inProgress.armorLevel == ItemResourceType.FullPlateArmor)
                                    {
                                        DssRef.achieve.UnlockAchievement_async(AchievementIndex.men_of_steel);
                                    }
                                    break;
                                //case ItemResourceType.KnightsLance:
                                //    DssRef.achieve.UnlockAchievement_async(AchievementIndex.knights);
                                //    break;
                                case ItemResourceType.ManCannonIron:
                                case ItemResourceType.SiegeCannonIron:
                                    DssRef.achieve.UnlockAchievement_async(AchievementIndex.iron_cannon);
                                    break;
                            }

                            switch (processC.sel.inProgress.animal)
                            {
                                case ItemResourceType.WarHorse:
                                    if (processC.sel.inProgress.man == ItemResourceType.NobleMen)
                                    {
                                        DssRef.achieve.UnlockAchievement_async(AchievementIndex.knights);
                                    }
                                    break;
                                case ItemResourceType.AlphaWarg:
                                    DssRef.achieve.UnlockAchievement_async(AchievementIndex.the_alpha);
                                    break;

                                case ItemResourceType.Oliphant:
                                    switch (processC.sel.inProgress.weapon)
                                    {
                                        case ItemResourceType.ManCannonBronze:
                                        case ItemResourceType.ManCannonIron:
                                            DssRef.achieve.UnlockAchievement_async(AchievementIndex.cannonphant);
                                            break;
                                    }
                                    break;

                            }
                        }
                    }
                    else
                    {
                        barracksInUse[(int)processC.sel.type] += processC.sel.unitsNeeded;
                    }
                }
            //}

            for (int i = 0; i < conscriptOrders.Count; i++)
            {
                ConscriptOrder order = conscriptOrders.array[i];
                if (order.que > 0)
                {
                    order.followsRequirements(this, out bool population, out bool food);
                  
                    if (population && food)
                    {
                        ConscriptOrder.PayItems(this, buildingStructure.BarracksCapacity(order.type) - barracksInUse[(int)order.type], order.profile, CommitOption.Commit, out int unitsNeeded, out int totalMen, out bool allCollected);

                        if (allCollected)
                        {
                            if (order.CountDownQue())
                            {
                                barracksInUse[(int)order.type] += unitsNeeded;
                                ConscriptProcess process = new ConscriptProcess(order, unitsNeeded);
                                conscriptProcesses.Add(process);
                                //status.active++;
                                //status.countdown = new TimeInGameCountdown(new TimeLength(ConscriptProfile.TrainingTime(status.inProgress.training, status.inProgress.animal, status.type)));
                            }
                        }
                    }
                }
            }
        }
    }
}
