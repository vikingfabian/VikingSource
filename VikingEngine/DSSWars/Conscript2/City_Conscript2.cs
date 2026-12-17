using Microsoft.VisualBasic.FileIO;
using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.Core.DSSWars.Conscript2;
using VikingEngine.Core.DSSWars.XP.TechTree;
using VikingEngine.EngineSpace;

namespace VikingEngine.DSSWars.GameObject
{
    //CONSCRIPT 2
    partial class City
    {
        public StructList<ConscriptOrder> conscriptOrders = new StructList<ConscriptOrder>(4);
        public SpottedStructList<ConscriptProcess> conscriptProcesses = new SpottedStructList<ConscriptProcess>(8);

        public ushort GetUsedBarracks(BarracksCategory category)
        {
            return DssRef.world.city_barracksCategoryUsage[myIndex * ConscriptOrder.CategoryCOUNT + (int)category];
        }
        public void SetUsedBarracks(BarracksCategory category, int value)
        {
            DssRef.world.city_barracksCategoryUsage[myIndex * ConscriptOrder.CategoryCOUNT + (int)category] = (ushort)value;
        }

    }
}
