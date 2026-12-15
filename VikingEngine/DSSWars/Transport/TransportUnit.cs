using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VikingEngine.Core.BlackBolts.GO.Creature;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Map.MapLib;
using VikingEngine.DSSWars.Map.Path;
using VikingEngine.DSSWars.Map.Path3;
using VikingEngine.DSSWars.Work;
using VikingEngine.PJ.CarBall;

namespace VikingEngine.Core.DSSWars.Transport
{
    class TransportUnit: AbsWorkerUnit
    {
        public int hash;
        bool markedForDelete;
        bool bNeedDelete;


        public DetailWalkingPathResult detailPath = null;
        City city;
        TransportWorkerStatus transportWorker;
        float rotation;
        public TransportUnit(City city, int workerIndex)
        {
            hash = new TransportWorkerId(city.Pointer(), workerIndex).GetHashCode();
            this.city = city;
            this.transportWorker = city.transportWorkers.Array[workerIndex];
            model = city.pfaction.GetFaction().AutoLoadModelInstance_batched(
               DssLib.WorkerModel, DssConst.Men_StandardModelScale * 0.9f);
            transportWorker.moveAlongHighPath.WorldPos(city.transportPaths[transportWorker.pathIndex].path, out var position, out var nodeStart , out var nodeEnd);
            model.position = position;

            rotation = lib.V2ToAngle(VectorExt.V3XZtoV2(nodeEnd - nodeStart));
            WP.Rotation1DToQuaterion(model, rotation);
            updateGroundY(true);
            walkingAnimation = WalkingAnimation.WorkerTrading;
            model.Frame = walkingAnimation.startframe;

            IconName.Item(transportWorker.carry.type, out var sprite, out _);
            createResourcePlane(sprite);
        }

        public void asyncPathUpdate(Path3Thread thread)
        {
            if (detailPath == null)
            {
                var path = city.transportPaths[transportWorker.pathIndex].path;

                detailPath = thread.FindDetailPath(path, model.position, path.nodes[0].wp, conv.ToDir8_INT(rotation), isShip, false, false);
            }
        }

        public void markForDeletePass1()
        {
            markedForDelete = true;
        }
        public void unmarkForDelete()
        {
            markedForDelete = false;
        }
        public void markForDeletePass2()
        {
            bNeedDelete &= markedForDelete;
        }

        public bool update()
        {
            if (bNeedDelete)
            {
                return true;
            }

            var detailPath_sp = detailPath;

            if (detailPath_sp != null && !Ref.isPaused)
            {
                if (detailPath_sp.DirToNextNode(VectorExt.V3XZtoV2(model.position),
                     out Vector2 walkDir, out isShip))
                {

                    rotation = lib.V2ToAngle(walkDir);
                    var moveCost = DssRef.world.subTileGrid.Get(WP.ToMapTilePos(model.position)).GetMoveCost();
                    float speed = transportWorker.MoveSpeed() / moveCost.land * Ref.DeltaGameTimeMs;

                    model.position += VectorExt.V2toV3XZ(walkDir * speed);
                    WP.Rotation1DToQuaterion(model, rotation);
                    updateGroundY(false);
                    updateWalkAnim(speed);
                }
                else
                {
                    return true;
                }
            }
            return false;
        }

        public override GameObjectType gameobjectType()
        {
            return GameObjectType.TransportWorker;
        }
    }
}
