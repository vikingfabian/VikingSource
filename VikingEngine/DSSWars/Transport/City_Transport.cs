using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Map.MapProcess.CityStructure;
using VikingEngine.Core.DSSWars.Transport;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Map.Path3;
using VikingEngine.EngineSpace;

namespace VikingEngine.DSSWars.GameObject
{
    //TRADE
    partial class City
    {
        public const int TransportCapacityPerBuilding = 2;

        public int LocalTransportCapacity => buildingStructure.LocalTransport_count * TransportCapacityPerBuilding;
        public int MerchantTransportCapacity => buildingStructure.MerchantTransport_count * TransportCapacityPerBuilding;
        int ArmedTransportCapacity => buildingStructure.ArmedTransport_count * TransportCapacityPerBuilding;

        public SpottedStructList<TransportRoute> transportRoutes = new SpottedStructList<TransportRoute>();
        public StructList<TransportWorkerStatus> transportWorkers = new StructList<TransportWorkerStatus>();
        public StructList<TransportPath> transportPaths = new StructList<TransportPath>(4);
        static List<int> Transport_freeSpots = new List<int>(4);

        public void async_transportUpdate(float time)
        {
            //int fullCount = transports.Count;
            int localTransportCount = 0;
            int merchantTransportCount = 0;
            bool assignedTask = false;
            Transport_freeSpots.Clear();

            if (transportWorkers.Count > 0)
            {

                for (int i = 0; i < transportWorkers.Count; ++i)
                {
                    var worker = transportWorkers[i];

                    switch (worker.state)
                    {
                        case TransportState.Deleted:
                        case TransportState.Killed:
                            Transport_freeSpots.Add(i);
                            break;
                        default:
                        case TransportState.Idle:
                            countWorker();
                            if (!assignedTask)
                            {
                                assignedTask = true;
                                //Find next available route
                                bool allFilled = true;
                                for (int routeIx = 0; routeIx < transportRoutes.Count; ++routeIx)
                                {
                                    if (transportRoutes.array[routeIx].IsReady(Pointer(), out var left))
                                    {
                                        allFilled = false;
                                        transportRoutes.array[routeIx].BeginRoute(worker.WeightCarry());
                                        transportWorkers[i].BeginTransport(routeIx);
                                    }
                                }

                                if (allFilled)
                                {
                                    for (int routeIx = 0; routeIx < transportRoutes.Count; ++routeIx)
                                    {
                                        transportRoutes.array[routeIx].reset();
                                    }
                                }
                            }                            
                            break;
                        case TransportState.WaitingForResource:
                            countWorker();
                            if (transportRoutes[worker.routeIx].TryBeginNode(this, ref transportWorkers.array[i], out PCity fromCity, out var toCity))
                            { 
                                //Build a path to the goal
                                var path = new TransportPath(){ from = fromCity, to = toCity};
                                if (findPath(path, out int pathIx))
                                {
                                    transportWorkers.array[i].applyPath(pathIx);
                                }
                                else
                                {
                                    //TODO recycle old
                                    transportWorkers.array[i].applyPath(transportPaths.Count);
                                    transportPaths.Add(path);
                                }
                            }
                            break;
                        case TransportState.InRoute:
                            countWorker();

                            if (transportPaths.array[worker.routeIx].complete)
                            {                                 
                                if (transportWorkers[i].moveAlongHighPath.update(worker.MoveSpeed(), time, transportPaths.array[worker.routeIx].path))
                                {
                                    //Transport node complete
                                    transportWorkers[i].completeTransport(this);
                                }
                            }
                            break;
                    }

                    void countWorker()
                    {
                        switch (transportWorkers[i].tier)
                        {
                            case DeliveryTier.LocalTransport:
                                localTransportCount++;
                                break;
                            case DeliveryTier.MerchantTransport:
                                merchantTransportCount++;
                                break;
                        }
                    }
                }
            }

            while (localTransportCount < LocalTransportCapacity)
            {
                addWorker(DeliveryTier.LocalTransport);
                localTransportCount++;
            }
            while (merchantTransportCount < MerchantTransportCapacity)
            {
                addWorker(DeliveryTier.MerchantTransport);
                merchantTransportCount++;
            }


            void addWorker(DeliveryTier tier)
            {
                TransportWorkerStatus workerStatus = new TransportWorkerStatus() { tier = tier, state = TransportState.Idle, mapTilePos = maptilePos };
                if (Transport_freeSpots.Count > 0)
                {
                    transportWorkers.array[arraylib.PullLastMember(Transport_freeSpots)] = workerStatus;
                }
                else
                {
                    transportWorkers.Add(workerStatus);
                }
            }

            bool findPath(TransportPath path, out int index)
            {
                int hash = path.GetHashCode();
                for (int i = 0; i < transportPaths.Count; i++)
                {
                    if (transportPaths[i].GetHashCode() == hash)
                    {
                        index = i;
                        return true;
                    }
                }
                index = -1;
                return false;
            }
        }

    }
}
