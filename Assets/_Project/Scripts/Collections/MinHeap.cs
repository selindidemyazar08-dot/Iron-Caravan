using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public sealed class MinHeap<TItem, TPriority>
    {
        private struct Entry
        {
            public TItem Item;
            public TPriority Priority;
            public long Order;
            public int Handle;
        }

        private readonly Entry[] heap;
        private readonly int[] positions;
        private readonly int[] freeHandles;

        private readonly IComparer<TPriority> comparer;

        private int count;
        private int freeCount;
        private long nextOrder;

        public MinHeap(
            int capacity,
            IComparer<TPriority> comparer = null)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(capacity));

            heap = new Entry[capacity];
            positions = new int[capacity];
            freeHandles = new int[capacity];

            this.comparer =
                comparer ?? Comparer<TPriority>.Default;

            Clear();
        }

        public int Capacity => heap.Length;

        public int Count()
        {
            return count;
        }

        public int Enqueue(TItem item, TPriority priority)
        {
            if (count == heap.Length)
                throw new InvalidOperationException(
                    "Heap is full.");

            int handle = freeHandles[--freeCount];

            int index = count++;

            heap[index] = new Entry
            {
                Item = item,
                Priority = priority,
                Order = nextOrder++,
                Handle = handle
            };

            positions[handle] = index;

            SiftUp(index);

            return handle;
        }

        public bool TryPeek(
            out TItem item,
            out TPriority priority)
        {
            if (count == 0)
            {
                item = default;
                priority = default;
                return false;
            }

            item = heap[0].Item;
            priority = heap[0].Priority;

            return true;
        }

        public bool TryDequeue(
            out TItem item,
            out TPriority priority)
        {
            if (count == 0)
            {
                item = default;
                priority = default;
                return false;
            }

            Entry removed = heap[0];

            item = removed.Item;
            priority = removed.Priority;

            positions[removed.Handle] = -1;
            freeHandles[freeCount++] = removed.Handle;

            count--;

            if (count > 0)
            {
                heap[0] = heap[count];

                positions[heap[0].Handle] = 0;

                SiftDown(0);
            }

            heap[count] = default;

            return true;
        }

        public TItem Dequeue()
        {
            if (!TryDequeue(out TItem item, out _))
                throw new InvalidOperationException(
                    "Heap is empty.");

            return item;
        }

        public bool DecreaseKey(
            int handle,
            TPriority newPriority)
        {
            if (handle < 0 ||
                handle >= positions.Length)
            {
                return false;
            }

            int index = positions[handle];

            if (index < 0)
                return false;

            if (comparer.Compare(
                newPriority,
                heap[index].Priority) > 0)
            {
                return false;
            }

            heap[index].Priority = newPriority;

            SiftUp(index);

            return true;
        }

        public void Clear()
        {
            Array.Clear(heap, 0, heap.Length);

            count = 0;
            nextOrder = 0;
            freeCount = heap.Length;

            for (int i = 0; i < heap.Length; i++)
            {
                positions[i] = -1;

                freeHandles[i] =
                    heap.Length - 1 - i;
            }
        }

        private int Compare(Entry a, Entry b)
        {
            int result = comparer.Compare(
                a.Priority, b.Priority);

            if (result != 0)
                return result;

            return a.Order.CompareTo(b.Order);
        }

        private void SiftUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;

                if (Compare(
                    heap[index],
                    heap[parent]) >= 0)
                {
                    return;
                }

                Swap(index, parent);

                index = parent;
            }
        }

        private void SiftDown(int index)
        {
            while (index < count / 2)
            {
                int left = index * 2 + 1;
                int right = left + 1;

                int smallest = left;

                if (right < count &&
                    Compare(
                        heap[right],
                        heap[left]) < 0)
                {
                    smallest = right;
                }

                if (Compare(
                    heap[index],
                    heap[smallest]) <= 0)
                {
                    return;
                }

                Swap(index, smallest);

                index = smallest;
            }
        }

        private void Swap(int first, int second)
        {
            Entry temp = heap[first];

            heap[first] = heap[second];
            heap[second] = temp;

            positions[heap[first].Handle] = first;
            positions[heap[second].Handle] = second;
        }
    }
}