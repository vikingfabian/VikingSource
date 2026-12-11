using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportRoute
    {
        public const int MinCapacity = 1;
        public DeliveryTier tier;
        
        public int CurrentSentCapacity;
        public int SendCapacity = MinCapacity;
        public const int MaxQue = 20;
        /// <summary>
        /// Repeate count
        /// </summary>
        public int que;
        public PSpottedStructList<TransportRouteNode> nodes;

        public TransportRoute(PCity home)
        {
            nodes = new PSpottedStructList<TransportRouteNode>();

            nodes.Add(ref DssRef.world.transportNodes, new TransportRouteNode()
            {
                resourceType = ItemResourceType.NONE,
                toCity = PCity.Auto,
            });
            nodes.Add(ref DssRef.world.transportNodes, new TransportRouteNode()
            {
                resourceType = ItemResourceType.NONE,
                toCity = home,
            });
        }
    }

    struct TransportRouteNode : ISpottedStructListMember
    {
        public bool HasValue { get; set; } = true;
        public int Version { get; set; } = -1;
        StructListId next = StructListId.Empty;

        public PCity toCity;
        public ItemResourceType resourceType;
        public bool useSenderMin;
        public int senderMin;

        public bool useRecieverMax;
        public int recieverMax;

        //public int parentRoute_inUse;

        public TransportRouteNode()
        {
            //parentRoute_inUse = -1;            
        }

        public StructListId NextLinkId()
        {
            return next;
        }
        public void SetNextLinkId(StructListId next)
        {
            this.next = next;
        }
    }

    enum DeliveryTier
    { 
        LocalTransport,
        MerchantTransport,
        NUM
    }
}
