using System;
using Game.Simulation;
using NUnit.Framework;

public class GreedyAutoLoadTests
{
    [Test]
    public void Load_HighestRatio_IsSelectedFirst()
    {
        var items = new[]
        {
            new CargoItem("Coal", 10, 20),
            new CargoItem("Gold", 5, 100),
            new CargoItem("Iron", 10, 50)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 5, loaded);

        Assert.AreEqual(1, result.LoadedCount);
        Assert.AreEqual("Gold", loaded[0].Name);
        Assert.AreEqual(5, result.TotalWeight);
        Assert.AreEqual(100L, result.TotalValue);
    }

    [Test]
    public void Load_RespectsCapacity()
    {
        var items = new[]
        {
            new CargoItem("Gold", 5, 100),
            new CargoItem("Iron", 10, 50),
            new CargoItem("Coal", 10, 20)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 15, loaded);

        Assert.AreEqual(2, result.LoadedCount);
        Assert.AreEqual(15, result.TotalWeight);
        Assert.AreEqual(150L, result.TotalValue);
        Assert.AreEqual(0, result.RemainingCapacity);
    }

    [Test]
    public void Load_SkipsItemsThatDoNotFit()
    {
        var items = new[]
        {
            new CargoItem("Gold", 20, 1000),
            new CargoItem("Food", 5, 30),
            new CargoItem("Water", 3, 10)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 8, loaded);

        Assert.AreEqual(2, result.LoadedCount);
        Assert.AreEqual("Food", loaded[0].Name);
        Assert.AreEqual("Water", loaded[1].Name);
        Assert.AreEqual(8, result.TotalWeight);
        Assert.AreEqual(40L, result.TotalValue);
    }

    [Test]
    public void Load_ZeroCapacity_LoadsNothing()
    {
        var items = new[]
        {
            new CargoItem("Iron", 10, 50)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 0, loaded);

        Assert.AreEqual(0, result.LoadedCount);
        Assert.AreEqual(0, result.TotalWeight);
        Assert.AreEqual(0L, result.TotalValue);
    }

    [Test]
    public void Load_EmptyInput_LoadsNothing()
    {
        var items = new CargoItem[0];
        var loaded = new CargoItem[0];

        var result = GreedyAutoLoad.Load(items, 100, loaded);

        Assert.AreEqual(0, result.LoadedCount);
        Assert.AreEqual(100, result.RemainingCapacity);
    }

    [Test]
    public void Load_AllItemsFit_LoadsEverything()
    {
        var items = new[]
        {
            new CargoItem("Coal", 10, 20),
            new CargoItem("Iron", 15, 50),
            new CargoItem("Gold", 5, 100)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 100, loaded);

        Assert.AreEqual(3, result.LoadedCount);
        Assert.AreEqual(30, result.TotalWeight);
        Assert.AreEqual(170L, result.TotalValue);
        Assert.AreEqual(70, result.RemainingCapacity);
    }

    [Test]
    public void Load_NoItemsFit_LoadsNothing()
    {
        var items = new[]
        {
            new CargoItem("Iron", 20, 50),
            new CargoItem("Coal", 30, 60)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 10, loaded);

        Assert.AreEqual(0, result.LoadedCount);
        Assert.AreEqual(10, result.RemainingCapacity);
    }

    [Test]
    public void Load_EqualRatios_PrefersLighterItem()
    {
        var items = new[]
        {
            new CargoItem("Iron", 10, 50),
            new CargoItem("Food", 5, 25)
        };

        var loaded = new CargoItem[items.Length];

        var result = GreedyAutoLoad.Load(items, 10, loaded);

        Assert.AreEqual(1, result.LoadedCount);
        Assert.AreEqual("Food", loaded[0].Name);
        Assert.AreEqual(5, result.RemainingCapacity);
    }

    [Test]
    public void Load_NegativeCapacity_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            GreedyAutoLoad.Load(
                new CargoItem[0],
                -1,
                new CargoItem[0]));
    }

    [Test]
    public void Load_NullInput_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            GreedyAutoLoad.Load(
                null,
                10,
                new CargoItem[0]));
    }

    [Test]
    public void Load_NullOutput_Throws()
    {
        Assert.Throws<ArgumentNullException>(() =>
            GreedyAutoLoad.Load(
                new CargoItem[0],
                10,
                null));
    }

    [Test]
    public void Load_OutputTooSmall_Throws()
    {
        var items = new[]
        {
            new CargoItem("Iron", 10, 50)
        };

        Assert.Throws<ArgumentException>(() =>
            GreedyAutoLoad.Load(
                items,
                100,
                new CargoItem[0]));
    }

    [TestCase(0)]
    [TestCase(-5)]
    public void CargoItem_InvalidWeight_Throws(int weight)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CargoItem("Iron", weight, 50));
    }

    [Test]
    public void CargoItem_NegativeValue_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new CargoItem("Iron", 10, -50));
    }

    [Test]
    public void Load_InvalidDefaultCargo_Throws()
    {
        var items = new CargoItem[1];
        var loaded = new CargoItem[1];

        Assert.Throws<ArgumentException>(() =>
            GreedyAutoLoad.Load(items, 100, loaded));
    }

    [Test]
    public void Load_SameInputAndOutput_Throws()
    {
        var items = new[]
        {
            new CargoItem("Iron", 10, 50)
        };

        Assert.Throws<ArgumentException>(() =>
            GreedyAutoLoad.Load(items, 100, items));
    }

    [Test]
    public void Load_PreallocatedBuffers_DoesNotAllocate()
    {
        var items = new CargoItem[100];
        var loaded = new CargoItem[100];

        for (int i = 0; i < items.Length; i++)
        {
            items[i] = new CargoItem(
                "Cargo",
                i + 1,
                (i + 1) * 10);
        }

        GreedyAutoLoad.Load(items, 500, loaded);

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        var result =
            GreedyAutoLoad.Load(items, 500, loaded);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
        Assert.LessOrEqual(result.TotalWeight, 500);
    }
}