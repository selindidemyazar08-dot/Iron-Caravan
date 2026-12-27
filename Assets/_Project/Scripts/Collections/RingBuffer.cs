using System;

namespace Game.Collections
{
    public sealed class RingBuffer<T> where T : struct
    {
        private readonly T[] items;
        private int start;
        private int end;
        private int count;

        public RingBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            items = new T[capacity];
            start = 0;
            end = 0;
            count = 0;
        }

        public int Count()
        {
            return count;
        }

        public int Capacity => items.Length;

        // O(1): Overwrites the oldest item when full.
        public void PushBack(in T item)
        {
            items[end] = item;
            end = (end + 1) % items.Length;

            if (count == items.Length)
                start = (start + 1) % items.Length;
            else
                count++;
        }

        // O(1): Removes the newest item.
        public bool TryPopBack(out T item)
        {
            if (count == 0)
            {
                item = default;
                return false;
            }

            end = (end - 1 + items.Length) % items.Length;
            item = items[end];
            items[end] = default;
            count--;

            return true;
        }

        // O(1): Removes the oldest item.
        public bool TryPopFront(out T item)
        {
            if (count == 0)
            {
                item = default;
                return false;
            }

            item = items[start];
            items[start] = default;
            start = (start + 1) % items.Length;
            count--;

            return true;
        }

        // O(n): Clears stored items without allocating.
        public void Clear()
        {
            Array.Clear(items, 0, items.Length);
            start = 0;
            end = 0;
            count = 0;
        }
    }
}