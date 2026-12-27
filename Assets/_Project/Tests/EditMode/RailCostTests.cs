using NUnit.Framework;
using Game.Simulation;

public class RailCostTests
{
    static Caravan Create() => new Caravan(new Journey(new int[0]),
        new Market(new[] {new Offer("Coal",1,1,2,1)}, 5));

    [Test]
    public void RemovalAndBothDirectionsOfHistoryConserveGold()
    {
        var game=Create();
        for(int i=0;i<4;i++)
        {
            Assert.IsFalse(game.Trip.Built);
            game.Trip.Select(2);
            Assert.AreNotEqual(2,game.Trip.State.Route);
            Assert.IsTrue(game.Edit(i));
            Assert.AreEqual(240-25*(i+1),game.Market.Money);
        }
        Assert.IsTrue(game.Trip.Built);
        for(int i=0;i<100;i++)
        {
            Assert.IsTrue(game.Edit(3));
            Assert.AreEqual(165,game.Market.Money);
            Assert.IsFalse(game.Trip.Built);
            Assert.IsTrue(game.Edit(-1));
            Assert.AreEqual(140,game.Market.Money);
            Assert.IsTrue(game.Edit(-2));
            Assert.AreEqual(165,game.Market.Money);
            Assert.IsTrue(game.Edit(3));
            Assert.AreEqual(140,game.Market.Money);
            Assert.IsFalse(game.Canyon.CanRedo);
        }
    }

    [Test]
    public void InsufficientGoldNeverConsumesHistory()
    {
        var g=Create();
        g.Edit(0);
        g.Edit(-1);
        Assert.IsTrue(g.Market.Spend(216));
        Assert.IsFalse(g.Edit(1));
        Assert.IsFalse(g.Edit(-2));
        Assert.IsTrue(g.Canyon.CanRedo);
        Assert.IsFalse(g.Canyon.CanUndo);
        Assert.AreEqual(24,g.Market.Money);
        Assert.AreEqual(0,g.Canyon.Mask);
        g=Create();
        g.Edit(0);
        g.Edit(0);
        g.Market.Spend(240);
        Assert.IsFalse(g.Edit(-1));
        Assert.IsTrue(g.Canyon.CanUndo);
        Assert.IsFalse(g.Canyon.CanRedo);
        Assert.AreEqual(0,g.Market.Money);
        Assert.AreEqual(0,g.Canyon.Mask);
    }
}
