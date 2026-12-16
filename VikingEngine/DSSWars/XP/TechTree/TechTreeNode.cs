using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Engine;

namespace VikingEngine.Core.DSSWars.XP.TechTree
{

    struct TechTreeField
    {
        public TechFieldType techField;

        public PartialList2<TechFieldBransch> branshes;
    }

    struct TechFieldBransch
    {
        public int inFieldIndex;

        /// <summary>
        /// Starts locked under a parent bransh
        /// </summary>
        public bool locked;
        public int childNodeLevel;
        public bool isOption;
        public PartialList2<TechTreeNode> nodes;

    }

    struct TechTreeNode
    {
        public const int NoParent = -1;
        public int inBranschIndex;
        //public SpriteName icon;
        public TechNodeType type;
        public int pointsCost;

        public TechTreeNode(TechNodeType type, double pointsCost)
        {
            //this.icon = icon;
            this.type = type;
            this.pointsCost = (int)pointsCost;
#if DEBUG
            if (this.pointsCost > UInt12_flag4.Max12BitValue)
            {
                throw new ArgumentOutOfRangeException();
            }
#endif
        }
    }


    struct TechTreeNodeProgress_Faction
    {
        public const ushort FactionWideUnlock = ushort.MaxValue;
        public ushort cityUnlocks;
    }

    enum TechFieldType
    {
        Build,
        Farm,
        Casting,
        MetalWork,
        Wood,
        Chemistry,
        NUM_NONE
    }


    struct FieldResearch
    {
        public TechNodeType selected;
        public TechNodeType parent;
        public ushort pointsNeeded;

        public FieldResearch(TechTreeNode node)
        {
            selected = node.type;
            parent = selected;
            pointsNeeded = (ushort)node.pointsCost;
        }

        public bool HasValue()
        {
            return selected != TechNodeType.NONE && pointsNeeded > 0;
        }
    }

    enum TechNodeType : byte
    {
        //BUILDINGS
        NONE,
        Logistics, 
            CraftBuildings, CommonHall,
            Economics, Logistics2, TingsHouse,
            NobelHouse, 
                Embassy, 
                Bank,
        CityHall_village, CityHall_town, CityHall_capital,
        ImmigrantTent, Delivery, DeliveryUpgraded,
        //CommonHall, LordSeat1, LordSeat2, LordSeat3,
        Stakes, WoodWall, StoneWall,        
        GravelRoad, CobblestoneRoad, PavedRoad, DecorRoad, Statues,

        //FARM
        Trapper, 
            PenTier1, PenTier2, DraftPen, WarPen,
            WildPenTier1, WildPenTier2, WildPenTier3,
            AnimalTrainer, WarAnimalTrainer, WildAnimalTrainer,
        BaseFarming, AdvancedFarming, TreePlant, UpgradedFarm,
        GardenGrass, GardenPlants,

        //CAST
        CastCopper, CastBronze, CastBronzeGun, CastBronzeCannon,
        CastIron, CastIronGun, CastIronCannon,
        CastSilverGold, CastTinLead, CastMithril,

        //METAL
        ironProduction,
        steelProduction,
       // mithrilProduction,

        ironCraft_base,

        shortsword, sword, longsword, zweihänder,

        HeaterShield, BucklerShield, TowerShield,

        Pike, Lance, Halberd,

        heavyPaddedArmor, lightIronArmor, heavyIronArmor, steelarmor, warhammer, heavySteelarmor,

        mechanics_base, 
        wagon4, wagonClosed, ironwagon, steelwagon,
        toolkit, LockMechanic, AdvancedLockMechanic,

        //WOOD
        woodBase, //container
        javelin, shortBow, LongBow, CrossBow,
        ballista, catapult, manuballista,

        //CHEMISTRY
        coalPit,
        foodConservation, foodStorage,
        beer, coolingFluid,
        blackPowder, gunPowder, 

        NUM_NONE
    }
}
