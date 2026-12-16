using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.Path3;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportWorkerId
    {
        public PCity city;

        public int workerIndex;

        public TransportWorkerId(PCity city, int workerIndex)
        {
            this.city = city;
            this.workerIndex = workerIndex;
        }

        public override int GetHashCode()
        {
            return HashBuilder.SimpleHash(workerIndex, city.cityIndex);
        }

    }
    struct TransportWorkerStatus
    {
        //public TimeInGameCountdown countdown;
        public DeliveryTier tier;
        public ItemResourceType wagon;
        public ItemResourceType animal;

        public TransportState state;
        public byte nodeIx;
        public ushort routeIx, routeVersion;        

        public ItemResource carry;

        public int pathIndex;

        public MoveAlongHighPath moveAlongHighPath;
        public IntVector2 mapTilePos;

        public void write(System.IO.BinaryWriter w)
        { }
        public void read(System.IO.BinaryReader r, int subVersion)
        { }

        public int WeightCarry()
        {
            return 1;
        }

        public void BeginTransport(int routeIx)
        {
            nodeIx = 0;
            this.routeIx = (ushort)routeIx;
            pathIndex = -1;
            state = TransportState.WaitingForResource;
        }

        public void completeTransport(City home)
        {
            tier = DeliveryTier.LocalTransport;
            var currentNode = home.transportRoutes.array[routeIx].nodes.GetIndex(DssRef.world.transportNodes, nodeIx);
            currentNode.toCity.City().dropOffItem(carry, out _, out _);
            carry = ItemResource.Empty;
            nodeIx++;
            if (nodeIx < home.transportRoutes.array[routeIx].nodes.Count)
            {
                state = TransportState.WaitingForResource;
            }
            else
            { 
                //Back home
                state = TransportState.Idle;
            }
        }

        public void applyPath(int pathIndex)
        {
            this.pathIndex = pathIndex;
            moveAlongHighPath = new MoveAlongHighPath();
        }

        public float MoveSpeed()
        {
            return DssConst.Men_StandardWalkingSpeed * 1.4f;
        }

        
    }

    enum TransportState : byte
    { 
        Deleted,
        Killed,
        Idle,
        WaitingForResource,
        InRoute,
        
    }
}
