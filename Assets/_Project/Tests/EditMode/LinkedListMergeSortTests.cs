using System;
using System.Collections.Generic;
using NUnit.Framework;

public class LinkedListMergeSortTests
{
    [Test]
    public void Sort_UnsortedList_SortsAscending()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(5);
        var b = list.AddLast(2);
        var c = list.AddLast(8);
        var d = list.AddLast(1);
        var e = list.AddLast(3);

        list.SortInPlace();

        Assert.IsNull(d.onceki);
        Assert.AreSame(b, d.sonraki);
        Assert.AreSame(e, b.sonraki);
        Assert.AreSame(a, e.sonraki);
        Assert.AreSame(c, a.sonraki);
        Assert.IsNull(c.sonraki);
        Assert.AreEqual(5, list.Count());
    }

    [Test]
    public void Sort_AlreadySorted_PreservesOrder()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(1);
        var b = list.AddLast(2);
        var c = list.AddLast(3);

        list.SortInPlace();

        Assert.IsNull(a.onceki);
        Assert.AreSame(b, a.sonraki);
        Assert.AreSame(c, b.sonraki);
        Assert.IsNull(c.sonraki);
    }

    [Test]
    public void Sort_ReverseOrder_SortsCorrectly()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(3);
        var b = list.AddLast(2);
        var c = list.AddLast(1);

        list.SortInPlace();

        Assert.IsNull(c.onceki);
        Assert.AreSame(b, c.sonraki);
        Assert.AreSame(a, b.sonraki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Sort_EmptyList_RemainsEmpty()
    {
        var list = new DoublyLinkedList<int>();

        list.SortInPlace();

        Assert.AreEqual(0, list.Count());
    }

    [Test]
    public void Sort_SingleNode_RemainsUnchanged()
    {
        var list = new DoublyLinkedList<int>();

        var node = list.AddLast(42);

        list.SortInPlace();

        Assert.AreEqual(42, node.veri);
        Assert.IsNull(node.onceki);
        Assert.IsNull(node.sonraki);
        Assert.AreEqual(1, list.Count());
    }

    [Test]
    public void Sort_EqualValues_PreservesOriginalOrder()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(5);
        var b = list.AddLast(1);
        var c = list.AddLast(5);
        var d = list.AddLast(1);

        list.SortInPlace();

        Assert.IsNull(b.onceki);
        Assert.AreSame(d, b.sonraki);
        Assert.AreSame(a, d.sonraki);
        Assert.AreSame(c, a.sonraki);
        Assert.IsNull(c.sonraki);
    }

    [Test]
    public void Sort_CustomComparer_SortsDescending()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(2);
        var b = list.AddLast(1);
        var c = list.AddLast(3);

        var comparer = Comparer<int>.Create(
            (x, y) => y.CompareTo(x));

        list.SortInPlace(comparer);

        Assert.IsNull(c.onceki);
        Assert.AreSame(a, c.sonraki);
        Assert.AreSame(b, a.sonraki);
        Assert.IsNull(b.sonraki);
    }

    [Test]
    public void Sort_BackwardLinks_AreCorrect()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(4);
        var b = list.AddLast(1);
        var c = list.AddLast(3);
        var d = list.AddLast(2);

        list.SortInPlace();

        Assert.IsNull(b.onceki);
        Assert.AreSame(b, d.onceki);
        Assert.AreSame(d, c.onceki);
        Assert.AreSame(c, a.onceki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Sort_ExistingNodesAndValues_ArePreserved()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(30);
        var b = list.AddLast(10);
        var c = list.AddLast(20);

        list.SortInPlace();

        Assert.AreEqual(30, a.veri);
        Assert.AreEqual(10, b.veri);
        Assert.AreEqual(20, c.veri);

        Assert.AreSame(c, b.sonraki);
        Assert.AreSame(a, c.sonraki);
        Assert.AreEqual(3, list.Count());
    }

    [Test]
    public void Sort_AddLastAfterSorting_UsesCorrectTail()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(3);
        var b = list.AddLast(1);

        list.SortInPlace();

        var c = list.AddLast(4);

        Assert.IsNull(b.onceki);
        Assert.AreSame(a, b.sonraki);
        Assert.AreSame(c, a.sonraki);
        Assert.AreSame(a, c.onceki);
        Assert.IsNull(c.sonraki);
        Assert.AreEqual(3, list.Count());
    }

    [Test]
    public void Sort_RemoveAfterSorting_PreservesLinks()
    {
        var list = new DoublyLinkedList<int>();

        var a = list.AddLast(3);
        var b = list.AddLast(1);
        var c = list.AddLast(2);

        list.SortInPlace();
        list.Remove(c);

        Assert.AreSame(a, b.sonraki);
        Assert.AreSame(b, a.onceki);
        Assert.IsNull(c.onceki);
        Assert.IsNull(c.sonraki);
        Assert.AreEqual(2, list.Count());
    }

    [Test]
    public void Sort_LargeList_SortsCorrectly()
    {
        var list = new DoublyLinkedList<int>();

        Node<int> smallest = null;

        for (int i = 10000; i >= 1; i--)
        {
            smallest = list.AddLast(i);
        }

        list.SortInPlace();

        Node<int> current = smallest;
        Node<int> previous = null;

        for (int i = 1; i <= 10000; i++)
        {
            Assert.IsNotNull(current);
            Assert.AreEqual(i, current.veri);
            Assert.AreSame(previous, current.onceki);

            previous = current;
            current = current.sonraki;
        }

        Assert.IsNull(current);
        Assert.AreEqual(10000, list.Count());
    }

    [Test]
    public void Sort_AutoArrange_SortsByWeight()
    {
        var list =
            new DoublyLinkedList<(string Name, int Weight)>();

        var a = list.AddLast(("Coal", 20));
        var b = list.AddLast(("Food", 5));
        var c = list.AddLast(("Iron", 15));
        var d = list.AddLast(("Water", 5));

        var comparer =
            Comparer<(string Name, int Weight)>.Create(
                (x, y) => x.Weight.CompareTo(y.Weight));

        list.SortInPlace(comparer);

        Assert.IsNull(b.onceki);
        Assert.AreSame(d, b.sonraki);
        Assert.AreSame(c, d.sonraki);
        Assert.AreSame(a, c.sonraki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Sort_WithCachedComparer_DoesNotAllocate()
    {
        var list = new DoublyLinkedList<int>();

        for (int i = 100; i >= 1; i--)
            list.AddLast(i);

        var comparer = Comparer<int>.Default;

        list.SortInPlace(comparer);
        list.Reverse();

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        list.SortInPlace(comparer);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
    }
}