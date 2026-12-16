using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public static class HeapPartialSort
    {
        public static int SelectTopK<T>(
            T[] items,
            int k,
            T[] result,
            IComparer<T> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            if (result == null)
                throw new ArgumentNullException(nameof(result));

            if (k < 0)
                throw new ArgumentOutOfRangeException(nameof(k));

            int count = Math.Min(k, items.Length);

            if (result.Length < count)
                throw new ArgumentException(
                    "Output buffer is too small.",
                    nameof(result));

            if (ReferenceEquals(items, result))
                throw new ArgumentException(
                    "Input and output buffers must be different.");

            if (count == 0)
                return 0;

            comparer ??= Comparer<T>.Default;

            for (int i = 0; i < count; i++)
                result[i] = items[i];

            for (int i = count / 2 - 1; i >= 0; i--)
                SiftDown(result, i, count, comparer);

            for (int i = count; i < items.Length; i++)
            {
                if (comparer.Compare(items[i], result[0]) < 0)
                {
                    result[0] = items[i];

                    SiftDown(result, 0, count, comparer);
                }
            }

            for (int end = count - 1; end > 0; end--)
            {
                Swap(result, 0, end);

                SiftDown(result, 0, end, comparer);
            }

            return count;
        }

        private static void SiftDown<T>(
            T[] heap,
            int index,
            int count,
            IComparer<T> comparer)
        {
            while (index < count / 2)
            {
                int left = index * 2 + 1;
                int right = left + 1;
                int largest = index;

                if (left < count &&
                    comparer.Compare(heap[left], heap[largest]) > 0)
                {
                    largest = left;
                }

                if (right < count &&
                    comparer.Compare(heap[right], heap[largest]) > 0)
                {
                    largest = right;
                }

                if (largest == index)
                    return;

                Swap(heap, index, largest);

                index = largest;
            }
        }

        private static void Swap<T>(
            T[] items,
            int first,
            int second)
        {
            T temp = items[first];
            items[first] = items[second];
            items[second] = temp;
        }
    }
}