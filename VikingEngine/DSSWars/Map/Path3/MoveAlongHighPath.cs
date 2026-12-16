using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Map.MapData;
using VikingEngine.DSSWars.Map.Path3;

namespace VikingEngine.Core.DSSWars.Map.Path3
{
    struct MoveAlongHighPath
    {
        public ushort currentNode = ushort.MaxValue;
        public Half moveLengthPerc = Half.Zero;

        public MoveAlongHighPath()
        { 
        }

        //Advances a walking path position based on movement speed and elapsed time.The movement speed.The elapsed time in milliseconds.The walking path to update./// <returns><see langword="true"/> when the current node is zero; otherwise <see langword="false"/>.</returns>
        public bool update(float moveSpeed, float timeMS, LayerWalkingPathResult path)
        {
            if (currentNode == ushort.MaxValue)
            {
                currentNode = (ushort)(path.nodes.Count - 1);
            }
            else if (currentNode == 0)
            {
                return true;
            }

            if (WorldPos(path, out var position, out Vector3 nodeStart, out Vector3 nodeEnd))
            {
                var moveCost = DssRef.world.subTileGrid.Get(WP.ToMapTilePos(position)).GetMoveCost();
                var moveLength = moveSpeed / moveCost.land * timeMS;
                var diff = nodeEnd - position;
                float l = diff.Length();
                if (l <= moveLength)
                {
                    currentNode = (ushort)Bound.Min(currentNode - Convert.ToInt32( moveLength / l), 0);
                    moveLengthPerc = Half.Zero;
                }
                else
                {
                    float totalL = (nodeStart - nodeEnd).Length();
                    float movePerc = moveLength / totalL;
                    float movetotalPerc = ((float)moveLengthPerc + movePerc);
                    if (movetotalPerc >= 1f)
                    {
                        currentNode--;
                        moveLengthPerc = Half.Zero;
                    }
                    else
                    {
                        moveLengthPerc = (Half)movetotalPerc;
                    }
                }
            }
            return false;
        }

        public bool Complete()
        {
            return currentNode == 0;
        }

        public bool WorldPos(LayerWalkingPathResult path, out Vector3 position, out Vector3 nodeStart, out Vector3 nodeEnd)
        {
            if (path != null && currentNode < path.nodes.Count)
            {
                nodeStart = path.nodes[currentNode].wp;
                if (currentNode == 0)
                {
                    position = nodeStart;
                    nodeEnd = position;
                }
                else
                {
                    nodeEnd = path.nodes[currentNode-1].wp;
                    float perc = (float)moveLengthPerc;
                    position = nodeStart * (1 - perc) + nodeEnd * perc;
                }
                return true;
            }
            position = Vector3.Zero;
            nodeStart = Vector3.Zero;
            nodeEnd = Vector3.Zero;

            return false;
        }
    }
}
