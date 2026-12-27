using NUnit.Framework;

public class ObjectPoolTests
{
    [Test]
    public void Constructor_PreparesObjects()
    {
        var pool = new ObjectPool<object>(() => new object(), 3);

        Assert.AreEqual(3, pool.Count());
    }

    [Test]
    public void Get_DecreasesCount()
    {
        var pool = new ObjectPool<object>(() => new object(), 3);

        var nesne = pool.Get();

        Assert.IsNotNull(nesne);
        Assert.AreEqual(2, pool.Count());
    }

    [Test]
    public void Release_IncreasesCount()
    {
        var pool = new ObjectPool<object>(() => new object(), 3);

        var nesne = pool.Get();
        pool.Release(nesne);

        Assert.AreEqual(3, pool.Count());
    }

    [Test]
    public void Get_ReusesReleasedObject()
    {
        var pool = new ObjectPool<object>(() => new object(), 2);

        var nesne = pool.Get();
        pool.Release(nesne);

        Assert.AreSame(nesne, pool.Get());
    }

    [Test]
    public void Get_CreatesObjectWhenEmpty()
    {
        var pool = new ObjectPool<object>(() => new object(), 1);

        var a = pool.Get();
        var b = pool.Get();

        Assert.IsNotNull(b);
        Assert.AreNotSame(a, b);
        Assert.AreEqual(0, pool.Count());
    }

    [Test]
    public void Release_Null_ThrowsException()
    {
        var pool = new ObjectPool<object>(() => new object(), 2);

        Assert.Throws<System.ArgumentNullException>(
            () => pool.Release(null));
    }

    [Test]
    public void Constructor_InvalidCapacity_ThrowsException()
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(
            () => new ObjectPool<object>(() => new object(), 0));
    }

    [Test]
    public void Constructor_NullFactory_ThrowsException()
    {
        Assert.Throws<System.ArgumentNullException>(
            () => new ObjectPool<object>(null, 2));
    }

    [Test]
    public void Get_UsesLifoOrder()
    {
        var pool = new ObjectPool<object>(() => new object(), 2);

        var a = pool.Get();
        var b = pool.Get();

        pool.Release(a);
        pool.Release(b);

        Assert.AreSame(b, pool.Get());
        Assert.AreSame(a, pool.Get());
    }
}