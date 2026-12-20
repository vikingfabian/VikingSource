
using Microsoft.Xna.Framework;
using Sentry;
using System;
using System.Collections.Generic;
using VikingEngine;
using VikingEngine.Core.DSSWars.Work;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.Interface;
using VikingEngine.DSSWars.Players;
using VikingEngine.DSSWars.Players.Orders;
using VikingEngine.DSSWars.Resource;
using VikingEngine.DSSWars.XP;
using VikingEngine.Graphics;
using VikingEngine.HUD.RichBox;
using VikingEngine.HUD.RichBox.Artistic;
using VikingEngine.LootFest.GO.Gadgets;


namespace VikingEngine.DSSWars.Work
{
    struct WorkTemplate
    {
        public const byte NoPrio = 0;
        public const byte MinPrio = 1;
        public const byte MaxPrio = 5;
        public const int SafeGuardPrio = MaxPrio + 1;

        public static readonly int COUNT = (int)WorkPriorityType.NUM_NONE;


        bool isCity;
        public int workComponentStartIndex;
      
        public static void InitComponents(WorkPriority[] work, int startIndex)
        {
            work[startIndex + (int)WorkPriorityType.move].value = 3;
            work[startIndex + (int)WorkPriorityType.collectWater].value = (byte)(DssRef.storage.ruleset_instance.module_foodAndWater? 3 : 0);
            work[startIndex + (int)WorkPriorityType.wood].value = 2;
            work[startIndex + (int)WorkPriorityType.stone].value = 2;
            work[startIndex + (int)WorkPriorityType.collectClay].value = 1;
            work[startIndex + (int)WorkPriorityType.craftBrick].value = 1;
            work[startIndex + (int)WorkPriorityType.craftFuel].value = 1;
            work[startIndex + (int)WorkPriorityType.farmFood].value = (byte)(DssRef.storage.ruleset_instance.module_foodAndWater ? 4 : 0); ;
            work[startIndex + (int)WorkPriorityType.farmRawFood].value = (byte)(DssRef.storage.ruleset_instance.module_foodAndWater ? 1 : 0); ;
            work[startIndex + (int)WorkPriorityType.craftBeer].value = 1;

            work[startIndex + (int)WorkPriorityType.smeltIron].value = 3;
            work[startIndex + (int)WorkPriorityType.craftSharpStick].value = 1;
            work[startIndex + (int)WorkPriorityType.craftPaddedArmor].value = 1;
            work[startIndex + (int)WorkPriorityType.farmfuel].value = 2;
            work[startIndex + (int)WorkPriorityType.farmlinen].value = 3;
            work[startIndex + (int)WorkPriorityType.landSurveyingInsideBorders].value = 1;
            work[startIndex + (int)WorkPriorityType.bogiron].value = 1;
            work[startIndex + (int)WorkPriorityType.miningIron].value = 3;
            work[startIndex + (int)WorkPriorityType.trading].value = 2;
            work[startIndex + (int)WorkPriorityType.autoBuild].value = 1;
            work[startIndex + (int)WorkPriorityType.buildOrders].value = 2;
            work[startIndex + (int)WorkPriorityType.smeltGold].value = 3;
        }
        WorkPriority[] Work()
        {
            return isCity ? DssRef.world.cityWork : DssRef.world.factionWork;
        }
        /*
        public void applyUnlock(Unlocks unlocks)
        {
            //new
            WorkPriority[] work = Work();


            // Coinage
            work[workComponentStartIndex + (int)WorkPriorityType.coinmaker_copper].unlocked = unlocks.coinMaking;
            work[workComponentStartIndex + (int)WorkPriorityType.coinmaker_bronze].unlocked = unlocks.coinMaking;
            work[workComponentStartIndex + (int)WorkPriorityType.coinmaker_silver].unlocked = unlocks.coinMaking;
            work[workComponentStartIndex + (int)WorkPriorityType.coinmaker_mithril].unlocked = unlocks.coinMaking;

            // Tools
            work[workComponentStartIndex + (int)WorkPriorityType.craftToolkit].unlocked = unlocks.item_tools;

            // Advanced Metals
            work[workComponentStartIndex + (int)WorkPriorityType.craftCastIron].unlocked = unlocks.item_castIron;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMithril].unlocked = unlocks.item_castMithril;

            // Iron Tier
            work[workComponentStartIndex + (int)WorkPriorityType.smeltIron].unlocked = unlocks.item_Iron; // Mapped craft_iron to smeltIron
            work[workComponentStartIndex + (int)WorkPriorityType.craftShortSword].unlocked = unlocks.item_Sword;
            work[workComponentStartIndex + (int)WorkPriorityType.craftSword].unlocked = unlocks.item_Sword;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMailArmor].unlocked = unlocks.item_IronArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftHeavyMailArmor].unlocked = unlocks.item_IronArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMountMailArmor].unlocked = unlocks.item_IronArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMountHeavyMailArmor].unlocked = unlocks.item_IronArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftWarhammer].unlocked = unlocks.item_Sword;

            // work[resourceComponentStartIndex + (int)WorkPriorityType.craftKnightslance].unlocked = unlocks.item_Sword; // TODO: Add 'craftKnightslance' to Enum

            // Steel Tier
            work[workComponentStartIndex + (int)WorkPriorityType.craftBloomeryIron].unlocked = unlocks.item_Steel;
            work[workComponentStartIndex + (int)WorkPriorityType.craftSteel].unlocked = unlocks.item_Steel;
            work[workComponentStartIndex + (int)WorkPriorityType.craftLongSword].unlocked = unlocks.item_LongSword;
            work[workComponentStartIndex + (int)WorkPriorityType.craftTwoHandSword].unlocked = unlocks.item_LongSword;
            work[workComponentStartIndex + (int)WorkPriorityType.craftPlateArmor].unlocked = unlocks.item_SteelArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftFullPlateArmor].unlocked = unlocks.item_SteelArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMountPlateArmor].unlocked = unlocks.item_SteelArmor;
            work[workComponentStartIndex + (int)WorkPriorityType.craftMountFullPlateArmor].unlocked = unlocks.item_SteelArmor;

            // Siege Engines
            work[workComponentStartIndex + (int)WorkPriorityType.craftCatapult].unlocked = unlocks.item_catapult;
            work[workComponentStartIndex + (int)WorkPriorityType.craftManuBallista].unlocked = unlocks.item_catapult;
            work[workComponentStartIndex + (int)WorkPriorityType.craftCrossbow].unlocked = unlocks.item_crossbow;

            // Black Powder
            work[workComponentStartIndex + (int)WorkPriorityType.craftBlackPowder].unlocked = unlocks.item_blackPowder;
            work[workComponentStartIndex + (int)WorkPriorityType.craftBullet].unlocked = unlocks.item_blackPowder;
            work[workComponentStartIndex + (int)WorkPriorityType.craftHandCannon].unlocked = unlocks.item_blackPowder;
            work[workComponentStartIndex + (int)WorkPriorityType.craftHandCulverin].unlocked = unlocks.item_blackPowder;

            // Gunpowder
            work[workComponentStartIndex + (int)WorkPriorityType.craftGunPowder].unlocked = unlocks.item_gunPowder;
            work[workComponentStartIndex + (int)WorkPriorityType.craftRifle].unlocked = unlocks.item_gunPowder;
            work[workComponentStartIndex + (int)WorkPriorityType.craftBlunderbuss].unlocked = unlocks.item_gunPowder;

            // Cannons
            work[workComponentStartIndex + (int)WorkPriorityType.craftSiegeCannonBronze].unlocked = unlocks.item_cannon;
            work[workComponentStartIndex + (int)WorkPriorityType.craftManCannonBronze].unlocked = unlocks.item_cannon;
            work[workComponentStartIndex + (int)WorkPriorityType.craftSiegeCannonIron].unlocked = unlocks.item_cannon;
            work[workComponentStartIndex + (int)WorkPriorityType.craftManCannonIron].unlocked = unlocks.item_cannon;
        }
        */
        public WorkTemplate(bool isCity, int index)
        {
            this.isCity = isCity;
            workComponentStartIndex = index * COUNT;
        }

        public void writeGameState(System.IO.BinaryWriter w)
        {
            WorkPriority[] work = Work();
            int exEnd = workComponentStartIndex + COUNT;

            for (int i = workComponentStartIndex; i < exEnd; i++)
            {
                work[i].writeGameState(w, isCity);
            }
        }
        public void readGameState(System.IO.BinaryReader r, int subversion, bool isCity)
        {   
            this.isCity = isCity;

            WorkPriority[] work = Work();
            int exEnd = workComponentStartIndex + COUNT;

            for (int i = workComponentStartIndex; i < exEnd; i++)
            {
                work[i].readGameState(r, subversion, isCity);
            }
        }

        public void setAllToFollowFactionAndUpdate(City city, WorkTemplate factionTemplate)
        {
            setAllToFollowFaction();
            onFactionChange(city, factionTemplate, false);
        }

        public void onFactionChange(City city, WorkTemplate factionTemplate, bool duringStartup)
        {
            for (int i = 0; i < COUNT; i++)
            {
                var factionValue = DssRef.world.factionWork[factionTemplate.workComponentStartIndex + i];
                DssRef.world.cityWork[workComponentStartIndex + i].onFactionValueChange(factionValue);
            }

            if (!duringStartup)
            {
                city.workTemplate.checkBuildMax(city);
            }
        }

        public void setAllToFollowFaction()
        {
            WorkPriority[] work = Work();
            int exEnd = workComponentStartIndex + COUNT;

            for (int i = workComponentStartIndex; i < exEnd; i++)
            {
                work[i].followFaction = true;
            }
        }

        public void setWorkPrio(WorkPriorityType priorityType, byte set)
        {
            ref var work = ref GetRefWorkPriority(priorityType);
            work.value = set;
            work.followFaction = false;
        }

        public void setWorkPrio(WorkPriorityType priorityType, byte set, bool fullStock)
        {
            ref var work = ref GetRefWorkPriority(priorityType);
            work.value = set;
            work.followFaction = false;
            work.waitForStockpile = fullStock;
        }

        public void followFactionClick(City city, WorkPriorityType priorityType, WorkTemplate factionTemplate)
        {
            ref var work = ref GetRefWorkPriority(priorityType);
            work.followFaction = !work.followFaction;
            work.onFactionValueChange(factionTemplate.Get(priorityType));
            //SetWorkPriority(prioType, work);
            if (priorityType == WorkPriorityType.buildOrders)
            {
                checkBuildMax(city);
            }
        }

        public void checkBuildMax(City city)
        {

            if (city != null)
            {
                int max = city.MaxBuildPrio();
                ref var work = ref GetRefWorkPriority(WorkPriorityType.buildOrders);
                if (work.value > max)
                {
                    work.value = (byte)max;
                }
            }
        }

        public WorkPriority GetWorkPriority(ItemResourceType item, out bool hasPriority, out WorkPriorityType priorityType)
        {
            
            priorityType = ItemPropertyColl.Get(item).work1;
            if (priorityType == WorkPriorityType.NUM_NONE)
            {
                hasPriority = false;
                return WorkPriority.Empty;
            }
            else
            {
                hasPriority = true;
                return Work()[workComponentStartIndex + (int)priorityType];
            }
        }

        public ref WorkPriority GetRefWorkPriority(WorkPriorityType priorityType)
        {
            return ref Work()[workComponentStartIndex + (int)priorityType];
        }

        public WorkPriority Get(WorkPriorityType priorityType)
        {
            return Work()[workComponentStartIndex + (int)priorityType];
        }
        public void Set(WorkPriorityType priorityType, WorkPriority work)
        {
            Work()[workComponentStartIndex + (int)priorityType] = work;
        }

        public void SetWorkPriority(ItemResourceType item, WorkPriority work)
        {
            var priorityType = ItemPropertyColl.Get(item).work1;
            if (priorityType != WorkPriorityType.NUM_NONE)
            {
                Work()[workComponentStartIndex + (int)priorityType] = work;
            }
        }
        public void SetWorkPriority(WorkPriorityType priorityType, WorkPriority work)
        {
            if (priorityType != WorkPriorityType.NUM_NONE)
            {
                Work()[workComponentStartIndex + (int)priorityType] = work;
            }
        }

        public void toHud(Players.LocalPlayer player, RichBoxContent content, ResourceGroupType tab, Faction faction, City city)
        {
            var workList = WorkLib.ViewOrder_Group_Work[(int)tab];

            foreach (var workType in workList)
            {
                var work = Get(workType);
                work.toHud(workType, player, content, city, faction);
            }
        }
        
    }

    struct WorkPriority
    {
        public static readonly WorkPriority Empty = new WorkPriority();

        public byte value;
        public bool followFaction;
        //public bool unlocked;

        /// <summary>
        /// Used by butcher and minter
        /// </summary>
        public bool waitForStockpile;
        public bool useWorkerCountLimit;
        /// <summary>
        /// Player set limit
        /// </summary>
        public ushort workerCountLimit;

        public WorkPriority()
        {
            followFaction = true;
            //unlocked = true;
        }

        public WorkPriority(byte defaultVal)//, bool safeguard)
        {
            followFaction = true;
            //unlocked = true;
            value = defaultVal;
            useWorkerCountLimit = true;
            workerCountLimit = 4;
        }
        
        public void set(int value)
        { 
            this.value = (byte)value;
            followFaction = false;
        }

        public void onFactionValueChange(WorkPriority factionTemplate)
        {
            if (followFaction/* && unlocked*/)
            {
                value = factionTemplate.value;
            }
        }
        public void titleToHud(RichBoxContent content, string name, SpriteName sprite1, SpriteName sprite2)
        {
            content.Add(new RbImage(sprite1));
            if (sprite2 != SpriteName.NO_IMAGE)
            {
                content.Add(new RbImage(sprite2));
            }
            content.hspace();
            content.Add(new RbText(name, HudLib.TitleColor_Label));


        }
        public void toHud(WorkPriorityType priorityType, LocalPlayer player, RichBoxContent content, City city, Faction faction, int? profilePropertyIndex = null)
        {
            var prop = WorkPropertyColl.Get(priorityType);

            //if (prop.techRequirement == Core.DSSWars.XP.TechTree.TechNodeType.NUM_NONE ||
            //    city.GetProgress(prop.techRequirement).points_bUnlocked_non_bComplete.Flag3)
            //{

            int? mineCount = null;
            if (prop.relatedMine.HasValue && city != null)
            {
                mineCount = city.terrainStructure.Get(prop.relatedMine.Value);
            }

            if (profilePropertyIndex == null)
            {
                content.newLine();
            }
            var infoContent = new List<AbsRichBoxMember>(2);
            infoContent.Add(new RbImage(prop.icon1));
            if (prop.icon2 != SpriteName.NO_IMAGE)
            {
                infoContent.Add(new RbImage(prop.icon2));
            }

            Faction playerFaction = player != null ? player.pfaction.GetFaction() : faction;

            var infoButton = new ArtButton(RbButtonStyle.HoverArea, infoContent, null, new RbTooltip(workTooltip, new WorkTooltipArgs()
            {
                Faction = playerFaction,
                City = city,
                Name = prop.name,
                resourceInfo = prop.relatedResource1,
                mineCount = mineCount,
                viewMode = prop.workView,
                secondaryResourceInfo = prop.relatedResource2
            }));

            content.Add(infoButton);
            content.Add(new RbTab(0.2f));

            if (profilePropertyIndex == null && mineCount.HasValue && mineCount <= 0 && city != null)
            {
                content.Add(new RbText(DssRef.lang.Work_NoMines, HudLib.NotAvailableColor));
            }
            else if (prop.techRequirement == Core.DSSWars.XP.TechTree.TechNodeType.NUM_NONE ||
                (city != null && city.GetProgress(prop.techRequirement).points_bUnlocked_non_bComplete.Flag3))
            {
                priorityToHud(player, content, priorityType, faction, city, profilePropertyIndex);
            }
            else
            {
                content.Add(new RbImage(SpriteName.birdLock));
            }
        }

        struct WorkTooltipArgs
        {
            public Faction Faction;
            public City City;
            public string Name;

            public ItemResourceType resourceInfo;
            public ItemResourceType secondaryResourceInfo;
            public int? mineCount;
            public WorkViewMode viewMode;
        }

        void workTooltip(RichBoxContent content, object tag)
        {
            WorkTooltipArgs args = (WorkTooltipArgs)tag;
            content.h1(args.Name, HudLib.TitleColor_Head);

            if (args.viewMode == WorkViewMode.Slaughter)
            {
                var properties = ItemPropertyColl.Get(args.secondaryResourceInfo);
                properties.bp1.toMenu(content, args.City, false, true);
            }


            if (args.resourceInfo != ItemResourceType.NONE)
            {
                if (args.mineCount != null)
                {
                    IconName.Item(args.resourceInfo, out SpriteName itemIcon, out string itemName);
                    content.icontext(SpriteName.WarsWorkMine, TextLib.LargeFirstLetter(string.Format(DssRef.lang.Language_XCountIsY, string.Format(DssRef.lang.BuildingType_ResourceMine, itemName), args.mineCount.Value)));

                    content.newLine();
                }
                content.Add(new RbSeperationLine());
                ResourceLib.FullResourceInfo(args.Faction, args.City, args.resourceInfo, content);
            }
        }

        public void priorityToHud(Players.LocalPlayer player, RichBoxContent content, WorkPriorityType priorityType, Faction faction, City city, int? profilePropertyIndex)
        {
            //if (unlocked)
            //{

                if (city != null)
                {
                    HudLib.FollowFactionButton(followFaction,
                        faction.workTemplate.Get(priorityType).value,
                        new RbAction2Arg<WorkPriorityType, City>(faction.workFollowFactionClick, priorityType, city, followFaction ? RbSoundType.Back : RbSoundType.Default),
                        player, content);
                }

                int min = 0, max = WorkTemplate.MaxPrio;

                if (priorityType == WorkPriorityType.buildOrders)
                {
                    min = 1;
                    if (city != null)
                    {
                        max = city.MaxBuildPrio();
                    }
                }

                for (int prio = min; prio <= max; prio++)
                {
                    var button = new ArtToggle(prio == value, new List<AbsRichBoxMember> {
                                new RbText(prio.ToString())
                            },
                        new RbAction4Arg<int, WorkPriorityType, City, int?>(faction.setWorkPrio, prio, priorityType, city, profilePropertyIndex, RbSoundType.Option),
                        Bound.IsWithin( prio, WorkTemplate.MinPrio +1, WorkTemplate.MaxPrio -1) ? null : new RbTooltip(prioTooltip, prio));
                    
                    content.Add(button);
                    if (prio == 0)
                    {
                        content.space();
                    }
                }
            //}
            //else
            //{
            //    content.Add(new RbImage(SpriteName.birdLock));
            //}
        }

        void prioTooltip(RichBoxContent content, object tag)
        {
            SpriteName icon = SpriteName.NO_IMAGE;
            string prioText = null;
            switch ((int)tag)
            {
                case WorkTemplate.NoPrio:
                    icon = SpriteName.WarsHudIconSpeed_Pause;
                    prioText = DssRef.lang.Work_OrderPrio_No;
                    break;

                case WorkTemplate.MinPrio:
                    icon = SpriteName.WarsHudIconSpeed_Low;
                    prioText = DssRef.lang.Work_OrderPrio_Min;
                    break;

                case WorkTemplate.MaxPrio:
                    icon = SpriteName.WarsHudIconSpeed_High;
                    prioText = DssRef.lang.Work_OrderPrio_Max;
                    break;
            }

            content.icontext(icon, prioText);
        }

        public void writeGameState(System.IO.BinaryWriter w, bool isCity)
        {
            EightBit eightBit = new EightBit(followFaction, waitForStockpile/*, unlocked*/);
            eightBit.write(w);

            if (!isCity || !followFaction)
            {
                w.Write(value);
            }
        }
        public void readGameState(System.IO.BinaryReader r, int subversion, bool isCity)
        {
            EightBit eightBit = new EightBit(r);
            followFaction = eightBit.Get(0);
            waitForStockpile = eightBit.Get(1);
            //unlocked = eightBit.Get(2);
            
            if (!isCity || !followFaction)
            {
                value = r.ReadByte();
            }          
        }

        public void addPrio(int add)
        {
            followFaction = false;
            value = (byte)Bound.Set(value + add, 0, WorkTemplate.MaxPrio);
        }

        public void addPrio_belowMax(int add)
        {
            followFaction = false;
            value = (byte)Bound.Set(value + add, 0, WorkTemplate.MaxPrio - 1);
        }

        public bool HasPrio()
        {
            return value > WorkTemplate.NoPrio;
        }
        public bool HasPrio_r(out byte prio)
        {
            prio = value;
            return value > WorkTemplate.NoPrio;
        }
    }

    enum WorkPriorityType : byte
    {
        
        move,

        collectWater,
        wood,
        stone,
        miningBrick,
        craftBrick,
        craftFuel,
        craftFood,
        craftConservedFood,
        craftBeer,
        craftCoolingFluid,

        smeltIron,
        smeltTin,
        smeltCopper,
        smeltLead,
        smeltSilver,
        craftBronze,
        craftCastIron,
        craftBloomeryIron,
        craftSteel,
        craftMithril,
        craftPalisade,
        craftContainer,
        craftToolkit,
        craftLockMechanic,
        craftAdvancedLockMechanic,
        craftFineLockMechanic,

        craftWagon2Wheel,
        craftWagon4Wheel,
        craftWagonClosed,
        craftWagonIron,
        craftWagonSteel,
        craftBlackPowder,
        craftGunPowder,
        craftBullet,

        craftSharpStick,
        craftBronzeSword,
        craftShortSword,
        craftSword,
        craftLongSword,
        craftHandSpear,
        craftPike,
        craftLance,
        craftHalberd,

        craftWarhammer,
        craftTwoHandSword,
        craftMithrilSword,

        craftSlingshot,
        craftThrowingspear,
        craftBow,
        craftLongbow,
        craftCrossbow,
        craftMithrilbow,

        craftHandCannon,
        craftHandCulverin,
        craftRifle,
        craftBlunderbuss,

        craftBallista,
        craftManuBallista,
        craftCatapult,
        craftBatteringRam,
        craftSiegeCannonBronze,
        craftManCannonBronze,
        craftSiegeCannonIron,
        craftManCannonIron,

        craftPaddedArmor,
        craftHeavyPaddedArmor,
        craftBronzeArmor,
        craftMailArmor,
        craftHeavyMailArmor,
        craftPlateArmor,
        craftFullPlateArmor,
        craftMithrilArmor,

        craftMountPaddedArmor,
        craftMountHeavyPaddedArmor,
        craftMountBronzeArmor,
        craftMountMailArmor,
        craftMountHeavyMailArmor,
        craftMountPlateArmor,
        craftMountFullPlateArmor,
        craftMountMithrilArmor,

        craftBucklerShield,
        craftRoundShield,
        craftHeaterShield,
        craftTowerShield,

        farmFood,
        farmRawFood,
        farmfuel,
        farmlinen,
        bogiron,
        collectClay,

        landSurveyingInsideBorders,
        landSurveyingOutsideBorders,

        miningIron,
        miningTin,
        miningCopper,
        miningLead,
        miningSilver,
        miningGold,
        miningMithril,
        miningSalt,
        miningSulfur,
        miningCoal,

        
        autoBuild,
        buildOrders,
        //expandFarms,
        smeltGold,
        coinmaker_copper,
        coinmaker_bronze,
        coinmaker_silver,
        coinmaker_mithril,

        SlaughterHen,
        SlaughterPig,
        SlaughterOxen,
        SlaughterKineOxen,

        SlaughterPony,
        SlaughterHorse,
        SlaughterWarHorse,
        SlaughterDraftHorse,

        SlaughterWildPig,
        SlaughterWildHog,
        SlaughterWarHog,
        SlaughterStagHog,

        SlaughterWolf,
        SlaughterWarg,
        SlaughterAlphaWarg,

        SlaughterWildCat,
        SlaughterLion,
        SlaughterWarLion,

        SlaughterElephant,
        SlaughterWarElephant,
        SlaughterOliphant,

        SlaughterFowl,
        SlaughterBoar,

        WriteTechScrolls,
        trading,

        RESERVED3,
            RESERVED4,
            RESERVED5,
            RESERVED6,
            RESERVED7,
            RESERVED8,
            RESERVED9,
            RESERVED10,


        NUM_NONE
    }

    enum WorkViewMode
    { 
        Default,
        Slaughter,
    }

}
