using NUnit.Framework;

public class RingQueueTests
{
    [Test]
    public void Enqueue_Dequeue_FIFO()
    {
        var queue = new RingQueue<int>(4);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Assert.That(queue.Dequeue(), Is.EqualTo(10));
        Assert.That(queue.Dequeue(), Is.EqualTo(20));
        Assert.That(queue.Dequeue(), Is.EqualTo(30));
    }

    [Test]
    public void Count_ReturnsCorrectValue()
    {
        var queue = new RingQueue<int>(4);

        Assert.That(queue.Count(), Is.EqualTo(0));

        queue.Enqueue(10);
        queue.Enqueue(20);

        Assert.That(queue.Count(), Is.EqualTo(2));

        queue.Dequeue();

        Assert.That(queue.Count(), Is.EqualTo(1));
    }

    [Test]
    public void Peek_DoesNotRemoveElement()
    {
        var queue = new RingQueue<int>(4);

        queue.Enqueue(10);
        queue.Enqueue(20);

        Assert.That(queue.Peek(), Is.EqualTo(10));
        Assert.That(queue.Count(), Is.EqualTo(2));
    }

    [Test]
    public void Enqueue_ExpandsCapacity()
    {
        var queue = new RingQueue<int>(2);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        Assert.That(queue.Count(), Is.EqualTo(3));
        Assert.That(queue.Dequeue(), Is.EqualTo(10));
        Assert.That(queue.Dequeue(), Is.EqualTo(20));
        Assert.That(queue.Dequeue(), Is.EqualTo(30));
    }

    [Test]
    public void Queue_WrapAround()
    {
        var queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        queue.Dequeue();
        queue.Dequeue();

        queue.Enqueue(40);
        queue.Enqueue(50);

        Assert.That(queue.Dequeue(), Is.EqualTo(30));
        Assert.That(queue.Dequeue(), Is.EqualTo(40));
        Assert.That(queue.Dequeue(), Is.EqualTo(50));
    }

    [Test]
    public void Queue_ExpandsAfterWrapAround()
    {
        var queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        queue.Dequeue();
        queue.Enqueue(40);
        queue.Enqueue(50);

        Assert.That(queue.Count(), Is.EqualTo(4));
        Assert.That(queue.Dequeue(), Is.EqualTo(20));
        Assert.That(queue.Dequeue(), Is.EqualTo(30));
        Assert.That(queue.Dequeue(), Is.EqualTo(40));
        Assert.That(queue.Dequeue(), Is.EqualTo(50));
    }

    [Test]
    public void Clear_EmptiesQueue()
    {
        var queue = new RingQueue<int>(3);

        queue.Enqueue(10);
        queue.Enqueue(20);
        queue.Enqueue(30);

        queue.Dequeue();
        queue.Enqueue(40);

        queue.Clear();

        Assert.That(queue.Count(), Is.EqualTo(0));
        Assert.That(queue.TryDequeue(out _), Is.False);

        queue.Enqueue(50);

        Assert.That(queue.Dequeue(), Is.EqualTo(50));
    }

    [Test]
    public void TryDequeue_ReturnsTrueWhenNotEmpty()
    {
        var queue = new RingQueue<int>(4);

        queue.Enqueue(10);

        bool sonuc = queue.TryDequeue(out int eleman);

        Assert.That(sonuc, Is.True);
        Assert.That(eleman, Is.EqualTo(10));
        Assert.That(queue.Count(), Is.EqualTo(0));
    }

    [Test]
    public void TryDequeue_ReturnsFalseWhenEmpty()
    {
        var queue = new RingQueue<int>(4);

        bool sonuc = queue.TryDequeue(out int eleman);

        Assert.That(sonuc, Is.False);
        Assert.That(eleman, Is.EqualTo(0));
    }

    [Test]
    public void Dequeue_ThrowsWhenEmpty()
    {
        var queue = new RingQueue<int>(4);

        Assert.Throws<System.InvalidOperationException>(
            () => queue.Dequeue());
    }

    [Test]
    public void Peek_ThrowsWhenEmpty()
    {
        var queue = new RingQueue<int>(4);

        Assert.Throws<System.InvalidOperationException>(
            () => queue.Peek());
    }

    [Test]
    public void Constructor_RejectsInvalidCapacity()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => new RingQueue<int>(0));

        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => new RingQueue<int>(-1));
    }
}

