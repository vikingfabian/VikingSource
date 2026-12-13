using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.Path3;
using VikingEngine.DSSWars.Data;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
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

        public void applyPath(int pathIndex)
        {
            this.pathIndex = pathIndex;
            moveAlongHighPath = new MoveAlongHighPath();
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
