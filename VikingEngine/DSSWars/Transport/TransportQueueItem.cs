using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Resource;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportQueueItem
    {
        public DeliveryTier tier;
        public PCity toCity;

        public int CurrentSentAmount;
        public int SendAmount;
        public ItemResourceType type;

        public const int MaxQue = 20;
        /// <summary>
        /// Repeate count
        /// </summary>
        public int que;

        public bool useSenderMin;
        public int senderMin;

        public bool useRecieverMax;
        public int recieverMax;
    }

    enum DeliveryTier
    { 
        LocalTransport,
        MerchantTransport,
        NUM
    }
}
