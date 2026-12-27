using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using VikingEngine.Core.DSSWars.Conscript2;
using VikingEngine.Core.DSSWars.Data.Sound;
using VikingEngine.Core.DSSWars.Interface.MapObjMenu;
using VikingEngine.Core.DSSWars.Resource;
using VikingEngine.Core.DSSWars.Transport;
using VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Defence;
using VikingEngine.DSSWars.Delivery;
using VikingEngine.DSSWars.EntityComponent;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.DetailObj.Data;
using VikingEngine.DSSWars.GameState.BattleLab;
using VikingEngine.DSSWars.Interface.HudPinUi;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Players.PlayerControls.Casual;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.Stockpile;
using VikingEngine.DSSWars.Work;
using VikingEngine.DSSWars.XP;
using VikingEngine.Graphics;
using VikingEngine.HUD;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.HUD.RichMenu;
using VikingEngine.ToGG;


namespace VikingEngine.DSSWars.Interface.MapObjMenu
{
    partial class MapObjMenu //CITY MENU
    {
        public static List<MenuTab> CityTabs;
        public static List<MenuTab> CasualTabs = new List<MenuTab> { MenuTab.Info, MenuTab.Casual_Recruit, MenuTab.Casual_Build, MenuTab.Tag };
        //protected LocalPlayer player;
        protected City city;
        
        public static readonly AutomationFocus[] AvailableAutomationFocuses =
        {
            AutomationFocus.NoFocus,
            AutomationFocus.Food,
            AutomationFocus.Grow,
            AutomationFocus.Export,
            AutomationFocus.Military
        };

        public static void InitGame()
        {
            CityTabs = new List<MenuTab>() {
                MenuTab.Info, MenuTab.Resources, MenuTab.BlackMarket,
                MenuTab.Build, MenuTab.Delivery, MenuTab.Conscript, MenuTab.Reassign, 
                MenuTab.Defence, 
                MenuTab.Progress,
                MenuTab.Tag};

            if (DssRef.difficulty.setting_gameMode == GameModeMainType.Spectator)
            {
                CityTabs.Insert(1, MenuTab.God_Recruit);
            }
            //else
            //{
            //    CityTabs.Add(MenuTab.Help);
            //}
        }

        public MapObjMenu(LocalPlayer player, City city, RichMenu menu, RichBoxContent content, out RichBoxContent secondMenuContent)
        {
            this.player = player;
            this.city = city;
            //this.menu = menu;
            mapObj = city;
            secondMenuContent = null;

            if (DssRef.storage.ruleset_instance.module_physicalGold)
            {
                content.newLine();
                content.Add(new RbImage(SpriteName.rtsMoney));
                content.space();
                content.Add(new RbText(DssRef.lang.ResourceType_Gold + ": " + TextLib.LargeNumber(city.money.GetGold()),  HudLib.NegativeRed(city.money.GetGold())));
                content.Add(new RbNewLine());
            }

            content.newLine();

            if (city.automateCity && !player.profile.casualControls) 
            {
                cityInfoPage(city, false, player, menu, content);
            }
            else
            {
                int tabSel = 0;

                var tabs = new List<ArtTabMember>((int)MenuTab.NUM_NONE);

                List<MenuTab> availableTabs = player.AvailableCityTabs();
                for (int i = 0; i < availableTabs.Count; ++i)
                {
                    var text = new RbText(LangLib.Tab(availableTabs[i], out string description, out var tabColor));

                    if (tabColor == null)
                    {
                        text.overrideColor = HudLib.RbSettings.tabSelected.Color;
                    }
                    else
                    {
                        text.overrideColor = tabColor;
                    }

                    AbsRbAction enter = null;
                    if (description != null)
                    {
                        enter = new RbAction(() =>
                        {
                            RichBoxContent content = new RichBoxContent();
                            content.text(description).overrideColor = HudLib.InfoYellow_Light;

                            player.hud.tooltip.create(player, content, true);
                        }, RbSoundType.NUM_NONE);
                    }

                    tabs.Add(new ArtTabMember(new List<AbsRichBoxMember>
                    {
                        text
                    }, enter));

                    if (availableTabs[i] == player.cityTab)
                    {
                        tabSel = i;
                    }
                }

                bool viewControllerTabs = player.gameControls.tabFocusColor(Players.PlayerControls.ControllerTabFocus.CityMenu, out Color focusColor);
                if (viewControllerTabs && player.gameControls.input.Controller_TabLeft.IsActive)
                {
                    content.Add(new RbImage(player.gameControls.input.Controller_TabLeft.Icon) { color = focusColor });
                    content.space(0.5f);
                }
               
                var tabGroup = new ArtTabgroup(tabs, tabSel, player.cityTabClick);
                if (viewControllerTabs && player.gameControls.input.Controller_TabRight.IsActive)
                {
                    tabGroup.endAttach = new List<AbsRichBoxMember> { new RbSpace(0.5f), new RbImage(player.gameControls.input.Controller_TabRight.Icon) { color = focusColor } };
                }
                content.Add(tabGroup);
                content.newLine();

                switch (player.cityTab)
                {
                    case MenuTab.Info:
                        cityInfoPage(city, false, player, menu, content);
                        break;

                    case MenuTab.Resources:
                        resourcesToMenu(content);
                        break;

                    case MenuTab.BlackMarket:
                        MarketTab(content);
                        break;

                    case MenuTab.Conscript:
                        conscriptTab(content);
                        break;

                    case MenuTab.Defence:
                        defenceTab(content);
                        break;

                    case MenuTab.Reassign:
                        ResassignTab(content, out secondMenuContent);
                        break;

                    case MenuTab.Delivery:
                        deliveryTab(content);
                        break;
                                           
                    //case MenuTab.Trade:
                    //    tradeTab(content);
                    //    break;

                    case MenuTab.Build:
                        player.gameControls.build.toHud(player, content, city);
                        break;

                    case MenuTab.Progress:
                        progressTab(content);
                        break;

                    case MenuTab.CessPit:
                        city.cesspitToHud(player, content);
                        break;

                    case MenuTab.Tag:
                        tagsToMenu(content);
                        break;

                    case MenuTab.Help:
                        helpTab(content);
                        break;

                    case MenuTab.God_Recruit:
                        godRecruitTab(content);
                        break;

                    case MenuTab.Casual_Recruit:                        
                        casualRecruitTab(content);
                        break;
                    case MenuTab.Casual_Build:
                        CasualBuild.ToHud(player, content, city);

                        break;
                }
            }
        }

        public static void cityInfoPage(City city, bool minimal, LocalPlayer player, RichMenu menu, RichBoxContent content)
        {
            Faction faction = city.pfaction.GetFaction();
            bool interactive = player.pfaction == city.pfaction;

            if (faction == null)
            {
                //Unclaimed view

                if (!player.profile.casualControls)
                {
                    content.Add(new RbSeperationLine());

                    content.h2(DssRef.lang.Action_PlaceSettlement, HudLib.TitleColor_Head2);

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsCityHall));
                    content.hspace();
                    content.Add(new RbText(DssRef.lang.Tutorial_SelectACity));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsHudTabSelected));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Tutorial_SelectTabX, DssRef.lang.Conscription_Title)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsSettlerAdd));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Tutorial_ClickButton, DssRef.lang.UnitType_Settler)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbImage(SpriteName.WarsMobilityIcon));
                    content.hspace();
                    content.Add(new RbText(string.Format(DssRef.lang.Tutorial_MoveXToY, DssRef.lang.UnitType_Settler, DssRef.lang.UnitType_UnclaimedLand)));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbText(string.Format(DssRef.lang.Language_ItemCount_Colon, DssRef.lang.Tutorial_ClickButton, DssRef.lang.Action_PlaceSettlement)));

                    content.newParagraph();
                    content.Add(new RbSeperationLine());
                    city.waterToHud(content, false);
                    city.terrainStructure.miningOverviewHud(player, content);
                }
            }
            else if (minimal)
            {
                content.Add(new RbImage(SpriteName.WarsWorker));
                content.space(0.5f);
                content.Add(new RbText(TextLib.LargeNumber(city.workForce.amount)));

                if (interactive)
                {
                    content.Add(new RbText("/" + city.HousingCount_Workers.ToString(), HudLib.SecondaryTextColor));
                    if (city.children() == 0)
                    {
                        content.Add(new RbText("!", HudLib.NotAvailableColor));
                    }
                    int warningCount = 0;

                    if (city.WorkerStats_IdleCount >= 10)
                    {
                        HudLib.BulletSeperationPoint(content);
                        content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueIdle));
                        content.hspace();
                        content.Add(new RbText(city.WorkerStats_IdleCount.ToString()));
                        warningCount++;
                    }


                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsStrengthIcon));
                    content.space(0.5f);
                    content.Add(new RbText(TextLib.OneDecimal(city.strengthValue)));

                    content.Add(new RbLockLine(true));
                    {
                        if (DssRef.storage.ruleset_instance.module_foodAndWater)
                        {
                            lowResource(ItemResourceType.Water_G, 1);
                            lowResource(ItemResourceType.Food_G);
                        }
                        lowResource(ItemResourceType.Wood_G);
                        lowResource(ItemResourceType.FineWood_G);
                        lowResource(ItemResourceType.Stone_G);
                        lowResource(ItemResourceType.SkinLinen_G);
                        lowResource(ItemResourceType.Fuel_G);
                        lowResource(ItemResourceType.Iron_G);
                        lowResource(ItemResourceType.ServiceMen, 5);
                    }
                    content.Add(new RbLockLine(false));

                    void lowResource(ItemResourceType resourceType, int low = 10)
                    {
                        var res = city.GetGroupedResource(resourceType);
                        if (res.amount <= low && warningCount < 3)
                        {
                            HudLib.BulletSeperationPoint(content);
                            IconName.Item(resourceType, out var icon, out _);
                            content.Add(new RbImage(icon));
                            content.space(0.5f);
                            content.Add(new RbText(res.amount.ToString(), res.amount <= 0 ? HudLib.NotAvailableColor : null));
                            warningCount++;
                        }
                    }
                }
            }
            else
            {
                if (interactive && !player.profile.casualControls)
                {
                    if (city.automateCity)
                    {
                        content.newParagraph();
                    }
                    else
                    {
                        content.newLine();
                    }

                    if (city.automateCity || player.tutorial == null || player.tutorial.AdvisorMode())
                    {
                        content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsHudIconCityProfile),
                               new RbSpace(0.5f),
                            new RbText("City profile")
                            }, new RbAction2Arg<string, StackOption>(menu.OpenMenu, CityProfileMenu.ProfilesMenu, StackOption.Stack),

                            new RbTooltip_Text("Premade city settings")));
                    }

                    if (city.automateCity)
                    {
                        content.newLine();
                        HudLib.Label(content, DssRef.lang.Automation_AutomationFocus);

                        content.newLine();
                        foreach (var focus in MapObjMenu.AvailableAutomationFocuses)
                        {
                            SpriteName sprite = SpriteName.NO_IMAGE;
                            string caption = null;
                            switch (focus)
                            {
                                case AutomationFocus.NoFocus:
                                    caption = DssRef.lang.Hud_None;
                                    break;
                                case AutomationFocus.Food:
                                    sprite = SpriteName.WarsResource_Food;
                                    caption = TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Food);
                                    break;
                                case AutomationFocus.Grow:
                                    sprite = SpriteName.WarsBuild_WorkerHuts;
                                    caption = DssRef.lang.Automation_AutomationFocus_Grow;
                                    break;
                                case AutomationFocus.Export:
                                    sprite = SpriteName.WarsBuild_Postal;
                                    caption = DssRef.lang.Automation_AutomationFocus_Export;
                                    break;
                                case AutomationFocus.Military:
                                    sprite = SpriteName.WarsBuild_Barracks;
                                    caption = DssRef.lang.Automation_AutomationFocus_War;
                                    break;
                            }

                            var buttonContent = new List<AbsRichBoxMember>(3);
                            if (sprite != SpriteName.NO_IMAGE)
                            {
                                buttonContent.Add(new RbImage(sprite));
                                buttonContent.Add(new RbSpace(0.5f));
                            }
                            buttonContent.Add(new RbText(caption));

                            var button = new ArtOption(city.automationFocus == focus,
                                buttonContent,
                                new RbAction(() =>
                                {
                                    city.automationFocus = focus;
                                    city.nextAutoConscriptTime.setTimeFromNow(DssConst.TrainingTimeSec_Basic);
                                }, RbSoundType.Option),
                                new RbTooltip(automationToolTip, focus));

                            content.Add(button);
                        }

                        switch (city.automationFocus)
                        {
                            case AutomationFocus.Export:
                                content.newParagraph();
                                HudLib.Label(content, DssRef.lang.Automation_AutomationFocus_Export);
                                content.newLine();
                                for (ExportAutoType type = 0; type < ExportAutoType.NUM; type++)
                                {

                                    var optionContent = new List<AbsRichBoxMember>(4);
                                    if (type == ExportAutoType.Resources)
                                    {
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_RawFood));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Wood));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Stone));
                                        optionContent.Add(new RbSpace());
                                        optionContent.Add(new RbText(DssRef.lang.WarsResourceGroup_Resources, HudLib.SubOptionTextColor));
                                    }
                                    else
                                    {
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Bow));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_Sword));
                                        optionContent.Add(new RbImage(SpriteName.WarsResource_PaddedArmor));
                                        optionContent.Add(new RbSpace());
                                        optionContent.Add(new RbText(DssRef.lang.WarsResourceGroup_Weapons, HudLib.SubOptionTextColor));
                                    }

                                    var button = new ArtOption(type == city.exportAutoType,
                                       optionContent,
                                       new RbAction1Arg<ExportAutoType>((ExportAutoType type) =>
                                       {
                                           city.exportAutoType = type;
                                       }, type, RbSoundType.Option), null);

                                    content.Add(button);
                                }
                                break;
                            case AutomationFocus.Military:
                                content.newParagraph();

                                armyTypeOption(SpriteName.WarsSoldierMan, DssRef.lang.Hud_Mixed, ArmyType.Mix);
                                armyTypeOption(SpriteName.WarsArmy, DssRef.lang.Conscript_Soldiers_ArmyType, ArmyType.ArmyMen);
                                armyTypeOption(SpriteName.WarsGuard, DssRef.lang.Conscript_Soldiers_GuardType, ArmyType.CityGuard);


                                void armyTypeOption(SpriteName sprite, string caption, ArmyType armyType)
                                {
                                    content.Add(new ArtOption(city.warAutoArmyType == armyType,
                                        new List<AbsRichBoxMember> {
                                        new RbImage(sprite),
                                        new RbSpace(0.5f),
                                        new RbText(caption) },
                                        new RbAction1Arg<ArmyType>((ArmyType selected)=> { city.warAutoArmyType = selected; }, armyType, RbSoundType.Option)));
                                }
                                

                                HudLib.Label(content, DssRef.lang.CityAutomation_SoldierQuality);
                                content.newLine();
                                for (WarAutoQuality quality = 0; quality < WarAutoQuality.NUM; quality++)
                                {
                                    string caption;
                                    switch (quality)
                                    {
                                        default:
                                            caption = DssRef.lang.Hud_Low;
                                            break;
                                        case WarAutoQuality.Medium:
                                            caption = DssRef.lang.Hud_Medium;
                                            break;
                                        case WarAutoQuality.High:
                                            caption = DssRef.lang.Hud_High;
                                            break;
                                    }

                                    var button = new ArtOption(quality == city.warAutoQuality,
                                       new List<AbsRichBoxMember>
                                       {
                                            new RbText(caption, HudLib.SubOptionTextColor),
                                       },
                                       new RbAction1Arg<WarAutoQuality>((WarAutoQuality quality) =>
                                       {
                                           city.warAutoQuality = quality;
                                       }, quality, RbSoundType.Option), new RbTooltip(AutoConscriptLib.autoWarQualityToolTip, quality));

                                    content.Add(button);
                                }
                                content.newParagraph();
                                HudLib.Label(content, DssRef.lang.CityAutomation_SoldierWeaponType);
                                content.newLine();
                                for (WarAutoWeaponType weaponType = 0; weaponType < WarAutoWeaponType.NUM; weaponType++)
                                {
                                    string caption;
                                    SpriteName icon;
                                    switch (weaponType)
                                    {
                                        default:
                                            icon = SpriteName.NO_IMAGE;
                                            caption = DssRef.lang.WarsResourceGroup_AllWeaponTypes;
                                            break;
                                        case WarAutoWeaponType.Melee:
                                            icon = SpriteName.WarsResource_Sword;
                                            caption = DssRef.lang.WarsResourceGroup_MeleeHandWeapons;
                                            break;
                                        case WarAutoWeaponType.Ranged:
                                            icon = SpriteName.WarsResource_Bow;
                                            caption = DssRef.lang.WarsResourceGroup_RangedHandWeapons;
                                            break;
                                        case WarAutoWeaponType.Warmachine:
                                            icon = SpriteName.WarsResource_Ballista;
                                            caption = DssRef.lang.WarsResourceGroup_Warmachines;
                                            break;
                                    }

                                    List<AbsRichBoxMember> buttonContent = new List<AbsRichBoxMember>(3);
                                    if (icon != SpriteName.NO_IMAGE)
                                    {
                                        buttonContent.Add(new RbImage(icon));
                                        buttonContent.Add(new RbSpace(0.5f));
                                    }
                                    buttonContent.Add(new RbText(caption, HudLib.SubOptionTextColor));

                                    var button = new ArtOption(weaponType == city.warAutoWeaponType,
                                       buttonContent,
                                       new RbAction1Arg<WarAutoWeaponType>((WarAutoWeaponType weaponType) =>
                                       {
                                           city.warAutoWeaponType = weaponType;
                                       }, weaponType, RbSoundType.Option));

                                    content.Add(button);
                                }

                                break;
                        }

                        content.Add(new RbSeperationLine());

                    }
                }

                if (interactive)
                {

                    HudLib.LabelAndText(content, SpriteName.WarsWorkerAdd, DssRef.lang.ResourceType_Children, city.children().ToString());
                    content.space();
                    if (interactive)
                    {
                        HudLib.InfoButton(content, new RbTooltip(city.childrenTooltip, city));
                    }

                    HudLib.LabelAndText(content, SpriteName.WarsUnitIcon_Immigrant, DssRef.lang.Hud_Immigrants, city.immigrants.Int().ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_Tent));
                    content.space();
                    content.Add(new RbText(city.buildingStructure.ImmigrationTent_count.ToString()));
                    content.space();
                    if (interactive)
                    {
                        HudLib.InfoButton(content, new RbTooltip(city.immigrantsTooltip, city));
                    }
                }

                HudLib.LabelAndText(content, SpriteName.WarsWorker, DssRef.lang.ResourceType_Workers, city.workForce.amount.ToString());
                content.Add(new RbTab(0.4f));
                content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                content.space();
                content.Add(new RbImage(SpriteName.WarsBuild_WorkerHuts));
                content.space();
                content.Add(new RbText(city.HousingCount_Workers.ToString()));
                content.space();
                HudLib.InfoButton(content, new RbTooltip(city.workerTooltip));


                HudLib.LabelAndText(content, SpriteName.WarsGuard, DssRef.lang.Hud_GuardCount, city.soldiersCount.ToString());

                if (!player.profile.casualControls)
                {
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_GuardOffice));
                    content.space();
                    content.Add(new RbText(city.HousingCount_Guard.ToString()));
                }

                if (!player.profile.casualControls)
                {
                    HudLib.LabelAndText(content, SpriteName.WarsServiceMen, DssRef.lang.ResourceType_ServiceMen, city.freeServiceMen.amount.ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsServiceMenTotal));
                    content.space();
                    content.Add(new RbText(city.TotalServiceMen().ToString()));


                    HudLib.LabelAndText(content, SpriteName.WarsNobelman, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_NobelMen), city.freeNobelMen.amount.ToString());
                    content.Add(new RbTab(0.4f));
                    content.Add(new RbImage(SpriteName.warsBulletSeperationPoint));
                    content.space();
                    content.Add(new RbImage(SpriteName.WarsBuild_Nobelhouse));
                    content.space();
                    content.Add(new RbText(city.HousingCount_NobelMen.ToString()));
                }

                CityEconomyData cityEconomy = new CityEconomyData(city);
                HudLib.LabelAndText(content, SpriteName.WarsStrengthIcon, DssRef.lang.Hud_StrengthRating, TextLib.OneDecimal(city.strengthValue));


                if (!interactive)
                {
                    content.newLine();
                    ResourceLib.ResourceIconCountDisplay(city, ItemResourceType.Food_G, content);

                }

                if (interactive && !player.profile.casualControls)
                {
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsResource_RawFoodRemove));
                    content.space();                    
                    content.Add(new RbImage(SpriteName.WarsBuild_PigPen));
                    content.space();
                    content.Add(new RbText(DssRef.lang.Economy_AnimalPenUpkeep + ":", HudLib.TitleColor_Label));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsResource_RawFood));
                    content.hspace();
                    content.Add(new RbText(cityEconomy.animalPenUpkeep.rawFood.ToString()));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsResource_RawMeat));
                    content.hspace();
                    content.Add(new RbText(cityEconomy.animalPenUpkeep.meat.ToString()));

                    if (!city.PenUpkeep_IsPayed)
                    {
                        content.space(2);
                        content.Add(new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsResource_FoodEmpty) },
                            null, new RbTooltip((RichBoxContent content, object tag) => {
                                content.h2(DssRef.lang.Message_CannotPayUpkeep, HudLib.NotAvailableColor);
                                content.text(DssRef.lang.Animals_ProductionStop);

                                content.Add(new RbSeperationLine() { thick = true });
                                content.newParagraph();
                                ResourceLib.FullResourceInfo(city.pfaction.GetFaction(), city, ItemResourceType.RawFood_G, content);
                                content.Add(new RbSeperationLine() { thick = true });
                                content.newParagraph();
                                ResourceLib.FullResourceInfo(city.pfaction.GetFaction(), city, ItemResourceType.Meat, content);
                            })));
                    }
                }

                {
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsHammerAdd));
                    content.space();
                    content.Add(new RbText(DssRef.lang.WorkQueue_Title + ":", HudLib.TitleColor_Label));
                    content.hspace();
                    content.Add(new RbText(city.WorkerStats_WorkQueueLength.ToString()));

                    HudLib.BulletSeperationPoint(content);
                    content.Add(new RbImage(SpriteName.WarsWorker));
                    content.hspace();
                    content.Add(new RbText((city.WorkerStats_TotalUnits - city.WorkerStats_IdleCount).ToString()));

                    content.space();

                    content.Add(new RbImage(SpriteName.WarsIcon_WorkQueueIdle));
                    content.hspace();
                    content.Add(new RbText(city.WorkerStats_IdleCount.ToString()));

                    content.space();
                    HudLib.InfoButton(content, new RbTooltip(city.workQueueInfo));
                }

                if (!player.profile.casualControls && city.cityType > CityType.Campsite)
                {
                    city.cultureToHud(player, content, interactive);
                    Data.Biome.biomeToHud(city.cityBiome, player, content, interactive);
                }

                if (!player.profile.casualControls)
                {
                    city.terrainStructure.miningOverviewHud(player, content);
                    //new XP.TechnologyHud(player, city).technologyOverviewHud(content, faction);
                }

                if (!player.profile.casualControls)
                {
                    content.Add(new RbSeperationLine());
                    content.newParagraph();
                    content.h2(DssRef.lang.MenuTab_Economy, HudLib.TitleColor_Head2);                    
                    new EconomyDisplay(player, city).ToHud(player, content);
                    
                }

                city.tradeBetweenPlayers_toHud(player, content);
            }


            void automationToolTip(RichBoxContent content, object tag)
            {
                AutomationFocus focus = (AutomationFocus)tag;
                switch (focus)
                {
                    case AutomationFocus.NoFocus:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_NoFocus_Description, HudLib.InfoYellow_Light));
                        break;

                    case AutomationFocus.Food:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WheatFarms));
                        content.space();
                        content.Add(new RbText(string.Format(DssRef.lang.BuildingType_ResourceFarm, DssRef.lang.Resource_TypeName_Wheat)));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Cook));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Cook));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_CoalPit));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_CoalPit));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsResource_Food));
                        content.space();
                        content.Add(new RbText(DssRef.lang.Resource_TypeName_Food));
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Postal));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Postal));
                        break;

                    case AutomationFocus.Export:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_Postal));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_Postal));
                        
                        break;

                    case AutomationFocus.Military:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_SoldierBarracks));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_SoldierBarracks));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsSoldierIcon));
                        content.space();
                        content.Add(new RbText(DssRef.lang.UnitType_Soldier));

                        break;

                    case AutomationFocus.Grow:
                        content.Add(new RbText(DssRef.lang.Automation_AutomationFocus_WillProduce, HudLib.TitleColor_Label));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WorkerHuts));
                        content.space();
                        content.Add(new RbText(DssRef.lang.BuildingType_WorkerHut));

                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.space();
                        content.Add(new RbImage(SpriteName.WarsBuild_WheatFarms));
                        content.space();
                        content.Add(new RbText(DssRef.lang.Resource_TypeName_Wheat));

                        break;
                }
            }
        }

        void MarketTab(RichBoxContent content)
        {
            for (Interface.MapObjMenu.MarketTab sTab = 0; sTab < Interface.MapObjMenu.MarketTab.NUM; ++sTab)
            {
                var tabContent = new RichBoxContent();
                string description = null;
                //string text = null;
                switch (sTab)
                {
                    case Interface.MapObjMenu.MarketTab.BlackMarket:                       
                        tabContent.Add(new RbText(DssRef.lang.Hud_BlackMarket));
                        break;

                    case Interface.MapObjMenu.MarketTab.Convert:
                        tabContent.Add(new RbText(DssRef.todoLang.Resource_ConvertTitle));
                        break;

                }

                var subTab = new ArtButton(player.marketSubTab == sTab ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected, tabContent,
                    new RbAction1Arg<MarketTab>((MarketTab selected) =>
                    {
                        player.marketSubTab = selected;
                    }, sTab, RbSoundType.Tab), new RbTooltip_Text(description));

                content.Add(subTab);
                //content.space();
            }
            content.newParagraph();

            switch (player.marketSubTab)
            {
                case Interface.MapObjMenu.MarketTab.BlackMarket:
                    BlackMarketResources.ToHud(player, content, city);
                    break;
                case Interface.MapObjMenu.MarketTab.Convert:
                    ResourceQuickConvert.ToMenu(player, city, content);
                    break;
            }


        }

        static readonly int[] RecruitTabCounts = [2, 5, 10, 25];


        void godRecruitTab(RichBoxContent content)
        {
            GodConscript.ToHud(content, addSoldier);

            void addSoldier(int count)
            {
                if (city != null && city.pfaction.TryGetFaction(out _))
                {
                    SoldierConscriptProfile SoldierProfile = new SoldierConscriptProfile()
                    {
                        conscript = BattleLabStorage.Singleton.setup.conscript,
                      
                    };

                    var army = city.recruitToClosestArmy();

                    if (army == null)
                    {
                        army = city.pfaction.GetFaction().NewArmy(city.recruitToTile);
                    }

                    for (int i = 0; i < count; ++i)
                    {
                        new SoldierGroup(army, SoldierProfile, army.position);
                    }

                    army.setAsStartArmy();
                }
            }
        }

        void casualRecruitTab(RichBoxContent content)
        {
            if (city.getCount(CasualBuildType.Barracks) > 0)
            {
            
                buySoldierOption(city.casualCityProfile.guard,  CasualSoldierType.Guard);
                content.newParagraph();
                buySoldierOption(city.casualCityProfile.folkmen, CasualSoldierType.FolkMen);
                buySoldierOption(city.casualCityProfile.shipmen,  CasualSoldierType.Seamen);
                buySoldierOption(city.casualCityProfile.meleeMen, CasualSoldierType.Melee);
                buySoldierOption(city.casualCityProfile.rangedMen, CasualSoldierType.Ranged);
                buySoldierOption(city.casualCityProfile.riderMen, CasualSoldierType.Rider);
                buySoldierOption(city.casualCityProfile.siegeMen, CasualSoldierType.Siege);
                content.newParagraph();
                buySoldierOption(city.casualCityProfile.settler, CasualSoldierType.Settler);

                city.GetCasualProgress().RecruitToHud(player, city, content);
            }
            else
            {
                content.text(DssRef.lang.Hud_EmptyList).overrideColor = HudLib.InfoYellow_Light;
                content.newParagraph();
                content.h2(DssRef.lang.Hud_PurchaseTitle_Requirement).overrideColor = HudLib.TitleColor_Label;
                content.newLine();
                content.Add(new RbImage(SpriteName.WarsBuild_Barracks));
                content.space();
                content.Add(new RbText(DssRef.lang.BuildingType_Barracks));
            }


            void buySoldierOption(SoldierPurchaseOption option, CasualSoldierType soldierType)
            {
                if (option.Available)
                {
                    content.newLine();

                    option.ButtonVisuals(soldierType, out SpriteName icon, out string caption);

                    var recruitOption = new CasualRecruitQueueItem(soldierType, option, 1);

                    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {
                        new RbImage(icon),
                        new RbSpace(),
                        new RbText(caption),
                        new RbSpace(2),
                        new RbImage(SpriteName.rtsMoney),
                        new RbText(option.FullPrice.ToString(), player.pfaction.GetFaction().hasGold(option.FullPrice, city)? HudLib.AvailableColor_Dark : HudLib.NotAvailableColor_Dark),
                    }, new RbAction1Arg<CasualRecruitQueueItem>(casualRecruitGroup, recruitOption), new RbTooltip(casualRecruitTooltip, recruitOption)));

                    content.Add(new RbTab(0.4f));
                    foreach (var counts in RecruitTabCounts)
                    {
                        recruitOption.count = counts;

                        content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> {                       
                            new RbText(string.Format(DssRef.lang.Hud_XTimes, counts), player.pfaction.GetFaction().hasGold(option.FullPrice * counts, city)? HudLib.AvailableColor_Dark : HudLib.NotAvailableColor_Dark),
                            },
                            new RbAction1Arg<CasualRecruitQueueItem>(casualRecruitGroup, recruitOption), new RbTooltip(casualRecruitTooltip, recruitOption)));
                    }                    
                }               
            }
            void casualRecruitGroup(CasualRecruitQueueItem recruitOption)//CasualSoldierType soldierType, SoldierPurchaseOption option, int count)
            {
                city.GetCasualProgress().AddRecruit(city, recruitOption);
            }

            void casualRecruitTooltip(RichBoxContent content, object tag)
            {
                CasualRecruitQueueItem recruitOption = (CasualRecruitQueueItem)tag;
                var conscript = recruitOption.ConscriptProfile(city);
                content.newLine();

                SoldierConscriptProfile SoldierProfile = new SoldierConscriptProfile()
                {
                    conscript = conscript,
                };
                var data = SoldierProfile.createSoldierData();


                content.h1(string.Format(DssRef.lang.Language_XCountIsY, DssRef.lang.UnitType_SoldierGroup, recruitOption.count), HudLib.TitleColor_Head);
                content.h2(DssRef.lang.Hud_PurchaseTitle_Cost, HudLib.TitleColor_Label);

                content.newLine();
                HudLib.BulletPoint(content);
                HudLib.ResourceCost(content, ResourceType.Gold, recruitOption.purchaseOption.FullPrice * recruitOption.count, (int)player.pfaction.GetFaction().GetGold(city));

                content.newLine();
                HudLib.BulletPoint(content);
                HudLib.ResourceCost(content, ResourceType.Worker, data.workForceCount() * recruitOption.count, city.workForce.amount);

                content.newLine();
                HudLib.BulletPoint(content);
                content.Add(new RbImage(SpriteName.IconSandGlass));
                content.space();
                content.Add(new RbText(string.Format(DssRef.lang.Conscript_TrainingTime, new TimeLength(city.casualRecruitTime_sec(recruitOption.soldierType) * recruitOption.count).LongString())));

                content.newParagraph();
                content.h2(DssRef.lang.Hud_PurchaseTitle_Gain, HudLib.TitleColor_Label);
                conscript.toHud(content, false);

                content.newLine();
                content.Add(new RbImage(SpriteName.WarsStrengthIcon));
                content.Add(new RbText(TextLib.TwoDecimal(AllUnits.GroupStrengh(data.UnitCount(), ref data, true))));

            }
        }

        

        void helpTab(RichBoxContent content)
        {
            content.h2(DssRef.lang.Help_Work_Title, HudLib.TitleColor_Head);

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsHammer));
            content.space();
            content.Add(new RbText(DssRef.lang.Tutorial_HighPriority));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsBluePrint));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Work_Resources));
            
            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsUnitLevelProfessional));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Work_Skill));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsStockpileStop));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Work_Stockpile));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsHammer));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Work_Priority));

            content.newParagraph();

            content.h2(DssRef.lang.Help_Soldiers_Title, HudLib.TitleColor_Head);

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsBuild_Barracks));
            content.space();
            content.Add(new RbText(string.Format(DssRef.lang.Help_Soldiers_PlaceBuildingX, DssRef.lang.BuildingType_Barracks)));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsWorker));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Soldiers_Workers));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsResource_Sword));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Soldiers_Weapon));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsSoldierIcon));
            content.space();
            content.Add(new RbText(string.Format(DssRef.lang.Help_Soldiers_StartX, DssRef.lang.Hud_ProductionQueue)));


            content.newParagraph();

            content.h2(TextLib.LargeFirstLetter( DssRef.lang.Resource_TypeName_Food), HudLib.TitleColor_Head);

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsResource_FoodSub));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Food_WhoEats));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsArmy));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Food_BigArmy));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsBuild_TreeApple));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Food_DontBuild));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsResource_Water));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Food_UseWater));

            content.newLine();
            HudLib.BulletPoint(content);
            content.Add(new RbImage(SpriteName.WarsBuild_Postal));
            content.space();
            content.Add(new RbText(DssRef.lang.Help_Food_Postal));

        }


        void progressTab(RichBoxContent content)
        {
            //bool foodSafeGuard = false;
           
            for (ProgressSubTab workSubTab = 0; workSubTab < ProgressSubTab.NUM; ++workSubTab)
            {
                
                var tabContent = new RichBoxContent();
                string description = null;
                //string text = null;
                switch (workSubTab)
                {
                    default:
                        TechFieldType fieldTab = (TechFieldType)workSubTab;
                        SpriteName fieldIcon = SpriteName.MissingImage;
                        IconName.TechField(fieldTab, out fieldIcon, out description);
                        if (fieldTab == (TechFieldType)city.techFocus)
                        {
                            tabContent.Add(new RbOverlapImage(new RbImage(fieldIcon, 1.2f), SpriteName.WarsHudHeadBarPlayIcon, Vector2.Zero, 0.8f));
                        }
                        else
                        {
                            tabContent.Add(new RbImage(fieldIcon));
                        }
                        break;

                    case ProgressSubTab.TechFieldNUM:
                        content.space();
                        continue;

                    case ProgressSubTab.TechnologyInfo:
                        tabContent.Add(new RbImage(SpriteName.WarsHudInfoIcon));
                        tabContent.space(0.6f);
                        tabContent.Add(new RbText(DssRef.lang.Lobby_Tutorial));
                        description = DssRef.lang.Technology_Description;
                        break;

                    case ProgressSubTab.Experience:
                        tabContent.Add(new RbImage(SpriteName.WarsUnitLevelProfessional));
                        tabContent.space(0.6f);
                        tabContent.Add(new RbText(DssRef.lang.Experience_Title));
                        description = DssRef.lang.Experience_Description;
                        break;

                    //case ProgressSubTab.Schools:
                    //    tabContent.Add(new RbImage(SpriteName.WarsBuild_School));
                    //    tabContent.space(0.6f);
                    //    tabContent.Add(new RbText(DssRef.lang.BuildingType_School_Tab));
                    //    description = DssRef.lang.BuildingType_School_Description + Environment.NewLine +
                    //         DssRef.lang.Building_ListDescription;
                    //    break;
                    //case ProgressSubTab.Research:
                    //    tabContent.Add(new RbImage(SpriteName.WarsBuild_ResearchCenter));
                    //    tabContent.space(0.6f);
                    //    tabContent.Add(new RbText(DssRef.lang.Research_Tab));
                    //    description = DssRef.lang.Building_ListDescription;
                    //    break;
                }
            

                var subTab = new ArtButton(player.progressSubTab == workSubTab? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected, tabContent,
                    new RbAction1Arg<ProgressSubTab>((resourcesSubTab) =>
                    {
                        player.progressSubTab = resourcesSubTab;
                    }, workSubTab, RbSoundType.Tab), new RbTooltip_Text(description));
                
                content.Add(subTab);
                //content.space();
            }
            content.newParagraph();

            switch (player.progressSubTab)
            {
                default:
                    TechFieldType fieldTab = (TechFieldType)player.progressSubTab;
                    new TechtreeMenu().ToHud(city, player, content, player.hud.objMenu.menu, fieldTab);
                    break;
                case ProgressSubTab.TechnologyInfo:
                    //content.newParagraph();
                    new TechnologyHud(player, city).technologyHud(content, city.pfaction.GetFaction());
                    break;

                case ProgressSubTab.Experience:
                    experienceTab(content);
                    break;

                //case ProgressSubTab.Schools:
                //    new SchoolMenu().ToHud(city, player, content);
                //    break;

                //case ProgressSubTab.Research:
                //    new ResearchMenu().ToHud(city, player, content, player.hud.objMenu.menu);
                //    break;
            }
            
        }

        void experienceTab(RichBoxContent content)
        {
            HudLib.Label(content, DssRef.lang.Experience_TopExperience);
            experience(TechFieldType.Build, city.cityExperienceLevels.levels_HouseBuilding);
            experience(TechFieldType.Farm, city.cityExperienceLevels.levels_Farm);
            experience(TechFieldType.Casting,  city.cityExperienceLevels.levels_Casting);
            experience(TechFieldType.MetalWork, city.cityExperienceLevels.levels_CraftMetal);
            experience(TechFieldType.Wood,  city.cityExperienceLevels.levels_Wood);
            experience(TechFieldType.Chemistry,  city.cityExperienceLevels.levels_Chemistry);

            content.newParagraph();
            HudLib.Description(content, string.Format(DssRef.lang.Experience_TimeReductionDescription, MathExt.PercentageInteger(DssConst.XpLevelWorkTimePercReduction)));

            content.newParagraph();
            content.Add(new RbBeginTitle());
            var prioTitle = new RbText( DssRef.lang.ExperenceOrDistancePrio_Title);
            prioTitle.overrideColor = HudLib.TitleColor_Label;
            content.Add(prioTitle);
            content.space();
            HudLib.InfoButton(content, new RbTooltip_Text(DssRef.lang.ExperenceOrDistancePrio_Description));

            content.newLine();
            for (ExperienceOrDistancePrio prio = 0; prio < ExperienceOrDistancePrio.NUM; ++prio)
            {
                string text = null;
                switch (prio)
                {
                    case ExperienceOrDistancePrio.Distance:
                        text = DssRef.lang.Hud_Distance;
                        break;
                    case ExperienceOrDistancePrio.Mix:
                        text = DssRef.lang.Hud_Mixed;
                        break;
                    case ExperienceOrDistancePrio.Experience:
                        text = DssRef.lang.Experience_Title;
                        break;

                }
                var option = new ArtOption(city.experenceOrDistance == prio, new List<AbsRichBoxMember> { new RbText(text) },
                    new RbAction1Arg<ExperienceOrDistancePrio>((val) =>
                    {
                        city.experenceOrDistance = val;
                    }, prio, RbSoundType.Option));
                content.Add(option);
            }
            
            void experience(TechFieldType experienceType, WorkExperienceLevels experienceLevels)
            {
                IconName.TechField(experienceType, out SpriteName fieldIcon, out string fieldName);
                ExperienceLevel level = experienceLevels.Max();

                content.newLine();
                content.Add(new RbImage(fieldIcon));
                content.space();
                var typeNameText = new RbText(fieldName + ":");
                typeNameText.overrideColor = HudLib.TitleColor_TypeName;
                content.Add(typeNameText);

                if (StartupSettings.UnlockAllProgress)
                {
                    content.Add(new ArtButton(RbButtonStyle.GodPower, new List<AbsRichBoxMember> { new RbText("+1") }, 
                        new RbAction1Arg<TechFieldType>(city.debug_addOneMaster, experienceType)));
                }

                content.Add(new RbTab(0.4f));
                content.Add(new RbImage(LangLib.ExperienceLevelIcon(level)));
                content.Add(new RbText(LangLib.ExperienceLevel(level)));

                content.Add(new RbTab(0.7f));               
                content.Add(new ArtButton(RbButtonStyle.Outline, new List<AbsRichBoxMember> { new RbImage(SpriteName.cmdSpyglass) }, null, new RbTooltip(infoTooltip, experienceLevels)));
                player.hud.pins.toggleButton(content, new CityHudPinId(city.myIndex, new HudPin(experienceType)));

                

                void infoTooltip(RichBoxContent content, object tag)
                {
                    WorkExperienceLevels experienceLevels = (WorkExperienceLevels)tag;

                    int total = 0;
                    level(ExperienceLevel.Beginner_1, experienceLevels.Beginner_1_count);
                    level(ExperienceLevel.Practitioner_2, experienceLevels.Practitioner_2_count);
                    level(ExperienceLevel.Expert_3, experienceLevels.Expert_3_count);
                    level(ExperienceLevel.Master_4, experienceLevels.Master_4_count);
                    level(ExperienceLevel.Legendary_5, experienceLevels.Legendary_5_count);

                    if (total == 0)
                    {
                        content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
                    }

                    void level(ExperienceLevel level, int count)
                    {
                        if (count > 0)
                        {
                            total++;
                            content.Add(new RbText(count.ToString()));
                            content.Add(new RbImage(SpriteName.WarsWorker));
                            content.Add(new RbTab(0.16f));
                            content.Add(new RbImage(LangLib.ExperienceLevelIcon(level)));
                            content.Add(new RbText(LangLib.ExperienceLevel(level)));
                            content.newLine();
                        }
                    }
                }
            }
        }

        public void tagsToMenu(RichBoxContent content)
        {
            if (player.profile.casualControls)
            {
                player.tagSubTab = TagSubTab.Tag;
                HudLib.Label(content, DssRef.lang.ObjectUi_ViewOnMap + string.Format(" ({0})", DssRef.lang.Hud_AllCities));
                content.newLine();
                player.cityHudSettings.toHud(content, true, true);
                content.newParagraph();
            }
            else
            {
                for (TagSubTab subTabType = 0; subTabType < TagSubTab.NUM; ++subTabType)
                {
                    var tabContent = new RichBoxContent();
                    string description = null;
                    //string text = null;
                    switch (subTabType)
                    {
                        case TagSubTab.Tag:
                            tabContent.Add(new RbImage(SpriteName.warsFolder_carton, 0.7f));
                            tabContent.space(0.6f);
                            tabContent.Add(new RbText(DssRef.lang.MenuTab_Tag));
                            description = DssRef.lang.ObjectTag_Description;
                            break;

                        case TagSubTab.HudPin:
                            tabContent.Add(new RbImage(SpriteName.HudPinIcon, 0.7f));
                            tabContent.space(0.6f);
                            tabContent.Add(new RbText(DssRef.lang.HudPins));
                            description = DssRef.lang.HudPins_Description;
                            break;

                        case TagSubTab.TagSettings:
                            tabContent.Add(new RbImage(SpriteName.WarsHudIconSettings, 0.7f));
                            tabContent.space(0.6f);
                            tabContent.Add(new RbText(Ref.langOpt.Options_title));
                            break;
                    }

                    var subTab = new ArtButton(player.tagSubTab == subTabType ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected, tabContent,
                        new RbAction1Arg<TagSubTab>((subTabType) =>
                        {
                            player.tagSubTab = subTabType;
                        }, subTabType, RbSoundType.Tab), description == null ? null : new RbTooltip_Text(description));
                    content.Add(subTab);
                }
                content.newParagraph();
            }

            switch (player.tagSubTab)
            {
                case TagSubTab.TagSettings:

                    HudLib.Label(content, DssRef.lang.ObjectUi_ViewOnMap + string.Format(" ({0})", DssRef.lang.Hud_AllCities));
                    content.newLine();
                    player.cityHudSettings.toHud(content, true, false);
                    break;

                default:
                    TagLib.TagsToMenu(content, player, city);
                    
                    break;

                case TagSubTab.HudPin:
                    for (ResourceGroupType managementType = 0; managementType < ResourceGroupType.Mint; managementType++)
                    {
                        IconName.Tab(managementType, out SpriteName managementIcon, out string managementName);

                        var subTab = new ArtButton(player.resourcesSubTab.resourceGroup == managementType ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                            new List<AbsRichBoxMember> { new RbImage(managementIcon) },
                            new RbAction1Arg<ResourceGroupType>((tab) =>
                            {
                                player.resourcesSubTab.resourceGroup = tab;
                            }, managementType, RbSoundType.Tab), new RbTooltip_Text(DssRef.lang.Work_SelectCategory));

                        content.Add(subTab);
                       
                    }

                    var itemList = ResourceLib.ResourceGroupList(player.resourcesSubTab.resourceGroup);

                    foreach (var item in itemList)
                    {
                        content.newLine();
                        IconName.Item(item, out var itemIcon, out var itemName);

                        content.Add(new ArtCheckbox(new List<AbsRichBoxMember> {
                            new RbImage(itemIcon), new RbSpace(), new RbText(TextLib.LargeFirstLetter(itemName)) },
                            player.hud.pins.isPinnedProperty)
                        { propertyTag = new CityHudPinId(city.myIndex, new HudPin(item)) });
                    }

                    content.newParagraph();

                    content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText(DssRef.lang.Editor_Canvas_Clear) },
                        new RbAction(() => { player.hud.pins.clear(city); })));


                    break;

            }


        }

        void resourceManagementTabToolTip(RichBoxContent content, object tag)
        {
            ResourceManagementType tab = (ResourceManagementType)tag;
            IconName.Tab(tab, out SpriteName categoryIcon, out string category);
            //IconName.Tab(tab.resourceGroup, out SpriteName tabIcon, out string tabName);

            content.text(DssRef.todoLang.Work_SelectResourceManagement, HudLib.TitleColor_Action);
            content.newParagraph();
            content.Add(new RbBeginTitle());
            content.Add(new RbImage(categoryIcon));
            content.space();
            content.Add(new RbText(category, HudLib.TitleColor_Head));

            //content.icontext(tabIcon, tabName);
        }
        void resourceGroupToolTip(RichBoxContent content, object tag)
        {
            ResourceGroupType tab = (ResourceGroupType)tag;
            IconName.Tab(tab, out SpriteName tabIcon, out string tabName);

            content.text(DssRef.lang.Work_SelectCategory, HudLib.TitleColor_Action);
            content.newParagraph();
            content.icontext(tabIcon, tabName);
        }
        void resourceTabToolTip(RichBoxContent content, object tag)
        {
            ResourcesSubTab tab = (ResourcesSubTab)tag;
            IconName.Tab(tab.managementType, out SpriteName categoryIcon, out string category); 
            IconName.Tab(tab.resourceGroup,  out SpriteName tabIcon, out string tabName);

            content.text(DssRef.lang.Work_SelectCategory, HudLib.TitleColor_Action);
            content.newParagraph();
            content.Add(new RbBeginTitle());
            content.Add(new RbImage(categoryIcon));
            content.space();
            content.Add(new RbText(category, HudLib.TitleColor_Head));

            content.icontext(tabIcon, tabName);
        }

        void resourceTabsInfo(RichBoxContent content, object tag)
        {
            ResourceManagementType tab = (ResourceManagementType)tag;
            IconName.Tab(tab, out SpriteName categoryIcon, out string category);

            content.Add(new RbBeginTitle());
            content.Add(new RbImage(categoryIcon));
            content.hspace();
            content.Add(new RbText(category, HudLib.TitleColor_Head));

            content.newLine();

            switch (tab)
            {
                case ResourceManagementType.Overview:
                    HudLib.BulletPoint(content);
                    GroupedResource.BufferIconInfo(content, false);
                    
                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbText(1.ToString()));
                    content.Add(new RbImage( SpriteName.WarsResource_Food));
                    content.Add(new RbText(DssRef.lang.Resource_TypeName_Food));
                    var arrow = new RbImage(SpriteName.pjNumArrowR);
                    arrow.color = Color.CornflowerBlue;
                    content.Add(arrow);
                    content.Add(new RbText(string.Format(DssRef.lang.Hud_EnergyAmount, DssRef.storage.ruleset_instance.FoodEnergySett)));
                    
                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbText(DssRef.lang.Work_BadValueDescription));

                    break;

                case ResourceManagementType.WorkPrio:
                    content.text( string.Format(DssRef.lang.Work_OrderPrioDescription, WorkTemplate.MaxPrio));
                    break;

                case ResourceManagementType.Stockpile:

                    HudLib.BulletPoint(content);
                    content.Add(new RbText(DssRef.lang.Resource_StockPile_Info));

                    content.newLine();
                    HudLib.BulletPoint(content);
                    GroupedResource.BufferIconInfo(content, false);
                    
                    content.newLine();
                    HudLib.BulletPoint(content);
                    content.Add(new RbText(DssRef.lang.Work_BadValueDescription));
                    content.text(DssRef.lang.StockPile_ItemsAreNotLost, HudLib.InfoYellow_Light);
                    break;
            }
        }

        public void resourcesToMenu(RichBoxContent content)
        {
            if (player.tutorial == null || player.tutorial.DisplayResourseSubTabs())
            {
               
                for (ResourceManagementType managementType = 0; managementType < ResourceManagementType.Auto; managementType++)
                {
                    IconName.Tab(managementType, out SpriteName managementIcon, out string managementName);

                    content.Add(new ArtButton(player.resourcesSubTab.managementType == managementType ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                        new List<AbsRichBoxMember> { new RbImage(managementIcon) },
                        new RbAction1Arg<ResourceManagementType>((ResourceManagementType selected) =>
                        {
                            if (player.resourcesSubTab.managementType != selected)
                            {
                                SoundLib.SubTab(selected);
                            }
                            player.resourcesSubTab.managementType = selected;

                        }, managementType, RbSoundType.Option),
                        new RbTooltip(resourceManagementTabToolTip, managementType)));
                }
                content.newLine();

                for (ResourceGroupType group = 0; group < ResourceGroupType.NUM; group++)
                {
                    if (group == ResourceGroupType.Mint)
                    {
                        bool includeMint = player.resourcesSubTab.managementType == ResourceManagementType.WorkPrio && city.buildingStructure.CoinMinter_count > 0;
                        if (!includeMint)
                        {
                            continue;
                        }
                    }

                    IconName.Tab(group, out SpriteName groupIcon, out string groupName);
                    //var tab = new ResourcesSubTab(managementType, group);
                    content.Add(new ArtButton(group == player.resourcesSubTab.resourceGroup ? RbButtonStyle.FilterSelected : RbButtonStyle.Filter,
                        new List<AbsRichBoxMember> { new RbImage(groupIcon) },
                        new RbAction1Arg<ResourceGroupType>((ResourceGroupType selected) =>
                        {
                            player.resourcesSubTab.resourceGroup = selected;

                        }, group, RbSoundType.Option),
                        new RbTooltip(resourceGroupToolTip, group),
                        true));
                }
                content.newParagraph();
            }
        

            switch (player.resourcesSubTab.managementType)
            {
                case ResourceManagementType.Overview:
                    resourceOverview(content, player.resourcesSubTab.resourceGroup); 
                    break;                

                case ResourceManagementType.WorkPrio:
                    content.h2(DssRef.lang.Work_OrderPrioTitle, HudLib.TitleColor_Head);
                    city.workTemplate.toHud(player, content, player.resourcesSubTab.resourceGroup, city.pfaction.GetFaction(), city);
                    break;

                case ResourceManagementType.WorkCount:
                    content.h2(DssRef.todoLang.Work_WorkerCountTitle, HudLib.TitleColor_Head);
                    new WorkerLimitMenu(content, city, city.pfaction.GetFaction()).toHud(player, player.resourcesSubTab.resourceGroup);
                    break;

                case ResourceManagementType.Stockpile:
                    content.h2(DssRef.lang.Resource_Tab_Stockpile, HudLib.TitleColor_Head);
                    new StockPileMenu(content, city, city.pfaction.GetFaction()).toHud(player, player.resourcesSubTab.resourceGroup);
                    break;
                
                case ResourceManagementType.Delivery:
                    content.h2(DssRef.lang.MenuTab_Delivery, HudLib.TitleColor_Head);
                    new DeliveryRequestMenu(content, city, city.pfaction.GetFaction()).toHud(player, player.resourcesSubTab.resourceGroup);
                    break;
            }

        }

        void resourceOverview(RichBoxContent content, ResourceGroupType resourceGroup)
        {
            bool reachedBuffer = false;

            switch (resourceGroup)
            {
                case ResourceGroupType.Resources:
                    content.newLine();
                    
                    city.GetGroupedResource(CityResourceIndex.water).toMenu(content, ItemResourceType.Water_G, ref reachedBuffer, player, city);
                    content.hspace();
                    city.waterToHud(content, true);
                    city.GetGroupedResource(CityResourceIndex.wood).toMenu(content, ItemResourceType.Wood_G, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.FineWood).toMenu(content, ItemResourceType.FineWood_G, ref reachedBuffer, player, city);

                    city.GetGroupedResource(CityResourceIndex.fuel).toMenu(content, ItemResourceType.Fuel_G, ref reachedBuffer, player, city);
                    int totalmines = 0;
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_coal, ItemResourceType.Coal, Map.MapData.MapTile1_1.Empty, ref totalmines);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Fuel1, null, true);
                    content.space();
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Charcoal);

                    city.GetGroupedResource(CityResourceIndex.stone).toMenu(content, ItemResourceType.Stone_G, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.Clay).toMenu(content, ItemResourceType.Clay, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.Brick).toMenu(content, ItemResourceType.Brick, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ClayBrick);

                    city.GetGroupedResource(CityResourceIndex.skinLinnen).toMenu(content, ItemResourceType.SkinLinen_G, ref reachedBuffer, player, city);

                    content.newParagraph();

                    city.GetGroupedResource(CityResourceIndex.Meat).toMenu(content, ItemResourceType.Meat, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.rawFood).toMenu(content, ItemResourceType.RawFood_G, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.Salt).toMenu(content, ItemResourceType.Salt, ref reachedBuffer, player, city);

                    if (DssRef.storage.ruleset_instance.module_foodAndWater)
                    {
                        city.GetGroupedResource(CityResourceIndex.food).toMenu(content, ItemResourceType.Food_G, ref reachedBuffer, player, city);
                        HudLib.blueprintButton(city, player, content, CraftResourceLib.Food1, CraftResourceLib.Food2);
                        content.space();

                        city.GetGroupedResource(CityResourceIndex.ConservedFood).toMenu(content, ItemResourceType.ConservedFood, ref reachedBuffer, player, city);
                        HudLib.blueprintButton(city, player, content, CraftResourceLib.ConservedFood_Barrel, CraftResourceLib.ConservedFood_Smoked);

                        city.GetGroupedResource(CityResourceIndex.beer).toMenu(content, ItemResourceType.Beer, ref reachedBuffer, player, city);
                        HudLib.blueprintButton(city, player, content, CraftResourceLib.Beer);

                        city.GetGroupedResource(CityResourceIndex.coolingfluid).toMenu(content, ItemResourceType.CoolingFluid, ref reachedBuffer, player, city);
                        HudLib.blueprintButton(city, player, content, CraftResourceLib.CoolingFluid);
                    }

                    city.GetGroupedResource(CityResourceIndex.Container).toMenu(content, ItemResourceType.Container, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Container_wood, CraftResourceLib.Container_clay);

                    
                    content.newParagraph();
                    city.GetGroupedResource(CityResourceIndex.TechScoll_Build).toMenu(content, ItemResourceType.TechScroll_Build, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    city.GetGroupedResource(CityResourceIndex.TechScoll_Farm).toMenu(content, ItemResourceType.TechScroll_Farm, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    city.GetGroupedResource(CityResourceIndex.TechScoll_Casting).toMenu(content, ItemResourceType.TechScroll_Casting, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    city.GetGroupedResource(CityResourceIndex.TechScoll_MetalWork).toMenu(content, ItemResourceType.TechScroll_MetalWork, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    city.GetGroupedResource(CityResourceIndex.TechScoll_Wood).toMenu(content, ItemResourceType.TechScroll_Wood, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    city.GetGroupedResource(CityResourceIndex.TechScoll_Chemistry).toMenu(content, ItemResourceType.TechScroll_Chemistry, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TechScroll);

                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_Misc);

                    break;

                case ResourceGroupType.Metals:

                    int totalMines = 0;

                    city.GetGroupedResource(CityResourceIndex.ironore).toMenu(content, ItemResourceType.IronOre_G, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_bogIron, ItemResourceType.BogIron, Map.MapData.MapTile1_1.Empty, ref totalMines);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_iron, ItemResourceType.Iron_G, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.TinOre).toMenu(content, ItemResourceType.TinOre, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_tin, ItemResourceType.Tin, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.CopperOre).toMenu(content, ItemResourceType.CopperOre, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_copper, ItemResourceType.Copper, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.LeadOre).toMenu(content, ItemResourceType.LeadOre, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_lead, ItemResourceType.Lead, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.SilverOre).toMenu(content, ItemResourceType.SilverOre, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_silver, ItemResourceType.Silver, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.GoldOre).toMenu(content, ItemResourceType.GoldOre, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_gold, ItemResourceType.Gold, Map.MapData.MapTile1_1.Empty, ref totalMines);
                    HudLib.blueprintButton(city, player, content, Minting.ConvertGoldOre);

                    content.newParagraph();


                    city.GetGroupedResource(CityResourceIndex.iron).toMenu(content, ItemResourceType.Iron_G, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Iron, CraftResourceLib.Iron_AndCooling);

                    city.GetGroupedResource(CityResourceIndex.Tin).toMenu(content, ItemResourceType.Tin, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Tin);

                    city.GetGroupedResource(CityResourceIndex.Copper).toMenu(content, ItemResourceType.Copper, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Copper, CraftResourceLib.Cupper_AndCooling);

                    city.GetGroupedResource(CityResourceIndex.Lead).toMenu(content, ItemResourceType.Lead, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Lead);

                    city.GetGroupedResource(CityResourceIndex.Silver).toMenu(content, ItemResourceType.Silver, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Silver, CraftResourceLib.Silver_AndCooling);

                    city.GetGroupedResource(CityResourceIndex.RawMithril).toMenu(content, ItemResourceType.RawMithril, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_mithril, ItemResourceType.Mithril, Map.MapData.MapTile1_1.Empty, ref totalMines);

                    city.GetGroupedResource(CityResourceIndex.Sulfur).toMenu(content, ItemResourceType.Sulfur, ref reachedBuffer, player, city);
                    city.terrainStructure.mine(player, content, city.terrainStructure.mineCount_sulfur, ItemResourceType.Sulfur, Map.MapData.MapTile1_1.Empty, ref totalMines);
                    content.newParagraph();


                    city.GetGroupedResource(CityResourceIndex.Bronze).toMenu(content, ItemResourceType.Bronze, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Bronze);

                    city.GetGroupedResource(CityResourceIndex.CastIron).toMenu(content, ItemResourceType.CastIron, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.CastIron);

                    city.GetGroupedResource(CityResourceIndex.BloomeryIron).toMenu(content, ItemResourceType.BloomeryIron, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BloomeryIron);

                    city.GetGroupedResource(CityResourceIndex.Steel).toMenu(content, ItemResourceType.Steel, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Steel, CraftResourceLib.Steel_AndCooling);

                    city.GetGroupedResource(CityResourceIndex.Mithril).toMenu(content, ItemResourceType.Mithril, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Mithril);


                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_Metals);
                    break;

                case ResourceGroupType.Equipment:
                    city.GetGroupedResource(CityResourceIndex.Palisade).toMenu(content, ItemResourceType.Palisade, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Palisade);

                    city.GetGroupedResource(CityResourceIndex.Toolkit).toMenu(content, ItemResourceType.Toolkit, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Toolkit);

                    city.GetGroupedResource(CityResourceIndex.LockMechanic).toMenu(content, ItemResourceType.LockMechanic, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.LockMechanic);

                    city.GetGroupedResource(CityResourceIndex.AdvancedLockMechanic).toMenu(content, ItemResourceType.AdvancedLockMechanic, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.AdvancedLockMechanic);

                    city.GetGroupedResource(CityResourceIndex.Wagon2Wheel).toMenu(content, ItemResourceType.Wagon2Wheel, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Wagon2Wheel);

                    city.GetGroupedResource(CityResourceIndex.Wagon4Wheel).toMenu(content, ItemResourceType.Wagon4Wheel, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Wagon4Wheel);

                    city.GetGroupedResource(CityResourceIndex.WagonClosed).toMenu(content, ItemResourceType.WagonClosed, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.WagonClosed);

                    city.GetGroupedResource(CityResourceIndex.WagonIron).toMenu(content, ItemResourceType.WagonIron, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.WagonIron);

                    city.GetGroupedResource(CityResourceIndex.WagonSteel).toMenu(content, ItemResourceType.WagonSteel, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.WagonSteel);

                    city.GetGroupedResource(CityResourceIndex.BlackPowder).toMenu(content, ItemResourceType.BlackPowder, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BlackPowder);

                    city.GetGroupedResource(CityResourceIndex.GunPowder).toMenu(content, ItemResourceType.GunPowder, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.GunPowder);

                    city.GetGroupedResource(CityResourceIndex.LedBullet).toMenu(content, ItemResourceType.LedBullet, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.LedBullets);


                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_Equipment);
                    break;

                case ResourceGroupType.Weapons:

                    city.GetGroupedResource(CityResourceIndex.sharpstick).toMenu(content, ItemResourceType.SharpStick, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.SharpStick);

                    city.GetGroupedResource(CityResourceIndex.BronzeSword).toMenu(content, ItemResourceType.BronzeSword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BronzeSword);

                    city.GetGroupedResource(CityResourceIndex.HandSpear).toMenu(content, ItemResourceType.HandSpear, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.HandSpearIron, CraftResourceLib.HandSpearBronze);

                    city.GetGroupedResource(CityResourceIndex.Pike).toMenu(content, ItemResourceType.Pike, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.PikeIron, CraftResourceLib.PikeBronze);

                    city.GetGroupedResource(CityResourceIndex.Halberd).toMenu(content, ItemResourceType.Halberd, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Halberd);

                    city.GetGroupedResource(CityResourceIndex.Lance).toMenu(content, ItemResourceType.Lance, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Lance);

                    city.GetGroupedResource(CityResourceIndex.shortsword).toMenu(content, ItemResourceType.ShortSword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ShortSword);

                    city.GetGroupedResource(CityResourceIndex.Sword).toMenu(content, ItemResourceType.Sword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Sword);

                    city.GetGroupedResource(CityResourceIndex.LongSword).toMenu(content, ItemResourceType.LongSword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.LongSword);

                   
                    city.GetGroupedResource(CityResourceIndex.Warhammer).toMenu(content, ItemResourceType.Warhammer, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.WarhammerIron, CraftResourceLib.WarhammerBronze);

                    city.GetGroupedResource(CityResourceIndex.twohandsword).toMenu(content, ItemResourceType.TwoHandSword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TwoHandSword);

                    city.GetGroupedResource(CityResourceIndex.MithrilSword).toMenu(content, ItemResourceType.MithrilSword, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MithrilSword);

                    content.newParagraph();

                    city.GetGroupedResource(CityResourceIndex.BucklerShield).toMenu(content, ItemResourceType.BucklerShield, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BucklerShield);

                    city.GetGroupedResource(CityResourceIndex.RoundShield).toMenu(content, ItemResourceType.RoundShield, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.RoundShield);

                    city.GetGroupedResource(CityResourceIndex.HeaterShield).toMenu(content, ItemResourceType.HeaterShield, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.HeaterShield);

                    city.GetGroupedResource(CityResourceIndex.TowerShield).toMenu(content, ItemResourceType.TowerShield, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.TowerShield);

                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_WeaponMelee);

                    break;

                case ResourceGroupType.Projectile:

                    city.GetGroupedResource(CityResourceIndex.SlingShot).toMenu(content, ItemResourceType.SlingShot, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Slingshot);

                    city.GetGroupedResource(CityResourceIndex.ThrowingSpear).toMenu(content, ItemResourceType.ThrowingSpear, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ThrowingSpear1, CraftResourceLib.ThrowingSpear2);

                    city.GetGroupedResource(CityResourceIndex.bow).toMenu(content, ItemResourceType.Bow, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Bow);

                    city.GetGroupedResource(CityResourceIndex.longbow).toMenu(content, ItemResourceType.LongBow, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.LongBow);

                    city.GetGroupedResource(CityResourceIndex.crossbow).toMenu(content, ItemResourceType.Crossbow, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.CrossBow);

                    city.GetGroupedResource(CityResourceIndex.MithrilBow).toMenu(content, ItemResourceType.MithrilBow, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MithrilBow);


                    city.GetGroupedResource(CityResourceIndex.HandCannon).toMenu(content, ItemResourceType.HandCannon, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BronzeHandCannon);

                    city.GetGroupedResource(CityResourceIndex.HandCulvertin).toMenu(content, ItemResourceType.HandCulverin, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BronzeHandCulverin);

                    city.GetGroupedResource(CityResourceIndex.Rifle).toMenu(content, ItemResourceType.Rifle, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Rifle);

                    city.GetGroupedResource(CityResourceIndex.Blunderbuss).toMenu(content, ItemResourceType.Blunderbuss, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Blunderbuss);
                    content.newParagraph();

                    city.GetGroupedResource(CityResourceIndex.ballista).toMenu(content, ItemResourceType.Ballista, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Ballista_Iron, CraftResourceLib.Ballista_Bronze);

                    city.GetGroupedResource(CityResourceIndex.Manuballista).toMenu(content, ItemResourceType.Manuballista, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ManuBallista);

                    city.GetGroupedResource(CityResourceIndex.Catapult).toMenu(content, ItemResourceType.Catapult, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.Catapult);

                    city.GetGroupedResource(CityResourceIndex.SiegeCannonBronze).toMenu(content, ItemResourceType.SiegeCannonBronze, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.SiegeCannonBronze);

                    city.GetGroupedResource(CityResourceIndex.ManCannonBronze).toMenu(content, ItemResourceType.ManCannonBronze, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ManCannonBronze);

                    city.GetGroupedResource(CityResourceIndex.SiegeCannonIron).toMenu(content, ItemResourceType.SiegeCannonIron, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.SiegeCannonIron);

                    city.GetGroupedResource(CityResourceIndex.ManCannonIron).toMenu(content, ItemResourceType.ManCannonIron, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.ManCannonIron);


                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_WeaponRanged);

                    break;

                case ResourceGroupType.Armor:

                    city.GetGroupedResource(CityResourceIndex.paddedArmor).toMenu(content, ItemResourceType.PaddedArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.PaddedArmor);

                    city.GetGroupedResource(CityResourceIndex.HeavyPaddedArmor).toMenu(content, ItemResourceType.HeavyPaddedArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.HeavyPaddedArmor);

                    city.GetGroupedResource(CityResourceIndex.BronzeArmor).toMenu(content, ItemResourceType.BronzeArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.BronzeArmor);

                    city.GetGroupedResource(CityResourceIndex.mailArmor).toMenu(content, ItemResourceType.IronArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MailArmor);

                    city.GetGroupedResource(CityResourceIndex.heavyMailArmor).toMenu(content, ItemResourceType.HeavyIronArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.HeavyMailArmor);

                    city.GetGroupedResource(CityResourceIndex.LightPlateArmor).toMenu(content, ItemResourceType.LightPlateArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.PlateArmor);

                    city.GetGroupedResource(CityResourceIndex.FullPlateArmor).toMenu(content, ItemResourceType.FullPlateArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.FullPlateArmor);

                    city.GetGroupedResource(CityResourceIndex.MithrilArmor).toMenu(content, ItemResourceType.MithrilArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MithrilArmor);

                    content.newParagraph();

                    // Mount Padded Armor
                    city.GetGroupedResource(CityResourceIndex.MountPaddedArmor).toMenu(content, ItemResourceType.MountPaddedArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountPaddedArmor);

                    // Mount Heavy Padded Armor
                    city.GetGroupedResource(CityResourceIndex.MountHeavyPaddedArmor).toMenu(content, ItemResourceType.MountHeavyPaddedArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountHeavyPaddedArmor);

                    // Mount Bronze Armor
                    city.GetGroupedResource(CityResourceIndex.MountBronzeArmor).toMenu(content, ItemResourceType.MountBronzeArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountBronzeArmor);

                    // Mount Iron Armor (mapped from Mail)
                    city.GetGroupedResource(CityResourceIndex.MountIronArmor).toMenu(content, ItemResourceType.MountIronArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountIronArmor);

                    // Mount Heavy Iron Armor (mapped from Heavy Mail)
                    city.GetGroupedResource(CityResourceIndex.MountHeavyIronArmor).toMenu(content, ItemResourceType.MountHeavyIronArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountHeavyIronArmor);

                    // Mount Light Plate Armor
                    city.GetGroupedResource(CityResourceIndex.MountLightPlateArmor).toMenu(content, ItemResourceType.MountLightPlateArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountLightPlateArmor);

                    // Mount Full Plate Armor
                    city.GetGroupedResource(CityResourceIndex.MountFullPlateArmor).toMenu(content, ItemResourceType.MountFullPlateArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountFullPlateArmor);

                    // Mount Mithril Armor
                    city.GetGroupedResource(CityResourceIndex.MountMithrilArmor).toMenu(content, ItemResourceType.MountMithrilArmor, ref reachedBuffer, player, city);
                    HudLib.blueprintButton(city, player, content, CraftResourceLib.MountMithrilArmor);

                    godPowerSetAllResources(content, ResourceLib.MovableCityResource_Armor);
                    break;

                case ResourceGroupType.Animals:

                    bool hideZeroAnimals = false;//DssRef.difficulty.setting_gameMode != GameModeMainType.Spectator && !StartupSettings.UnlockAllProgress;

                    // --- Farm ---
                    city.GetGroupedResource(CityResourceIndex.Fowl).toMenu(content, ItemResourceType.Fowl, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterFowl);

                    city.GetGroupedResource(CityResourceIndex.Hen).toMenu(content, ItemResourceType.Hen, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterHen);

                    city.GetGroupedResource(CityResourceIndex.Boar).toMenu(content, ItemResourceType.Boar, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterBoar);

                    city.GetGroupedResource(CityResourceIndex.Pig).toMenu(content, ItemResourceType.Pig, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterPig);


                    // --- Dogs ---
                    city.GetGroupedResource(CityResourceIndex.Dog).toMenu(content, ItemResourceType.Dog, ref reachedBuffer, player, city);
                    city.GetGroupedResource(CityResourceIndex.Hound).toMenu(content, ItemResourceType.Hound, ref reachedBuffer, player, city, hideZeroAnimals);

                    // --- Oxen ---
                    city.GetGroupedResource(CityResourceIndex.Oxen).toMenu(content, ItemResourceType.Oxen, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterOxen);

                    city.GetGroupedResource(CityResourceIndex.KineOxen).toMenu(content, ItemResourceType.KineOxen, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterKineOxen);


                    // --- Horses ---
                    city.GetGroupedResource(CityResourceIndex.Pony).toMenu(content, ItemResourceType.Pony, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterPony);

                    city.GetGroupedResource(CityResourceIndex.Horse).toMenu(content, ItemResourceType.Horse, ref reachedBuffer, player, city);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterHorse);

                    city.GetGroupedResource(CityResourceIndex.WarHorse).toMenu(content, ItemResourceType.WarHorse, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWarHorse);

                    city.GetGroupedResource(CityResourceIndex.DraftHorse).toMenu(content, ItemResourceType.DraftHorse, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterDraftHorse);


                    // --- Wild Pigs ---
                    city.GetGroupedResource(CityResourceIndex.WildPig).toMenu(content, ItemResourceType.WildPig, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWildPig);

                    city.GetGroupedResource(CityResourceIndex.WildHog).toMenu(content, ItemResourceType.WildHog, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWildHog);

                    city.GetGroupedResource(CityResourceIndex.WarHog).toMenu(content, ItemResourceType.WarHog, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWarHog);

                    city.GetGroupedResource(CityResourceIndex.StagHog).toMenu(content, ItemResourceType.StagHog, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterStagHog);


                    // --- Wolves ---
                    city.GetGroupedResource(CityResourceIndex.Wolf).toMenu(content, ItemResourceType.Wolf, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWolf);

                    city.GetGroupedResource(CityResourceIndex.Warg).toMenu(content, ItemResourceType.Warg, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWarg);

                    city.GetGroupedResource(CityResourceIndex.AlphaWarg).toMenu(content, ItemResourceType.AlphaWarg, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterAlphaWarg);


                    // --- Cats ---
                    city.GetGroupedResource(CityResourceIndex.WildCat).toMenu(content, ItemResourceType.WildCat, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWildCat);

                    city.GetGroupedResource(CityResourceIndex.Lion).toMenu(content, ItemResourceType.Lion, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterLion);

                    city.GetGroupedResource(CityResourceIndex.WarLion).toMenu(content, ItemResourceType.WarLion, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWarLion);


                    // --- Elephants ---
                    city.GetGroupedResource(CityResourceIndex.Elephant).toMenu(content, ItemResourceType.Elephant, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterElephant);

                    city.GetGroupedResource(CityResourceIndex.WarElephant).toMenu(content, ItemResourceType.WarElephant, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterWarElephant);

                    city.GetGroupedResource(CityResourceIndex.Oliphant).toMenu(content, ItemResourceType.Oliphant, ref reachedBuffer, player, city, hideZeroAnimals);
                    HudLib.butcherBlueprintButton(city, player, content, CraftResourceLib.SlaughterOliphant);

                    break;
            }
        }

        private void godPowerSetAllResources(RichBoxContent content, ItemResourceType[] Resources)
        {
            if (DssRef.difficulty.GodPowers())
            {
                content.newParagraph();

                HudLib.Label(content, DssRef.lang.GeneralSetting_SetAll);
                content.space();
                content.Add(new ArtButton(RbButtonStyle.GodPower, new List<AbsRichBoxMember> { new RbText("= 0", HudLib.GodPower_Color) },
                   new RbAction(() =>
                   {
                       foreach (var res in Resources)
                       {
                           city.AddGroupedResource(res, -city.GetGroupedResource(res).amount);
                       }
                   }),
                   null, true));

                content.Add(new ArtButton(RbButtonStyle.GodPower, new List<AbsRichBoxMember> { new RbText("+100", HudLib.GodPower_Color) },
                   new RbAction(() =>
                   {
                       foreach (var res in Resources)
                       {
                           city.AddGroupedResource(res, 100);
                       }
                   }),
                null, true));
            }
        }

        void conscriptTab(RichBoxContent content)
        {
            new ConscriptMenu2().ToHud(city, player, content);
        }

        void defenceTab(RichBoxContent content)
        {
            new DefenceMenu().ToHud(city, player, content);
        }

        void deliveryTab(RichBoxContent content)
        {
            new TransportMenu().ToHud(city, player, content);
            //new DeliveryMenu().ToHud(city, player, content);
        }

        public void burnToolTip()
        {
            RichBoxContent content = new RichBoxContent();

            content.text(DssRef.lang.CityOption_BurnItDown_Description);
        }
        
    }

    enum MenuTab
    {         
        Info,
        Statistics,
        Tag,
        Conscript,
        Economy,
        Resources,
        StockPile,
        Work,
        Trade,
        BlackMarket,
        Delivery,
        Build,
        Automation,
        Disband,
        Divide,
        Reassign,
        Progress,
        Mix,
        Help,
        Defence,
        CessPit,
        God_Recruit,

        Casual_Recruit,
        Casual_Build,
        NUM_NONE
    }

    enum MixTabEditType
    { 
        None,
        Stockpile,
        WorkPrio,
        BlackMarket,
    }

    struct ResourcesSubTab
    {
        public ResourceGroupType resourceGroup;
        public ResourceManagementType managementType;

        public ResourcesSubTab(ResourceManagementType managementType, ResourceGroupType resourceGroup)
        { 
            this.managementType = managementType;
            this.resourceGroup = resourceGroup;
        }

        public bool EqualTab(ResourcesSubTab other)
        { 
            return resourceGroup == other.resourceGroup && managementType == other.managementType;
        }
    }

    enum ProgressSubTab
    { 
        TechFieldStart,
        TechFieldNUM = TechFieldType.NUM_NONE,
        
        Experience,

        TechnologyInfo,
        //Schools,
        //Research,
        NUM
    }

    enum TagSubTab
    { 
        Tag,
        HudPin,
        TagSettings,
        NUM
    }

    enum MarketTab
    {
        BlackMarket,
        Convert,
        NUM
    }
}
