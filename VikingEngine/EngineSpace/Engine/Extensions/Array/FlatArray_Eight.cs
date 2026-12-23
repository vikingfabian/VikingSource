using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VikingEngine
{
    using System;

    /// <summary>
    /// A complete garbage-free fixed array of up to 8 items.
    /// </summary>
    public struct FlatArray_Eight<T> where T : struct
    {
        public FlatArray_Eight(T value1)
        {
            this.value1 = value1;
            this.Count = 1;
        }
        public FlatArray_Eight(T value1, T value2)
        {
            this.value1 = value1;
            this.value2 = value2;
            this.Count = 2;
        }
        public FlatArray_Eight(T value1, T value2, T value3)
        {
            this.value1 = value1;
            this.value2 = value2;
            this.value3 = value3;
            this.Count = 3;
        }
        public FlatArray_Eight(T value1, T value2, T value3, T value4)
        {
            this.value1 = value1;
            this.value2 = value2;
            this.value3 = value3;
            this.value4 = value4;
            this.Count = 4;
        }
        public FlatArray_Eight(T value1, T value2, T value3, T value4, T value5)
        {
            this.value1 = value1;
            this.value2 = value2;
            this.value3 = value3;
            this.value4 = value4;
            this.value5 = value5;
            this.Count = 5;
        }
        public FlatArray_Eight(T value1, T value2, T value3, T value4, T value5, T value6, T value7, T value8) 
        { 
            this.value1 = value1;
            this.value2 = value2;
            this.value3 = value3;
            this.value4 = value4;
            this.value5 = value5;
            this.value6 = value6;
            this.value7 = value7;
            this.value8 = value8;
            this.Count = 8;
        }

        public int Count;
        public T value1;
        public T value2;
        public T value3;
        public T value4;
        public T value5;
        public T value6;
        public T value7;
        public T value8;

        public void Add(T v)
        {
            switch (Count)
            {
                case 0: value1 = v; break;
                case 1: value2 = v; break;
                case 2: value3 = v; break;
                case 3: value4 = v; break;
                case 4: value5 = v; break;
                case 5: value6 = v; break;
                case 6: value7 = v; break;
                case 7: value8 = v; break;
                default: throw new InvalidOperationException("FlatArray is full.");
            }
            Count++;
        }

        public T Last()
        {
            if (Count > 0)
            {
                return (Count - 1) switch
                {
                    0 => value1,
                    1 => value2,
                    2 => value3,
                    3 => value4,
                    4 => value5,
                    5 => value6,
                    6 => value7,
                    7 => value8,
                    _ => throw new IndexOutOfRangeException()
                };
            }

            return default;
        }

        public void DeleteLast()
        {
            if (Count > 0)
            {
                Count--;
            }
        }


        public void ReplaceLast(T value)
        {
            switch (Count - 1)
            {
                case 0: value1 = value; break;
                case 1: value2 = value; break;
                case 2: value3 = value; break;
                case 3: value4 = value; break;
                case 4: value5 = value; break;
                case 5: value6 = value; break;
                case 6: value7 = value; break;
                case 7: value8 = value; break;
                default: throw new IndexOutOfRangeException();
            }
        }
        public T this[int index]
        {
            readonly get
            {
                return index switch
                {
                    0 => value1,
                    1 => value2,
                    2 => value3,
                    3 => value4,
                    4 => value5,
                    5 => value6,
                    6 => value7,
                    7 => value8,
                    _ => throw new IndexOutOfRangeException()
                };
            }
            set
            {
                switch (index)
                {
                    case 0: value1 = value; break;
                    case 1: value2 = value; break;
                    case 2: value3 = value; break;
                    case 3: value4 = value; break;
                    case 4: value5 = value; break;
                    case 5: value6 = value; break;
                    case 6: value7 = value; break;
                    case 7: value8 = value; break;
                    default: throw new IndexOutOfRangeException();
                }
            }
        }

        public bool InBounds(int index)
        {
            return index >= 0 && index < Count;
        }
    }
}
