using NUnit.Framework;

public class UIScreenStackTests
{
    [Test]
    public void NewStack_IsEmpty()
    {
        var stack = new UIScreenStack<string>();

        Assert.AreEqual(0, stack.Count());
    }

    [Test]
    public void Open_AddsScreen()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");

        Assert.AreEqual(1, stack.Count());
        Assert.AreEqual("MainMenu", stack.Current());
    }

    [Test]
    public void Current_ReturnsLatestScreen()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");
        stack.Open("Market");

        Assert.AreEqual("Market", stack.Current());
    }

    [Test]
    public void Back_ReturnsPreviousScreen()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");
        stack.Open("Market");

        Assert.IsTrue(stack.Back());
        Assert.AreEqual("MainMenu", stack.Current());
        Assert.AreEqual(1, stack.Count());
    }

    [Test]
    public void Back_PreservesFirstScreen()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");

        Assert.IsFalse(stack.Back());
        Assert.AreEqual(1, stack.Count());
    }

    [Test]
    public void Back_EmptyStack_ReturnsFalse()
    {
        var stack = new UIScreenStack<string>();

        Assert.IsFalse(stack.Back());
    }

    [Test]
    public void Back_FollowsLifoOrder()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");
        stack.Open("Station");
        stack.Open("Market");

        stack.Back();
        Assert.AreEqual("Station", stack.Current());

        stack.Back();
        Assert.AreEqual("MainMenu", stack.Current());
    }

    [Test]
    public void Clear_RemovesAllScreens()
    {
        var stack = new UIScreenStack<string>();

        stack.Open("MainMenu");
        stack.Open("Market");
        stack.Clear();

        Assert.AreEqual(0, stack.Count());
        Assert.IsFalse(stack.Back());
    }
}