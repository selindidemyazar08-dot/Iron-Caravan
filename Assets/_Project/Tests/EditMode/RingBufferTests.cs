using System;
using Game.Collections;
using NUnit.Framework;

public class RingBufferTests
{
    [Test]
    public void Constructor_InitializesEmptyBuffer()
    {
        var buffer = new RingBuffer<int>(500);

        Assert.AreEqual(0, buffer.Count());
        Assert.AreEqual(500, buffer.Capacity);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Constructor_InvalidCapacity_Throws(int capacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new RingBuffer<int>(capacity));
    }

    [Test]
    public void PushBack_IncreasesCount()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(10);
        buffer.PushBack(20);

        Assert.AreEqual(2, buffer.Count());
    }

    [Test]
    public void TryPopBack_ReturnsNewestFirst()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(10);
        buffer.PushBack(20);
        buffer.PushBack(30);

        Assert.IsTrue(buffer.TryPopBack(out int item));
        Assert.AreEqual(30, item);

        Assert.IsTrue(buffer.TryPopBack(out item));
        Assert.AreEqual(20, item);

        Assert.IsTrue(buffer.TryPopBack(out item));
        Assert.AreEqual(10, item);

        Assert.AreEqual(0, buffer.Count());
    }

    [Test]
    public void PushBack_WhenFull_OverwritesOldest()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(1);
        buffer.PushBack(2);
        buffer.PushBack(3);
        buffer.PushBack(4);

        Assert.AreEqual(3, buffer.Count());

        buffer.TryPopBack(out int item);
        Assert.AreEqual(4, item);

        buffer.TryPopBack(out item);
        Assert.AreEqual(3, item);

        buffer.TryPopBack(out item);
        Assert.AreEqual(2, item);

        Assert.IsFalse(buffer.TryPopBack(out _));
    }

    [Test]
    public void TryPopBack_WhenEmpty_ReturnsFalse()
    {
        var buffer = new RingBuffer<int>(3);

        Assert.IsFalse(buffer.TryPopBack(out int item));
        Assert.AreEqual(0, item);
    }

    [Test]
    public void TryPopFront_ReturnsOldestFirst()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(10);
        buffer.PushBack(20);
        buffer.PushBack(30);

        Assert.IsTrue(buffer.TryPopFront(out int item));
        Assert.AreEqual(10, item);

        Assert.IsTrue(buffer.TryPopFront(out item));
        Assert.AreEqual(20, item);

        Assert.AreEqual(1, buffer.Count());
    }

    [Test]
    public void TryPopFront_WhenEmpty_ReturnsFalse()
    {
        var buffer = new RingBuffer<int>(3);

        Assert.IsFalse(buffer.TryPopFront(out int item));
        Assert.AreEqual(0, item);
    }

    [Test]
    public void MixedOperations_PreserveOrder()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(1);
        buffer.PushBack(2);
        buffer.PushBack(3);

        buffer.TryPopFront(out _);
        buffer.PushBack(4);

        buffer.TryPopBack(out int item);
        Assert.AreEqual(4, item);

        buffer.PushBack(5);

        buffer.TryPopFront(out item);
        Assert.AreEqual(2, item);

        buffer.TryPopBack(out item);
        Assert.AreEqual(5, item);

        buffer.TryPopBack(out item);
        Assert.AreEqual(3, item);

        Assert.AreEqual(0, buffer.Count());
    }

    [Test]
    public void CapacityOne_OverwritesCorrectly()
    {
        var buffer = new RingBuffer<int>(1);

        buffer.PushBack(10);
        buffer.PushBack(20);

        Assert.AreEqual(1, buffer.Count());

        buffer.TryPopBack(out int item);
        Assert.AreEqual(20, item);

        Assert.IsFalse(buffer.TryPopBack(out _));
    }

    [Test]
    public void Clear_ResetsBufferForReuse()
    {
        var buffer = new RingBuffer<int>(3);

        buffer.PushBack(1);
        buffer.PushBack(2);
        buffer.PushBack(3);

        buffer.Clear();

        Assert.AreEqual(0, buffer.Count());
        Assert.AreEqual(3, buffer.Capacity);
        Assert.IsFalse(buffer.TryPopBack(out _));

        buffer.PushBack(99);
        buffer.TryPopBack(out int item);

        Assert.AreEqual(99, item);
    }

    [Test]
    public void TimeCompass_KeepsLatest500Snapshots()
    {
        var buffer = new RingBuffer<int>(500);

        for (int i = 0; i < 1000; i++)
            buffer.PushBack(i);

        Assert.AreEqual(500, buffer.Count());
        Assert.AreEqual(500, buffer.Capacity);

        for (int i = 999; i >= 500; i--)
        {
            Assert.IsTrue(buffer.TryPopBack(out int item));
            Assert.AreEqual(i, item);
        }

        Assert.AreEqual(0, buffer.Count());
        Assert.IsFalse(buffer.TryPopBack(out _));
    }

    [Test]
    public void RecordingAndRewinding_AllocateZeroBytes()
    {
        var buffer = new RingBuffer<int>(500);

        // Warm-up.
        buffer.PushBack(1);
        buffer.TryPopBack(out _);
        GC.GetAllocatedBytesForCurrentThread();

        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int i = 0; i < 10000; i++)
        {
            buffer.PushBack(i);
            buffer.TryPopBack(out _);
        }

        long after = GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
    }
}