using System;
using System.Diagnostics;
using NUnit.Framework;
using Game.Simulation;
using Unity.Profiling;

public class IntegrationTests
{
    [Test]
    public void PatienceCancelsOnlyTheWaitingTicketAndPreservesVip()
    {
        var q = new StationSession<int>();
        q.Enqueue(1);
        q.Enqueue(2);
        q.Priority(3,0);
        Assert.IsFalse(q.TickPatience(2,out _));
        Assert.IsTrue(q.TickPatience(2,out int leaving));
        Assert.AreEqual(2,leaving);
        Assert.AreEqual(2,q.Remaining);
        Assert.IsTrue(q.TryStart());
        Assert.AreEqual(3,q.CompleteBoarding());
        Assert.AreEqual(1,q.CompleteBoarding());
        Assert.AreEqual(0,q.Remaining);
    }

    [Test]
    public void StormReroutesTravelAndRewindRestoresTheOriginalLine()
    {
        var trip = new Journey(new[]{1,2,3});
        trip.Step(1,false);
        Assert.AreEqual(1,trip.State.Route);
        trip.Step(1,false);
        Assert.IsTrue(trip.State.Ambush);
        trip.Step(0,true);
        Assert.IsFalse(trip.State.Ambush);
        trip.Step(0,true);
        Assert.AreEqual(0,trip.State.Route);
        Assert.IsFalse(trip.State.Storm);
        trip.Couple(true);
        Assert.IsTrue(trip.State.Split);
        Assert.IsFalse(trip.State.Ambush);
    }
    [Test]
    public void ReversedConsistKeepsTheCorrectHeadAfterSplit()
    {
        var chain = new TrainChain();
        chain.InsertCargo();
        chain.Reverse();
        var lead = chain.First;
        var tail = lead.sonraki;
        chain.SetSplit(true);
        Assert.AreSame(lead, chain.First);
        Assert.IsNull(lead.sonraki);
        Assert.AreSame(tail, chain.Detached);
        chain.SetSplit(false);
        Assert.AreSame(lead, tail.onceki);
        chain.Arrange();
        Assert.AreEqual(0, chain.First.veri);
        Assert.AreEqual(4, chain.Count);
    }

    [Test]
    public void CancelledTicketIsSkippedAndRankingHandlesLargeBoards()
    {
        var station = new StationSession<int>();
        station.Enqueue(1);
        station.Enqueue(2);
        Assert.IsTrue(station.Cancel(out int actor));
        Assert.AreEqual(2, actor);
        station.Enqueue(3);
        Assert.IsTrue(station.TryStart());
        Assert.AreEqual(1, station.CompleteBoarding());
        Assert.AreEqual(3, station.CompleteBoarding());
        Assert.IsFalse(station.Boarding);
        var scores = new int[10001];
        for (int i = 0; i < scores.Length; i++) scores[i] = i - 5000;
        Assert.AreEqual(5001, new Market(new Offer[0], 55).Rank(scores));
    }
    [Test]
    public void RewindRestoresWeatherWavesAndCouplings()
    {
        var trip = new Journey(new[] { 3, 6, 9, 12 });
        for (int i = 0; i < 10; i++) trip.Step(1, false);
        Assert.IsTrue(trip.Train.Split);
        Assert.IsFalse(trip.State.Storm);
        for (int i = 0; i < 6; i++) trip.Step(0, true);
        Assert.IsFalse(trip.Train.Split);
        Assert.IsTrue(trip.State.Storm);
        Assert.AreEqual(3, trip.Train.Count);
        for (int i = 0; i < 2; i++) trip.Step(0, false);
        Assert.IsTrue(trip.Train.Split);
        Assert.AreEqual(1, trip.Train.Count);
    }

    [Test]
    public void MarketAndRouteChangeGameplay()
    {
        var trip = new Journey(new[] { 1 });
        var market = new Market(new[] { new Offer("A", 3, 2, 12, 1), new Offer("B", 5, 2, 13, 1) }, 5);
        var game = new Caravan(trip, market);
        market.AutoLoad();
        Assert.AreEqual("A", market.Hold[0].Item.Name);
        Assert.AreEqual(3, market.Inventory.yuk_ogren());
        var top = market.BestRoutes(false, true, new[] { 0, 50, 60, 70, 80, 100 });
        Assert.AreEqual(5, top.Length);
        for (int i = 0; i < top.Length; i++)
        {
            if (i > 0) Assert.GreaterOrEqual(top[i - 1].Profit, top[i].Profit);
            for (int j = 0; j < i; j++)
                Assert.IsTrue(top[i].Destination != top[j].Destination || top[i].Line != top[j].Line);
        }
        Assert.AreEqual(1, trip.Routes.Fastest(true, false));
        int beforeRails = market.Money;
        for (int i = 0; i < 200; i++) game.Edit(i % 4);
        for (int i = 0; i < 200; i++) game.Edit(-1);
        Assert.AreEqual(0, game.Canyon.Mask);
        Assert.AreEqual(beforeRails, market.Money);
        for (int i = 0; i < 4; i++) game.Edit(-2);
        Assert.IsTrue(game.Canyon.Ready);
        Assert.AreEqual(beforeRails - 100, market.Money);
        Assert.AreEqual(2, trip.State.Route);
        game.Depart(9);
        for (int i = 0; i < 4000; i++) trip.Step(1, false);
        Assert.IsTrue(trip.Arrived);
        game.Sell();
        Assert.AreEqual(0, market.Inventory.yuk_ogren());
        Assert.AreEqual(45, market.Score);
        int balance = market.Money;
        game.Sell();
        var next = game.Next(new Journey(new[] { 1 }));
        Assert.AreEqual(balance, next.Market.Money);
        Assert.IsTrue(next.Trip.Built);
        Assert.AreEqual(0, next.Market.Score);
    }

    [Test]
    public void PriorityAndNavigation()
    {
        var station = new StationSession<int>();
        station.Enqueue(1);
        station.Priority(2, 0);
        station.Priority(3, 0);
        Assert.IsTrue(station.TryStart());
        Assert.AreEqual(2, station.CompleteBoarding());
        Assert.AreEqual(3, station.CompleteBoarding());
        Assert.AreEqual(1, station.CompleteBoarding());
        station.Forward(); station.Forward(); station.Back(); station.Back();
        Assert.AreEqual(Page.Station, station.Current);
    }

    public static string Benchmark(out double ms, out long gc, out int bytes)
    {
        var graph = new StationGraph(200, 3);
        for (int i = 0; i < 200; i++)
        {
            graph.AddEdge(i, (i + 1) % 200, 1);
            graph.AddEdge(i, (i + 7) % 200, 8);
            graph.AddEdge(i, (i + 17) % 200, 22);
        }
        var solver = new Dijkstra(graph);
        var path = new int[200];
        var trip = new Journey(new[] { 20, 40, 65, 90 });
        for (int i = 0; i < 32; i++) solver.FindPath(0, 199, path, out _);
        for (int i = 0; i < 500; i++) trip.Step(1, false);
        for (int i = 0; i < 500; i++) trip.Step(0, true);
        using var recorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC.Alloc", 1024,
            ProfilerRecorderOptions.CollectOnlyOnCurrentThread);
        GC.KeepAlive(new byte[100000]);
        recorder.Stop();
        if (!recorder.Valid || recorder.Count == 0) throw new Exception("GC.Alloc control failed");
        var watch = new Stopwatch();
        float cost = 0;
        recorder.Reset();
        recorder.Start();
        watch.Start();
        for (int i = 0; i < 1000; i++) solver.FindPath(i % 200, (i + 199) % 200, path, out cost);
        watch.Stop();
        recorder.Stop();
        int routeGc = recorder.Count;
        ms = watch.Elapsed.TotalMilliseconds / 1000;
        if (cost != 199) throw new Exception("Invalid path");
        recorder.Reset();
        recorder.Start();
        for (int loop = 0; loop < 20; loop++)
        {
            for (int i = 0; i < 500; i++) trip.Step(1, false);
            for (int i = 0; i < 500; i++) trip.Step(0, true);
        }
        recorder.Stop();
        gc = recorder.Count;
        bytes = System.Runtime.InteropServices.MemoryMarshal.AsBytes(
            new JourneyFrame[Journey.Samples].AsSpan()).Length;
        return $"Dijkstra: {ms:F5} ms mean, {routeGc} GC.Alloc; Compass: {bytes} B payload, {gc} GC.Alloc over 20000 steps";
    }

    [Test]
    public void PerformanceBudget()
    {
        string report = Benchmark(out double ms, out long gc, out int bytes);
        TestContext.WriteLine(report);
        Assert.Less(ms, 1.0, report);
        Assert.Less(bytes, 4000000, report);
        Assert.AreEqual(0, gc, report);
    }
}
