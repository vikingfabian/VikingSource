using System;
using System.Collections.Generic;
using System.Text;

namespace VikingEngine
{
    struct HashBuilder
    {
        int count;
        uint hash;

        public int Combine(int value1, int value2)
        {
            Add(value1);
            Add(value2);
            return GetHash();
        }
        public int Combine(int value1, int value2, int value3)
        {
            Add(value1);
            Add(value2);
            Add(value3);
            return GetHash();
        }

        public void Add(int value)
        {
            if (count == 0)
            {
                hash = (uint)value;
            }
            else
            {
                //0x9e3779b9 is the golden ratio
                hash ^= (uint)value + 0x9e3779b9 + (hash << 6) + (hash >> 2);
            }
            count++;
        }

        public static int SimpleHash(int value1, int value2)
        {
            return value1 << 16 + value2;
        }
        public static int SimpleHash(int value1, int value2, int value3)
        {
            return value1 << 22 + value2 << 11 + value3;
        }

        public int GetHash()
        {
            return (int)hash;
        }
    }
}
