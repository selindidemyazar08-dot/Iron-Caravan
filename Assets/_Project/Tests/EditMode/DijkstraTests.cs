using System;
using System.Diagnostics;
using Game.Simulation;
using NUnit.Framework;

public class DijkstraTests
{
    [Test]
    public void FindPath_DirectConnection_ReturnsPath()
    {
        var graph = new StationGraph(2, 2);

        graph.AddEdge(0, 1, 10f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[2];

        int count = dijkstra.FindPath(
            0, 1, path, out float cost);

        Assert.AreEqual(2, count);
        Assert.AreEqual(10f, cost);
        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(1, path[1]);
    }

    [Test]
    public void FindPath_ChoosesLowestCost()
    {
        var graph = new StationGraph(3, 3);

        graph.AddEdge(0, 2, 100f);
        graph.AddEdge(0, 1, 10f);
        graph.AddEdge(1, 2, 20f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[3];

        int count = dijkstra.FindPath(
            0, 2, path, out float cost);

        Assert.AreEqual(3, count);
        Assert.AreEqual(30f, cost);

        Assert.AreEqual(
            new[] { 0, 1, 2 }, path);
    }

    [Test]
    public void FindPath_WeatherChangesBestRoute()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1, 5f, 4f);
        graph.AddEdge(1, 3, 5f);

        graph.AddEdge(0, 2, 8f);
        graph.AddEdge(2, 3, 8f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[4];

        int count = dijkstra.FindPath(
            0, 3, path, out float cost);

        Assert.AreEqual(3, count);
        Assert.AreEqual(16f, cost);
        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(2, path[1]);
        Assert.AreEqual(3, path[2]);
    }

    [Test]
    public void FindPath_DecreaseKey_UpdatesRoute()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1, 50f);
        graph.AddEdge(0, 2, 10f);
        graph.AddEdge(2, 1, 5f);
        graph.AddEdge(1, 3, 10f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[4];

        int count = dijkstra.FindPath(
            0, 3, path, out float cost);

        Assert.AreEqual(4, count);
        Assert.AreEqual(25f, cost);

        Assert.AreEqual(
            new[] { 0, 2, 1, 3 }, path);
    }

    [Test]
    public void FindPath_Unreachable_ReturnsInfinity()
    {
        var graph = new StationGraph(3, 2);

        graph.AddEdge(0, 1, 10f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[3];

        int count = dijkstra.FindPath(
            0, 2, path, out float cost);

        Assert.AreEqual(0, count);

        Assert.IsTrue(
            float.IsPositiveInfinity(cost));
    }

    [Test]
    public void FindPath_StartEqualsDestination()
    {
        var graph = new StationGraph(3, 2);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[3];

        int count = dijkstra.FindPath(
            1, 1, path, out float cost);

        Assert.AreEqual(1, count);
        Assert.AreEqual(0f, cost);
        Assert.AreEqual(1, path[0]);
    }

    [Test]
    public void FindPath_CyclicGraph_WorksCorrectly()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1, 5f);
        graph.AddEdge(1, 2, 5f);
        graph.AddEdge(2, 0, 5f);
        graph.AddEdge(2, 3, 5f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[4];

        int count = dijkstra.FindPath(
            0, 3, path, out float cost);

        Assert.AreEqual(4, count);
        Assert.AreEqual(15f, cost);

        Assert.AreEqual(
            new[] { 0, 1, 2, 3 }, path);
    }

    [Test]
    public void FindPath_EqualCosts_PreservesArrivalOrder()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1, 5f);
        graph.AddEdge(0, 2, 5f);
        graph.AddEdge(1, 3, 5f);
        graph.AddEdge(2, 3, 5f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[4];

        int count = dijkstra.FindPath(
            0, 3, path, out float cost);

        Assert.AreEqual(3, count);
        Assert.AreEqual(10f, cost);
        Assert.AreEqual(1, path[1]);
    }

    [Test]
    public void FindPath_DirectedEdge_CannotTravelBackward()
    {
        var graph = new StationGraph(2, 2);

        graph.AddEdge(0, 1, 10f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[2];

        int count = dijkstra.FindPath(
            1, 0, path, out float cost);

        Assert.AreEqual(0, count);
        Assert.IsTrue(float.IsPositiveInfinity(cost));
    }

    [Test]
    public void FindPath_RepeatedSearches_WorkCorrectly()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1, 10f);
        graph.AddEdge(0, 2, 5f);
        graph.AddEdge(2, 3, 5f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[4];

        Assert.AreEqual(
            2,
            dijkstra.FindPath(
                0, 1, path, out float firstCost));

        Assert.AreEqual(10f, firstCost);

        Assert.AreEqual(
            3,
            dijkstra.FindPath(
                0, 3, path, out float secondCost));

        Assert.AreEqual(10f, secondCost);
        Assert.AreEqual(2, path[1]);
        Assert.AreEqual(3, path[2]);
    }

    [Test]
    public void FindPath_InvalidStart_Throws()
    {
        var graph = new StationGraph(3, 2);
        var dijkstra = new Dijkstra(graph);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => dijkstra.FindPath(
                -1, 2, new int[3], out _));
    }

    [Test]
    public void FindPath_InvalidDestination_Throws()
    {
        var graph = new StationGraph(3, 2);
        var dijkstra = new Dijkstra(graph);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => dijkstra.FindPath(
                0, 5, new int[3], out _));
    }

    [Test]
    public void FindPath_NullBuffer_Throws()
    {
        var graph = new StationGraph(3, 2);
        var dijkstra = new Dijkstra(graph);

        Assert.Throws<ArgumentNullException>(
            () => dijkstra.FindPath(
                0, 2, null, out _));
    }

    [Test]
    public void FindPath_SmallBuffer_Throws()
    {
        var graph = new StationGraph(3, 2);
        var dijkstra = new Dijkstra(graph);

        Assert.Throws<ArgumentException>(
            () => dijkstra.FindPath(
                0, 2, new int[1], out _));
    }

    [Test]
    public void Constructor_NullGraph_Throws()
    {
        Assert.Throws<ArgumentNullException>(
            () => new Dijkstra(null));
    }

    [Test]
    public void FindPath_FractionalCosts_WorkCorrectly()
    {
        var graph = new StationGraph(3, 2);

        graph.AddEdge(0, 1, 1.5f);
        graph.AddEdge(1, 2, 2.25f);

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[3];

        int count = dijkstra.FindPath(
            0, 2, path, out float cost);

        Assert.AreEqual(3, count);
        Assert.AreEqual(3.75f, cost, 0.0001f);
    }

    [Test]
    public void FindPath_200Stations600Edges_WorksCorrectly()
    {
        StationGraph graph = CreateLargeGraph();

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[200];

        int count = dijkstra.FindPath(
            0, 199, path, out float cost);

        Assert.AreEqual(200, count);
        Assert.AreEqual(199f, cost);

        for (int i = 0; i < count; i++)
            Assert.AreEqual(i, path[i]);
    }

    [Test]
    public void FindPath_PreallocatedBuffers_DoNotAllocate()
    {
        StationGraph graph = CreateLargeGraph();

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[200];

        dijkstra.FindPath(0, 199, path, out _);

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        int count = dijkstra.FindPath(
            0, 199, path, out float cost);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
        Assert.AreEqual(200, count);
        Assert.AreEqual(199f, cost);
    }

    [Test]
    public void FindPath_PerformanceBenchmark()
    {
        StationGraph graph = CreateLargeGraph();

        var dijkstra = new Dijkstra(graph);
        int[] path = new int[200];

        const int iterations = 1000;

        for (int i = 0; i < 20; i++)
            dijkstra.FindPath(0, 199, path, out _);

        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
            dijkstra.FindPath(0, 199, path, out _);

        stopwatch.Stop();

        double averageMilliseconds =
            stopwatch.Elapsed.TotalMilliseconds /
            iterations;

        TestContext.WriteLine(
            $"Average route search: " +
            $"{averageMilliseconds:F6} ms");

        Assert.Less(
            averageMilliseconds,
            1.0,
            "Average route search exceeded 1 ms.");
    }

    private static StationGraph CreateLargeGraph()
    {
        var graph = new StationGraph(200, 3);

        for (int i = 0; i < 200; i++)
        {
            graph.AddEdge(
                i, (i + 1) % 200, 1f);

            graph.AddEdge(
                i, (i + 7) % 200, 1000f);

            graph.AddEdge(
                i, (i + 13) % 200, 1000f);
        }

        return graph;
    }
}
