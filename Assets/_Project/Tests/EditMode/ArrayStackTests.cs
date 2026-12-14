using NUnit.Framework;

public class ArrayStackTests
{
    [Test]
    public void PushPopTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        Assert.That(stack.Pop(), Is.EqualTo(30));
        Assert.That(stack.Pop(), Is.EqualTo(20));
        Assert.That(stack.Pop(), Is.EqualTo(10));
    }
    [Test]
    public void CountTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        stack.Push(10);
        stack.Push(20);
        Assert.That(stack.Count(), Is.EqualTo(2));
        stack.Pop();
        Assert.That(stack.Count(), Is.EqualTo(1));

    }
    [Test]
    public void PeekTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        stack.Push(10);
        stack.Push(20);
        Assert.That(stack.Peek(), Is.EqualTo(20));
        Assert.That(stack.Count(), Is.EqualTo(2));
    }
    [Test]
    public void ClearTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Clear();
        Assert.That(stack.Count(), Is.EqualTo(0));
    }
    [Test]
    public void ResizeTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(2);
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        Assert.That(stack.Count(), Is.EqualTo(3));
        Assert.That(stack.Pop(), Is.EqualTo(30));
        Assert.That(stack.Pop(), Is.EqualTo(20));
        Assert.That(stack.Pop(), Is.EqualTo(10));
    }
    [Test]
    public void TryPopTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        stack.Push(10);
        stack.Push(20);
        int cıkan;
        bool basarili = stack.TryPop(out cıkan);
        Assert.That(cıkan, Is.EqualTo(20));
        Assert.That(basarili, Is.EqualTo(true));
        Assert.That(stack.Count(), Is.EqualTo(1));
    }
    [Test]
    public void TryPopEmptyTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        int cıkarılan;
        bool basarılı = stack.TryPop(out cıkarılan);
        Assert.That(cıkarılan, Is.EqualTo(0));
        Assert.That(basarılı, Is.EqualTo(false));
        Assert.That(stack.Count(), Is.EqualTo(0));
    }
    [Test]
    public void PopEmptyTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        Assert.Throws<System.InvalidOperationException>(() => stack.Pop());
    }
    [Test]
    public void PeekEmptyTest()
    {
        ArrayStack<int> stack = new ArrayStack<int>(4);
        Assert.Throws<System.InvalidOperationException>(() => stack.Peek());
    }
    [Test]
    public void InvalidCapacityTest()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => new ArrayStack<int>(0));
        Assert.Throws<System.ArgumentOutOfRangeException>(() => new ArrayStack<int>(-1));
    }
}
