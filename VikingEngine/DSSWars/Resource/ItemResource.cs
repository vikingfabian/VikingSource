using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.HUD.RichBox;

namespace VikingEngine.DSSWars.Resource
{
    struct ItemResource
    {
        public static readonly ItemResource Empty = new ItemResource();

        public ItemResourceType type;

        /// <summary>
        /// Goes from 0: broken, to 255: masterpiece
        /// </summary>
        //public int quality;

        /// <summary>
        /// Tracks time, risk and expences. Based on seconds of work.
        /// </summary>
        //public int cost;

        public ushort amount;

        public void writeGameState(System.IO.BinaryWriter w)
        {
            w.Write((byte)type);
            w.Write((ushort)amount);
        }
        public void readGameState(System.IO.BinaryReader r, int subversion)
        {
            type = (ItemResourceType)r.ReadByte();
            amount = r.ReadUInt16();
        }

        //public ItemResource(ItemResourceType type, int amount)
        //{
        //    this.type = type;
        //    .quality = quality;
        //    this.cost = cost;
        //    this.amount = amount;
        //}

        public ItemResource(ItemResourceType type, ushort amount)
        {
            this.type = type;
            //this.quality = 1;
           // this.cost = 1;
            this.amount = amount;
        }
        public ItemResource(ItemResourceType type, int amount)
        {
            this.type = type;
            //this.quality = 1;
            // this.cost = 1;
            this.amount = (ushort)amount;
        }

        public void merge(ItemResource other)
        {
            //quality = quality * amount + other.quality * other.amount;
            amount += other.amount;
            //quality /= amount;
            //cost += other.cost;
        }

        public void ToHud(RichBoxContent content)
        {
            IconName.Item(type, out var itemIcon, out var itemName);
            content.Add(new RbText(amount.ToString()));
            content.hspace();
            content.Add(new RbImage(itemIcon));
            //content.hspace();
            //content.Add(new RbText(itemName, HudLib.TitleColor_TypeName));
        }

        public override string ToString()
        {
            return "Item: " + amount.ToString() + type.ToString();
        }
    }

    enum ItemResourceType : byte
    {
        NONE,
                
        Egg,
        Meat,

        Wheat,
        Beer,
        Food_G,
        ConservedFood,

        Water_G,
        Fuel_G,

        Leather,
        Stone_G,
        Clay,
        Brick,

        
        WoodContainer,
        PotContainer,
        Container,
        Wagon2Wheel,
        Wagon4Wheel,
        WagonClosed,
        WagonIron,
        WagonSteel,

        Toolkit,        
        LockMechanic,
        AdvancedLockMechanic,
        FineLockMechanic,

        CoolingFluid,

        SoftWood,
        HardWood,
        DryWood,
        FineWood_G,
        Wood_G,
        RawFood_G,
        SkinLinen_G,
        
        Rapeseed,
        Hemp,
        Linen,

        Salt,
        Coal,
        BogIron,
        IronOre_G,
        TinOre,
        CopperOre,
        SilverOre,
        GoldOre,
        RawMithril,

        Iron_G,
        Steel,
        Tin,
        Copper,
        Bronze,
        Silver,
        Gold,
        Mithril,

        Bow,
        LongBow,

        SharpStick,
        Sword,
        

        BucklerShield, RoundShield, HeaterShield, TowerShield,


        BronzeArmor,
        PaddedArmor,
        HeavyPaddedArmor,
        IronArmor,
        HeavyIronArmor,
        LightPlateArmor,
        FullPlateArmor,
        MithrilArmor,

        MountBronzeArmor,
        MountPaddedArmor,
        MountHeavyPaddedArmor,
        MountIronArmor,
        MountHeavyIronArmor,
        MountLightPlateArmor,
        MountFullPlateArmor,
        MountMithrilArmor,

        Ballista,
        //KnightsLance,
        TwoHandSword,

        BronzeSword,
        ShortSword,
        HandSpear,       
        Pike,
        Lance,
        Halberd,

        LongSword,
        Warhammer,
        MithrilSword,
        SlingShot,
        ThrowingSpear,
        Crossbow,
        MithrilBow,

        Sulfur,
        LeadOre,
        Lead,
        BloomeryIron,
        CastIron,

        BlackPowder,
        GunPowder,
        LedBullet,
        HandCulverin,
        HandCannon,
        Rifle,
        Blunderbuss,

        Manuballista,
        Catapult,
        UN_Trebuchet,
        UN_BatteringRam,
        SiegeCannonBronze,
        ManCannonBronze,
        SiegeCannonIron,
        ManCannonIron,
        
        CopperCoin,
        BronzeCoin,
        SilverCoin,
        ElfCoin,

        AutomatedItem,

        RoseWarrior_soldier,
        RoseWarrior_tank,
        RoseWarrior_dog,

        Men,
        NobleMen,
        ServiceMen,

        Hen,
        Pig,
        Oxen,
        KineOxen,

        Dog,
        Hound,

        Pony,
        Horse,
        WarHorse,
        DraftHorse,

        WildPig,
        WildHog,
        WarHog,
        StagHog,

        Wolf,
        Warg,
        AlphaWarg,

        WildCat,
        Lion,
        WarLion,

        Elephant,
        WarElephant,
        Oliphant,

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

        Palisade,
        //WorkerTent,
        Settler,
        
        Fowl,
        SlaughterFowl,
        Boar,
        SlaughterBoar,

        /// <summary>
        /// Generic scroll description
        /// </summary>
        TechScroll,
        DiscoveredTechScroll,
        TechScroll_Build,
        TechScroll_Farm,
        TechScroll_Casting,
        TechScroll_MetalWork,
        TechScroll_Wood,
        TechScroll_Chemistry,

        NUM,
        RESOURCES,
        Pheasant,
        ImmigrantsOrWorkers,
    }

}
