using System;
using System.Collections.Generic;
using Game.Collections;

namespace Game.Simulation
{
    public readonly struct CargoItem
    {
        public readonly string Name;
        public readonly int Weight;
        public readonly int Value;

        public CargoItem(string name, int weight, int value)
        {
            if (weight <= 0)
                throw new ArgumentOutOfRangeException(nameof(weight));

            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value));

            Name = name;
            Weight = weight;
            Value = value;
        }

        public double Ratio => (double)Value / Weight;
    }

    public readonly struct AutoLoadResult
    {
        public readonly int LoadedCount;
        public readonly int TotalWeight;
        public readonly long TotalValue;
        public readonly int RemainingCapacity;

        public AutoLoadResult(
            int loadedCount,
            int totalWeight,
            long totalValue,
            int remainingCapacity)
        {
            LoadedCount = loadedCount;
            TotalWeight = totalWeight;
            TotalValue = totalValue;
            RemainingCapacity = remainingCapacity;
        }
    }

    public static class GreedyAutoLoad
    {
        private static readonly IComparer<CargoItem> RatioComparer =
            Comparer<CargoItem>.Create(CompareCargo);

        private static int CompareCargo(CargoItem a, CargoItem b)
        {
            long left = (long)a.Value * b.Weight;
            long right = (long)b.Value * a.Weight;

            int comparison = right.CompareTo(left);

            if (comparison != 0)
                return comparison;

            comparison = a.Weight.CompareTo(b.Weight);

            if (comparison != 0)
                return comparison;

            return string.CompareOrdinal(a.Name, b.Name);
        }

        public static AutoLoadResult Load(
            CargoItem[] items,
            int capacity,
            CargoItem[] loadedItems)
        {
            if (items == null)
                throw new ArgumentNullException(nameof(items));

            if (loadedItems == null)
                throw new ArgumentNullException(nameof(loadedItems));

            if (capacity < 0)
                throw new ArgumentOutOfRangeException(nameof(capacity));

            if (loadedItems.Length < items.Length)
                throw new ArgumentException(
                    "Output buffer is too small.",
                    nameof(loadedItems));

            if (ReferenceEquals(items, loadedItems))
                throw new ArgumentException(
                    "Input and output buffers must be different.");

            for (int i = 0; i < items.Length; i++)
            {
                if (items[i].Weight <= 0 || items[i].Value < 0)
                    throw new ArgumentException(
                        "Invalid cargo item.",
                        nameof(items));
            }

            HybridQuickSort.SortInPlace(items, RatioComparer);

            int loadedCount = 0;
            int remaining = capacity;
            int totalWeight = 0;
            long totalValue = 0;

            for (int i = 0; i < items.Length; i++)
            {
                CargoItem item = items[i];

                if (item.Weight > remaining)
                    continue;

                loadedItems[loadedCount] = item;
                loadedCount++;

                remaining -= item.Weight;
                totalWeight += item.Weight;
                totalValue += item.Value;

                if (remaining == 0)
                    break;
            }

            return new AutoLoadResult(
                loadedCount,
                totalWeight,
                totalValue,
                remaining);
        }
    }
}