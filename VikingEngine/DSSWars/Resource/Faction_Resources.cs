using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Data.GameSetup;
using VikingEngine.Core.DSSWars.EntityComponent;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Work;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;


namespace VikingEngine.DSSWars
{
    //RESOURCES
    partial class Faction
    {
        public Money money = new Money(4000);
        //Money storeMoney = Money.Zero;
        Money previuosMoney = Money.Zero;

        /// <summary>
        /// Ai descision helper
        /// </summary>
        public int FactionPreviousIncome_Gold()
        {
            return Convert.ToInt32((money.copper - previuosMoney.copper) * Money.CopperToGold);
        }
            
        public int totalWorkForce, armyFoodImportCost, armyFoodBlackMarketCost;
        public SoldierUpkeep totalArmiesUpkeep = new SoldierUpkeep();
        public int embassyCount = 0;

        public TradeTemplate tradeTemplate = new TradeTemplate();
        public WorkTemplate workTemplate = new WorkTemplate();
        public CityEconomyData citiesEconomy;
        public int CityTradeExport = 0;
        public int CityTradeImport = 0;

        public int CityTradeExportCounting = 0;
        public int CityTradeImportCounting = 0;

        //public int CityFoodProduction = 0;
        //public int CityFoodSpending = 0;
        public int CitySoldResources = 0;

        public int resourceComponentStartIndex;
        //SoldierUpkeep totalArmiesUpkeep = new SoldierUpkeep();
        public int WorkForceInCityCount()
        { 
            return totalWorkForce / CityHallSetup.HeadCityStartMaxWorkForce;
        }
        public bool craftOnFullStockProperty(object tag, bool set, bool value)
        {
            WorkPriorityType work = (WorkPriorityType)tag;

            ref var prio = ref workTemplate.GetRefWorkPriority(work);

            if (set)
            {
                prio.waitForStockpile = value;
            }
            return prio.waitForStockpile;
        }

        /// <summary>
        /// To measure the strength a faction could muster
        /// </summary>
        /// <returns></returns>
        public float PotensialMilitaryStrength()
        {
            return militaryStrength + totalWorkForce / DssConst.SoldierGroup_DefaultCount;
        }

        //public long GoldSecDiff()
        //{
        //    return storeMoney.GetGold() - previuosMoney.GetGold();
        //}

        public void resourceTab(LocalPlayer player, RichBoxContent content)
        {
            //if (player.resourcesSubTab > ResourcesSubTab.Overview_Armor)
            //{
            //    player.resourcesSubTab = 0;
            //}
            player.resourcesSubTab.managementType = ResourceManagementType.Overview;

            content.newLine();
            for (ResourceGroupType resourceGroup = 0; resourceGroup < ResourceGroupType.Mint; resourceGroup++)//ResourcesSubTab resourcesSubTab = 0; resourcesSubTab <= ResourcesSubTab.Overview_Armor; ++resourcesSubTab)
            {
                IconName.Tab(resourceGroup, out SpriteName groupIcon, out string groupName);
                var subTab = new ArtButton(player.resourcesSubTab.resourceGroup == resourceGroup? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected, 
                    new List<AbsRichBoxMember> { new RbImage(groupIcon) },
                    new RbAction1Arg<ResourceGroupType>((ResourceGroupType resourceGroup) =>
                    {
                        player.resourcesSubTab.resourceGroup = resourceGroup;
                    }, resourceGroup, RbSoundType.Tab));

                content.Add(subTab);
            }

            ItemResourceType[] items = ResourceLib.ResourceGroupList(player.resourcesSubTab.resourceGroup);

            
            CircleCounterUp lineCounter = new CircleCounterUp(1, 1);
            foreach (var item in items)
            {
                if (lineCounter.Next_IsReset())
                {
                    content.Add(new RbSeperationLine());
                }
                int itemIndex = ItemPropertyColl.CityIndex(item);
                var resource = DssRef.world.factionResourceOverviews[resourceComponentStartIndex + itemIndex];

                resource.toFactionOverViewMenu(content, item);
            }
        }

        public void stockPileTab(LocalPlayer player, RichBoxContent content)
        {
            player.resourcesSubTab.managementType = ResourceManagementType.Stockpile;

            content.newLine();
            content.h2(DssRef.lang.Resource_Tab_Stockpile, HudLib.TitleColor_Head);
            content.newLine();

            for (ResourceGroupType resourceGroup = 0; resourceGroup < ResourceGroupType.NUM; resourceGroup++)//ResourcesSubTab resourcesSubTab = ResourcesSubTab.Stockpile_Resources; resourcesSubTab <= ResourcesSubTab.Stockpile_Armor; ++resourcesSubTab)
            {
                IconName.Tab(resourceGroup, out var icon, out var name);


                var subTab = new ArtButton(player.resourcesSubTab.resourceGroup == resourceGroup ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected, 
                    new List<AbsRichBoxMember> { new RbImage(icon) },
                    new RbAction1Arg<ResourceGroupType>((ResourceGroupType resourceGroup) =>
                    {
                        player.resourcesSubTab.resourceGroup = resourceGroup;
                    }, resourceGroup, RbSoundType.Tab));

                content.Add(subTab);
            }

            new StockPileMenu(content, null, this).toHud(player, player.resourcesSubTab.resourceGroup);
           
        }

        public void workTab(RichBoxContent content)
        {
            var p = player.GetLocalPlayer();

            p.resourcesSubTab.managementType = ResourceManagementType.WorkPrio;

            content.h2(DssRef.lang.Work_OrderPrioTitle, HudLib.TitleColor_Head);
            content.newLine();
            
            for (ResourceGroupType resourceGroup = 0; resourceGroup < ResourceGroupType.NUM; resourceGroup++)//ResourcesSubTab resourcesSubTab = ResourcesSubTab.Stockpile_Resources; resourcesSubTab <= ResourcesSubTab.Stockpile_Armor; ++resourcesSubTab)
            {
                
                IconName.Tab(resourceGroup, out var icon, out var name);

                var subTab = new ArtButton(p.resourcesSubTab.resourceGroup == resourceGroup ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                    new List<AbsRichBoxMember> { new RbImage(icon) }, 
                    new RbAction1Arg<ResourceGroupType>((ResourceGroupType resourceGroup) =>
                    {
                        p.resourcesSubTab.resourceGroup = resourceGroup;
                    }, resourceGroup, RbSoundType.Tab));

                content.Add(subTab);
            }
            
            content.Add(new RbSeperationLine());
           
            workTemplate.toHud(p, content, p.resourcesSubTab.resourceGroup, this, null);
        }

        public void setWorkPrio(int set, WorkPriorityType priorityType, City city, int? profilePropertyIndex)
        {
            if (profilePropertyIndex.HasValue)
            {
                ref var work = ref DssRef.storage.cityProfileStorage.profiles.SelRef().workProfiles.array[profilePropertyIndex.Value].workPriority;
                work.value = (byte)set;
                work.followFaction = false;
            }
            else if (city != null)
            {
                city.workTemplate.setWorkPrio(priorityType, (byte)set);
            }
            else
            {                
                workTemplate.setWorkPrio(priorityType, (byte)set);
                refreshCityWork();                
            }
        }

        public void refreshCityWork()
        {
            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
            while (citiesC.Next(ref cities, DssRef.world.cities, out City citySel))
            {
                citySel.workTemplate.onFactionChange(citySel, workTemplate, false);
            }
        }

        public void workFollowFactionClick(WorkPriorityType prioType, City city)
        {
            city.workTemplate.followFactionClick(city, prioType, workTemplate);
        }

        public long GetGold(City city)
        {
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                return city.money.GetGold();
            }
            else
            {
                return money.GetGold();
            }
        }

        public bool hasGold(int cost, AbsMapObject mapObj)
        {
            if (cost <= 0)
            {
                return true;
            }

            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                return mapObj.money.GetGold() >= cost;
            }
            else
            {
                return money.GetGold() >= cost;
            }
        }

        public bool hasMoney(Money cost, AbsMapObject mapObj)
        {
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                return mapObj.money >= cost;
            }
            else
            {
                return money >= cost;
            }
        }

        //public ref Money GetRefMoney(AbsMapObject mapObj)
        //{
        //    if (DssRef.storage.ruleset_instance.module_physicalGold)
        //    {
        //        return ref money;
        //    }
        //    else
        //    {
        //        return ref mapObj.money;
        //    }
        //}

        public bool payGold(int cost, bool allowDept, AbsArmy mapObj, EconomySource economySource)
        {
#if DEBUG
            if (player != null && player.IsLocalPlayer() && StartupSettings.EndlessResources)
            {
                return true;
            }
#endif
            bool result;
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            { 
                result = mapObj.money.PayGold(cost, allowDept);    
            }
            else
            {
                result = money.PayGold(cost, allowDept);
            }

            if (result)
            {
                if (mapObj.IsCity())
                {
                    DssRef.world.cityEconomy[mapObj.myIndex * EconomyMinuteStats.COUNT + (int)economySource].addGold(cost);
                }
                else
                {
                    var army = mapObj.GetArmy();
                    if (economySource == EconomySource.ArmyTrade)
                    {
                        army.foodCosts_trade.addGold(cost);
                    }
                    else
                    {
                        army.foodCosts_blackmarket.addGold(cost);
                    }
                }
            }
            return result;
        }

        public bool pay(long copper, bool allowDept, AbsArmy mapObj, EconomySource economySource)
        {
#if DEBUG
            if (player != null && player.IsLocalPlayer() && StartupSettings.EndlessResources)
            {
                return true;
            }
#endif
            bool result;
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                result = mapObj.money.pay(copper, allowDept);
            }
            else
            {
                result = money.pay(copper, allowDept);
            }

            if (result)
            {
                if (mapObj.IsCity())
                {
                    DssRef.world.cityEconomy[mapObj.myIndex * EconomyMinuteStats.COUNT + (int)economySource].addGold(copper);
                }
                else
                {
                    var army = mapObj.GetArmy();
                    if (economySource == EconomySource.ArmyTrade)
                    {
                        army.foodCosts_trade.addGold(copper);
                    }
                    else
                    {
                        army.foodCosts_blackmarket.addGold(copper);
                    }
                }
            }
            return result;
        }

        public int payGold_MuchAsPossible(int cost, City city, EconomySource economySource)
        {
            int payed;
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                payed = (int)city.money.payGold_MuchAsPossible(cost);
            }
            else
            {
                payed = (int)money.payGold_MuchAsPossible(cost);
            }
            DssRef.world.cityEconomy[city.myIndex * EconomyMinuteStats.COUNT + (int)economySource].addGold(payed);
            return payed;
        }


        public void addGold(long value, City city, EconomySource economySource)
        {
            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                city.money.AddGold(value);
            }
            else
            { 
                money.AddGold(value);
            }
            DssRef.world.cityEconomy[city.myIndex * EconomyMinuteStats.COUNT + (int)economySource].addGold(value);
        }

        public void addGold_factionWide(int value)
        {   
            money.AddGold(value);
            int cityCount = cities.Count;
            if (cityCount > 0)
            {
                int perCity = value / cityCount;

                SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                while (citiesC.Next(ref cities, DssRef.world.cities, out City citySel))
                {
                    citySel.money.AddGold(perCity);
                }
            }           
        }

        

        public void resources_updateAsynch(float oneSecondUpdate, bool oneMinute, out float citiesMilitaryStrenght)
        {
            int workForceCount = 0;
            
            CityEconomyData newCitiesEconomy = new CityEconomyData();
            float soldResources = 0;
            citiesMilitaryStrenght = 0;
            int soldierSupplyBuildings = 0;

            SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
            while (citiesC.Next(ref cities, DssRef.world.cities, out City citySel))
            {
                CityEconomyData data = new CityEconomyData(citySel);
                newCitiesEconomy.Add(data);
                workForceCount += citySel.workForce.amount;
                
                soldResources += citySel.soldResources.displayValue_perMinute;
                citiesMilitaryStrenght += citySel.strengthValue;
                soldierSupplyBuildings += citySel.buildingStructure.SoldiersQuarter_Small_count * DssConst.SoldiersQuarter_Small_Supply + 
                    citySel.buildingStructure.SoldiersQuarter_Large_count * DssConst.SoldiersQuarter_Large_Supply;
            }
            ArmySupply = soldierSupplyBuildings;
            totalWorkForce = workForceCount;
            citiesEconomy = newCitiesEconomy;

            CitySoldResources = Convert.ToInt32(soldResources);

            float foodImport = 0;
            float foodBlackMarket = 0;

            bool casual = player != null && player.profile.casualControls;
            SoldierUpkeep _totalArmiesUpkeep = new SoldierUpkeep();
            var armiesC = armies.counter();
            while (armiesC.Next())
            {
                

                bool missingUpkeep = false;
                SoldierUpkeep armyUpkeep = new SoldierUpkeep();
                float moneyCarry = 0;

                var groups = armiesC.sel.groups.counter();
                while (groups.Next())
                {
                    groups.sel.Upkeep(casual, ref armyUpkeep, ref moneyCarry);
                }
                
                armiesC.sel.goldCarryCapacity = Convert.ToInt32(moneyCarry);
                armiesC.sel.totalUpkeep = armyUpkeep;
                _totalArmiesUpkeep += armyUpkeep;


                if (oneMinute)
                {
                    //float copperUpkeep = armyUpkeep.copper;
                    
                    //money.PayUpkeep(copperUpkeep, true);
                    this.pay((long)armyUpkeep.copper, DssRef.storage.ruleset_instance.module_deptAndDeserters, 
                        armiesC.sel, EconomySource.ArmyUpkeep);

                    if (DssRef.storage.ruleset_instance.module_foodAndWater && !casual)
                    {
                        armiesC.sel.food -= armyUpkeep.food;
                        if (armiesC.sel.food < 0 && armiesC.sel.conservedFood > 0)
                        {
                            float rest = lib.SmallestValue(armiesC.sel.conservedFood, -armiesC.sel.food);
                            armiesC.sel.conservedFood -= rest;
                            armiesC.sel.food += rest;
                        }

                        if (armiesC.sel.food < -armyUpkeep.food * 60)
                        {
                            armiesC.sel.foodMarketCheck();
                            if (hasDeserters)
                            {
                                missingUpkeep = true;
                            }
                            else
                            {
                                armiesC.sel.setMaxFood();
                            }
                        }
                    }
                }

                if (oneSecondUpdate > 0)
                {
                    if (missingUpkeep)
                    {
                        armiesC.sel.missingUpkeepSeconds++;
                        if (DssRef.storage.ruleset_instance.module_deptAndDeserters &&
                            armiesC.sel.missingUpkeepSeconds > 20)
                        {
                            Ref.update.AddSyncAction(new SyncAction(armiesC.sel.hungerDeserters));
                        }
                    }
                    else
                    {
                        armiesC.sel.missingUpkeepSeconds = 0;
                    }
                }
            }
            
            armyFoodImportCost = Convert.ToInt32(foodImport);
            armyFoodBlackMarketCost = Convert.ToInt32(foodBlackMarket);

            totalArmiesUpkeep = _totalArmiesUpkeep;
        }

        public ref GroupedResource GetRefResourceOverview(ItemResourceType item)
        {
            int itemIndex = ItemPropertyColl.CityIndex(item);
            return ref DssRef.world.factionResourceOverviews[resourceComponentStartIndex + itemIndex];
        }

        public GroupedResource GetResourceOverview(ItemResourceType item)
        {
            int itemIndex = ItemPropertyColl.CityIndex(item);
            return DssRef.world.factionResourceOverviews[resourceComponentStartIndex + itemIndex];
        }

        int resourceMinuteUpdates = 0;

        public void resourceOverviewOneMinuteUpdate()
        {
            resourceMinuteUpdates++;            
        }
        
        public void updateResourceOverview_async()
        {
            if (resourceMinuteUpdates > 0)
            {
                resourceMinuteUpdates--;
                
                int end = resourceComponentStartIndex + CityResourceIndex.COUNT;

                if (end > DssRef.world.factionResourceOverviews.Length)
                {
                    return;
                }

                for (int itemIx = resourceComponentStartIndex; itemIx < end; itemIx++)
                {
                    DssRef.world.factionResourceOverviews[itemIx].clearFactionOverView();
                }

                SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                while (citiesC.Next(ref cities))
                {
                    int start = citiesC.sel * CityResourceIndex.COUNT;

                    if (start + CityResourceIndex.COUNT > DssRef.world.factionResourceOverviews.Length)
                    {
                        continue;
                    }

                    for (int index = 0; index < CityResourceIndex.COUNT; index++)
                    {
                        ref var cityResource = ref DssRef.world.cityResouces[start + index];
                        cityResource.changeRate.oneMinuteUpdate();

                        ref var factionOverview = ref DssRef.world.factionResourceOverviews[resourceComponentStartIndex + index];
                        factionOverview.amount += cityResource.amount;
                        factionOverview.changeRate.prevConsumed += cityResource.changeRate.prevConsumed;
                        factionOverview.changeRate.prevProduced += cityResource.changeRate.prevProduced;
                    }
                }

            }

            
        }
    }
}
