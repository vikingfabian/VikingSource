using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine;
using VikingEngine.Core.DSSWars.Map.MapData;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.PJ.Joust;


namespace VikingEngine.DSSWars.GameObject
{
    partial class Army
    {
        float foodBackOrderTimeSec = 0;

        public void setAsStartArmy()
        {
           
            refreshGroupPlacements2(maptilePos, false, true, false);
            setMaxFood();
        }

        public void setMassiveFood()
        {
            setMaxFood();
            food *= 10;
            conservedFood *= 10;
        }

        public void setMaxFood()
        {
            //float energy = DssConst.ManDefaultEnergyCost / DssRef.difficulty.FoodEnergySett * DssConst.SoldierGroup_DefaultCount * Bound.Min(groups.Count, 1);
            //float minuteEnergy = TimeExt.MinuteInSeconds * energy;
            //float bufferGoalFood = friendlyAreaFoodBuffer_minutes * minuteEnergy;
            //float bufferGoalConservedFood = friendlyAreaConservedFoodBuffer_minutes * minuteEnergy;
            getFoodGoalBuffer(out float bufferGoalFood, out float bufferGoalConservedFood);
            //#if DEBUG
            //            if (Debug.CorruptValue(food))
            //            {
            //                lib.DoNothing();
            //            }
            //#endif
            food = bufferGoalFood;
            conservedFood = bufferGoalConservedFood;
        }

        void getFoodGoalBuffer(out float bufferGoalFood, out float bufferGoalConservedFood)
        {
            const float FoodBuffer_minutes = 15f;
            const float ConservedFoodBuffer_minutes = FoodBuffer_minutes * 2f;

            float energy = DssConst.ManDefaultEnergyCost / DssRef.storage.ruleset_instance.FoodEnergySett * DssConst.SoldierGroup_DefaultCount * Bound.Min(groups.Count, 1);
            float minuteEnergy = TimeExt.MinuteInSeconds * energy;
            bufferGoalFood = FoodBuffer_minutes * minuteEnergy;
            bufferGoalConservedFood = ConservedFoodBuffer_minutes * minuteEnergy;
        }

        public void async_workUpdate(Faction faction, float seconds)
        {
            if ( pfaction.HasValue())
            {
                bool casual = GetCasual();

                if (seconds > 0)
                {
                    
                    goldUpkeepUpdate_async(seconds);

                    if (!casual)
                    {
                        foodUpkeepUpdate_async(faction, seconds);
                    }
                }

                if (!casual && !inRender_detailLayer)
                {
                    processAsynchWork(ref workerStatuses);
                }
            }        
        }

        void goldUpkeepUpdate_async(float seconds)
        {

        }

        public static float ManUpkeepToFoodUpkeep(float manUpkeep)
        {
            float energyUpkeep = manUpkeep * DssConst.ManDefaultEnergyCost;
            float foodUpkeep = energyUpkeep / DssRef.storage.ruleset_instance.FoodEnergySett;
            return foodUpkeep;
        }

        void foodUpkeepUpdate_async(Faction faction, float seconds)
        {

            //if (debugTagged)
            //{
            //    lib.DoNothing();
            //}

            //float energyUpkeep = totalUpkeep * DssConst.ManDefaultEnergyCost;
            //float foodUpkeep = energyUpkeep * DssRef.difficulty.FoodEnergySett;
            //float foodUpkeep = //ManUpkeepToFoodUpkeep(totalCopperUpkeep);

            if (foodBackOrderTimeSec > 0)
            {
                foodBackOrderTimeSec -= seconds;
            }
            else
            {
                //Order new food
                City city = DssRef.world.sumtileGrid.Get(WP.MaptileToSumTile( maptilePos)).pcity.City();
                if (city != null && city.pfaction.TryGetFaction(out _))
                {
                    float bufferGoal_percentage = -1;
                    int goldCostMulti = 1;
                    if (city.pfaction == pfaction)
                    {
                        bufferGoal_percentage = 1f;
                        goldCostMulti = 0;
                    }
                    else if (!DssRef.world.diplomacy.GetRelation(city.pfaction, pfaction).InWar())
                    {
                        bufferGoal_percentage = 0.5f;
                    }

                    //float bufferGoalFood = bufferGoal_minutes * TimeExt.MinuteInSeconds * totalUpkeep.food;
                    if (bufferGoal_percentage > 0)
                    {
                        getFoodGoalBuffer(out float bufferGoalFood, out float bufferGoalConservedFood);
                        bufferGoalFood *= bufferGoal_percentage;
                        bufferGoalConservedFood *= bufferGoal_percentage;

                        if (Ref.peRnd.ChanceF(0.6f))
                        {
                            orderMissingFood(food, bufferGoalFood, city.resourceAmount(EntityComponent.CityResourceIndex.food), DssConst.FoodGoldValue * goldCostMulti, ItemResourceType.Food_G);
                        }
                        else
                        {
                            orderMissingFood(conservedFood, bufferGoalConservedFood, city.resourceAmount(EntityComponent.CityResourceIndex.ConservedFood), DssConst.ConservedFoodGoldValue * goldCostMulti, ItemResourceType.ConservedFood);
                        }

                        void orderMissingFood(float hasAmount, float goalAmount, int cityAmount, int goldValue, ItemResourceType foodType)
                        {
                            goldValue *= ItemPropertyColl.CarryFood;

                            if (
                                hasAmount < goalAmount &&
                                cityAmount >= ItemPropertyColl.CarryFood &&
                                faction.payGold(goldValue, false, this, Core.DSSWars.EntityComponent.EconomySource.ArmyTrade))
                            {
                                int statusIx = getOrCreateFreeWorker();
                                var status = workerStatuses[statusIx];
                                //status.createWorkOrder(WorkType.TrossCityTrade, (int)foodType, 0, XP.WorkExperienceType.NUM_NONE, -1, city.maptilePos, null);
                                status.createWorkOrder(WorkType.TrossCityTrade, (int)foodType, 0, TechFieldType.NUM_NONE, WorkPriorityType.NUM_NONE, -1, city.maptilePos, null);
                                //if (goldValue > 0)
                                //{
                                //    foodCosts_trade.add(status.carry.amount);
                                //}
                                workerStatuses[statusIx] = status;

                                //Calc backorder 
                                float perc = (ItemPropertyColl.ArmyFoodOrderSize + hasAmount) / goalAmount;

                                if (perc > 0)
                                {
                                    foodBackOrderTimeSec += status.processTimeLengthSec * perc * 0.8f;
                                }
                            } }
                    } }


            }

            foodMarketCheck();

            int getOrCreateFreeWorker()
            {
                var worker = new WorkerStatus(true) { subTileEnd = maptilePos };
                lock (WorkerStatusLock)
                {
                    for (int i = 0; i < workerStatuses.Count; i++)
                    {
                        if (workerStatuses.array[i].work == WorkType.IsDeleted)
                        {
                            workerStatuses.array[i] = worker;
                            return i;
                        }
                    }
                    workerStatuses.Add(worker);
                    return workerStatuses.Count - 1;
                }
            }
        }

        public void foodMarketCheck()
        {
            float minBuffer = totalUpkeep.food * 2;

            if (food + conservedFood < minBuffer)
            {
                bool allowDept = false;

                if (pfaction.TryGetLocalPlayer(out var lp))
                {
                    //goNegative = false;
                    Ref.update.AddSyncAction(new SyncAction(() =>
                    {
                        lp.hud.messages.armyLowFoodMessage(this);
                    }));
                }
                else if (!DssRef.storage.ruleset_instance.module_physicalGold && money.copper > -soldiersCount * DssConst.FoodGoldValue_BlackMarket * 100)
                {
                    allowDept = true;
                }

                var cost = (int)Math.Ceiling(DssConst.FoodGoldValue_BlackMarket * (minBuffer - food - conservedFood));

                if (pfaction.GetFaction().payGold(cost, allowDept, this, Core.DSSWars.EntityComponent.EconomySource.BlackMarketFood))
                {
                    //foodCosts_blackmarket.add(cost);
                    food = minBuffer;
                    conservedFood = 0;
                }
            }
        }

        protected override void onWorkComplete_async(ref WorkerStatus status)
        {
            status.WorkComplete(this, false);
        }
    }
}

