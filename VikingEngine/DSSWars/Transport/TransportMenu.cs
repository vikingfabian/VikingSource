using Sentry.Extensibility;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Delivery;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Interface.Component;
using VikingEngine.DSSWars.Interface.MapObjMenu;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportMenuSelection
    {
        public PCity pCity = PCity.Empty;
        public int route = -1;
        public StructListId node = StructListId.Empty;
        public TransportNodeSetting nodeSetting = TransportNodeSetting.None;
        public TransportMenuSelection(PCity pCity)
        {
            this.pCity = pCity;
        }
       
    }

    enum TransportNodeSetting
    { 
        None,
        Resource,
        City,


    }

    class TransportMenu
    {
        City city;
        LocalPlayer player;
        ProgressQue que = new ProgressQue();
        void queClick(int length)
        {
            city.transportRoutes.Array[player.transportSel.route].que = length;
        }
        public void ToHud(City city, LocalPlayer player, RichBoxContent content)
        {
            this.city = city;
            this.player = player;

            if (player.transportSel.pCity != city.Pointer())
            {
                player.transportSel = new TransportMenuSelection(city.Pointer());
            }

            capacityDisplay(city.LocalTransportCapacity, SpriteName.WarsBuild_Postal);
            capacityDisplay(city.MerchantTransportCapacity, SpriteName.WarsBuild_Recruitment);

            void capacityDisplay(int capacity, SpriteName icon)
            {
                HudLib.BulletSeperationPoint(content);
                content.icontext_line(icon, capacity.ToString());
                content.space();
            }
            content.newLine();

            content.Add(new ArtButton(player.transportMenuRoutesTab ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                new List<AbsRichBoxMember>{ new RbText("Routes") },
                new RbAction1Arg<bool>((bool selected) =>
                {
                    player.transportMenuRoutesTab = selected;
                }, true, RbSoundType.Tab)));
            content.Add(new ArtButton(!player.transportMenuRoutesTab ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                new List<AbsRichBoxMember> { new RbText("Workers") },
                new RbAction1Arg<bool>((bool selected) =>
                {
                    player.transportMenuRoutesTab = selected;
                }, false, RbSoundType.Tab)));

            content.halfParagraph();
            if (player.transportMenuRoutesTab)
            {
                RoutesTab(content);
            }
            else
            {
                WorkersTab(content);
            }
        }
        void WorkersTab(RichBoxContent content)
        {
            for (int i = 0; i < city.transportWorkers.Count; ++i)
            {
                var worker = city.transportWorkers[i];

                RichBoxContent buttonContent = new RichBoxContent();
                buttonContent.Add(new RbImage(worker.tier == DeliveryTier.LocalTransport ? SpriteName.WarsBuild_Postal : SpriteName.WarsBuild_Recruitment));
                buttonContent.hspace();
                buttonContent.Add(new RbText("Worker"));
                buttonContent.hspace();
                buttonContent.Add(new RbText(i.ToString(), HudLib.SecondaryTextColor));

                buttonContent.space();
                buttonContent.Add(new RbText(worker.state.ToString(), HudLib.InfoYellow_Dark));

                content.newLine();
                content.Add(new ArtButton(RbButtonStyle.HoverArea, buttonContent, null));
            }
        }
        void RoutesTab(RichBoxContent content)
        {
            if (city.transportRoutes.InBound_List(player.transportSel.route))
            {
                //SELECTED
                TransportRoute currentRoute = city.transportRoutes.Array[player.transportSel.route];

                switch (player.transportSel.nodeSetting)
                {
                    default:
                        
                        HudLib.buildingMenuTitle(content, SpriteName.WarsDelivery, "Transport route", 0,
                            player.transportSel.route, city.transportRoutes.Count,
                            () => { player.transportSel.route = -1; },
                            (int next) =>
                            {
                                player.transportSel.route = Bound.SetRollover(player.transportSel.route + next, 0, city.transportRoutes.Count - 1);
                            });

                        HudLib.Label(content, ".Weight capacity");
                        content.newLine();
                        RbDragButton.RbDragButtonGroup(content, new List<float> { 4, 16, 128 }, new DragButtonSettings(1, 1024, 1),
                            getSetWeightCapacity, true);
                      
                        var loop = currentRoute.nodes.LoopBegin();
                        while (currentRoute.nodes.LoopNext(DssRef.world.transportNodes, ref loop, out var item))
                        {
                            NodeToHud(item, loop.itemId, content);
                        }

                        int maxNodes = 3;
                        if (currentRoute.nodes.Count < maxNodes)
                        {
                            content.newParagraph();
                            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText("Add transport node") },
                                new RbAction(() =>
                                {
                                    currentRoute.nodes.Add(ref DssRef.world.transportNodes, new TransportRouteNode());
                                    city.transportRoutes.Array[player.transportSel.route] = currentRoute;
                                })));
                        }

                        //QUEUE
                        if (currentRoute.approvedRoute(city.Pointer(), out var error))
                        {
                            content.newParagraph();
                            que.labelToHud(content);
                            que.buttonsToHud(player, content, queClick, currentRoute.que, 4, true);

                        }
                        else
                        {
                            content.icontext(HudLib.NotAvailableIcon, "Incomplete route", HudLib.NotAvailableColor);
                            if (error == RouteError.MustGoHome)
                            {
                                content.icontext(HudLib.NotAvailableIcon, "Routes must return home", HudLib.NotAvailableColor);
                            }
                        }

                        int getSetWeightCapacity(object tag, bool set, int value)
                        {
                            if (set)
                            {
                                city.transportRoutes.Array[player.transportSel.route].SendCapacity = value;
                            }
                            return city.transportRoutes.Array[player.transportSel.route].SendCapacity;
                        }
                        break;
                    case TransportNodeSetting.Resource:
                        PickResourceToHud(content); 
                        break;
                    case TransportNodeSetting.City:
                        PickCityToHud(content); 
                        break;

                }
            }
            else
            {
                
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                        new RbText(string.Format( DssRef.lang.Hud_AddX, "transport route")),
                    }, new RbAction(() =>
                    {
                        player.transportSel.route = city.transportRoutes.Count;
                        city.transportRoutes.Add(new TransportRoute(city.Pointer()));
                    })));

                content.newParagraph();

                if (city.transportRoutes.Count == 0)
                {
                    content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
                    
                }
                else
                {
                    

                    //LIST ALL
                    for (int i = 0; i < city.transportRoutes.Count; ++i)
                    {
                        TransportRoute currentItem = city.transportRoutes.Array[i];
                        content.newLine();
                        var buttonContent = new RichBoxContent();
                        buttonContent.space();
                        buttonContent.Add(new RbText($"{TextLib.LargeNumber(currentItem.CurrentSentCapacity)}/{TextLib.LargeNumber(currentItem.SendCapacity)}"));
                        content.Add(new ArtButton(RbButtonStyle.Primary, buttonContent,
                            new RbAction1Arg<int>(selectClick, i, RbSoundType.Default)));
                    }

                    void selectClick(int index)
                    {
                        player.transportSel.route = index;
                    }
                }
            }

           
        }

        public void NodeToHud(TransportRouteNode routeNode, StructListId id, RichBoxContent content)
        {
            content.newParagraph();

            IconName.Item(routeNode.resourceType, out SpriteName itemIcon, out string itemName);
            HudLib.Label(content, DssRef.lang.Resource);
            content.space();
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                new RbImage(itemIcon),
                new RbSpace(0.5f),
                new RbText(itemName)
            }, new RbAction(() => {
                player.transportSel.node = id;
                player.transportSel.nodeSetting = TransportNodeSetting.Resource; })));


            HudLib.Label(content, DssRef.lang.Hud_RecieveingCity);
            content.space();
            RichBoxContent buttonContent = new RichBoxContent();
            cityButton(routeNode.toCity, buttonContent);
            content.Add(new ArtButton(RbButtonStyle.Primary,
                buttonContent, 
                new RbAction(() => {
                player.transportSel.node = id;
                player.transportSel.nodeSetting = TransportNodeSetting.City; })));

            content.Add(new RbSeperationLine());
        }

        public void PickResourceToHud(RichBoxContent content)
        {
            DssRef.world.transportNodes.TryGet(player.transportSel.node, out var routeNode);

            for (ResourceGroupType resourceGroup = 0; resourceGroup < ResourceGroupType.Mint; resourceGroup++)
            {
                var tabContent = new RichBoxContent();
                //string text = null;
                switch (resourceGroup)
                {
                    case ResourceGroupType.Resources:
                        tabContent.Add(new RbText(DssRef.lang.Hud_category));
                        tabContent.space();
                        tabContent.Add(new RbImage(SpriteName.WarsResource_Wood));
                        break;

                    case ResourceGroupType.Metals:
                        tabContent.Add(new RbImage(SpriteName.WarsResource_Iron));
                        break;
                    case ResourceGroupType.Weapons:
                        tabContent.Add(new RbImage(SpriteName.WarsResource_Sword));
                        break;

                    case ResourceGroupType.Projectile:
                        tabContent.Add(new RbImage(SpriteName.WarsResource_Bow));
                        break;

                    case ResourceGroupType.Armor:
                        tabContent.Add(new RbImage(SpriteName.cmdMailArmor));
                        break;

                    case ResourceGroupType.Animals:
                        tabContent.Add(new RbImage(SpriteName.WarsResource_Pig));
                        break;
                }
                var subTab = new ArtButton(player.resourcesSubTab.resourceGroup == resourceGroup ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                    tabContent,
                    new RbAction1Arg<ResourceGroupType>((ResourceGroupType resourcesSubTab) =>
                    {
                        player.resourcesSubTab.resourceGroup = resourcesSubTab;
                    }, resourceGroup, RbSoundType.Tab));

                //subTab.setGroupSelectionColor(HudLib.RbSettings, player.resourcesSubTab == resourcesSubTab);
                content.Add(subTab);
                //content.space();
            }
            //AUTO RESOURCE
            {
                content.space();
                var tabContent = new RichBoxContent();
                tabContent.Add(new RbImage(SpriteName.AutomationGearIcon));

                var subTab = new ArtToggle(routeNode.resourceType == ItemResourceType.AutomatedItem, tabContent,
                    new RbAction1Arg<ResourceGroupType>((ResourceGroupType resourcesSubTab) =>
                    {
                        player.resourcesSubTab.resourceGroup = resourcesSubTab;
                        itemClick(ItemResourceType.AutomatedItem);

                    }, ResourceGroupType.Auto, RbSoundType.Tab),
                    new RbTooltip((RichBoxContent content, object tag) =>
                    {
                        //RichBoxContent content = new RichBoxContent();

                        content.h2(DssRef.lang.Automation_Title);
                        content.text(DssRef.lang.Delivery_AutoResourceDescription).overrideColor = HudLib.InfoYellow_Light;

                        //player.hud.tooltip.create(player, content, true);
                    }));
                //subTab.setGroupSelectionColor(HudLib.RbSettings, player.resourcesSubTab == ResourcesSubTab.Auto);
                content.Add(subTab);
                content.space();
            }

            if (player.resourcesSubTab.resourceGroup != ResourceGroupType.Auto)
            {

                content.Add(new RichBoxScale(1.6f));
                content.newLine();
                ItemResourceType[] resourceTypes = ResourceLib.ResourceGroupList(player.resourcesSubTab.resourceGroup);

                foreach (var item in resourceTypes)
                {
                    IconName.Item(item, out SpriteName itemIcon, out string itemName);

                    var button = new ArtToggle(item == routeNode.resourceType, new List<AbsRichBoxMember>{
                                new RbImage(itemIcon)
                            },
                    new RbAction1Arg<ItemResourceType>(itemClick, item, RbSoundType.Option),
                    new RbTooltip((RichBoxContent content, object tag) =>
                    {
                        //RichBoxContent content = new RichBoxContent();

                        content.h2(DssRef.lang.Hud_ThisCity).overrideColor = HudLib.TitleColor_Label;
                        bool reachedBuffer = false;
                        //bool safeGuard = city.foodSafeGuardIsActive(item);

                        city.GetGroupedResource(item).toMenu(content, item, ref reachedBuffer);

                        if (routeNode.toCity.HasValue() && !routeNode.toCity.IsAuto())
                        {
                            content.newParagraph();
                            content.h2(DssRef.lang.Hud_RecieveingCity).overrideColor = HudLib.TitleColor_Label;
                            routeNode.toCity.City().GetGroupedResource(item).toMenu(content, item, ref reachedBuffer);

                        }

                        //player.hud.tooltip.create(player, content, true);
                    }));
                    //button.setGroupSelectionColor(HudLib.RbSettings, item == currentStatus.profile.type);
                    content.Add(button);
                    //content.space();
                }
                content.Add(new RichBoxScale());
                content.newParagraph();
            }
            void itemClick(ItemResourceType item)
            {
                DssRef.world.transportNodes.array[player.transportSel.node.index].resourceType = item;
                player.transportSel.nodeSetting = TransportNodeSetting.None;
                //city.transportQueue.Array[city.selectedTransportQueueItem].type = item;
            }
        }
        public void PickCityToHud(RichBoxContent content)
        {
            DssRef.world.transportNodes.TryGet(player.transportSel.node, out var routeNode);
            int none = 0;
            listCities(city.pfaction.GetFaction(), false, ref none);

            //AUTO CITY
            {

                var button = new ArtToggle(routeNode.toCity.IsAuto(),
                    new List<AbsRichBoxMember>{
                            new RbImage(SpriteName.AutomationGearIcon)
                        },
                        new RbAction1Arg<PCity>(cityClick, PCity.Auto, RbSoundType.Option),
                        new RbTooltip((RichBoxContent content, object tag) =>
                        {
                            content.h2(DssRef.lang.Automation_Title).overrideColor = HudLib.TitleColor_Name;
                            content.text(DssRef.lang.Delivery_AutoReceiver_Description).overrideColor = HudLib.InfoYellow_Light;
                        }));
                content.Add(button);
            }

            /*
             //ALLY CITIES TEMP REMOVE
            content.newLine();
            content.Add(new RbText(DssRef.lang.Diplomacy_RelationType_Ally + ":", HudLib.TitleColor_Label2));
            content.newLine();
            int alliedCities = 0;
            RelationsLoop allies = new RelationsLoop(city.pfaction);
            while (allies.nextAlly())
            {
                if (allies.OtherFaction(out Faction ally))
                {
                    listCities(ally, true, ref alliedCities);
                } 
            }
            if (alliedCities == 0)
            {
                content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
            }
            */
            


            void listCities(Faction faction, bool ally, ref int count)
            {
                SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                while (citiesC.Next(ref faction.cities, DssRef.world.cities, out City citySel))
                {
                    if (citySel != city && city.maptilePos.SideLength(citySel.maptilePos) <= DssConst.DeliveryMaxDistance)
                    {
                        count++;
                        cityOption(citySel);
                        //var buttonContent = new RichBoxContent();
                        //if (ally)
                        //{
                        //    buttonContent.Add(faction.FlagTextureToHud());
                        //}
                        //citySel.Tag.tagToHud(buttonContent);
                        //if (buttonContent.Count > 0)
                        //{
                        //    buttonContent.hspace();
                        //}
                        //buttonContent.Add(new RbText(TextLib.SetMaxLenght(citySel.Name(out _), 12, true), HudLib.TitleColor_Name));
                        //buttonContent.space();
                        //buttonContent.Add(new RbText(citySel.myIndex.ToString(), HudLib.TitleColor_Name_Dark));

                        //var button = new ArtToggle(citySel.myIndex == routeNode.toCity.cityIndex, buttonContent,
                        //    new RbAction1Arg<PCity>(cityClick, citySel.Pointer(), RbSoundType.Option),
                        //    new RbTooltip((RichBoxContent content, object tag) =>
                        //    {
                        //        City toCity = (City)tag;
                        //        content.h2(toCity.Name(out _), HudLib.TitleColor_Name);
                        //        if (ally)
                        //        {
                        //            content.newLine();
                        //            content.Add(faction.FlagTextureToHud());
                        //            content.hspace();
                        //            toCity.ownerToHud(new ObjectHudArgs(null, content, player, false), false);
                        //        }
                        //        TimeLength time = DeliveryProfile.DeliveryTime(city, toCity, 0 /*currentItem.level*/, out float distance);
                        //        content.text(string.Format(DssRef.lang.Delivery_DistanceX, TextLib.OneDecimal(distance)));
                        //        content.text(string.Format(DssRef.lang.Delivery_DeliveryTimeX, time.LongString()));

                        //        if (routeNode.resourceType != ItemResourceType.NONE &&
                        //            routeNode.resourceType != ItemResourceType.AutomatedItem)
                        //        {
                        //            content.newParagraph();
                        //            content.h2(DssRef.lang.Hud_ThisCity).overrideColor = HudLib.TitleColor_Label;
                        //            bool reachedBuffer = false;
                        //            city.GetGroupedResource(routeNode.resourceType).toMenu(content, routeNode.resourceType, ref reachedBuffer);

                        //            content.newParagraph();
                        //            content.h2(DssRef.lang.Hud_RecieveingCity).overrideColor = HudLib.TitleColor_Label;
                        //            toCity.GetGroupedResource(routeNode.resourceType).toMenu(content, routeNode.resourceType, ref reachedBuffer);
                        //        }
                        //    }, citySel));
                        //content.Add(button);
                    }
                }
                content.newLine();
                cityOption(city);

                void cityOption(City citySel)
                {
                    RichBoxContent buttonContent = new RichBoxContent();
                    if (ally)
                    {
                        buttonContent.Add(faction.FlagTextureToHud());
                    }
                    //citySel.Tag.tagToHud(buttonContent);
                    //if (buttonContent.Count > 0)
                    //{
                    //    buttonContent.hspace();
                    //}
                    //if (citySel == city)
                    //{
                    //    buttonContent.Add(new RbText("Return home"));
                    //}
                    //else
                    //{
                    //    buttonContent.Add(new RbText(TextLib.SetMaxLenght(citySel.Name(out _), 12, true), HudLib.TitleColor_Name));
                    //    buttonContent.space();
                    //    buttonContent.Add(new RbText(citySel.myIndex.ToString(), HudLib.TitleColor_Name_Dark));
                    //}
                    cityButton(citySel.Pointer(), buttonContent);

                    var button = new ArtToggle(citySel.myIndex == routeNode.toCity.cityIndex, buttonContent,
                        new RbAction1Arg<PCity>(cityClick, citySel.Pointer(), RbSoundType.Option),
                        new RbTooltip((RichBoxContent content, object tag) =>
                        {
                            City toCity = (City)tag;
                            content.h2(toCity.Name(out _), HudLib.TitleColor_Name);
                            if (ally)
                            {
                                content.newLine();
                                content.Add(faction.FlagTextureToHud());
                                content.hspace();
                                toCity.ownerToHud(new ObjectHudArgs(null, content, player, false), false);
                            }
                            TimeLength time = DeliveryProfile.DeliveryTime(city, toCity, 0 /*currentItem.level*/, out float distance);
                            content.text(string.Format(DssRef.lang.Delivery_DistanceX, TextLib.OneDecimal(distance)));
                            content.text(string.Format(DssRef.lang.Delivery_DeliveryTimeX, time.LongString()));

                            if (routeNode.resourceType != ItemResourceType.NONE &&
                                routeNode.resourceType != ItemResourceType.AutomatedItem)
                            {
                                content.newParagraph();
                                content.h2(DssRef.lang.Hud_ThisCity).overrideColor = HudLib.TitleColor_Label;
                                bool reachedBuffer = false;
                                city.GetGroupedResource(routeNode.resourceType).toMenu(content, routeNode.resourceType, ref reachedBuffer);

                                content.newParagraph();
                                content.h2(DssRef.lang.Hud_RecieveingCity).overrideColor = HudLib.TitleColor_Label;
                                toCity.GetGroupedResource(routeNode.resourceType).toMenu(content, routeNode.resourceType, ref reachedBuffer);
                            }
                        }, citySel));
                    content.Add(button);
                }
                
            }

            void cityClick(PCity pCity)
            {
                DssRef.world.transportNodes.array[player.transportSel.node.index].toCity = pCity;
                player.transportSel.nodeSetting = TransportNodeSetting.None;
                //city.transportQueue.Array[city.selectedTransportQueueItem].toCity = pCity;
            }


            
        }

        
        void cityButton(PCity pcity, RichBoxContent buttonContent)
        {
            if (pcity.IsAuto())
            {
                buttonContent.Add(new RbImage(SpriteName.AutomationGearIcon));
                buttonContent.hspace();
                buttonContent.Add(new RbText(DssRef.lang.Automation_Title));
            }
            else
            {
                City citySel = pcity.City();
                citySel.Tag.tagToHud(buttonContent);
                if (buttonContent.Count > 0)
                {
                    buttonContent.hspace();
                }
                if (citySel == city)
                {
                    buttonContent.Add(new RbText("Return home"));
                }
                else
                {
                    buttonContent.Add(new RbText(TextLib.SetMaxLenght(citySel.Name(out _), 12, true), HudLib.TitleColor_Name));
                    buttonContent.space();
                    buttonContent.Add(new RbText(citySel.myIndex.ToString(), HudLib.SecondaryTextColor));
                }
            }
        }

        
    }
}
