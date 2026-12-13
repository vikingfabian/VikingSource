using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using VikingEngine.DSSWars;
using VikingEngine.DSSWars.GameObject.ObjectPointer;
using VikingEngine.DSSWars.Map.Path3;
using VikingEngine.PJ.CarBall;

namespace VikingEngine.Core.DSSWars.Transport
{
    struct TransportPath
    {
        public bool complete => path != null;

        public PCity from, to;

        public ushort inUse;

        public LayerWalkingPathResult path = null;

        public TransportPath()
        { }

        public override int GetHashCode()
        {
            return HashCode.Combine(from.cityIndex, to.cityIndex);
        }

        public void asyncPathCalc(Path3Thread thread)
        {
            path = DssRef.world.path3Thread_test.FindHighPath(from.City().position, to.City().position, -1, false, false);
       
        }
    }
}
