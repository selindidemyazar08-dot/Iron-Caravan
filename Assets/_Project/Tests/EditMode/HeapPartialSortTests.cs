using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

public class HeapPartialSortTests
{
    [Test]
    public void SelectTopK_ReturnsFiveSmallestValues()
    {
        int[] items = { 9, 3, 7, 1, 8, 2, 6, 5, 4 };
        int[] result = new int[5];

        int count = HeapPartialSort.SelectTopK(
            items, 5, result);

        Assert.AreEqual(5, count);

        Assert.AreEqual(
            new[] { 1, 2, 3, 4, 5 }, result);
    }

    [Test]
    public void SelectTopK_CustomComparer_ReturnsLargestValues()
    {
        int[] items = { 9, 3, 7, 1, 8, 2, 6, 5, 4 };
        int[] result = new int[5];

        var comparer = Comparer<int>.Create(
            (a, b) => b.CompareTo(a));

        int count = HeapPartialSort.SelectTopK(
            items, 5, result, comparer);

        Assert.AreEqual(5, count);

        Assert.AreEqual(
            new[] { 9, 8, 7, 6, 5 }, result);
    }

    [Test]
    public void SelectTopK_Duplicates_ArePreserved()
    {
        int[] items = { 3, 1, 2, 1, 5, 2 };
        int[] result = new int[4];

        HeapPartialSort.SelectTopK(items, 4, result);

        Assert.AreEqual(
            new[] { 1, 1, 2, 2 }, result);
    }

    [Test]
    public void SelectTopK_NegativeNumbers_SortsCorrectly()
    {
        int[] items = { -3, 5, -1, 0, -8 };
        int[] result = new int[3];

        HeapPartialSort.SelectTopK(items, 3, result);

        Assert.AreEqual(
            new[] { -8, -3, -1 }, result);
    }

    [Test]
    public void SelectTopK_ZeroK_ReturnsZero()
    {
        int[] items = { 1, 2, 3 };
        int[] result = new int[0];

        int count = HeapPartialSort.SelectTopK(
            items, 0, result);

        Assert.AreEqual(0, count);
    }

    [Test]
    public void SelectTopK_EmptyInput_ReturnsZero()
    {
        int[] items = new int[0];
        int[] result = new int[5];

        int count = HeapPartialSort.SelectTopK(
            items, 5, result);

        Assert.AreEqual(0, count);
    }

    [Test]
    public void SelectTopK_KGreaterThanLength_ReturnsAll()
    {
        int[] items = { 3, 1, 2 };
        int[] result = new int[3];

        int count = HeapPartialSort.SelectTopK(
            items, 5, result);

        Assert.AreEqual(3, count);

        Assert.AreEqual(
            new[] { 1, 2, 3 }, result);
    }

    [Test]
    public void SelectTopK_OneElement_ReturnsBest()
    {
        int[] items = { 9, 5, 2, 7, 1 };
        int[] result = new int[1];

        int count = HeapPartialSort.SelectTopK(
            items, 1, result);

        Assert.AreEqual(1, count);
        Assert.AreEqual(1, result[0]);
    }

    [Test]
    public void SelectTopK_InputRemainsUnchanged()
    {
        int[] items = { 5, 3, 1, 4, 2 };
        int[] result = new int[3];

        HeapPartialSort.SelectTopK(items, 3, result);

        Assert.AreEqual(
            new[] { 5, 3, 1, 4, 2 }, items);
    }

    [Test]
    public void SelectTopK_NullInput_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            HeapPartialSort.SelectTopK<int>(
                null, 5, new int[5]));
    }

    [Test]
    public void SelectTopK_NullOutput_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            HeapPartialSort.SelectTopK(
                new[] { 1, 2, 3 }, 3, null));
    }

    [Test]
    public void SelectTopK_NegativeK_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            HeapPartialSort.SelectTopK(
                new[] { 1, 2, 3 }, -1, new int[3]));
    }

    [Test]
    public void SelectTopK_OutputTooSmall_Throws()
    {
        Assert.Throws<ArgumentException>(() =>
            HeapPartialSort.SelectTopK(
                new[] { 1, 2, 3 }, 3, new int[2]));
    }

    [Test]
    public void SelectTopK_SameInputAndOutput_Throws()
    {
        int[] items = { 1, 2, 3 };

        Assert.Throws<ArgumentException>(() =>
            HeapPartialSort.SelectTopK(items, 3, items));
    }

    [Test]
    public void SelectTopK_LargeInput_ReturnsBestFive()
    {
        int[] items = new int[10000];
        int[] result = new int[5];

        for (int i = 0; i < items.Length; i++)
            items[i] = items.Length - i;

        HeapPartialSort.SelectTopK(items, 5, result);

        Assert.AreEqual(
            new[] { 1, 2, 3, 4, 5 }, result);
    }

    [Test]
    public void SelectTopK_Routes_ReturnsFiveCheapest()
    {
        var routes = new[]
        {
            (Name: "Route A", Cost: 120),
            (Name: "Route B", Cost: 30),
            (Name: "Route C", Cost: 80),
            (Name: "Route D", Cost: 10),
            (Name: "Route E", Cost: 50),
            (Name: "Route F", Cost: 90),
            (Name: "Route G", Cost: 20)
        };

        var result = new (string Name, int Cost)[5];

        var comparer =
            Comparer<(string Name, int Cost)>.Create(
                (a, b) => a.Cost.CompareTo(b.Cost));

        int count = HeapPartialSort.SelectTopK(
            routes, 5, result, comparer);

        Assert.AreEqual(5, count);
        Assert.AreEqual("Route D", result[0].Name);
        Assert.AreEqual("Route G", result[1].Name);
        Assert.AreEqual("Route B", result[2].Name);
        Assert.AreEqual("Route E", result[3].Name);
        Assert.AreEqual("Route C", result[4].Name);
    }

    [Test]
    public void SelectTopK_PreallocatedBuffer_DoesNotAllocate()
    {
        int[] items = new int[1000];
        int[] result = new int[5];

        for (int i = 0; i < items.Length; i++)
            items[i] = items.Length - i;

        var comparer = Comparer<int>.Default;

        HeapPartialSort.SelectTopK(
            items, 5, result, comparer);

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        HeapPartialSort.SelectTopK(
            items, 5, result, comparer);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
    }
}