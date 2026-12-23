using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Xml.Linq;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.XP;
using VikingEngine.Engine;
using VikingEngine.ToGG;

namespace VikingEngine.Core.DSSWars.XP.TechTree
{
    class TechTreeStructure
    {
        const double DefaultEarlyGameProcessPoints = 10;
        const double DefaultMidGameProcessPoints = 100;
        const double DefaultLateGameProcessPoints = 400;

        public List2<TechTreeField> fields;
        public List2<TechFieldBransch> bransches_all;
        public List2<TechTreeNode> nodes_all;

        public TechTreeStructure()
        {
            bransches_all = new List2<TechFieldBransch>(32);
            nodes_all = new List2<TechTreeNode>((int)TechNodeType.NUM_NONE);

            double earlyGamePoints = DefaultEarlyGameProcessPoints / DssRef.storage.ruleset_instance.TechMultiProperty(null, false, 0);
            double midGamePoints = DefaultMidGameProcessPoints / DssRef.storage.ruleset_instance.TechMultiProperty(null, false, 0);
            double lateGamePoints = DefaultLateGameProcessPoints / DssRef.storage.ruleset_instance.TechMultiProperty(null, false, 0);

            fields = new List2<TechTreeField>((int)TechFieldType.NUM_NONE);

            buildingFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);
            farmFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);
            castFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);
            metalFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);
            woodFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);
            chemistryFieldStructure(earlyGamePoints, midGamePoints, lateGamePoints);

            for (int fieldIx = 0; fieldIx < fields.array.Length; fieldIx++)
            {
                var field = fields.array[fieldIx];
                int[] currentParentOnLevel = new int[4];

                for (int branschIx = field.branshes.StartIndex; branschIx < field.branshes.ExEndIndex; branschIx++)
                {
                    bransches_all.array[branschIx].inFieldIndex = fieldIx;
                    
                    var bransch = bransches_all[branschIx];
#if DEBUG
                    if (bransch.locked && bransch.childNodeLevel == 0)
                    {
                        throw new Exception();                  
                    }
#endif
                    for (int nodeIx = bransch.nodes.StartIndex; nodeIx < bransch.nodes.ExEndIndex; nodeIx++)
                    {
                        nodes_all[nodeIx].inBranschIndex = branschIx;
                    }
                }
            }
        }
        void buildingFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.Build };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Logistics, 1 * earlyGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CraftBuildings, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.CommonHall, 1 * midGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Economics, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.Logistics2, 2 * midGamePoints),
                            new TechTreeNode(TechNodeType.TingsHouse, 1 * lateGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.NobelHouse, 2 * midGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 2,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Embassy, 2.5 * midGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 2,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Bank, 2.5 * midGamePoints)
                            )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CityHall_village, 1.5 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.CityHall_town, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.CityHall_capital, 1.4 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.ImmigrantTent, 0.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.Delivery, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.DeliveryUpgraded, 1.4 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Stakes, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.WoodWall, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.StoneWall, 1.4 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
              
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.GravelRoad, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.CobblestoneRoad, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.PavedRoad, 1.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.DecorRoad, 1.8 * midGamePoints),
                            new TechTreeNode(TechNodeType.Statues, 1 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }

        void farmFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.Farm };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Trapper, 1 * midGamePoints))
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.PenTier1, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.PenTier2, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.DraftPen, 1.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.WarPen, 1.6 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.WildPenTier1, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.WildPenTier2, 0.6 * midGamePoints),
                            new TechTreeNode(TechNodeType.WildPenTier3, 0.8 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.AnimalTrainer, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.WarAnimalTrainer, 0.6 * midGamePoints),
                            new TechTreeNode(TechNodeType.WildAnimalTrainer, 0.8 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.BaseFarming, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.AdvancedFarming, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.TreePlant, 1.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.UpgradedFarm, 0.6 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.GardenGrass, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.GardenPlants, 1.4 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }

        void castFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.Casting };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CastCopper, 0.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.CastBronze, 0.8 * midGamePoints),
                            new TechTreeNode(TechNodeType.CastBronzeGun, 3 * midGamePoints),
                            new TechTreeNode(TechNodeType.CastBronzeCannon, 2 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.ironProduction, 1 * midGamePoints)
                        )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CastIron, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.steelProduction, 1.5 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CastIronGun, 5 * midGamePoints),
                            new TechTreeNode(TechNodeType.CastIronCannon, 3 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.CastSilverGold, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.CastTinLead, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.CastMithril, 1 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }

        void metalFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.MetalWork };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.ironCraft_base, 2 * earlyGamePoints))
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.shortsword, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.sword, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.longsword, 1.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.zweihänder, 1.6 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.HeaterShield, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.TowerShield, 0.6 * midGamePoints),
                            new TechTreeNode(TechNodeType.BucklerShield, 0.8 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.lightIronArmor, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.heavyIronArmor, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.steelarmor, 1.4 * midGamePoints),
                            new TechTreeNode(TechNodeType.warhammer, 0.6 * midGamePoints),
                            new TechTreeNode(TechNodeType.heavySteelarmor, 1.8 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.Pike, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.Lance, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.Halberd, 1 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.mechanics_base, 2 * midGamePoints)
                        )
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.wagon4, 0.8 * midGamePoints),
                            new TechTreeNode(TechNodeType.wagonClosed, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.ironwagon, 1.2 * midGamePoints),
                            new TechTreeNode(TechNodeType.steelwagon, 1.4 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.toolkit, 2 * midGamePoints),
                            new TechTreeNode(TechNodeType.LockMechanic, 4 * midGamePoints),
                            new TechTreeNode(TechNodeType.AdvancedLockMechanic, 1.2 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }

        void woodFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.Wood };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.woodBase, 1 * earlyGamePoints))
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.javelin, 1 * earlyGamePoints),
                            new TechTreeNode(TechNodeType.shortBow, 2 * earlyGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 2,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.LongBow, 2 * midGamePoints),
                            new TechTreeNode(TechNodeType.CrossBow, 1 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 2,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.ballista, 1 * midGamePoints),
                            new TechTreeNode(TechNodeType.catapult, 2 * midGamePoints),
                            new TechTreeNode(TechNodeType.manuballista, 2.2 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }

        void chemistryFieldStructure(double earlyGamePoints, double midGamePoints, double lateGamePoints)
        {
            var field = new TechTreeField() { techField = TechFieldType.Chemistry };
            {
                field.branshes = new PartialList2<TechFieldBransch>(bransches_all);
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = false,
                        childNodeLevel = 0,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.coalPit, 1 * earlyGamePoints))
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                if (DssRef.storage.ruleset_instance.module_foodAndWater)
                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.foodConservation, 0.8 * midGamePoints),
                            new TechTreeNode(TechNodeType.foodStorage, 1.2 * midGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(nodes_all)                           
                    };

                    if (DssRef.storage.ruleset_instance.module_foodAndWater)
                    {
                        branch.nodes.Add(ref nodes_all, new TechTreeNode(TechNodeType.beer, 0.6f * midGamePoints));
                    }
                    branch.nodes.Add(ref nodes_all, new TechTreeNode(TechNodeType.coolingFluid, 1.4 * midGamePoints));

                    field.branshes.Add(ref bransches_all, branch);
                }

                {
                    var branch = new TechFieldBransch()
                    {
                        locked = true,
                        childNodeLevel = 1,
                        isOption = true,
                        nodes = new PartialList2<TechTreeNode>(ref nodes_all,
                            new TechTreeNode(TechNodeType.blackPowder, 2 * lateGamePoints),
                            new TechTreeNode(TechNodeType.gunPowder, 4 * lateGamePoints)
                            ),
                    };

                    field.branshes.Add(ref bransches_all, branch);
                }
            }
            fields.array[(int)field.techField] = field;
        }
        public bool findNode(TechFieldType fieldtype, TechNodeType nodeType, out TechTreeNode node, 
            out int branschIx, out int nodeIx)
        {
            int start, exend;
            if (fieldtype == TechFieldType.NUM_NONE)
            {
                start = 0; exend = XpLib.TechTree.bransches_all.Count;
            }
            else
            {
                var field = XpLib.TechTree.fields.array[(int)fieldtype];
                start = field.branshes.StartIndex;
                exend = field.branshes.ExEndIndex;
            }

            for (branschIx = start; branschIx < exend; branschIx++)
            {
                var bransch = XpLib.TechTree.bransches_all[branschIx];
                for (nodeIx = bransch.nodes.StartIndex; nodeIx < bransch.nodes.ExEndIndex; nodeIx++)
                {
                    if (XpLib.TechTree.nodes_all[nodeIx].type == nodeType)
                    {
                        node = XpLib.TechTree.nodes_all[nodeIx];
                        return true;
                    }
                }
            }
            nodeIx = -1;
            node = new TechTreeNode();
            return false;
        }

        public bool findParentBransch(int inBranschIndex, out int parentBranschIx)
        {
            int childLevel = XpLib.TechTree.bransches_all[inBranschIndex].childNodeLevel;
            if (childLevel > 0)
            {
                for (int branschIx = inBranschIndex - 1; branschIx >= 0; branschIx--)
                {
                    if (XpLib.TechTree.bransches_all[branschIx].childNodeLevel < childLevel)
                    {
                        parentBranschIx = branschIx;
                        return true;
                    }
                }
            }
            parentBranschIx = -1;
            return false;
        }

        public void branschStatus(City city, int branschIx, out bool unlocked, out bool completed, out int nextNode)
        {
            completed = true;
            unlocked = true;
            nextNode = -1;
            var bransch = XpLib.TechTree.bransches_all[branschIx];
            for (int nIx = bransch.nodes.StartIndex; nIx < bransch.nodes.ExEndIndex; nIx++)
            {
                var node =  XpLib.TechTree.nodes_all[nIx];
                var progress = city.GetProgress(node.type);
                unlocked &= !bransch.locked || progress.points_bUnlocked_non_bComplete.Flag1;
                completed &= progress.points_bUnlocked_non_bComplete.Flag3;

                if (unlocked && !completed && nextNode < 0)
                {
                    nextNode = nIx;
                }
            }
        }
    }

}
