using System;
using System.Collections.Generic;
using System.Text;

namespace VikingEngine.DSSWars.GameObject.ObjectPointer
{
    struct PCity
    {
        public static readonly PCity Empty = new PCity(EmptyPointer);
        public static readonly PCity Auto = new PCity(Automatic);
        const ushort EmptyPointer = ushort.MaxValue;
        public const ushort Automatic = ushort.MaxValue-1;
        public ushort cityIndex;

        public PCity(ushort cityIndex)
        {
            this.cityIndex = cityIndex;
        }

        public PCity(int cityIndex)
        {
            this.cityIndex = (ushort)cityIndex;
        }

        public void write(System.IO.BinaryWriter w)
        {
            w.Write(cityIndex);
        }

        public PCity(System.IO.BinaryReader r)
        {
            this.cityIndex = r.ReadUInt16();
        }
        public bool IsAuto()
        {
            return cityIndex == Automatic;
        }
        public bool HasValue()
        {
            return cityIndex != EmptyPointer;
        }
        public bool IsEmpty()
        {
            return cityIndex == EmptyPointer;
        }

        public City City()
        {
            if (cityIndex == EmptyPointer)
            {
                return null;
            }
            return DssRef.world.cities.GetIndex_Safe(cityIndex);
        }
        public City City(WorldData world)
        {
            if (cityIndex == EmptyPointer)
            {
                return null;
            }
            return world.cities.GetIndex_Safe(cityIndex);
        }
        public Faction Faction()
        {
            if (cityIndex == EmptyPointer)
            {
                return null;
            }
            return DssRef.world.cities[cityIndex].pfaction.GetFaction();
        }

        public bool Equals(PCity other)
        {
            return cityIndex == other.cityIndex;
        }

        public override bool Equals(object obj)
        {
            return obj is PCity other && Equals(other);
        }

        public override int GetHashCode()
        {
            return cityIndex.GetHashCode();
        }

        public static bool operator ==(PCity left, PCity right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(PCity left, PCity right)
        {
            return !left.Equals(right);
        }
    }
}
