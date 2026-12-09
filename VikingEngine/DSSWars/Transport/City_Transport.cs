using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.MapProcess.CityStructure;
using VikingEngine.Core.DSSWars.Transport;
using VikingEngine.EngineSpace;

namespace VikingEngine.DSSWars.GameObject
{
    //TRADE
    partial class City
    {
        public const int TransportCapacityPerBuilding = 2;

        int LocalTransportCapacity => buildingStructure.LocalTransport_count * TransportCapacityPerBuilding;
        int MerchantTransportCapacity => buildingStructure.MerchantTransport_count * TransportCapacityPerBuilding;
        int ArmedTransportCapacity => buildingStructure.ArmedTransport_count * TransportCapacityPerBuilding;


        public int selectedTransportQueueItem = -1;
        public StructList<TransportQueueItem> transportQueue = new StructList<TransportQueueItem>();


    }
}
