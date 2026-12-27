using NUnit.Framework;

public class DoublyLinkedListTests
{
    [Test]
    public void NewList_IsEmpty()
    {
        var liste = new DoublyLinkedList<int>();

        Assert.AreEqual(0, liste.Count());
    }

    [Test]
    public void AddLast_AddsFirstNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);

        Assert.AreEqual(10, a.veri);
        Assert.AreEqual(1, liste.Count());
        Assert.IsNull(a.onceki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void AddLast_ConnectsNodes()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);

        Assert.AreSame(b, a.sonraki);
        Assert.AreSame(a, b.onceki);
        Assert.AreEqual(2, liste.Count());
    }

    [Test]
    public void InsertAfter_InsertsBetweenNodes()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var c = liste.AddLast(30);

        var b = liste.InsertAfter(a, 20);

        Assert.AreSame(b, a.sonraki);
        Assert.AreSame(a, b.onceki);
        Assert.AreSame(c, b.sonraki);
        Assert.AreSame(b, c.onceki);
        Assert.AreEqual(3, liste.Count());
    }

    [Test]
    public void InsertAfter_UpdatesLastNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.InsertAfter(a, 20);
        var c = liste.AddLast(30);

        Assert.AreSame(c, b.sonraki);
        Assert.AreSame(b, c.onceki);
        Assert.AreEqual(3, liste.Count());
    }

    [Test]
    public void Remove_RemovesMiddleNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);
        var c = liste.AddLast(30);

        liste.Remove(b);

        Assert.AreSame(c, a.sonraki);
        Assert.AreSame(a, c.onceki);
        Assert.IsNull(b.onceki);
        Assert.IsNull(b.sonraki);
        Assert.AreEqual(2, liste.Count());
    }

    [Test]
    public void Remove_RemovesFirstNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);

        liste.Remove(a);

        Assert.IsNull(b.onceki);
        Assert.AreEqual(1, liste.Count());

        liste.Reverse();

        var c = liste.AddLast(30);
        Assert.AreSame(b, c.onceki);
    }

    [Test]
    public void Remove_RemovesLastNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);

        liste.Remove(b);

        Assert.IsNull(a.sonraki);
        Assert.AreEqual(1, liste.Count());

        var c = liste.AddLast(30);

        Assert.AreSame(c, a.sonraki);
        Assert.AreSame(a, c.onceki);
    }

    [Test]
    public void Remove_RemovesOnlyNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);

        liste.Remove(a);

        Assert.AreEqual(0, liste.Count());

        var b = liste.AddLast(20);

        Assert.IsNull(b.onceki);
        Assert.IsNull(b.sonraki);
        Assert.AreEqual(1, liste.Count());
    }

    [Test]
    public void SplitAfter_SplitsList()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);
        var c = liste.AddLast(30);
        var d = liste.AddLast(40);

        var ikinci = liste.SplitAfter(b);

        Assert.AreEqual(2, liste.Count());
        Assert.AreEqual(2, ikinci.Count());

        Assert.AreSame(b, a.sonraki);
        Assert.IsNull(b.sonraki);
        Assert.IsNull(c.onceki);
        Assert.AreSame(d, c.sonraki);
        Assert.AreSame(c, d.onceki);

        var e = ikinci.AddLast(50);
        Assert.AreSame(d, e.onceki);

        var f = liste.AddLast(60);
        Assert.AreSame(b, f.onceki);
    }

    [Test]
    public void SplitAfter_LastNode_ReturnsEmptyList()
    {
        var liste = new DoublyLinkedList<int>();
        liste.AddLast(10);
        var b = liste.AddLast(20);

        var ikinci = liste.SplitAfter(b);

        Assert.AreEqual(2, liste.Count());
        Assert.AreEqual(0, ikinci.Count());
        Assert.IsNull(b.sonraki);
    }

    [Test]
    public void Concat_CombinesTwoLists()
    {
        var birinci = new DoublyLinkedList<int>();
        var ikinci = new DoublyLinkedList<int>();

        var a = birinci.AddLast(10);
        var b = birinci.AddLast(20);
        var c = ikinci.AddLast(30);
        var d = ikinci.AddLast(40);

        birinci.Concat(ikinci);

        Assert.AreEqual(4, birinci.Count());
        Assert.AreEqual(0, ikinci.Count());

        Assert.AreSame(b, a.sonraki);
        Assert.AreSame(c, b.sonraki);
        Assert.AreSame(b, c.onceki);
        Assert.AreSame(d, c.sonraki);

        var e = birinci.AddLast(50);
        Assert.AreSame(d, e.onceki);

        var f = ikinci.AddLast(60);
        Assert.IsNull(f.onceki);
        Assert.IsNull(f.sonraki);
    }

    [Test]
    public void Concat_WithEmptyFirstList()
    {
        var birinci = new DoublyLinkedList<int>();
        var ikinci = new DoublyLinkedList<int>();

        var a = ikinci.AddLast(10);

        birinci.Concat(ikinci);

        Assert.AreEqual(1, birinci.Count());
        Assert.AreEqual(0, ikinci.Count());

        var b = birinci.AddLast(20);

        Assert.AreSame(a, b.onceki);
        Assert.AreSame(b, a.sonraki);
    }

    [Test]
    public void Concat_WithEmptySecondList()
    {
        var birinci = new DoublyLinkedList<int>();
        var ikinci = new DoublyLinkedList<int>();

        var a = birinci.AddLast(10);

        birinci.Concat(ikinci);

        Assert.AreEqual(1, birinci.Count());
        Assert.AreEqual(0, ikinci.Count());
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Reverse_ReversesAllConnections()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);
        var c = liste.AddLast(30);

        liste.Reverse();

        Assert.IsNull(c.onceki);
        Assert.AreSame(b, c.sonraki);
        Assert.AreSame(c, b.onceki);
        Assert.AreSame(a, b.sonraki);
        Assert.AreSame(b, a.onceki);
        Assert.IsNull(a.sonraki);
        Assert.AreEqual(3, liste.Count());

        var d = liste.AddLast(40);
        Assert.AreSame(a, d.onceki);
    }

    [Test]
    public void Reverse_EmptyList()
    {
        var liste = new DoublyLinkedList<int>();

        liste.Reverse();

        Assert.AreEqual(0, liste.Count());

        var a = liste.AddLast(10);
        Assert.IsNull(a.onceki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Reverse_SingleNode()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);

        liste.Reverse();

        Assert.AreEqual(1, liste.Count());
        Assert.IsNull(a.onceki);
        Assert.IsNull(a.sonraki);
    }

    [Test]
    public void Reverse_Twice_RestoresOriginalOrder()
    {
        var liste = new DoublyLinkedList<int>();
        var a = liste.AddLast(10);
        var b = liste.AddLast(20);
        var c = liste.AddLast(30);

        liste.Reverse();
        liste.Reverse();

        Assert.IsNull(a.onceki);
        Assert.AreSame(b, a.sonraki);
        Assert.AreSame(a, b.onceki);
        Assert.AreSame(c, b.sonraki);
        Assert.AreSame(b, c.onceki);
        Assert.IsNull(c.sonraki);
        Assert.AreEqual(3, liste.Count());
    }

    [Test]
    public void NullArguments_ThrowExceptions()
    {
        var liste = new DoublyLinkedList<int>();

        Assert.Throws<System.ArgumentNullException>(
            () => liste.InsertAfter(null, 10));

        Assert.Throws<System.ArgumentNullException>(
            () => liste.Remove(null));

        Assert.Throws<System.ArgumentNullException>(
            () => liste.SplitAfter(null));

        Assert.Throws<System.ArgumentNullException>(
            () => liste.Concat(null));
    }

    [Test]
    public void Concat_WithItself_ThrowsException()
    {
        var liste = new DoublyLinkedList<int>();
        liste.AddLast(10);

        Assert.Throws<System.ArgumentException>(
            () => liste.Concat(liste));

        Assert.AreEqual(1, liste.Count());
    }
}