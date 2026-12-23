using Steamworks;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.EngineSpace.Engine.Extensions.Struct.VikingEngine;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportRoute : ISpottedStructListMember
    {
        public DeliveryTier tier;

        public ushort version;
        public int Version => version;
        public bool HasValue => tier != DeliveryTier.IsDeleted;
        public const int MinCapacity = 1;
        public const int MaxCapacity = 1024;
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
            tier = DeliveryTier.LocalTransport;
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
        public void DeleteStruct()
        {
            version++;
            tier = DeliveryTier.IsDeleted;
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write((ushort)SendCapacity);
            w.Write((ushort)CurrentSentCapacity);
            new TwoNibble((byte)que, (byte)tier).write(w);

            w.Write((byte)nodes.Count);
            var loop = nodes.LoopBegin();
            while (nodes.LoopNext(DssRef.world.transportNodes, ref loop, out var item))
            {
                item.write(w);
            }
        }
        public void read(System.IO.BinaryReader r, int subversion)
        {
            SendCapacity = r.ReadUInt16();
            CurrentSentCapacity = r.ReadUInt16();
            TwoNibble queTier = new TwoNibble(r);
            que = queTier.Value1;
            tier = (DeliveryTier)queTier.Value2;

            int nodesCount = r.ReadByte();
            nodes = new PSpottedStructList<TransportRouteNode>();
            for (int i = 0; i < nodesCount; i++)
            {
                TransportRouteNode node = new TransportRouteNode();
                node.read(r, subversion);
                nodes.Add(ref DssRef.world.transportNodes, node);
            }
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
            workerStatus.prevCity = pickUpCity.Pointer();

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
        public StructListId NextLinkId()
        {
            throw new NotImplementedException();
        }
        public void SetNextLinkId(StructListId next)
        {
            throw new NotImplementedException();
        }
    }

    struct TransportRouteNode : ISpottedStructListMember
    {
        bool hasValue = true;
        public bool HasValue => hasValue;

        int version = -1;
        public int Version => version;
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
        public void write(System.IO.BinaryWriter w)
        {
            toCity.write(w);
            w.Write((byte)resourceType);

        }
        public void read(System.IO.BinaryReader r, int subVersion)
        {
            toCity = new PCity(r);
            resourceType = (ItemResourceType)r.ReadByte();
        }

        public StructListId NextLinkId()
        {
            return next;
        }
        public void SetNextLinkId(StructListId next)
        {
            this.next = next;
        }
        public void DeleteStruct()
        {
            version++;
            hasValue = false;
        }
    }

    enum DeliveryTier : byte
    { 
        IsDeleted,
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
