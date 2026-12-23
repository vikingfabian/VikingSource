
namespace VikingEngine
{
    using System;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    /// More optimized and feature rich list, make sure to always pass as "ref" since its a struct!
    /// </summary>
    public struct List2<T> : IEnumerable<T>
    {
        public T[] array;
        //public T sel = default;
        public int selIndex = -1;
        public int Count = 0;

        // Handles the null array scenario
        public int Capacity => array?.Length ?? 0;

        public List2(int capacity)
        {
            array = new T[capacity];
        }
        public List2(List2<T> values)
        {
            if (values.array != null)
            {
                array = (T[])values.array.Clone();
                Count = values.Count;
                this.selIndex = values.selIndex;
            }
            else
            {
                array = null;
            }
        }

        public void RandomShuffle()
        {
            if (array != null && Count > 1)
            {
                Random.Shared.Shuffle(array.AsSpan(0, Count));
            }
        }
        //public List2(Span<T> values)
        //{
        //    this.Array = values;
        //}

        public T PullIndex(int index)
        {
            T result = array[index];
            RemoveAt(index);
            return result;
        }
        public T PullRandom_SwapBack()
        {
            int index = Ref.rnd.Int(Count);
            T result = array[index];
            RemoveAtSwapBack(index);
            return result;
        }

        public T PullLast_NoClean()
        {
            return array[--Count];
        }

        public void SelectRandom()
        {
            selIndex = Ref.rnd.Int(Count);
        }

        // 1. Classic RemoveAt: Shifts all subsequent elements left
        public void RemoveAt(int index)
        {
            ValidateIndex(index);
            Count--;
            if (index < Count)
            {
                System.Array.Copy(array, index + 1, array, index, Count - index);
            }
            array[Count] = default;
        }

        // 2. Performant RemoveAt: Swaps the last element into the removed slot
        public void RemoveAtSwapBack(int index)
        {
            ValidateIndex(index);
            Count--;
            if (index < Count)
            {
                array[index] = array[Count];
            }
            array[Count] = default;
        }
        public void RemoveAtSwapBack_NoClean(int index)
        {
            Count--;
            if (index < Count)
            {
                array[index] = array[Count];
            }
        }

        // 3. Locked Index RemoveAt: Replaces with default, leaves Count intact so indices don't shift
        public void RemoveAtPreserveIndex(int index)
        {
            ValidateIndex(index);
            array[index] = default;
            // Note: Count is not decremented to maintain array alignment
        }

        // Selection Methods
        //public void Next()
        //{
        //    int idx = IndexOf(sel);
        //    if (idx >= 0 && idx < Count - 1)
        //    {
        //        sel = Array[idx + 1];
        //    }
        //}

        //public void Previous()
        //{
        //    int idx = IndexOf(sel);
        //    if (idx > 0)
        //    {
        //        sel = Array[idx - 1];
        //    }
        //}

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

        // Standard List Features
        public ref T this[int index]
        {
            get
            {
                ValidateIndex(index);
                return ref array[index];
            }
        }

        public void Add(T item)
        {
            EnsureCapacity(Count + 1);
            array[Count++] = item;
        }

        public bool Remove(T item)
        {
            int index = IndexOf(item);
            if (index >= 0)
            {
                RemoveAt(index);
                return true;
            }
            return false;
        }

        public void Clear()
        {
            if (array != null)
            {
                System.Array.Clear(array, 0, Count);
            }
            Count = 0;
            selIndex = -1;
        }

        public bool Contains(T item) => IndexOf(item) >= 0;

        public int IndexOf(T item)
        {
            if (array == null) return -1;
            return System.Array.IndexOf(array, item, 0, Count);
        }

        public void AddCapacity(int add)
        {
            EnsureCapacity(Count + add);
        }

        public void EnsureCapacity(int min)
        {
            if (array == null)
            {
                array = new T[min == 0 ? 4 : min];
                return;
            }

            if (array.Length < min)
            {
                int newCapacity = array.Length == 0 ? 4 : array.Length * 2;
                if (newCapacity < min) newCapacity = min;

                T[] newArray = new T[newCapacity];
                System.Array.Copy(array, newArray, Count);
                array = newArray;
            }
        }

        private void ValidateIndex(int index)
        {
            if ((uint)index >= (uint)Count)
                throw new ArgumentOutOfRangeException(nameof(index));
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int i = 0; i < Count; i++)
            {
                yield return array[i];
            }
        }

        public bool HasSelection()
        {
            return selIndex >= 0;
        }
        public void UnSelect()
        {
            selIndex = -1;
        }
        public bool HasValue()
        {
            return Count > 0;
        }

        public bool IsEmpty()
        {
            return Count == 0;
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
