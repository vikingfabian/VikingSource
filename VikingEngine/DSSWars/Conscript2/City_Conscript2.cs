using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Conscript2;
using VikingEngine.EngineSpace;

namespace VikingEngine.DSSWars.GameObject
{
    //CONSCRIPT 2
    partial class City
    {
        StructList<ConscriptOrder> conscriptOrders = new StructList<ConscriptOrder>(4);
        SpottedStructList<ConscriptProcess> conscriptProcesses = new SpottedStructList<ConscriptProcess>(8);
    }
}
