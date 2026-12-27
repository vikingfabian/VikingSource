using Microsoft.Xna.Framework;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VikingEngine.DSSWars.Map.Path3
{
    
    class LayerPathFinding
    {
        public const int MaxNodeLength = 30000;

        PriorityQueue<LayerPathNode, (float Value, float Heuristic)> open = new PriorityQueue<LayerPathNode, (float, float)>();

        Grid2D_L<LayerPathNode> nodeGrid;

        public int layer;


        public LayerPathFinding(MoveCostLayer layer)
        {
            this.layer = layer.layer;
            nodeGrid = new Grid2D_L<LayerPathNode>(layer.size);
        }


        //conv.ToDir8_INT(startDir)

        public void ApplyParentPath(LayerWalkingPathResult parentPath)
        {
            if (parentPath != null)
            {
                const int ParentTileScale = 4;

                foreach (var node in parentPath.nodes)
                {
                    IntVector2 pos = node.position * ParentTileScale;
                    IntVector2 end = pos + ParentTileScale;

                    for (int y = pos.Y; y < end.Y; y++)
                    {
                        for (int x = pos.X; x < end.X; x++)
                        {
                            nodeGrid.TrySet(new IntVector2(x, y), LayerPathNode.Thunnel);
                        }
                    }
                }
            }
        }
        public LayerWalkingPathResult FindPath(MoveCostLayer layer, IntVector2 center, int startDir, IntVector2 goal, bool startAsShip, bool endAsShip, Path3Thread thread = null)
        {
            /*
            * Path finding algorithm
            * ruta in världen, kanske var fjärde ruta
            * 1. Kolla 8riktingar
            * 2. Ge värde till rutorna
            * G - kostnad att gå dit, 10 rakt, 14 diagonalt
            * H - Avståndet till målet X + Y
            * F - totalt värde G+H
            * Parent - håll reda på parent ruta
            * -värdet ska vara oändligt om det finns hinder
            * -en liten bonus (2poäng) om man behåller riktingen, checka mot parentDir
            * 3.Varje kollad center ruta ska till en sluten lista
            * 4.Varje ny ruta ska till en öppen lista
            */

            if (!layer.InBounds(center) ||
                !layer.InBounds(goal))
            {
                return new LayerWalkingPathResult();
            }

            LayerPathNode startNode = new LayerPathNode(center, startDir, startAsShip);

            nodeGrid.Set(center, startNode);
            //bool endAsShip = DssRef.world.tileGrid.Get(goal).IsWater();
            LayerPathNode currentNode = startNode;
            int numLoops = 0;
            int toLay4Div = layer.layer == 2 ? MoveCostLayer.Lay2WidthOnLay4 : 1;

            while (true)
            {
                for (int dir = 0; dir < 8; dir++)
                {
                    IntVector2 pos = IntVector2.Dir8Array[dir] + currentNode.Position;
                    if (nodeGrid.TryGet(pos, out var tile) && !tile.closed)
                    {
                        DssRef.world.EnsureLayer4Tile(thread, toLay4Div == 1 ? pos : pos / toLay4Div);

                        // Add or relax node in open list
                        LayerPathNode node = new LayerPathNode(pos, dir, layer, currentNode, goal, endAsShip, tile.thunnelValue);
                        if (!tile.HasValue || node.gCost < tile.gCost)
                        {
                            open.Enqueue(node, (node.Value, node.Heuristic));
                            nodeGrid.Set(pos, node);
                        }
                    }
                }

                bool foundNext = false;
                while (open.Count > 0)
                {
                    var candidate = open.Dequeue();
                    var stored = nodeGrid.Get(candidate.Position);
                    if (!stored.closed && candidate.gCost <= stored.gCost)
                    {
                        currentNode = candidate;
                        foundNext = true;
                        break;
                    }
                }

                if (!foundNext)
                {
                    break;
                }

                currentNode.closed = true;
                nodeGrid.Set(currentNode.Position, currentNode);

                if (currentNode.Position == goal)
                {
                    break;
                }

                numLoops++;
                if (numLoops > 20000)
                {
                    break;
                }
            }

            //List<PathNodeResult> result = new List<PathNodeResult>();
            LayerWalkingPathResult path;

            //if (pathThreadIndex < 0)
            //{
            //    path = new LayerWalkingPath();
            //}
            //else
            //{
            //    path = DssRef.state.pathUpdates[pathThreadIndex].layerPathFindingPool.GetLayerResult();
            //}
            path = DssRef.world.GetPath3FromPool();

            while (currentNode.Position != startNode.Position)
            {
                path.nodes.Add(new PathNodeResult_v3(currentNode.Position, 
                    new Vector3(
                        currentNode.Position.X * layer.tileToWp.X + layer.tileToWpStart.X, 
                        0, 
                        currentNode.Position.Y * layer.tileToWp.Z + layer.tileToWpStart.Z),
                    currentNode.ship));
                IntVector2 pos = currentNode.PreviousPosition;
                currentNode = nodeGrid.Get(pos);

                numLoops++;
                if (numLoops > MaxNodeLength)
                    throw new EndlessLoopException("");

            }

            path.init();
            return path;
        }

        public void recycle()
        {
            open.Clear();
            nodeGrid.Clear();
            //for (int y = 0; y < DssRef.world.Size.Y; ++y)
            //{
            //    for (int x = 0; x < DssRef.world.Size.X; ++x)
            //    {
            //        nodeGrid[x, y] = PathNode.Empty;
            //    }
            //}
        }
    }

    struct PathNodeResult_v3
    {
        public bool ship;
        public IntVector2 position;
        public Vector3 wp;

        public PathNodeResult_v3(IntVector2 position, Vector3 wp, bool ship)
        {
            this.position = position;
            this.wp = wp;
            this.ship = ship;
        }

        public bool HasValue()
        {
            return position.X >= 0;
        }

        public override string ToString()
        {
            return $"tile:{position}, wp: {wp}, water {ship}";
        }
    }

    class LayerWalkingPathResult
    {
#if VISUAL_NODES
        List<Graphics.Mesh> nodeImages;
#endif
        const int IgnoreDirChangeTimes = 10;
        const float NodeMinDistance = 0.3f;

        public double timeStamp;
        public int currentNodeIx;
        public List<PathNodeResult_v3> nodes = new List<PathNodeResult_v3>(64);

        public Vector2 DirToNextNode(Vector2 myPos, out bool complete, out bool ship)
        {
            ship = nodes[currentNodeIx].ship;
            IntVector2 to = nodes[currentNodeIx].position;
            Vector2 diff = (to.Vec + VectorExt.V2Half) - myPos;
            if (diff.Length() <= NodeMinDistance)
            {
                --currentNodeIx;
            }
            complete = currentNodeIx < 0;
            diff.Normalize();
            return diff;
        }

        public void recycle()
        {
            nodes.Clear();
        }


        public void init(/*List<PathNodeResult> nodes*/)
        {
            //this.nodes = nodes;
            currentNodeIx = nodes.Count - 1;

#if VISUAL_NODES
            Ref.update.AddSyncAction(new SyncAction(createVisuals));
#endif
        }

#if VISUAL_NODES
        void createVisuals()
        {
            nodeImages = new List<Graphics.Mesh>();
            foreach (var n in nodes)
            {
                Vector3 pos = WP.ToSubTileWP_Centered(n.position);
                //WorldPosition wp = new WorldPosition(pos);

                var mesh = new Graphics.Mesh(LoadedMesh.cube_repeating, pos, new Vector3(0.3f), Graphics.TextureEffectType.Flat, SpriteName.ArmourGold, Color.White, false);
                mesh.AddToRender(DrawGame.UnitDetailLayer);
                nodeImages.Add(mesh);
            }
            new TimedAction0ArgTrigger(deleteVisuals, 10000);
        }

        void deleteVisuals()
        {
            foreach (var img in nodeImages)
            {
                img.DeleteMe();
            }
        }
#endif

        public bool TryGetCurrentNode(out PathNodeResult_v3 node)
        {
            int ix = currentNodeIx;

            if (ix >= 0 && ix < nodes.Count)
            {
                node = nodes[ix];
                return true;
            }
            node = new PathNodeResult_v3(IntVector2.MinValue, VectorExt.V3NegOne, false);
            return false;
        }

        public bool nextTwoNodesAreShip()
        {
            if (currentNodeIx > 0)
            {
                return nodes[currentNodeIx].ship && nodes[currentNodeIx - 1].ship;
            }
            return false;
        }
        public bool nextTwoNodesAreByFeet()
        {
            if (currentNodeIx > 0)
            {
                return !nodes[currentNodeIx].ship && !nodes[currentNodeIx - 1].ship;
            }
            return false;
        }

        public bool nextNodeIsShip()
        {
            if (currentNodeIx >= 0)
            {
                return nodes[currentNodeIx].ship;
            }
            return false;
        }
        public bool nextNodeIsFeet()
        {
            if (currentNodeIx >= 0)
            {
                return !nodes[currentNodeIx].ship;
            }
            return false;
        }

        public void NextNode()
        {
            --currentNodeIx;
        }

        public bool HasMoreNodes()
        {
            return currentNodeIx >= 0 && nodes.Count > 0;
        }

        public IntVector2 LastNode()
        {
            return nodes[0].position;
        }

        public Vector3 getNodeAhead(int distanceAhead, Vector3 start, out bool isTravelNode)
        {
            int maxLoops = 100;

            while (--maxLoops > 0)
            {
                if (HasMoreNodes())
                {
                    float dist = VectorExt.SideLength_XZ(nodes[currentNodeIx].wp, start);
                    if (dist <= 1)
                    {
                        NextNode();
                    }
                    else
                    {
                        //Next is distance one away
                        int aheadNode = Bound.Min(currentNodeIx - (distanceAhead - 1), 0);
                        isTravelNode = aheadNode >= 2;
                        return nodes[aheadNode].wp;
                    }
                }
                else
                {
                    isTravelNode = false;
                    return start;
                }
            }
            isTravelNode = false;
            return start;
        }

        public void refreshCurrentNode(IntVector2 tilePos, out bool offTrack)
        {
            int maxLoops = 100;

            while (HasMoreNodes() && --maxLoops > 0)
            {
                int dist = nodes[currentNodeIx].position.SideLength(tilePos);
                if (dist <= 1)
                {
                    NextNode();
                }
                else
                {
                    offTrack = dist > 2;
                    return;
                }
            }

            offTrack = false;
            return;
        }

        public int RemoveLast()
        {
            --currentNodeIx;
            nodes.RemoveAt(0);
            return nodes.Count;
        }

        public int PassedNodeCount()
        {
            return nodes.Count - 1 - currentNodeIx;
        }

        public int NodeCountLeft()
        {
            return currentNodeIx;
        }

        public override string ToString()
        {
            string result = $"LayerWalkingPathResult ({nodes.Count})";
            if (nodes.Count > 0)
            {
                result += $", from: {nodes.Last().ToString()}, to: {nodes.First().ToString()}";
            }
            return result;
        }
    }

    struct LayerPathNode
    {
        const float MoveCostStraight = 1.0f;
        const float MoveCostDiagonal = 1.4f;

        public static readonly LayerPathNode Empty = new LayerPathNode();
        public static readonly LayerPathNode Thunnel = new LayerPathNode() { thunnelValue = -10 };

        public float Value;
        public float thunnelValue;
        public float gCost;

        /// <summary>
        /// Distance to goal
        /// </summary>
        public float Heuristic;
        MoveCost moveCost;

        public IntVector2 Position;
        public IntVector2 PreviousPosition;

        public bool HasValue;
        public bool closed;
        public bool waterTile;
        public bool ship;

        int dir8;

        public LayerPathNode(IntVector2 pos, int dir8, bool ship)
        {
            this.Position = pos;
            this.dir8 = dir8;
            this.ship = ship;
            HasValue = true;
            closed = true;

            gCost = 0;
            Value = 0;
            PreviousPosition = pos;
            waterTile = ship;
        }

        public LayerPathNode(IntVector2 pos, int dir8, MoveCostLayer layer, LayerPathNode parent, IntVector2 goalPos, bool endAsShip, float thunnelValue = 0f)
        {
            this.Position = pos;
            this.dir8 = dir8;
            this.PreviousPosition = parent.Position;
            this.thunnelValue = thunnelValue;
            closed = false;

            moveCost = layer.Get_dir8(pos, dir8);

            float multiply = lib.IsEven(dir8) ? MoveCostStraight : MoveCostDiagonal;
            //if (dir8 == parent.dir8)
            //{ //Bonus for keeping direction
            //    multiply -= 1f;
            //}
            moveCost.land *= multiply;
            moveCost.water *= multiply;


            //Tile tile = world.tileGrid.Get(pos);
            ship = parent.ship;
            waterTile = moveCost.water < moveCost.land;

            float stepCost = ship ? moveCost.water : moveCost.land;
            if (ship != waterTile && stepCost > layer.MaxMoveCost)
            {
                //Must ship convert
                ship = waterTile;
                stepCost = ship ? moveCost.water : moveCost.land;
                if (waterTile == endAsShip)
                {//wanted convert
                    stepCost = Math.Max(0f, stepCost - 2 * layer.defaultMoveCost);
                }
                else
                {
                    stepCost += MoveCostStraight * 16 * layer.defaultMoveCost;
                }
            }

            gCost = parent.gCost + stepCost;

            Heuristic = (pos - goalPos).Length();

            const float DistanceToGoalWeight = 0.6f;
            Heuristic *= DistanceToGoalWeight * layer.defaultMoveCost;
            Value = gCost + Heuristic + thunnelValue;

            HasValue = true;
        }
    }
}
