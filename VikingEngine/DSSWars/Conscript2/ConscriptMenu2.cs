using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.Wand.Display.GameDisplay;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Conscript;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.DetailObj.Data;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Interface.Component;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Presentation;
using VikingEngine.DSSWars.Resource;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;

namespace VikingEngine.Core.DSSWars.Conscript2
{
    struct ConscriptMenu2Selection
    {
        public PCity pcity = PCity.Empty;
        public int selectedOrder = -1;

        public BarracksCategory barracksFilter = BarracksCategory.All;
        public ConscriptMenu2Selection()
        { }
    }
    class ConscriptMenu2
    {
        City city;
        LocalPlayer player;
        ProgressQue que = new ProgressQue();

        public void ToHud(City city, LocalPlayer player, RichBoxContent content)
        {
            this.player = player;
            this.city = city;

            if (city.conscriptOrders.InBound_List(player.conscriptSel.selectedOrder))
            {
                //SELECTED ORDER
                HudLib.buildingMenuTitle(content, SpriteName.WarsDelivery, "Conscript order", 0,
                           player.conscriptSel.selectedOrder, city.transportRoutes.Count,
                           () => { player.conscriptSel.selectedOrder = -1; },
                           (int next) =>
                           {
                               player.conscriptSel.selectedOrder = Bound.SetRollover(player.conscriptSel.selectedOrder + next, 0, city.conscriptOrders.Count - 1);
                           });

                listAllBarracks(content, false);
                orderToHud(content);                
            }
            else
            {
                listAllBarracks(content, true);
                content.newLine();
                //LIST ALL
                listAllOrders(content);
                listProgress(content);
            }
        }

        void orderToHud(RichBoxContent content)
        {
            bool advanced = city.buildingStructure.greatHall || StartupSettings.UnlockAllProgress;
            ConscriptOrder currentStatus = city.conscriptOrders.array[player.conscriptSel.selectedOrder];
            int menCostNext = currentStatus.profile.menCost();
            SpriteName icon = new SoldierConscriptProfile() { conscript = currentStatus.profile }.Icon();

            //string typeName = null;
            //ItemResourceType[] weapons = null;
            //bool hasGuardOption = true;
            //switch (currentStatus.type)
            //{
            //    case BarracksCategory.Soldier:
            //        typeName = DssRef.lang.BuildingType_SoldierBarracks;
            //        weapons = ConscriptDataLib.SoldierWeapons;
            //        break;
            //    case BarracksCategory.Archer:
            //        typeName = DssRef.lang.BuildingType_ArcherBarracks;
            //        weapons = ConscriptDataLib.ArcherWeapons;
            //        break;
            //    case BarracksCategory.Warmashine:
            //        typeName = DssRef.lang.BuildingType_WarmachineBarracks;
            //        weapons = ConscriptDataLib.WarmachineWeapons;
            //        break;
            //    case BarracksCategory.Gun:
            //        typeName = DssRef.lang.BuildingType_GunBarracks;
            //        weapons = ConscriptDataLib.GunWeapons;
            //        break;
            //    case BarracksCategory.Cannon:
            //        typeName = DssRef.lang.BuildingType_CannonBarracks;
            //        weapons = ConscriptDataLib.CannonWeapons;
            //        break;
            //}

            //HudLib.buildingMenuTitle(content, icon, typeName, currentStatus.idAndPosition, city.selectedConscript,
            //    city.conscriptBuildings.Count, () => { city.selectedConscript = -1; },
            //    (int next) => {
            //        city.selectedConscript = Bound.SetRollover(city.selectedConscript + next, 0, city.conscriptBuildings.Count - 1);
            //    });
            BarracksCategoryLib.Properties(currentStatus.type, out _, out string typeName, out ItemResourceType[] weapons, out bool hasGuardOption);

            content.newParagraph();

            bool guardTab = currentStatus.profile.specialization == SpecializationType.CityGuard;

            if (hasGuardOption)
            {
                content.Add(new ArtOption(!guardTab,
                    new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsArmy),
                            new RbSpace(),
                            new RbText(DssRef.lang.Conscript_Soldiers_ArmyType) },
                    new RbAction1Arg<bool>(guardTabClick, false, RbSoundType.Option), new RbTooltip_Text(DssRef.lang.Conscript_Soldiers_ArmyType_Description)));
                content.Add(new ArtOption(guardTab,

                    new List<AbsRichBoxMember> {
                            new RbImage(SpriteName.WarsGuard),
                            new RbSpace(),
                            new RbText(DssRef.lang.Conscript_Soldiers_GuardType) },
                    new RbAction1Arg<bool>(guardTabClick, true, RbSoundType.Option), new RbTooltip_Text(DssRef.lang.Conscript_Soldiers_GuardType_Description)));


                void guardTabClick(bool guard)
                {
                    ConscriptOrder defaultProfile = new ConscriptOrder(currentStatus.type);
                    currentStatus.profile.specialization = guard ? SpecializationType.CityGuard : defaultProfile.profile.specialization;
                    if (guard)
                    {
                        currentStatus.profile.animal = ItemResourceType.NONE;
                    }
                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }

                content.Add(new RbSeperationLine());
            }
            ConscriptUnitCount unitCount = new ConscriptUnitCount(currentStatus.profile);
            if (advanced)
            {
                content.newParagraph();
                HudLib.Label(content, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_ManType));
                content.space();
                foreach (var item in ConscriptDataLib.MenTypes)
                {
                    IconName.Item(item, out SpriteName itemIcon, out _);

                    var buttonContent = new List<AbsRichBoxMember>(3) {
                        new RbImage(itemIcon),
                    };

                    if (city.GetGroupedResource(item).amount >= menCostNext)
                    {
                        buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                    }

                    var button = new ArtOption(item == currentStatus.profile.man, buttonContent,
                    new RbAction1Arg<ItemResourceType>(manClick, item, RbSoundType.Option),
                    new RbTooltip(manTooltip, new ManTooltipArgs() { item = item, count = unitCount.TotalMen, })
                    );

                    content.Add(button);

                    void manClick(ItemResourceType item)
                    {
                        currentStatus.profile.man = item;
                        city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                    }
                    void manTooltip(RichBoxContent content, object tag)
                    {
                        ManTooltipArgs args = (ManTooltipArgs)tag;

                        float skillBonus = args.item == ItemResourceType.NobleMen ? DssConst.NobelMenSkillBonusAdd : 0;

                        //HudLib.LabelAndText(content, SpriteName.cmdStatsHealth, DssRef.lang.SoldierStats_Health, TextLib.TwoDecimal(DssConst.Soldier_DefaultHealth));
                        HudLib.LabelAndText(content, SpriteName.WarsMobilityIcon, DssRef.lang.Conscript_Mobility, TextLib.TwoDecimal(SoldierData.Mobility(DssConst.Men_StandardWalkingSpeed)));

                        SkillbonusUi(content, skillBonus, true);

                        content.newParagraph();
                        IconName.Item(args.item, out var itemIcon, out var itemName);
                        content.h2(string.Format(DssRef.lang.Language_ItemCount, TextLib.LargeFirstLetter(itemName), args.count), HudLib.TitleColor_Head2);
                        if (args.item == ItemResourceType.NobleMen)
                        {
                            HudLib.LabelAndText(content, SpriteName.rtsUpkeepTime, string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.ResourceType_Gold), TextLib.PlusMinus(Money.ToGoldF(DssConst.NobleHouseMenCount * args.count)));
                        }
                        HudLib.LabelAndText(content, SpriteName.WarsResource_FoodSub, TextLib.LargeFirstLetter(string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.Resource_TypeName_Food)), TextLib.TwoDecimal(args.count * DssRef.storage.ruleset_instance.manFoodUpkeep));
                        content.text(DssRef.lang.Hud_Time_ValuePerSecond, HudLib.InfoYellow_Light);

                        content.newParagraph();
                        content.Add(new RbSeperationLine() { thick = true });

                        ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, args.item, content);
                    }
                }
            }

            content.newParagraph();
            HudLib.Label(content, DssRef.lang.Conscript_WeaponTitle);
            content.newLine();

            foreach (var weapon in weapons)
            {
                IconName.Item(weapon, out SpriteName weaponicon, out _);

                var buttonContent = new List<AbsRichBoxMember>(3) {
                        new RbImage(weaponicon),
                    };

                if (city.GetGroupedResource(weapon).amount >= unitCount.TotalWeapons)
                {
                    buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                }

                var button = new ArtOption(weapon == currentStatus.profile.weapon, buttonContent,
                new RbAction1Arg<ItemResourceType>(weaponClick, weapon, RbSoundType.Option),
                new RbTooltip(weaponTooltip, weapon)
                );

                content.Add(button);

                void weaponClick(ItemResourceType item)
                {
                    currentStatus.profile.weapon = item;
                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }
                void weaponTooltip(RichBoxContent content, object tag)
                {
                    ItemResourceType weapon = (ItemResourceType)tag;

                    var data = new SoldierConscriptProfile() { conscript = new ConscriptProfile() { weapon = weapon } }.createSoldierData();

                    IconName.Item(weapon, out SpriteName weaponicon, out string weaponname);
                    content.h1(weaponname, HudLib.TitleColor_Head);
                    content.newLine();
                    content.Add(new RbImage(SpriteName.warsArmyTag_Hit));
                    content.space();
                    content.Add(new RbText(TextLib.LabelColon(DssRef.lang.Conscript_WeaponDamage), HudLib.TitleColor_Label));
                    content.hspace();
                    content.Add(new RbText(ConscriptProfile.WeaponDamage(weapon, out int splashCount).ToString()));

                    if (splashCount > 0)
                    {
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.Add(new RbText(splashCount < 6 ? DssRef.lang.Conscript_SplashDamage : DssRef.lang.Conscript_HighSplashDamage));
                    }

                    switch (weapon)
                    {
                        case ItemResourceType.HandSpear:
                            content.newLine();
                            content.Add(new RbImage(SpriteName.warsArmyTag_Shield));
                            content.space();
                            content.Add(new RbText(TextLib.LabelColon(DssRef.lang.Conscript_ArmorHealth), HudLib.TitleColor_Label));
                            content.hspace();
                            content.Add(new RbText(TextLib.PlusMinus(DssConst.WeaponHealthAdd_Handspear)));
                            break;
                    }

                    if (data.blockReducingAttack_Inv < 1f)
                    {
                        content.newLine();
                        HudLib.BulletPoint(content);
                        content.Add(new RbText(DssRef.lang.Conscript_BlockReducingAttack));
                    }
                    ResourceLib.SoldierAbilities(weapon, content);


                    content.newLine();
                    content.Add(new RbImage(SpriteName.cmdParry));
                    content.space();
                    content.Add(new RbText(string.Format(DssRef.lang.Conscript_BlockPerSecond, TextLib.OneDecimal(1f / data.blocksRefillTimeSec))));
                    content.newLine();
                    content.Add(new RbText(DssRef.lang.Conscript_BlockDescription, HudLib.InfoYellow_Light));

                    content.newParagraph();
                    content.Add(new RbSeperationLine() { thick = true });
                    ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, weapon, content);

                }
            }

            ConscriptOptions conscriptOptions = new ConscriptOptions(currentStatus.profile);
            conscriptOptions.CheckLegal(ref currentStatus.profile);

            if (advanced)
            {
                content.newParagraph();
                HudLib.Label(content, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Shield));
                content.newLine();

                var shields = conscriptOptions.AvailableShields;
                foreach (var item in shields)
                {
                    IconName.Item(item, out SpriteName itemIcon, out _);

                    var buttonContent = new List<AbsRichBoxMember>(3) {
                        new RbImage(itemIcon),
                    };

                    if (city.GetGroupedResource(item).amount >= unitCount.TotalWeapons)
                    {
                        buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                    }

                    var button = new ArtOption(item == currentStatus.profile.shield, buttonContent,
                    new RbAction1Arg<ItemResourceType>(shieldClick, item, RbSoundType.Option),
                    new RbTooltip(shieldTooltip, item)
                    );

                    content.Add(button);

                    void shieldClick(ItemResourceType item)
                    {
                        currentStatus.profile.shield = item;
                        city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                    }
                    void shieldTooltip(RichBoxContent content, object tag)
                    {
                        ItemResourceType item = (ItemResourceType)tag;
                        if (item != ItemResourceType.NONE)
                        {
                            IconName.Item(item, out SpriteName icon, out string name);
                            content.h1(TextLib.LargeFirstLetter(name), HudLib.TitleColor_Head);

                            DssVar.Shields[item].ToHud(content);

                            ResourceLib.SoldierAbilities(item, content);

                            content.newParagraph();
                            content.Add(new RbSeperationLine() { thick = true });


                        }
                        ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, item, content);
                    }
                }
            }

            HudLib.Label(content, DssRef.lang.Conscript_ArmorTitle);
            content.newLine();




            foreach (var armorLvl in ConscriptDataLib.ArmorOptions)
            {
                var buttonContent = new List<AbsRichBoxMember>(3);
                if (city.GetGroupedResource(armorLvl).amount >= menCostNext)
                {
                    buttonContent.Add(new RbImage(SpriteName.warsResourceChunkAvailable));
                }
                if (armorLvl != ItemResourceType.NONE)
                {
                    IconName.Item(armorLvl, out SpriteName armoricon, out _);
                    buttonContent.Add(new RbImage(armoricon));
                }

                var button = new ArtOption(armorLvl == currentStatus.profile.armorLevel, buttonContent,
                    new RbAction1Arg<ItemResourceType>(armorClick, armorLvl, RbSoundType.Option),
                new RbTooltip(armorTooltip, armorLvl));
                content.Add(button);

                void armorClick(ItemResourceType item)
                {
                    currentStatus.profile.armorLevel = item;
                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }
                
            }

            if (advanced && !guardTab)
            {
                content.newParagraph();
                HudLib.Label(content, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Animal));
                content.newLine();

                foreach (var item in ConscriptDataLib.AnimalTypes)
                {
                    IconName.Item(item, out SpriteName itemIcon, out _);

                    var buttonContent = new List<AbsRichBoxMember>(3) { new RbImage(itemIcon) };

                    int animalCount = unitCount.TotalAnimals;
                    if (animalCount == 0)
                    {
                        var animalProp = ItemPropertyColl.Get(item);
                        animalCount = animalProp.soldierData.UnitCount();
                        if (!animalProp.Filter_IsRidingAnimal)
                        {
                            animalCount /= 2;
                        }
                    }

                    if (city.GetGroupedResource(item).amount >= animalCount)
                    {
                        buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                    }
                    var animalTip = new ManTooltipArgs() { item = item, count = unitCount.groupUnitCount, };
                    var button = new ArtOption(item == currentStatus.profile.animal, buttonContent,
                    new RbAction1Arg<ItemResourceType>(animalClick, item, RbSoundType.Option),
                    new RbTooltip(animalTooltip, animalTip)
                    );

                    content.Add(button);

                    void animalClick(ItemResourceType item)
                    {
                        currentStatus.profile.animal = item;
                        city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                    }
                    void animalTooltip(RichBoxContent content, object tag)
                    {
                        ManTooltipArgs args = (ManTooltipArgs)tag;

                        IconName.Item(args.item, out SpriteName icon, out string name);
                        content.h1(TextLib.LargeFirstLetter(name), HudLib.TitleColor_Head);
                        content.newLine();
                        var properties = ItemPropertyColl.Get(args.item);

                        HudLib.LabelAndText(content, SpriteName.WarsResource_Sword, DssRef.lang.Conscript_WeaponDamage, TextLib.PlusMinus(properties.soldierData.attackDamage));
                        HudLib.LabelAndText(content, SpriteName.warsArmyTag_Shield, DssRef.lang.Conscript_ArmorHealth, TextLib.PlusMinus(properties.soldierData.basehealth));
                        HudLib.LabelAndText(content, SpriteName.WarsMobilityIcon, DssRef.lang.Conscript_RiderMobility, TextLib.TwoDecimal(properties.soldierData.mobilityValue()));
                        HudLib.LabelAndText(content, SpriteName.WarsResource_Wagon2Wheel, DssRef.lang.Conscript_LightWagonMobility, TextLib.TwoDecimal(SoldierData.Mobility(properties.soldierData.lightWagonSpeed)));
                        HudLib.LabelAndText(content, SpriteName.WarsResource_WagonSteel, DssRef.lang.Conscript_HeavyWagonMobility, TextLib.TwoDecimal(SoldierData.Mobility(properties.soldierData.heavyWagonSpeed)));
                        HudLib.LabelAndText(content, SpriteName.NO_IMAGE, DssRef.lang.Conscript_TrainingTime, "+" + new TimeLength(DssConst.TrainingTimeSec_Mount).LongString());

                        content.newParagraph();
                        content.h2(DssRef.lang.Hud_Upkeep, HudLib.TitleColor_Head2);
                        HudLib.LabelAndText(content, SpriteName.WarsResource_FoodSub, TextLib.LargeFirstLetter(string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.Resource_TypeName_Food)), TextLib.TwoDecimal(properties.soldierData.animalFoodUpkeep(args.count)));
                        content.text(DssRef.lang.Hud_Time_ValuePerSecond, HudLib.InfoYellow_Dark);

                        content.newParagraph();
                        content.Add(new RbSeperationLine() { thick = true });

                        ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, args.item, content);
                    }
                }

                if (currentStatus.profile.animal != ItemResourceType.NONE)
                {
                    if (conscriptOptions.AvailableAnimalArmor != null)
                    {
                        content.newParagraph();
                        HudLib.Label(content, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_MountArmorTitle));
                        content.newLine();

                        foreach (var item in conscriptOptions.AvailableAnimalArmor)
                        {
                            IconName.Item(item, out SpriteName itemIcon, out _);

                            var buttonContent = new List<AbsRichBoxMember>(3) {
                                new RbImage(itemIcon),
                            };

                            if (city.GetGroupedResource(item).amount >= unitCount.TotalAnimals)
                            {
                                buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                            }

                            var button = new ArtOption(item == currentStatus.profile.mountArmor, buttonContent,
                            new RbAction1Arg<ItemResourceType>(mountArmorClick, item, RbSoundType.Option),
                            new RbTooltip(armorTooltip, item)
                            );

                            content.Add(button);
                            void mountArmorClick(ItemResourceType item)
                            {
                                currentStatus.profile.mountArmor = item;
                                city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                            }
                        }
                    }

                    if (conscriptOptions.AvailableWagons != null)
                    {
                        content.newParagraph();
                        HudLib.Label(content, TextLib.LargeFirstLetter(DssRef.lang.Resource_TypeName_Vehicle));
                        content.newLine();

                        foreach (var item in conscriptOptions.AvailableWagons)
                        {
                            IconName.Item(item, out SpriteName itemIcon, out _);

                            var buttonContent = new List<AbsRichBoxMember>(3) {
                                    new RbImage(itemIcon),
                                };

                            if (item != ItemResourceType.NONE)
                            {
                                var testProfile = currentStatus.profile;
                                testProfile.vehicle = item;
                                ConscriptUnitCount unitCount_wagon = new ConscriptUnitCount(testProfile);
                                int vehicleCount = unitCount_wagon.TotalVehicles;

                                if (city.GetGroupedResource(item).amount >= vehicleCount)
                                {
                                    buttonContent.Insert(0, new RbImage(SpriteName.warsResourceChunkAvailable));
                                }
                            }
                            var button = new ArtOption(item == currentStatus.profile.vehicle, buttonContent,
                            new RbAction1Arg<ItemResourceType>(vehicleClick, item, RbSoundType.Option),
                            new RbTooltip(vehicleTooltip, item)
                            );

                            content.Add(button);
                            void vehicleClick(ItemResourceType item)
                            {
                                currentStatus.profile.vehicle = item;
                                city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                            }
                            void vehicleTooltip(RichBoxContent content, object tag)
                            {
                                ItemResourceType item = (ItemResourceType)tag;

                                IconName.Item(item, out SpriteName icon, out string name);
                                content.h1(TextLib.LargeFirstLetter(name), HudLib.TitleColor_Head);
                                content.newLine();
                                var properties = ItemPropertyColl.Get(item);

                                HudLib.LabelAndText(content, SpriteName.WarsResource_Sword, DssRef.lang.Conscript_WeaponDamage, TextLib.PlusMinus(properties.soldierData.attackDamage));
                                HudLib.LabelAndText(content, SpriteName.warsArmyTag_Shield, DssRef.lang.Conscript_ArmorHealth, TextLib.PlusMinus(properties.soldierData.basehealth));

                                content.newParagraph();
                                content.Add(new RbSeperationLine() { thick = true });

                                ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, item, content);
                            }
                        }
                    }
                }
            }

            content.newParagraph();

            HudLib.Label(content, DssRef.lang.Conscript_TrainingTitle);
            content.newLine();
            TrainingLevel minLevel;
            TrainingLevel maxLevel = TrainingLevel.Skillful;
            if (city.cityCulture == CityCulture.CrabMentality)
            {
                maxLevel = TrainingLevel.Basic;
            }

            if (currentStatus.profile.man == ItemResourceType.NobleMen)
            {
                minLevel = TrainingLevel.Basic;
                maxLevel = TrainingLevel.Professional;
            }
            else
            {
                minLevel = TrainingLevel.Minimal;
            }

            if (currentStatus.profile.training < minLevel || currentStatus.profile.training > maxLevel)
            {
                currentStatus.profile.training = minLevel;
                city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
            }


            for (TrainingLevel training = minLevel; training <= maxLevel; training++)
            {
                var button = new ArtOption(training == currentStatus.profile.training, new List<AbsRichBoxMember>{
                        new RbImage(LangLib.Training_Icon(training)),
                        new RbText( LangLib.Training(training))
                    }, new RbAction1Arg<TrainingLevel>(trainingClick, training, RbSoundType.Option),
                new RbTooltip(trainingTooltip, new TrainingTooltipArgs() { training = training, buildtype = currentStatus.type, soldierCount = unitCount.TotalMen }));

                content.Add(button);
                
                void trainingClick(TrainingLevel training)
                {
                    currentStatus.profile.training = training;

                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }

                void trainingTooltip(RichBoxContent content, object tag)
                {
                    TrainingTooltipArgs args = (TrainingTooltipArgs)tag;

                    HudLib.LabelAndText(content, SpriteName.NO_IMAGE, DssRef.lang.Conscript_TrainingTime, new TimeLength(ConscriptProfile.TrainingTime(args.training, ItemResourceType.NONE, args.buildtype)).LongString());
                    HudLib.LabelAndText(content, SpriteName.NO_IMAGE, DssRef.lang.Conscript_AttackSpeed, TextLib.PercentTextWithSymbol(ConscriptProfile.TrainingAttackSpeed(args.training)));

                    HudLib.LabelAndText(content, SpriteName.rtsUpkeepTime, string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.ResourceType_Gold), TextLib.TwoDecimal(Money.ToGoldF(DssConst.TrainingCopperUpkeep[(int)args.training] * args.soldierCount)));
                    content.text(DssRef.lang.Hud_Time_ValuePerSecond, HudLib.InfoYellow_Light);
                }
            }

            if (advanced && !guardTab)
            {
                content.newParagraph();

                HudLib.Label(content, DssRef.lang.Conscript_SpecializationTitle);
                content.newLine();

                SpecializationType[] specializationTypes = currentStatus.profile.avaialableSpecializations();


                foreach (var specialization in specializationTypes)
                {
                    IconName.SpecializationTypeName(specialization, out var specIcon, out string specName);
                    var button = new ArtOption(specialization == currentStatus.profile.specialization, new List<AbsRichBoxMember>{
                            new RbImage(specIcon, 0.8f),
                        },
                    new RbAction1Arg<SpecializationType>(specializationClick, specialization, RbSoundType.Option),
                    new RbTooltip(specializationToolTip, specialization));

                    content.Add(button);

                    void specializationClick(SpecializationType specialization)
                    {
                        currentStatus.profile.specialization = specialization;
                        city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                    }

                    void specializationToolTip(RichBoxContent content, object tag)
                    {
                        SpecializationType specialization = (SpecializationType)tag;
                        IconName.SpecializationTypeName(specialization, out var specIcon, out string specName);

                        content.h1(specIcon, specName, HudLib.TitleColor_Head);

                        content.newParagraph();
                        content.text(string.Format(DssRef.lang.Conscript_SpecializationDescription, TextLib.PercentTextWithSymbol(DssConst.Conscript_SpecializePercentage)), HudLib.InfoYellow_Light);
                    }
                }
            }

            content.newParagraph();
            HudLib.Label(content, DssRef.lang.Hud_PurchaseTitle_Cost);
            content.newLine();
            RichBoxContent costButtonContent = new RichBoxContent();
            resourcesToMenu(costButtonContent, city, currentStatus, true);
            content.Add(new ArtButton(RbButtonStyle.Outline, costButtonContent, null, new RbTooltip((RichBoxContent tooltipContent, object tag) =>
            {
                resourcesToMenu(tooltipContent, city, currentStatus, false);
            })));

            content.newParagraph();
            que.labelToHud(content);
            //progress(currentStatus);
            que.buttonsToHud(player, content, queClick, currentStatus.que, BarracksStatus.MaxQue, true);

            void queClick(int length)
            {
                currentStatus.que = length;
                city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
            }

            content.newParagraph();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsWorker), new RbSpace(), new RbText(DssRef.lang.Conscript_MaxPopulation) },
                maxPopulationProperty, new RbTooltip_Text(DssRef.lang.Conscript_MaxPopulation_Description)));
            content.newLine();
            content.Add(new ArtCheckbox(new List<AbsRichBoxMember> { new RbImage(SpriteName.WarsResource_Food), new RbSpace(), new RbText(DssRef.lang.Conscript_FoodAbundance) },
                maxFoodProperty, new RbTooltip_Text(DssRef.lang.Conscript_FoodAbundance_Description)));


            bool maxPopulationProperty(object tag, bool setValue, bool value)
            {
                if (setValue)
                {
                    currentStatus.requireMaxPopulation = value;
                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }
                return currentStatus.requireMaxPopulation;
            }
            bool maxFoodProperty(object tag, bool setValue, bool value)
            {
                if (setValue)
                {
                    currentStatus.requireMaxFood = value;
                    city.conscriptOrders.array[player.conscriptSel.selectedOrder] = currentStatus;
                }
                return currentStatus.requireMaxFood;
            }

            content.newParagraph();
            HudLib.Label(content, DssRef.lang.Hud_PurchaseTitle_Gain);
            content.newLine();
            content.Add(new ArtButton(RbButtonStyle.HoverArea, resultContent(currentStatus, false), null, new RbTooltip(resultTooltip)));

            RichBoxContent resultContent(ConscriptOrder profile, bool darkText)
            {
                RichBoxContent content = new RichBoxContent();
                //BarracksStatus profile = get();
                var conscriptPreview = new SoldierConscriptProfile() { conscript = profile.profile };
                var soldierPreview = conscriptPreview.createSoldierData();
                int count = soldierPreview.UnitCount();
                content.Add(new RbText(count.ToString(), null, LoadedFont.Bold));
                content.space();
                content.Add(new RbImage(AllUnits.UnitFilterIcon(conscriptPreview.filterType())));
                content.hspace();
                content.Add(new RbText(profile.profile.TypeName(), darkText ? HudLib.TitleColor_TypeName_Dark : HudLib.TitleColor_TypeName));

                content.space();

                profile.profile.toHud(content, true);
                return content;
            }
            void resultTooltip(RichBoxContent content, object tag)
            {
                var conscriptPreview = new SoldierConscriptProfile() { conscript = currentStatus.profile };
                var soldierPreview = conscriptPreview.createSoldierData();

                int count = soldierPreview.UnitCount();
                HudLib.LabelAndText(content, AllUnits.UnitFilterIcon(conscriptPreview.filterType()),
                    DssRef.lang.SoldierStats_UnitCount, count.ToString());

                float strengthValue = AllUnits.GroupStrengh(count, ref soldierPreview, true);
                HudLib.LabelAndText(content, SpriteName.WarsStrengthIcon, DssRef.lang.Hud_StrengthRating, TextLib.OneDecimal(strengthValue));
                
                content.newParagraph();
                content.h2(DssRef.lang.SoldierStats_Title, HudLib.TitleColor_Head2);
                soldierPreview.StatsToHud(content);
            }
            //content.newParagraph();
            //HudLib.copyPaste(content, player,
            //    new RbAction1Arg<LocalPlayer>(city.copyConscript, player, RbSoundType.Copy),
            //     new RbAction1Arg<LocalPlayer>(city.pasteConscript, player, RbSoundType.Paste));

            void armorTooltip(RichBoxContent content, object tag)
            {
                ItemResourceType armor = (ItemResourceType)tag;
                IconName.Item(armor, out SpriteName armoricon, out string armorname);
                content.h1(armorname, HudLib.TitleColor_Head);
                content.newLine();

                HudLib.LabelAndText(content, SpriteName.warsArmyTag_Shield, DssRef.lang.Conscript_ArmorHealth, ConscriptProfile.ArmorHealth(armor).ToString());

                if (armor != ItemResourceType.NONE)
                {
                    ResourceLib.SoldierAbilities(armor, content);

                    content.newParagraph();
                    content.Add(new RbSeperationLine() { thick = true });
                    ResourceLib.FullResourceInfo(player.pfaction.GetFaction(), city, armor, content);

                }
            }
        }
        

        public static void SkillbonusUi(RichBoxContent content, float skillBonus, bool add)
        {
            //HudLib.LabelAndText(content, SpriteName.WarsStrengthIcon, DssRef.lang.Conscript_SkillBonus, TextLib.PercentAddText(skillBonus));

            content.newLine();
            content.Add(new RbBeginTitle());
            content.Add(new RbImage(SpriteName.WarsStrengthIcon));
            content.space();
            content.Add(new RbText(DssRef.lang.Conscript_SkillBonus + ":", HudLib.TitleColor_Label));
            content.hspace();

            bool positive;
            if (add)
            {
                positive = skillBonus >= 0;
                content.Add(new RbText(TextLib.PercentAddTextF(skillBonus)));
            }
            else
            {
                positive = skillBonus >= 1;
                content.Add(new RbText(TextLib.PercentText(skillBonus)));
            }

            content.newLine();
            content.Add(new RbImage(SpriteName.WarsAttackSpeedIcon));
            content.Add(new RbText(DssRef.lang.Conscript_AttackSpeed + ":", HudLib.InfoYellow_Dark));
            content.hspace();
            if (add)
            {
                content.Add(new RbText(TextLib.PercentAddTextF(skillBonus), HudLib.InfoYellow_Light));
            }
            else
            {
                content.Add(new RbText(TextLib.PercentText(skillBonus), HudLib.InfoYellow_Light));
            }

            content.newLine();
            content.Add(new RbImage(SpriteName.warsArmyTag_Shield));
            content.Add(new RbText(DssRef.lang.Conscript_ArmorHealth + ":", HudLib.InfoYellow_Dark));
            content.hspace();
            if (add)
            {
                content.Add(new RbText(TextLib.PercentAddTextF(skillBonus), HudLib.InfoYellow_Light));
            }
            else
            {
                content.Add(new RbText(TextLib.PercentText(skillBonus), HudLib.InfoYellow_Light));
            }
        }
        public static void resourcesToMenu(RichBoxContent content, City city, ConscriptOrder currentStatus, bool compact)
        {
            ConscriptUnitCount unitCount = new ConscriptUnitCount(currentStatus.profile);
            //currentStatus.unitsNeeded = unitCount.groupUnitCount;
            //currentStatus.payItems(city, CommitOption.Preview, out int totalMen);
            if (!compact)
            {
                content.h2(DssRef.lang.Hud_PurchaseTitle_Cost, HudLib.TitleColor_Head2);
            }
            resource(content, currentStatus.profile.man, unitCount.menPerUnit);
            resource(content, currentStatus.profile.weapon, unitCount.weaponsPerUnit);
            resource(content, currentStatus.profile.shield, unitCount.menPerUnit);
            resource(content, currentStatus.profile.armorLevel, unitCount.menPerUnit);
            resource(content, currentStatus.profile.animal, unitCount.animalsPerUnit);
            resource(content, currentStatus.profile.mountArmor, unitCount.animalsPerUnit);
            resource(content, currentStatus.profile.vehicle, unitCount.vehiclesPerUnit);

            if (currentStatus.profile.specialization == SpecializationType.CityGuard)
            {
                //content.newParagraph();
                //content.h2(DssRef.lang.Hud_PurchaseTitle_Requirement, HudLib.TitleColor_Label);
                int totalMen = unitCount.groupUnitCount * unitCount.menPerUnit;
                content.newLine();
                //HudLib.BulletPoint(content);
                bool available = totalMen <= city.AvailableGuardHousing();
                content.Add(new RbImage(available ? SpriteName.warsResourceChunkAvailable : SpriteName.warsResourceChunkNotAvailable));
                content.space();
                HudLib.ResourceCost(content, SpriteName.WarsBuild_GuardOffice, DssRef.lang.GuardHousingCount, totalMen, city.AvailableGuardHousing());
            }

            if (!compact)
            {
                content.newParagraph();
                content.h2(DssRef.lang.Hud_Upkeep, HudLib.TitleColor_Head2);
                float goldUpkeep = Money.ToGoldF(unitCount.TotalMen * currentStatus.profile.copperUpkeepPerSoldier());
                HudLib.LabelAndText(content, SpriteName.rtsUpkeep, TextLib.LargeFirstLetter(string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.ResourceType_Gold)), TextLib.TwoDecimal(goldUpkeep));
                float foodUpkeep = unitCount.TotalMen * DssRef.storage.ruleset_instance.manFoodUpkeep;
                if (currentStatus.profile.animal != ItemResourceType.NONE)
                {
                    foodUpkeep += ItemPropertyColl.Get(currentStatus.profile.animal).soldierData.animalFoodUpkeep(unitCount.groupUnitCount);
                }
                HudLib.LabelAndText(content, SpriteName.WarsResource_FoodSub, TextLib.LargeFirstLetter(string.Format(DssRef.lang.Language_XUpkeep, DssRef.lang.Resource_TypeName_Food)), TextLib.TwoDecimal(foodUpkeep));
                content.text(DssRef.lang.Hud_Time_ValuePerSecond, HudLib.InfoYellow_Light);
            }

            void resource(RichBoxContent content, ItemResourceType resource, int perUnitCount)
            {
                if (resource != ItemResourceType.NONE && perUnitCount > 0)
                {
                    if (compact)
                    {
                        HudLib.BulletSeperationPoint(content);
                    }
                    else
                    {
                        content.newLine();
                    }
                    var resourceGroup = city.GetGroupedResource(resource);
                    int needCount = unitCount.groupUnitCount * perUnitCount;
                    bool available = resourceGroup.amount >= needCount;
                    IconName.Item(resource, out SpriteName icon, out string name);

                    content.Add(new RbImage(available ? SpriteName.warsResourceChunkAvailable : SpriteName.warsResourceChunkNotAvailable));
                    content.hspace();

                    if (compact)
                    {
                        content.Add(new RbText(needCount.ToString(), HudLib.ResourceCostColor(available)));
                        content.hspace();
                        content.Add(new RbImage(icon));

                    }
                    else
                    {
                        if (icon != SpriteName.NO_IMAGE)
                        {
                            content.Add(new RbImage(icon));
                            content.space(0.5f);
                        }

                        string text = string.Format(DssRef.lang.Hud_Purchase_ResourceCostOfAvailable,
                            TextLib.LargeFirstLetter(name), needCount.ToString(), TextLib.LargeNumber(resourceGroup.amount));

                        content.Add(new RbText(text, HudLib.ResourceCostColor(available)));
                    }
                }
            }
        }

        void listAllBarracks(RichBoxContent content, bool asFilter)
        {
            BarracksCategory first = asFilter ? 0 : BarracksCategory.Soldier;
            for (BarracksCategory type = first; type < BarracksCategory.AnimalTrainer; type++)
            {
                BarracksCategoryLib.Properties(type, out SpriteName icon, out string typeName, out _, out _);
                RichBoxContent buttonContent = new RichBoxContent();
                buttonContent.Add(new RbImage(icon));
                if (type != BarracksCategory.All)
                {
                    int capacity = city.buildingStructure.BarracksCapacity(type);
                    buttonContent.Add(new RbSpace(0.5f));
                    buttonContent.Add(new RbText(TextLib.LargeNumber(capacity)));
                }

                if (asFilter)
                {
                    content.Add(new ArtButton(type == player.conscriptSel.barracksFilter ? RbButtonStyle.FilterSelected : RbButtonStyle.Filter,
                        buttonContent, new RbAction1Arg<BarracksCategory>((BarracksCategory selected) => { player.conscriptSel.barracksFilter = selected; }, type),
                        new RbTooltip_Text(typeName)));
                }
                else
                {
                    content.Add(new ArtButton(type == player.conscriptSel.barracksFilter ? RbButtonStyle.SubTabSelected : RbButtonStyle.SubTabNotSelected,
                        buttonContent, new RbAction1Arg<BarracksCategory>((BarracksCategory selected) => {
                            player.conscriptSel.barracksFilter = selected;
                            city.conscriptOrders.array[player.conscriptSel.selectedOrder].applyBarracks(selected); }, type),
                        new RbTooltip_Text(typeName)));
                }
            }
        }

        void listAllOrders(RichBoxContent content)
        {
            content.Add(new ArtButton(RbButtonStyle.Primary, new List<AbsRichBoxMember> { new RbText("Add order") },
                new RbAction(() =>
                {
                    ConscriptOrder order = new ConscriptOrder(player.conscriptSel.barracksFilter);
                    player.conscriptSel.selectedOrder = city.conscriptOrders.Count;
                    city.conscriptOrders.Add(order);
                })));

            content.newParagraph();
            content.h2("Orders", HudLib.TitleColor_Head2);
            if (city.conscriptOrders.Count == 0)
            {
                content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);
            }
            else
            {
                for (int i = 0; i < city.conscriptOrders.Count; i++)
                {
                    content.newLine();
                    RichBoxContent buttonContent = new RichBoxContent();
                    city.conscriptOrders[i].toHud(buttonContent);
                    content.Add(new ArtButton(RbButtonStyle.ListItem, buttonContent,
                        new RbAction1Arg<int>((int selected) =>
                        {
                            player.conscriptSel.selectedOrder = selected;
                        }, i)));

                    content.Add(new ArtButton(RbButtonStyle.Secondary, new List<AbsRichBoxMember> { new RbImage(SpriteName.EditorRemoveCross) },
                        new RbAction1Arg<int>((int selected) =>
                        {
                            city.conscriptOrders.RemoveAt(selected);
                        }, i), new RbTooltip_Text(DssRef.lang.Hud_Delete)));
                }
            }
        }

        void listProgress(RichBoxContent content)
        {
            content.Add(new RbSeperationLine());
            content.h2("In progress", HudLib.TitleColor_Head2);
           
            if (city.conscriptProcesses.Count == 0)
            {
                //EMPTY
                content.text(DssRef.lang.Hud_EmptyList, HudLib.InfoYellow_Light);

                if (city.buildingStructure.AllBarracksCount() == 0)
                {
                    content.newParagraph();
                    content.h2(DssRef.lang.Hud_PurchaseTitle_Requirement, HudLib.TitleColor_Label);
                    content.newLine();
                    content.Add(new RbImage(SpriteName.WarsBuild_Barracks));
                    content.space();
                    content.Add(new RbText(DssRef.lang.BuildingType_Barracks));
                }
                
            }
            else
            {
                content.text(DssRef.lang.HUD_ClickToCancel, HudLib.TitleColor_Action);

                var processC = city.conscriptProcesses.counter();
                while (processC.Next())
                {
                    content.newLine();
                    RichBoxContent buttonContent = new RichBoxContent();
                    processC.sel.toHud(buttonContent);
                    content.Add(new ArtButton(RbButtonStyle.Secondary, buttonContent,
                        new RbAction1Arg<int>((int selected)=> {
                            ConscriptOrder.returnItems(city, processC.sel.inProgress);
                            city.conscriptProcesses.RemoveAt(selected, false); 
                        }, processC.CurrentIndex), null));
                }

            }
        }

        struct ManTooltipArgs
        {
            public ItemResourceType item;
            public int count;
        }
        struct TrainingTooltipArgs
        {
            public TrainingLevel training;
            public BarracksCategory buildtype;
            public int soldierCount;
        }
    }
}
