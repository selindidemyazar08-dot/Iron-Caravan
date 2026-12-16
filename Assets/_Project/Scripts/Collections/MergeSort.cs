using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public static class MergeSort
    {
        public static void SortInPlace<T>(
            T[] items,
            IComparer<T> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            if (items.Length <= 1)
                return;

            comparer ??= Comparer<T>.Default;

            T[] buffer = new T[items.Length];

            SortRange(items, buffer, 0,
                items.Length - 1, comparer);
        }

        private static void SortRange<T>(
            T[] items,
            T[] buffer,
            int left,
            int right,
            IComparer<T> comparer)
        {
            if (left >= right)
                return;

            int middle = left + (right - left) / 2;

            SortRange(items, buffer, left, middle, comparer);
            SortRange(items, buffer, middle + 1, right, comparer);

            if (comparer.Compare(items[middle], items[middle + 1]) <= 0)
                return;

            Merge(items, buffer, left, middle, right, comparer);
        }

        private static void Merge<T>(
            T[] items,
            T[] buffer,
            int left,
            int middle,
            int right,
            IComparer<T> comparer)
        {
            int i = left;
            int j = middle + 1;
            int k = left;

            while (i <= middle && j <= right)
            {
                if (comparer.Compare(items[i], items[j]) <= 0)
                    buffer[k++] = items[i++];
                else
                    buffer[k++] = items[j++];
            }

            while (i <= middle)
                buffer[k++] = items[i++];

            while (j <= right)
                buffer[k++] = items[j++];

            for (int index = left; index <= right; index++)
                items[index] = buffer[index];
        }
    }
}