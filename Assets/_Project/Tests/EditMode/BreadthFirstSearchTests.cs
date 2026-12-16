using System;
using Game.Simulation;
using NUnit.Framework;

public class BreadthFirstSearchTests
{
    [Test]
    public void FindPath_DirectConnection_ReturnsPath()
    {
        var graph = new StationGraph(2, 2);

        graph.AddEdge(0, 1);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[2];

        int count = bfs.FindPath(0, 1, path);

        Assert.AreEqual(2, count);
        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(1, path[1]);
    }

    [Test]
    public void FindPath_MultipleStations_ReturnsCorrectPath()
    {
        var graph = new StationGraph(4, 2);

        graph.AddEdge(0, 1);
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 3);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[4];

        int count = bfs.FindPath(0, 3, path);

        Assert.AreEqual(4, count);
        Assert.AreEqual(
            new[] { 0, 1, 2, 3 }, path);
    }

    [Test]
    public void FindPath_ChoosesFewestConnections()
    {
        var graph = new StationGraph(5, 3);

        graph.AddEdge(0, 1);
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 4);

        graph.AddEdge(0, 3);
        graph.AddEdge(3, 4);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[5];

        int count = bfs.FindPath(0, 4, path);

        Assert.AreEqual(3, count);
        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(3, path[1]);
        Assert.AreEqual(4, path[2]);
    }

    [Test]
    public void FindPath_UnreachableStation_ReturnsZero()
    {
        var graph = new StationGraph(3, 2);

        graph.AddEdge(0, 1);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[3];

        Assert.AreEqual(
            0, bfs.FindPath(0, 2, path));
    }

    [Test]
    public void FindPath_StartEqualsDestination()
    {
        var graph = new StationGraph(3, 2);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[3];

        int count = bfs.FindPath(1, 1, path);

        Assert.AreEqual(1, count);
        Assert.AreEqual(1, path[0]);
    }

    [Test]
    public void FindPath_CyclicGraph_TerminatesCorrectly()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1);
        graph.AddEdge(1, 2);
        graph.AddEdge(2, 0);
        graph.AddEdge(2, 3);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[4];

        int count = bfs.FindPath(0, 3, path);

        Assert.AreEqual(4, count);
        Assert.AreEqual(
            new[] { 0, 1, 2, 3 }, path);
    }

    [Test]
    public void FindPath_IgnoresWeights()
    {
        var graph = new StationGraph(3, 3);

        graph.AddEdge(0, 2, 100f);
        graph.AddEdge(0, 1, 1f);
        graph.AddEdge(1, 2, 1f);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[3];

        int count = bfs.FindPath(0, 2, path);

        Assert.AreEqual(2, count);
        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(2, path[1]);
    }

    [Test]
    public void FindPath_DirectedEdge_CannotTravelBackward()
    {
        var graph = new StationGraph(2, 2);

        graph.AddEdge(0, 1);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[2];

        Assert.AreEqual(
            0, bfs.FindPath(1, 0, path));
    }

    [Test]
    public void FindPath_RepeatedSearches_WorkCorrectly()
    {
        var graph = new StationGraph(4, 3);

        graph.AddEdge(0, 1);
        graph.AddEdge(0, 2);
        graph.AddEdge(2, 3);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[4];

        Assert.AreEqual(
            2, bfs.FindPath(0, 1, path));

        Assert.AreEqual(
            3, bfs.FindPath(0, 3, path));

        Assert.AreEqual(0, path[0]);
        Assert.AreEqual(2, path[1]);
        Assert.AreEqual(3, path[2]);
    }

    [Test]
    public void FindPath_InvalidStart_Throws()
    {
        var graph = new StationGraph(3, 2);
        var bfs = new BreadthFirstSearch(graph);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => bfs.FindPath(-1, 2, new int[3]));
    }

    [Test]
    public void FindPath_InvalidDestination_Throws()
    {
        var graph = new StationGraph(3, 2);
        var bfs = new BreadthFirstSearch(graph);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => bfs.FindPath(0, 5, new int[3]));
    }

    [Test]
    public void FindPath_NullBuffer_Throws()
    {
        var graph = new StationGraph(3, 2);
        var bfs = new BreadthFirstSearch(graph);

        Assert.Throws<ArgumentNullException>(
            () => bfs.FindPath(0, 2, null));
    }

    [Test]
    public void FindPath_SmallBuffer_Throws()
    {
        var graph = new StationGraph(3, 2);
        var bfs = new BreadthFirstSearch(graph);

        Assert.Throws<ArgumentException>(
            () => bfs.FindPath(0, 2, new int[1]));
    }

    [Test]
    public void FindPath_LargeGraph_WorksCorrectly()
    {
        var graph = new StationGraph(200, 3);

        for (int i = 0; i < 199; i++)
            graph.AddEdge(i, i + 1);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[200];

        int count = bfs.FindPath(0, 199, path);

        Assert.AreEqual(200, count);

        for (int i = 0; i < count; i++)
            Assert.AreEqual(i, path[i]);
    }

    [Test]
    public void FindPath_PreallocatedBuffers_DoNotAllocate()
    {
        var graph = new StationGraph(200, 3);

        for (int i = 0; i < 199; i++)
            graph.AddEdge(i, i + 1);

        var bfs = new BreadthFirstSearch(graph);
        int[] path = new int[200];

        bfs.FindPath(0, 199, path);

        long before =
            GC.GetAllocatedBytesForCurrentThread();

        int count = bfs.FindPath(0, 199, path);

        long after =
            GC.GetAllocatedBytesForCurrentThread();

        Assert.AreEqual(0L, after - before);
        Assert.AreEqual(200, count);
    }

    [Test]
    public void Graph_AddEdge_StoresWeatherCost()
    {
        var graph = new StationGraph(2, 2);

        graph.AddEdge(0, 1, 10f, 1.5f);

        StationEdge edge = graph.GetEdge(0, 0);

        Assert.AreEqual(1, edge.To);
        Assert.AreEqual(15f, edge.Cost);
    }

    [Test]
    public void Graph_NegativeLength_Throws()
    {
        var graph = new StationGraph(2, 2);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => graph.AddEdge(0, 1, -5f));
    }

    [Test]
    public void Graph_FullEdgeCapacity_Throws()
    {
        var graph = new StationGraph(3, 1);

        graph.AddEdge(0, 1);

        Assert.Throws<InvalidOperationException>(
            () => graph.AddEdge(0, 2));
    }
}