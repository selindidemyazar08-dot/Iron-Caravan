using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

public class HybridQuickSortTests
{
    [Test]
    public void Sort_UnsortedArray_SortsAscending()
    {
        int[] items = { 5, 2, 8, 1, 3 };

        HybridQuickSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { 1, 2, 3, 5, 8 }, items);
    }

    [Test]
    public void Sort_AlreadySorted_PreservesOrder()
    {
        int[] items = new int[1000];

        for (int i = 0; i < items.Length; i++)
            items[i] = i;

        HybridQuickSort.SortInPlace(items);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(i, items[i]);
    }

    [Test]
    public void Sort_ReverseOrder_SortsCorrectly()
    {
        int[] items = new int[1000];

        for (int i = 0; i < items.Length; i++)
            items[i] = items.Length - i;

        HybridQuickSort.SortInPlace(items);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(i + 1, items[i]);
    }

    [Test]
    public void Sort_Duplicates_SortsCorrectly()
    {
        int[] items = new int[1000];

        for (int i = 0; i < items.Length; i++)
            items[i] = i % 5;

        HybridQuickSort.SortInPlace(items);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(i / 200, items[i]);
    }

    [Test]
    public void Sort_NegativeNumbers_SortsCorrectly()
    {
        int[] items = { -3, 5, -1, 0, -8 };

        HybridQuickSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { -8, -3, -1, 0, 5 }, items);
    }

    [Test]
    public void Sort_EmptyArray_RemainsEmpty()
    {
        int[] items = new int[0];

        HybridQuickSort.SortInPlace(items);

        Assert.AreEqual(0, items.Length);
    }

    [Test]
    public void Sort_SingleElement_RemainsUnchanged()
    {
        int[] items = { 42 };

        HybridQuickSort.SortInPlace(items);

        Assert.AreEqual(42, items[0]);
    }

    [Test]
    public void Sort_NullArray_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => HybridQuickSort.SortInPlace<int>(null));
    }

    [Test]
    public void Sort_CustomComparer_SortsDescending()
    {
        int[] items = new int[1000];

        for (int i = 0; i < items.Length; i++)
            items[i] = i;

        var comparer = Comparer<int>.Create(
            (a, b) => b.CompareTo(a));

        HybridQuickSort.SortInPlace(items, comparer);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(items.Length - 1 - i, items[i]);
    }

    [Test]
    public void Sort_AllEqualValues_RemainsUnchanged()
    {
        int[] items = new int[10000];

        for (int i = 0; i < items.Length; i++)
            items[i] = 7;

        HybridQuickSort.SortInPlace(items);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(7, items[i]);
    }

    [Test]
    public void Sort_LargeRandomArray_SortsCorrectly()
    {
        int[] items = new int[20000];
        int[] frequencies = new int[1000];

        var random = new Random(42);

        for (int i = 0; i < items.Length; i++)
        {
            items[i] = random.Next(0, 1000);
            frequencies[items[i]]++;
        }

        HybridQuickSort.SortInPlace(items);

        for (int i = 1; i < items.Length; i++)
            Assert.LessOrEqual(items[i - 1], items[i]);

        for (int i = 0; i < items.Length; i++)
            frequencies[items[i]]--;

        for (int i = 0; i < frequencies.Length; i++)
            Assert.AreEqual(0, frequencies[i]);
    }

    [TestCase(15)]
    [TestCase(16)]
    [TestCase(17)]
    public void Sort_ThresholdBoundary_SortsCorrectly(int size)
    {
        int[] items = new int[size];

        for (int i = 0; i < size; i++)
            items[i] = size - i;

        HybridQuickSort.SortInPlace(items);

        for (int i = 0; i < size; i++)
            Assert.AreEqual(i + 1, items[i]);
    }

    [Test]
    public void Sort_Leaderboard_SortsHighestScoreFirst()
    {
        var players = new (int Id, int Score)[100];

        for (int i = 0; i < players.Length; i++)
            players[i] = (i, i * 10);

        var comparer =
            Comparer<(int Id, int Score)>.Create(
                (a, b) => b.Score.CompareTo(a.Score));

        HybridQuickSort.SortInPlace(players, comparer);

        Assert.AreEqual(990, players[0].Score);
        Assert.AreEqual(0, players[99].Score);

        for (int i = 1; i < players.Length; i++)
            Assert.GreaterOrEqual(
                players[i - 1].Score,
                players[i].Score);
    }
}