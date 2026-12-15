using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Text;
using VikingEngine.Core.DSSWars.Transport;
using VikingEngine.DSSWars.Map.Path3;

namespace VikingEngine.DSSWars
{
    //TRANSPORT UNITS
    partial class PlayState
    {
        Dictionary<int, int> transportUnitsInUse_hash_index = new Dictionary<int, int>(64);
        SpottedArray<TransportUnit> transportUnits = new SpottedArray<TransportUnit>(64);
        ConcurrentStack<TransportWorkerId> createTransportUnits = new ConcurrentStack<TransportWorkerId>();


        override public void async_transportUnitsPathUpdate(Path3Thread thread)
        {
            if (culling.playerInDetailView)
            {
                var transportUnitsC = transportUnits.counter();
                while (transportUnitsC.Next())
                {
                    transportUnitsC.sel.asyncPathUpdate(thread);
                }
            }
        }

        override protected void async_transportCullingUpdate()
        {
            if (culling.playerInDetailView)
            {
                var transportUnitsC = transportUnits.counter();
                while (transportUnitsC.Next())
                {
                    transportUnitsC.sel.markForDeletePass1();
                    transportUnitsInUse_hash_index.TryAdd(transportUnitsC.sel.hash, transportUnitsC.CurrentIndex);
                }

                var citiesC = DssRef.world.cities.counter();
                while (citiesC.Next())
                {
                    for (int workerIx = 0; workerIx < citiesC.sel.transportWorkers.Count; workerIx++)
                    {
                        if (citiesC.sel.transportWorkers.Array[workerIx].state == TransportState.InRoute)
                        {
                            if (citiesC.sel.transportWorkers.Array[workerIx].moveAlongHighPath.WorldPos(
                                citiesC.sel.transportPaths[citiesC.sel.transportWorkers.Array[workerIx].pathIndex].path, out var position, out _, out _))
                            {
                                IntVector2 pos = WP.ToMapTilePos(position);
                                foreach (var p in culling.players)//int p = 0; p < culling.players.Length; p++)
                                {
                                    var state = p.GetState();
                                    if (state.exitArea.IntersectTilePoint(pos))
                                    {
                                        TransportWorkerId id = new TransportWorkerId(citiesC.sel.Pointer(), workerIx);
                                        int hash = id.GetHashCode();
                                        if (transportUnitsInUse_hash_index.TryGetValue(hash, out int unitIndex))
                                        {
                                            transportUnits.GetIndex_Safe(unitIndex)?.unmarkForDelete();
                                            break;
                                        }
                                        else if (state.enterArea.IntersectTilePoint(pos))
                                        {
                                            if (transportUnitsInUse_hash_index.TryGetValue(hash, out unitIndex))
                                            {
                                                transportUnits.GetIndex_Safe(unitIndex)?.unmarkForDelete();
                                                break;
                                            }
                                            else
                                            {
                                                createTransportUnits.Push(id);
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                transportUnitsC.Reset();
                while (transportUnitsC.Next())
                {
                    transportUnitsC.sel.markForDeletePass2();
                }

                transportUnitsInUse_hash_index.Clear();
            }
        }
        void updateTransport()
        {
            if (culling.playerInDetailView)
            {
                while (createTransportUnits.TryPop(out var id))
                {
                    TransportUnit unit = new TransportUnit(id.city.City(), id.workerIndex);
                    transportUnits.Add(unit);
                }

                var transportUnitsC = transportUnits.counter();
                while (transportUnitsC.Next())
                {
                    if (transportUnitsC.sel.update())
                    {
                        transportUnitsC.sel.DeleteMe();
                        transportUnitsC.RemoveAtCurrent();
                    }
                }
            }
            else
            {
                //Wipe everything
                createTransportUnits.Clear();
                if (transportUnits.Count > 0)
                {
                    var transportUnitsC = transportUnits.counter();
                    while (transportUnitsC.Next())
                    {
                        transportUnitsC.sel.DeleteMe();
                    }
                    transportUnits.Clear();
                }
            }
        }
    }

}
