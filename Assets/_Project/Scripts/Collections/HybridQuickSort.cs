using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public static class HybridQuickSort
    {
        private const int Threshold = 16;

        public static void SortInPlace<T>(
            T[] items,
            IComparer<T> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            if (items.Length <= 1)
                return;

            comparer ??= Comparer<T>.Default;

            QuickSort(items, 0, items.Length - 1, comparer);
        }

        private static void QuickSort<T>(
            T[] items,
            int left,
            int right,
            IComparer<T> comparer)
        {
            while (left < right)
            {
                if (right - left + 1 <= Threshold)
                {
                    InsertionSortRange(
                        items, left, right, comparer);

                    return;
                }

                int middle = left + (right - left) / 2;

                if (comparer.Compare(items[left], items[middle]) > 0)
                    Swap(items, left, middle);

                if (comparer.Compare(items[left], items[right]) > 0)
                    Swap(items, left, right);

                if (comparer.Compare(items[middle], items[right]) > 0)
                    Swap(items, middle, right);

                T pivot = items[middle];

                int lower = left;
                int current = left;
                int upper = right;

                while (current <= upper)
                {
                    int comparison =
                        comparer.Compare(items[current], pivot);

                    if (comparison < 0)
                    {
                        Swap(items, lower, current);
                        lower++;
                        current++;
                    }
                    else if (comparison > 0)
                    {
                        Swap(items, current, upper);
                        upper--;
                    }
                    else
                    {
                        current++;
                    }
                }

                if (lower - left < right - upper)
                {
                    QuickSort(
                        items, left, lower - 1, comparer);

                    left = upper + 1;
                }
                else
                {
                    QuickSort(
                        items, upper + 1, right, comparer);

                    right = lower - 1;
                }
            }
        }

        private static void InsertionSortRange<T>(
            T[] items,
            int left,
            int right,
            IComparer<T> comparer)
        {
            for (int i = left + 1; i <= right; i++)
            {
                T key = items[i];
                int j = i - 1;

                while (j >= left &&
                       comparer.Compare(items[j], key) > 0)
                {
                    items[j + 1] = items[j];
                    j--;
                }

                items[j + 1] = key;
            }
        }

        private static void Swap<T>(
            T[] items,
            int first,
            int second)
        {
            if (first == second)
                return;

            T temp = items[first];
            items[first] = items[second];
            items[second] = temp;
        }
    }
}