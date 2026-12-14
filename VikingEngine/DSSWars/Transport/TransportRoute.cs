using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportRoute
    {
        public DeliveryTier tier;

        public ushort version;
        public const int MinCapacity = 1;        
        public int CurrentSentCapacity;
        public int SendCapacity = MinCapacity;
        public const int MaxQue = 5;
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

        /// <summary>
        /// Checks if route if correctly setup
        /// </summary>
        public bool approvedRoute(PCity home, out RouteError routeError)
        {
            routeError = RouteError.None;
            if (nodes.Count < 2)
            {
                routeError = RouteError.AtLeastTwo;
                return false;
            }
            var loop = nodes.LoopBegin();
            while (nodes.LoopNext(DssRef.world.transportNodes, ref loop, out var item))
            {
                if (item.toCity.IsAuto() || item.resourceType == ItemResourceType.AutomatedItem)
                {
                    routeError = RouteError.NoAutoYet;
                    return false;
                }

                if (loop.Last)
                {
                    if (item.toCity != home)
                    {
                        routeError = RouteError.MustGoHome;
                        return false;
                    }
                }
                else
                {
                    if (item.toCity == home)
                    {
                        routeError = RouteError.MustGoHome;
                        return false;
                    }
                }
            }

            return true;
        }

        public bool IsReady(PCity home, out int capacityLeft)
        {
            if (que > 0 &&
                CurrentSentCapacity < SendCapacity &&
                approvedRoute(home, out _))
            {
                capacityLeft = SendCapacity - CurrentSentCapacity;
                return true;
            }
            capacityLeft = 0;
            return false;
        }

        public void BeginRoute(int weightCarry)
        {
            CurrentSentCapacity += weightCarry;
            if (CurrentSentCapacity >= SendCapacity)
            {
                if (que <= MaxQue)
                {
                    que--;
                }
            }
        }

        public bool TryBeginNode(City home, ref TransportWorkerStatus workerStatus, out PCity fromCity, out PCity toCity)
        {
            City pickUpCity;
            TransportRouteNode node;
            if (workerStatus.nodeIx == 0)
            { 
                pickUpCity = home;
                fromCity = home.Pointer();
                node = nodes.GetFirst(DssRef.world.transportNodes);
            }
            else
            {
                var prevnode = nodes.GetIndex(DssRef.world.transportNodes, workerStatus.nodeIx -1);
                pickUpCity = prevnode.toCity.City();
                fromCity = prevnode.toCity;
                DssRef.world.transportNodes.TryGet(prevnode.NextLinkId(), out node);
            }
            var properties = ItemPropertyColl.Get(node.resourceType);
            var carry = workerStatus.WeightCarry();
            int max = (int)(carry / properties.weight);

            if (node.resourceType == ItemResourceType.NONE || 
                pickUpCity.payResource(properties.cityResourceIndex, max, false))
            {
                workerStatus.carry = new ItemResource(node.resourceType, max);
                workerStatus.state = TransportState.InRoute;
                toCity = node.toCity;
                return true;
            }
            else
            {
                toCity = PCity.Empty;
                return false;
            }
        }

        public void reset()
        {
            CurrentSentCapacity = 0;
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

    enum DeliveryTier : byte
    { 
        LocalTransport,
        MerchantTransport,
        NUM
    }

    enum RouteError
    { 
        None,
        AtLeastTwo,
        MustGoHome,
        BadCity,

        NoAutoYet,
    }
}
