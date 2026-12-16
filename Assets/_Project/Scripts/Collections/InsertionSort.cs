using System;
using System.Collections.Generic;

namespace Game.Collections
{
    public static class InsertionSort
    {
        public static void SortInPlace<T>(
            T[] items,
            IComparer<T> comparer = null)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            comparer ??= Comparer<T>.Default;

            for (int i = 1; i < items.Length; i++)
            {
                T key = items[i];
                int j = i - 1;

                while (j >= 0 &&
                       comparer.Compare(items[j], key) > 0)
                {
                    items[j + 1] = items[j];
                    j--;
                }

                items[j + 1] = key;
            }
        }
    }
}