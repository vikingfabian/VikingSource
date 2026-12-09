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
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;

namespace VikingEngine.Core.DSSWars.Transport
{
    class TransportMenu
    {
        City city;
        LocalPlayer player;
        public void ToHud(City city, LocalPlayer player, RichBoxContent content)
        {
            this.city = city;
            this.player = player;

            if (city.transportQueue.InBound_List(city.selectedTransportQueueItem))
            {
                //SELECTED
                TransportQueueItem currentItem = city.transportQueue.Array[city.selectedTransportQueueItem];

                HudLib.buildingMenuTitle(content, SpriteName.NO_IMAGE, "Transport request", 0,
                    city.selectedTransportQueueItem, city.transportQueue.Count,
                    () => { city.selectedTransportQueueItem = -1; },
                    (int next) => {
                        city.selectedTransportQueueItem = Bound.SetRollover(city.selectedTransportQueueItem + next, 0, city.transportQueue.Count - 1);
                    });

                content.newParagraph();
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

                    var subTab = new ArtToggle(currentItem.type == ItemResourceType.AutomatedItem, tabContent,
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

                        var button = new ArtToggle(item == currentItem.type, new List<AbsRichBoxMember>{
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

                            if (currentItem.toCity.HasValue() && !currentItem.toCity.IsAuto())
                            {
                                content.newParagraph();
                                content.h2(DssRef.lang.Hud_RecieveingCity).overrideColor = HudLib.TitleColor_Label;
                                currentItem.toCity.City().GetGroupedResource(item).toMenu(content, item, ref reachedBuffer);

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

                HudLib.Label(content, DssRef.lang.Hud_RecieveingCity);
                content.newLine();

                int none = 0;
                listCities(city.pfaction.GetFaction(), false, ref none);

                //AUTO CITY
                {

                    var button = new ArtToggle(currentItem.toCity.IsAuto(),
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

                HudLib.Label(content, ".Amount");
                content.newLine();
                RbDragButton.RbDragButtonGroup(content, new List<float> { 100, 1000, 10_000 }, new DragButtonSettings(10, 1_00_000, 10),
                    getSetAmount, true);
                if (currentItem.type != ItemResourceType.NUM && currentItem.type != ItemResourceType.AutomatedItem)
                {
                    var itemProp = ItemPropertyColl.Get(currentItem.type);
                    float weight = currentItem.SendAmount * itemProp.weight;
                    HudLib.LabelAndText(content, SpriteName.NO_IMAGE, "Total weight", TextLib.OneDecimal(weight));
                }

                void listCities(Faction faction, bool ally, ref int count)
                {
                    SpottedPointerArrayCounter citiesC = new SpottedPointerArrayCounter();
                    while (citiesC.Next(ref faction.cities, DssRef.world.cities, out City citySel))
                    {
                        if (citySel != city && city.maptilePos.SideLength(citySel.maptilePos) <= DssConst.DeliveryMaxDistance)
                        {
                            count++;
                            var buttonContent = new RichBoxContent();
                            if (ally)
                            {
                                buttonContent.Add(faction.FlagTextureToHud());
                            }
                            citySel.Tag.tagToHud(buttonContent);
                            if (buttonContent.Count > 0)
                            {
                                buttonContent.hspace();
                            }
                            buttonContent.Add(new RbText(TextLib.SetMaxLenght(citySel.Name(out _), 12, true), HudLib.TitleColor_Name));
                            buttonContent.space();
                            buttonContent.Add(new RbText(citySel.myIndex.ToString(), HudLib.TitleColor_Name_Dark));

                            var button = new ArtToggle(citySel.myIndex == currentItem.toCity.cityIndex, buttonContent,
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
                                    TimeLength time = DeliveryProfile.DeliveryTime(city, toCity,0 /*currentItem.level*/, out float distance);
                                    content.text(string.Format(DssRef.lang.Delivery_DistanceX, TextLib.OneDecimal(distance)));
                                    content.text(string.Format(DssRef.lang.Delivery_DeliveryTimeX, time.LongString()));

                                    if (currentItem.type != ItemResourceType.NONE &&
                                        currentItem.type != ItemResourceType.AutomatedItem)
                                    {
                                        content.newParagraph();
                                        content.h2(DssRef.lang.Hud_ThisCity).overrideColor = HudLib.TitleColor_Label;
                                        bool reachedBuffer = false;
                                        city.GetGroupedResource(currentItem.type).toMenu(content, currentItem.type, ref reachedBuffer);

                                        content.newParagraph();
                                        content.h2(DssRef.lang.Hud_RecieveingCity).overrideColor = HudLib.TitleColor_Label;
                                        toCity.GetGroupedResource(currentItem.type).toMenu(content, currentItem.type, ref reachedBuffer);
                                    }
                                }, citySel));
                            content.Add(button);
                        }
                    }
                }



                void itemClick(ItemResourceType item)
                {
                    city.transportQueue.Array[city.selectedTransportQueueItem].type = item;
                }
                void cityClick(PCity pCity)
                {
                    city.transportQueue.Array[city.selectedTransportQueueItem].toCity = pCity;
                }

                int getSetAmount(object tag, bool set, int value)
                {
                    if (set)
                    {
                        city.transportQueue.Array[city.selectedTransportQueueItem].SendAmount = value;
                    }
                    return city.transportQueue.Array[city.selectedTransportQueueItem].SendAmount;
                }
            }
            else
            {
                content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                        new RbText(string.Format( DssRef.lang.Hud_AddX, "transport request")),
                    }, new RbAction(() =>
                    {
                        city.selectedTransportQueueItem = city.transportQueue.Count;
                        city.transportQueue.Add(new TransportQueueItem());
                    })));

                content.newParagraph();

                if (city.transportQueue.Count == 0)
                {
                    content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
                    
                    /*
                    content.newParagraph();
                    content.h2(DssRef.lang.Hud_PurchaseTitle_Requirement, HudLib.TitleColor_Label);

                    Building(BuildAndExpandType.LocalTransport);
                    content.newLine();
                    content.text(DssRef.lang.Hud_RequirementOr);
                    Building(BuildAndExpandType.MerchantTransport);

                    void Building(BuildAndExpandType build)
                    {
                        var opt = BuildLib.Get(build);
                        content.newLine();
                        content.Add(new RbImage(opt.icon));
                        content.space();
                        content.Add(new RbText(opt.name));
                    } 
                    */
                }
                else
                {
                    

                    //LIST ALL
                    for (int i = 0; i < city.transportQueue.Count; ++i)
                    {
                        TransportQueueItem currentItem = city.transportQueue.Array[i];
                        content.newLine();
                        var buttonContent = new RichBoxContent();
                        IconName.Item(currentItem.type, out var itemIcon, out var itemName);
                        buttonContent.Add(new RbImage(itemIcon));
                        buttonContent.space();
                        buttonContent.Add(new RbText($"{TextLib.LargeNumber(currentItem.CurrentSentAmount)}/{TextLib.LargeNumber(currentItem.SendAmount)}"));
                        content.Add(new ArtButton(RbButtonStyle.Primary, buttonContent,
                            new RbAction1Arg<int>(selectClick, i, RbSoundType.Default)));
                    }

                    void selectClick(int index)
                    {
                        city.selectedTransportQueueItem = index;
                    }
                }
            }

           
        }

        
    }
}
