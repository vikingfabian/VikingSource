using System;
using System.Collections.Generic;
using System.Text;
using VikingEngine.DSSWars.Build;
using VikingEngine.DSSWars.GameObject;

namespace VikingEngine.Core.DSSWars.UserGeneratedContent.CityProfile
{
    struct BuidingProfile
    {
        public BuildAndExpandType buildType;
        public byte count;
        public bool accumulate;
        public byte buildPriority;
        public BuidingProfile(BuildAndExpandType buildingType)
        {
            this.buildType = buildingType;
            count = 1;
            buildPriority = 3;
        }
        public BuidingProfile(System.IO.BinaryReader r, int subversion)
        {
            read(r, subversion);
        }

        public void applyToCity(City city)
        {
            int _count = count;
            if (!accumulate)
            {
                _count -= city.buildingStructure.getCount(buildType);
            }
            if (_count > 0)
            {
                BuildControls.AutoPlaceBuilding(city, buildType, buildPriority, _count);
            }
        }
        public void write(System.IO.BinaryWriter w)
        {
            w.Write((byte)buildType);
            w.Write(count);
            w.Write(accumulate);
            w.Write(buildPriority);
        }
        public void read(System.IO.BinaryReader r, int subversion)
        {
            buildType = (BuildAndExpandType)r.ReadByte();
            count = r.ReadByte();
            accumulate = r.ReadBoolean();
            buildPriority = r.ReadByte();
        }
    }
}
