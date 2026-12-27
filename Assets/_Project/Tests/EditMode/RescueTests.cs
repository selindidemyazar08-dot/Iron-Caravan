using Game.Simulation;
using NUnit.Framework;

public class RescueTests
{
    static Caravan Start(bool reverse=false)
    {
        var trip=new Journey(new[]{1,2,300,320});
        if(reverse) trip.Train.Reverse();
        var game=new Caravan(trip,new Market(new[]{new Offer("Ore",12,15,23,1)},55));
        Assert.IsTrue(game.Market.Buy(game.Market.Rows[0]));
        Assert.IsTrue(game.Depart(8));
        trip.Step(1,false);
        trip.Step(1,false);
        return game;
    }
    [Test] public void LastTickRescueAndRepeatedRewindDoNotDuplicateGoods()
    {
        var game=Start();
        var t=game.Trip;
        var car=t.Train.Detached;
        Assert.AreEqual(250,t.Remaining);
        for(int i=0;i<249;i++)t.Step(1,false);
        Assert.AreEqual(1,t.Remaining);
        Assert.AreEqual(t.State.CutAt,t.State.Position);
        for(int i=0;i<30;i++)
        {
            t.Step(1,false);
            Assert.AreEqual(2,t.Train.Count);
            Assert.AreEqual(2,t.State.LostMask);
            Assert.AreEqual(0,game.Market.Count);
            Assert.AreEqual(0,game.Market.Inventory.yuk_ogren());
            Assert.AreEqual(8,game.Passengers);
            t.Step(0,true);
            Assert.AreSame(car,t.Train.Detached);
            Assert.AreEqual(1,t.Remaining);
            Assert.AreEqual(12,game.Market.Inventory.yuk_ogren());
            Assert.AreEqual(1,game.Market.Count);
            Assert.AreEqual(225,game.Market.Money);
        }
        t.Couple(false);
        Assert.AreSame(car,t.Train.First.sonraki);
        t.Step(1,false);
        Assert.AreEqual(3,t.Train.Count);
        Assert.IsFalse(t.State.Ambush);
    }

    [Test] public void TwoLossesRestorePassengersThenFreight()
    {
        var game=Start(true);
        var t=game.Trip;
        while(t.State.Tick<570)t.Step(0,false);
        Assert.AreEqual(1,t.Train.Count);
        Assert.AreEqual(0,game.Passengers);
        Assert.AreEqual(0,game.Market.Count);
        Assert.AreEqual(500,t.Recorded);
        t.Step(0,true);
        Assert.AreEqual(8,game.Passengers);
        Assert.AreEqual(0,game.Market.Count);
        for(int i=0;i<318;i++)t.Step(0,true);
        Assert.AreEqual(1,t.Remaining);
        Assert.AreEqual(1,game.Market.Count);
        Assert.AreEqual(225,game.Market.Money);
        t.Couple(false);
        Assert.AreEqual(3,t.Train.Count);
    }

    [Test] public void ExtraWagonRetainsOnlyItsManifest()
    {
        var offers=new Offer[6];
        int[] weights={16,7,28,19,10,5};
        for(int i=0;i<6;i++)offers[i]=new Offer("Lot"+i,weights[i],1,2,1);
        var game=new Caravan(new Journey(new[]{1,2}),new Market(offers,55));
        game.Workshop(0,65,55);
        foreach(var item in offers)Assert.IsTrue(game.Market.Buy(item));
        game.Depart(9);
        for(int i=0;i<252;i++)game.Trip.Step(0,false);
        Assert.AreEqual(8,game.Trip.State.LostMask);
        Assert.AreEqual(54,game.Market.Inventory.yuk_ogren());
        Assert.AreEqual(55,game.Market.Capacity);
        game.Trip.Step(0,true);
        Assert.AreEqual(85,game.Market.Inventory.yuk_ogren());
        Assert.AreEqual(100,game.Market.Capacity);
        Assert.AreEqual(6,game.Market.Count);
    }

    [Test] public void LostFreightCannotBeSold()
    {
        var g=Start();
        var t=g.Trip;
        for(int i=0;i<250;i++)t.Step(1,false);
        t.Protected=true;
        for(int i=0;i<5000 && !t.Arrived;i++)t.Step(1,false);
        Assert.IsTrue(t.Arrived);
        g.Sell();
        g.Sell();
        Assert.AreEqual(225+g.Fare,g.Market.Money);
        Assert.AreEqual(55,g.Next(new Journey(new int[0])).Market.Capacity);
    }
}
