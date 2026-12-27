using System;
using System.Collections.Generic;
using Game.Collections;
using NUnit.Framework;

public class MinHeapTests
{
    [Test]
    public void Enqueue_Dequeue_ReturnsLowestPriority()
    {
        var heap = new MinHeap<string, int>(5);

        heap.Enqueue("A", 30);
        heap.Enqueue("B", 10);
        heap.Enqueue("C", 20);

        Assert.AreEqual("B", heap.Dequeue());
        Assert.AreEqual("C", heap.Dequeue());
        Assert.AreEqual("A", heap.Dequeue());
    }

    [Test]
    public void EqualPriorities_PreserveArrivalOrder()
    {
        var heap = new MinHeap<string, int>(5);

        heap.Enqueue("First", 10);
        heap.Enqueue("Second", 10);
        heap.Enqueue("Third", 10);

        Assert.AreEqual("First", heap.Dequeue());
        Assert.AreEqual("Second", heap.Dequeue());
        Assert.AreEqual("Third", heap.Dequeue());
    }

    [Test]
    public void DecreaseKey_MovesItemToFront()
    {
        var heap = new MinHeap<string, int>(5);

        heap.Enqueue("A", 10);
        heap.Enqueue("B", 20);

        int handle = heap.Enqueue("C", 30);

        Assert.IsTrue(heap.DecreaseKey(handle, 5));

        Assert.AreEqual("C", heap.Dequeue());
        Assert.AreEqual("A", heap.Dequeue());
        Assert.AreEqual("B", heap.Dequeue());
    }

    [Test]
    public void DecreaseKey_RejectsHigherPriorityValue()
    {
        var heap = new MinHeap<string, int>(5);

        int handle = heap.Enqueue("A", 10);

        Assert.IsFalse(heap.DecreaseKey(handle, 20));

        heap.TryPeek(out string item, out int priority);

        Assert.AreEqual("A", item);
        Assert.AreEqual(10, priority);
    }

    [Test]
    public void DecreaseKey_InvalidHandle_ReturnsFalse()
    {
        var heap = new MinHeap<string, int>(5);

        Assert.IsFalse(heap.DecreaseKey(-1, 5));
        Assert.IsFalse(heap.DecreaseKey(100, 5));
        Assert.IsFalse(heap.DecreaseKey(0, 5));
    }

    [Test]
    public void DecreaseKey_RemovedHandle_ReturnsFalse()
    {
        var heap = new MinHeap<string, int>(5);

        int handle = heap.Enqueue("A", 10);

        heap.Dequeue();

        Assert.IsFalse(heap.DecreaseKey(handle, 5));
    }

    [Test]
    public void DecreaseKey_EqualPriority_PreservesArrivalOrder()
    {
        var heap = new MinHeap<string, int>(5);

        int first = heap.Enqueue("First", 30);

        heap.Enqueue("Second", 10);

        heap.DecreaseKey(first, 10);

        Assert.AreEqual("First", heap.Dequeue());
        Assert.AreEqual("Second", heap.Dequeue());
    }

    [Test]
    public void TryPeek_DoesNotRemoveItem()
    {
        var heap = new MinHeap<string, int>(5);

        heap.Enqueue("A", 10);

        Assert.IsTrue(
            heap.TryPeek(out string item, out int priority));

        Assert.AreEqual("A", item);
        Assert.AreEqual(10, priority);
        Assert.AreEqual(1, heap.Count());
    }

    [Test]
    public void TryPeek_EmptyHeap_ReturnsFalse()
    {
        var heap = new MinHeap<int, int>(5);

        Assert.IsFalse(heap.TryPeek(out _, out _));
    }

    [Test]
    public void TryDequeue_EmptyHeap_ReturnsFalse()
    {
        var heap = new MinHeap<int, int>(5);

        Assert.IsFalse(heap.TryDequeue(out _, out _));
    }

    [Test]
    public void Dequeue_EmptyHeap_Throws()
    {
        var heap = new MinHeap<int, int>(5);

        Assert.Throws<InvalidOperationException>(
            () => heap.Dequeue());
    }

    [Test]
    public void Enqueue_FullHeap_Throws()
    {
        var heap = new MinHeap<int, int>(2);

        heap.Enqueue(1, 10);
        heap.Enqueue(2, 20);

        Assert.Throws<InvalidOperationException>(
            () => heap.Enqueue(3, 30));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void Constructor_InvalidCapacity_Throws(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new MinHeap<int, int>(capacity));
    }

    [Test]
    public void Count_TracksItemsCorrectly()
    {
        var heap = new MinHeap<int, int>(5);

        Assert.AreEqual(0, heap.Count());

        heap.Enqueue(1, 10);
        heap.Enqueue(2, 20);

        Assert.AreEqual(2, heap.Count());

        heap.Dequeue();

        Assert.AreEqual(1, heap.Count());
    }

    [Test]
    public void Clear_ResetsHeap()
    {
        var heap = new MinHeap<int, int>(5);

        int handle = heap.Enqueue(1, 10);

        heap.Enqueue(2, 20);

        heap.Clear();

        Assert.AreEqual(0, heap.Count());
        Assert.IsFalse(heap.TryPeek(out _, out _));
        Assert.IsFalse(heap.DecreaseKey(handle, 5));

        heap.Enqueue(3, 30);

        Assert.AreEqual(3, heap.Dequeue());
    }

    [Test]
    public void RemovedSlots_CanBeReused()
    {
        var heap = new MinHeap<int, int>(2);

        for (int i = 0; i < 100; i++)
        {
            heap.Enqueue(i, i);

            Assert.AreEqual(i, heap.Dequeue());
        }

        Assert.AreEqual(0, heap.Count());
    }

    [Test]
    public void CustomComparer_ReversesPriority()
    {
        var comparer = Comparer<int>.Create(
            (a, b) => b.CompareTo(a));

        var heap = new MinHeap<string, int>(
            5, comparer);

        heap.Enqueue("A", 10);
        heap.Enqueue("B", 30);
        heap.Enqueue("C", 20);

        Assert.AreEqual("B", heap.Dequeue());
        Assert.AreEqual("C", heap.Dequeue());
        Assert.AreEqual("A", heap.Dequeue());
    }

    [Test]
    public void LargeHeap_ReturnsSortedPriorities()
    {
        var heap = new MinHeap<int, int>(10000);

        for (int i = 10000; i >= 1; i--)
            heap.Enqueue(i, i);

        for (int i = 1; i <= 10000; i++)
        {
            Assert.IsTrue(
                heap.TryDequeue(
                    out int item,
                    out int priority));

            Assert.AreEqual(i, item);
            Assert.AreEqual(i, priority);
        }

        Assert.AreEqual(0, heap.Count());
    }

    [Test]
    public void MultipleDecreaseKeys_UpdatePositions()
    {
        var heap = new MinHeap<string, int>(5);

        int a = heap.Enqueue("A", 50);
        int b = heap.Enqueue("B", 40);
        int c = heap.Enqueue("C", 30);

        Assert.IsTrue(heap.DecreaseKey(a, 20));
        Assert.IsTrue(heap.DecreaseKey(b, 10));
        Assert.IsTrue(heap.DecreaseKey(c, 5));

        Assert.AreEqual("C", heap.Dequeue());
        Assert.AreEqual("B", heap.Dequeue());
        Assert.AreEqual("A", heap.Dequeue());
    }

    [Test]
    public void Operations_WithPreallocatedHeap_DoNotAllocate()
    {
        var heap = new MinHeap<int, int>(100);

        int warmup = heap.Enqueue(1, 10);

        heap.DecreaseKey(warmup, 5);
        heap.Dequeue();
        heap.Clear();

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < 100; i++)
        {
            int handle = heap.Enqueue(i, i + 10);

            heap.DecreaseKey(handle, i);
        }

        for (int i = 0; i < 100; i++)
            heap.TryDequeue(out _, out _);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
        Assert.AreEqual(0, heap.Count());
    }
}