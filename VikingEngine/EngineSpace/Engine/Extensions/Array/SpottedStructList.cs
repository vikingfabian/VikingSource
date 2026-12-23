using Microsoft.CodeAnalysis.CSharp.Syntax;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VikingEngine.LootFest;
using VikingEngine.LootFest.Director;
using VikingEngine.LootFest.GO.Gadgets;
using static System.Net.Mime.MediaTypeNames;

namespace VikingEngine
{
    struct SpottedStructListLoop_Linked
    {
        public StructListId nextId;
        public int loopIndex;
        int count;
        public bool First => loopIndex == 0;
        public bool Last => loopIndex == count -1;

        public StructListId itemId;

        public SpottedStructListLoop_Linked(StructListId first, int count)
        {
            this.nextId = first;
            this.count = count;
            loopIndex = -1;
        }

    }
    struct SpottedStructListCounter<T> where T : struct, ISpottedStructListMember
    {
        int selIndex;
        public SpottedStructList<T> array;
        public T sel;

        public SpottedStructListCounter(SpottedStructList<T> array)
            : this()
        {
            this.array = array;
            Reset();
        }

        /// <summary>
        /// To be used in a while-loop
        /// </summary>
        public bool Next()
        {
            sel = array.NextIteration(ref selIndex);
            return sel.HasValue;
        }

        /// <summary>
        /// To be used in a while-loop
        /// </summary>
        public bool Next_MaxLoops(ref int maxLoops)
        {
            if (maxLoops <= 0)
            {
                return false;
            }
            maxLoops--;
            sel = array.NextIteration(ref selIndex);
            return sel.HasValue;
        }

        public bool HasMore()
        {
            return selIndex < 0 || sel.HasValue;
        }

        public bool Prev_Rollover()
        {
            if (array.Count == 0)
            {
                return false;
            }

            sel = array.NextIteration(ref selIndex);
            if (!sel.HasValue)
            {
                selIndex = -1;
                sel = array.NextIteration(ref selIndex);
            }
            return sel.HasValue;
        }

        //public bool Next_Rollover()
        //{
        //    if (array.Count == 0)
        //    {
        //        return false;
        //    }

        //    sel = array.PrevIteration(ref selIndex);
        //    if (sel == null)
        //    {
        //        selIndex = array.Array.Length;
        //        sel = array.PrevIteration(ref selIndex);
        //    }
        //    return sel != null;
        //}

        public void Reset(SpottedStructList<T> array)
        {
            this.array = array;
            Reset();
        }

        public void Reset()
        {
            this.selIndex = -1;
            sel = default(T);
        }
        public void RemoveAtCurrent()
        {
            array.RemoveAt(selIndex, false);
        }
        public T GetFromIndex(int index)
        {
            return array.array[index];
        }

        public SpottedStructListCounter<T> Clone()
        {
            SpottedStructListCounter<T> clone = this;
            clone.Reset();
            return clone;
        }

        public SpottedStructListCounter<T> IClone()
        {
            SpottedStructListCounter<T> clone = this;
            clone.Reset();
            return clone;
        }

        public int CurrentIndex { get { return this.selIndex; } }
        public T GetSelection { get { return sel; } }
    }

    /// <summary>
    /// Pointer that keep track of members
    /// </summary>
    struct PSpottedStructList<T> where T : struct, ISpottedStructListMember
    {
        public int Count = 0;
        public StructListId First = StructListId.Empty;

        public PSpottedStructList()
        { }

        public SpottedStructListLoop_Linked LoopBegin()
        {
            return new SpottedStructListLoop_Linked(First, Count);
        }
        public bool LoopNext(SpottedStructList<T> array, ref SpottedStructListLoop_Linked loop, out T item)
        {
            loop.loopIndex++;
            loop.itemId = loop.nextId;
            bool result = array.TryGet(loop.nextId, out item);
            loop.nextId = item.NextLinkId();
            return result;
        }

        public T GetIndex(SpottedStructList<T> array, int index)
        {
            StructListId itemId = First;
            for (int i = 0; i < index; i++)
            {
                array.TryGet(itemId, out var item);
                itemId = item.NextLinkId();
            }

            array.TryGet(itemId, out var result);
            return result;
        }

        public T GetFirst(SpottedStructList<T> array)
        {
            array.TryGet(First, out var result);
            return result;
        }

        public void Add(ref SpottedStructList<T> array, T item)
        {
            if (Count == 0)
            {
                First = array.Add(item, StructListId.Empty);
            }
            else
            {
                array.Last(First, out var last);
                array.Add(item, last);
            }

            Count++;
        }
    }


    struct StructListId
    {
        public static readonly StructListId Empty = new StructListId() { index = -1 };
        public int index;
        public int version;

        public StructListId(int index, int version)
        {
            this.index = index;
            this.version = version;
        }

        public bool HasValue => index >= 0;
    }

    interface ISpottedStructListMember
    {
        int Version { get; }
        bool HasValue { get; }

        /// <summary>
        /// Only used if the item is in a chain of items
        /// </summary>
        StructListId NextLinkId();
        void SetNextLinkId(StructListId next);

        void DeleteStruct();
    }

    struct ExampleSpotStruct : ISpottedStructListMember
    {
        bool hasValue = true;
        public bool HasValue => hasValue;

        int version = -1;
        public int Version => version;

        StructListId next = StructListId.Empty;
        public StructListId NextLinkId() 
        {
            return next;
        }
        public void SetNextLinkId(StructListId next)
        {
            this.next = next;
        }

        public ExampleSpotStruct()
        { }

        public void DeleteStruct() 
        {
            version++;
            hasValue = false;
        }
    }

    //GC optimized list that exposes the array for ref usage
    //Example: ref WorkerStatus status = ref workerStatuses.array[i];
    struct SpottedStructList<T> where T : struct, ISpottedStructListMember
    {
        public T[] array;
        public int Count;
        public int mostLeftFreePosition = 0;
        /// <summary>
        /// The used part of the array, can be greater than the member count
        /// </summary>
        public int SpottedLength;
        public int Capacity => array.Length;

        public int selIndex = -1;

        public SpottedStructList(int initialCapacity)
        {
            if (initialCapacity == 0)
            {
                array = null;
            }
            else
            {
                array = new T[initialCapacity];
            }
            Count = 0;
        }

        public SpottedStructList()
            : this(16)
        {
        }

        public void Init(int initialCapacity)
        {
            array = new T[initialCapacity];
        }

        public T Sel()
        {
            return array[selIndex];
        }
        public T Sel_safe()
        {
            if (selIndex >= 0 && selIndex < Count)
            {
                return array[selIndex];
            }
            return default;
        }
        public ref T SelRef()
        {
            return ref array[selIndex];
        }

        public bool Next()
        {
            return NextLink(ref selIndex);
            //if (selIndex >= 0)
            //{
            //    var next = array[selIndex].NextChainId();
            //    if (next.HasValue && array[next.index].Version == next.version)
            //    {
            //        selIndex = next.index;
            //        return true;
            //    }
            //    selIndex = -1;
            //}
            //return false;
        }

        public bool NextLink(ref int index)
        {
            if (index >= 0)
            {
                var next = array[index].NextLinkId();
                if (next.HasValue && array[next.index].Version == next.version)
                {
                    index = next.index;
                    return true;
                }
                index = -1;
            }
            return false;
        }

        public T NextIteration(ref int i)
        {
            ++i;
            for (; i < SpottedLength; ++i)
            {
                T result = array[i];
                if (result.HasValue)
                    return result;
            }

            return default(T);
        }

        public bool Last(StructListId first, out StructListId last)
        {
            if (first.HasValue && array[first.index].Version == first.version)
            {
                last = first;
                StructListId next = array[last.index].NextLinkId();
                while (next.HasValue && array[next.index].Version == next.version)
                {
                    last = next;
                    next = array[last.index].NextLinkId();
                }
                return true;
            }
            last = default;
            return false;
        }

        public bool PeekNext(int index, out int nextItemIndex)
        {
            if (index >= 0)
            {
                var next = array[index].NextLinkId();
                if (next.HasValue && array[next.index].Version == next.version)
                {
                    nextItemIndex = next.index;
                    return true;
                }                
            }
            nextItemIndex = -1;
            return false;
        }
        public StructListId Add(T item)
        {
            return Add(item, StructListId.Empty);
        }


        public StructListId Add(T item, StructListId previousLink)
        {
            int placementIndex = NextAvailableIndex();
            if (placementIndex >= array.Length)
                Resize();

            SpottedLength = lib.LargestValue(SpottedLength, placementIndex + 1);
            ++Count;
            mostLeftFreePosition = placementIndex + 1;
            
            //int version = array[placementIndex].Version + 1;
            //item.Version = version;
            array[placementIndex] = item;

            var result = new StructListId(placementIndex, item.Version);
            if (previousLink.HasValue)
            {
                array[previousLink.index].SetNextLinkId(result);
            }
            return result;
        }

        public int NextAvailableIndex()
        {
            int result = mostLeftFreePosition;

            if (result >= array.Length)
            { return array.Length; }
            else
            {
                while (array[result].HasValue)
                {
                    ++result;
                    if (result >= array.Length)
                    {
                        return array.Length;
                    }
                }
            }

            return result;
        }

        //public StructListId Add_ReturnId(T item)
        //{
        //    if (Count >= array.Length)
        //        Resize();

        //    //StructListId id = new StructListId() { index = Count };
        //    int index = Count++;
        //    int version = array[index].Version + 1;
        //    item.Version = version;
        //    array[index] = item;

        //    return new StructListId(index, version);
        //}

        public T Get(StructListId id)
        {
            T item = array[id.index];
            if (item.Version == id.version && item.HasValue)
            { 
                return item;
            }
            return default;
        }

        public bool TryGet(StructListId id, out T item)
        {
            if (id.index < 0)
            {
                item = default;
                return false;
            }
            item = array[id.index];
            return item.Version == id.version && item.HasValue;            
        }

        public ref T this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();

                return ref array[index]; //ref access!
            }
        }

        public void Clear()
        {
            Count = 0;
        }

        public void Resize()
        {
            Resize(array.Length * 2);
        }

        public void Resize(int newSize)
        {           
            Array.Resize(ref array, newSize);
        }
        public void AddCapacity(int add)
        {
            EnsureCapacity(Count + add);
        }
        public void EnsureCapacity(int min)
        {
            if (array.Length < min)
            {
                Resize(min);
            }
        }

        /// <summary>
        /// Removes the element at the index, no shifting to preserve indexes
        /// </summary>
        public void RemoveAt(int index, bool removeLinked)
        {
            if (removeLinked && PeekNext(index, out var nextItemIndex))
            {
                RemoveAt(nextItemIndex, removeLinked);
            }

            if (index < 0 || index >= SpottedLength) return;

            array[index].DeleteStruct();
            mostLeftFreePosition = lib.SmallestValue(mostLeftFreePosition, index);

            --Count;
            updateSpottedLength();
        }

        void updateSpottedLength()
        {
            while (SpottedLength > 0 && !array[SpottedLength - 1].HasValue)
            {
                --SpottedLength;
            }
        }

        public SpottedStructListCounter<T> counter()
        {
            return new SpottedStructListCounter<T>(this);
        }

        public bool InBound_List(int index)
        {
            return index >= 0 && index < Count;
        }
        public bool InBound_Array(int index)
        {
            return index >= 0 && index < array.Length;
        }
    }
}
