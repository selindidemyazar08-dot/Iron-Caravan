using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

public class MergeSortTests
{
    [Test]
    public void Sort_UnsortedArray_SortsAscending()
    {
        int[] items = { 5, 2, 8, 1, 3 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { 1, 2, 3, 5, 8 }, items);
    }

    [Test]
    public void Sort_AlreadySorted_PreservesOrder()
    {
        int[] items = { 1, 2, 3, 4, 5 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { 1, 2, 3, 4, 5 }, items);
    }

    [Test]
    public void Sort_ReverseOrder_SortsCorrectly()
    {
        int[] items = { 5, 4, 3, 2, 1 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { 1, 2, 3, 4, 5 }, items);
    }

    [Test]
    public void Sort_Duplicates_SortsCorrectly()
    {
        int[] items = { 3, 1, 3, 2, 1 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { 1, 1, 2, 3, 3 }, items);
    }

    [Test]
    public void Sort_NegativeNumbers_SortsCorrectly()
    {
        int[] items = { -3, 5, -1, 0, -8 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(
            new[] { -8, -3, -1, 0, 5 }, items);
    }

    [Test]
    public void Sort_EmptyArray_RemainsEmpty()
    {
        int[] items = new int[0];

        MergeSort.SortInPlace(items);

        Assert.AreEqual(0, items.Length);
    }

    [Test]
    public void Sort_SingleElement_RemainsUnchanged()
    {
        int[] items = { 42 };

        MergeSort.SortInPlace(items);

        Assert.AreEqual(42, items[0]);
    }

    [Test]
    public void Sort_NullArray_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => MergeSort.SortInPlace<int>(null));
    }

    [Test]
    public void Sort_CustomComparer_SortsDescending()
    {
        int[] items = { 2, 5, 1, 4, 3 };

        var comparer = Comparer<int>.Create(
            (a, b) => b.CompareTo(a));

        MergeSort.SortInPlace(items, comparer);

        Assert.AreEqual(
            new[] { 5, 4, 3, 2, 1 }, items);
    }

    [Test]
    public void Sort_EqualKeys_PreservesOriginalOrder()
    {
        var items = new[]
        {
            (Price: 20, Id: 1),
            (Price: 10, Id: 2),
            (Price: 20, Id: 3),
            (Price: 10, Id: 4)
        };

        var comparer =
            Comparer<(int Price, int Id)>.Create(
                (a, b) => a.Price.CompareTo(b.Price));

        MergeSort.SortInPlace(items, comparer);

        Assert.AreEqual(2, items[0].Id);
        Assert.AreEqual(4, items[1].Id);
        Assert.AreEqual(1, items[2].Id);
        Assert.AreEqual(3, items[3].Id);
    }

    [Test]
    public void Sort_LargeArray_SortsCorrectly()
    {
        int[] items = new int[10000];

        for (int i = 0; i < items.Length; i++)
            items[i] = items.Length - i;

        MergeSort.SortInPlace(items);

        for (int i = 0; i < items.Length; i++)
            Assert.AreEqual(i + 1, items[i]);
    }

    [Test]
    public void Sort_MultipleColumns_PreservesPreviousOrder()
    {
        var items = new[]
        {
            (Price: 20, Weight: 5),
            (Price: 10, Weight: 8),
            (Price: 20, Weight: 2),
            (Price: 10, Weight: 3)
        };

        var weightComparer =
            Comparer<(int Price, int Weight)>.Create(
                (a, b) => a.Weight.CompareTo(b.Weight));

        var priceComparer =
            Comparer<(int Price, int Weight)>.Create(
                (a, b) => a.Price.CompareTo(b.Price));

        MergeSort.SortInPlace(items, weightComparer);
        MergeSort.SortInPlace(items, priceComparer);

        Assert.AreEqual((10, 3), items[0]);
        Assert.AreEqual((10, 8), items[1]);
        Assert.AreEqual((20, 2), items[2]);
        Assert.AreEqual((20, 5), items[3]);
    }
}