
using System;
using System.Collections.Generic;

public class Node<T>
{
    public T veri;
    public Node<T> onceki;
    public Node<T> sonraki;

    public Node(T gelen_veri)
    {
        veri = gelen_veri;
        onceki = null;
        sonraki = null;
    }
}

public class DoublyLinkedList<T>
{
    private Node<T> ilk;
    private Node<T> son;
    private int adet;

    public DoublyLinkedList()
    {
        ilk = null;
        son = null;
        adet = 0;
    }

    public int Count()
    {
        return adet;
    }

    public Node<T> AddLast(T gelen_veri)
    {
        Node<T> yeni = new Node<T>(gelen_veri);

        if (ilk == null)
        {
            ilk = yeni;
            son = yeni;
        }
        else
        {
            yeni.onceki = son;
            son.sonraki = yeni;
            son = yeni;
        }

        adet++;
        return yeni;
    }

    public Node<T> InsertAfter(Node<T> hedef, T gelen_veri)
    {
        if (hedef == null)
        {
            throw new ArgumentNullException(nameof(hedef));
        }

        Node<T> yeni = new Node<T>(gelen_veri);

        yeni.sonraki = hedef.sonraki;
        yeni.onceki = hedef;

        if (hedef.sonraki != null)
        {
            hedef.sonraki.onceki = yeni;
        }
        else
        {
            son = yeni;
        }

        hedef.sonraki = yeni;
        adet++;

        return yeni;
    }

    public void Remove(Node<T> hedef)
    {
        if (hedef == null)
        {
            throw new ArgumentNullException(nameof(hedef));
        }

        if (hedef.onceki != null)
        {
            hedef.onceki.sonraki = hedef.sonraki;
        }
        else
        {
            ilk = hedef.sonraki;
        }

        if (hedef.sonraki != null)
        {
            hedef.sonraki.onceki = hedef.onceki;
        }
        else
        {
            son = hedef.onceki;
        }

        hedef.onceki = null;
        hedef.sonraki = null;

        adet--;
    }

    public DoublyLinkedList<T> SplitAfter(Node<T> hedef)
    {
        if (hedef == null)
        {
            throw new ArgumentNullException(nameof(hedef));
        }

        var result = new DoublyLinkedList<T>();
        SplitAfter(hedef, result);
        return result;
    }

    // Reuse a preallocated destination when a coupling breaks during simulation.
    public void SplitAfter(Node<T> hedef, DoublyLinkedList<T> yeni_liste)
    {
        if (hedef == null || yeni_liste == null)
            throw new ArgumentNullException();
        if (yeni_liste == this || yeni_liste.adet != 0)
            throw new ArgumentException("Expected a distinct empty destination.");

        if (hedef.sonraki == null)
        {
            return;
        }

        yeni_liste.ilk = hedef.sonraki;
        yeni_liste.son = son;
        yeni_liste.ilk.onceki = null;

        hedef.sonraki = null;
        son = hedef;

        Node<T> gecici = yeni_liste.ilk;

        while (gecici != null)
        {
            yeni_liste.adet++;
            gecici = gecici.sonraki;
        }

        adet -= yeni_liste.adet;

    }

    public void Concat(DoublyLinkedList<T> ikinci_liste)
    {
        if (ikinci_liste == null)
        {
            throw new ArgumentNullException(nameof(ikinci_liste));
        }

        if (ikinci_liste == this)
        {
            throw new ArgumentException(
                "Liste kendisiyle birlestirilemez.");
        }

        if (ikinci_liste.ilk == null)
        {
            return;
        }

        if (ilk == null)
        {
            ilk = ikinci_liste.ilk;
        }
        else
        {
            son.sonraki = ikinci_liste.ilk;
            ikinci_liste.ilk.onceki = son;
        }

        son = ikinci_liste.son;
        adet += ikinci_liste.adet;

        ikinci_liste.ilk = null;
        ikinci_liste.son = null;
        ikinci_liste.adet = 0;
    }

    public void Reverse()
    {
        Node<T> gecici = ilk;

        while (gecici != null)
        {
            Node<T> yedek = gecici.sonraki;

            gecici.sonraki = gecici.onceki;
            gecici.onceki = yedek;

            gecici = yedek;
        }

        Node<T> yedek_ilk = ilk;

        ilk = son;
        son = yedek_ilk;
    }

    // Linked List Merge Sort

    public void SortInPlace(IComparer<T> comparer = null)
    {
        if (adet <= 1)
            return;

        comparer ??= Comparer<T>.Default;

        ilk = MergeSortNodes(ilk, comparer);

        son = ilk;

        while (son.sonraki != null)
        {
            son = son.sonraki;
        }
    }

    private static Node<T> MergeSortNodes(
        Node<T> baslangic,
        IComparer<T> comparer)
    {
        if (baslangic == null ||
            baslangic.sonraki == null)
        {
            return baslangic;
        }

        Node<T> yavas = baslangic;
        Node<T> hizli = baslangic.sonraki;

        while (hizli != null &&
               hizli.sonraki != null)
        {
            yavas = yavas.sonraki;
            hizli = hizli.sonraki.sonraki;
        }

        Node<T> sag = yavas.sonraki;

        yavas.sonraki = null;
        sag.onceki = null;

        Node<T> sol = MergeSortNodes(
            baslangic, comparer);

        sag = MergeSortNodes(sag, comparer);

        return MergeNodes(sol, sag, comparer);
    }

    private static Node<T> MergeNodes(
        Node<T> sol,
        Node<T> sag,
        IComparer<T> comparer)
    {
        Node<T> yeni_ilk = null;
        Node<T> yeni_son = null;

        while (sol != null || sag != null)
        {
            Node<T> secilen;

            if (sag == null ||
                (sol != null &&
                 comparer.Compare(sol.veri, sag.veri) <= 0))
            {
                secilen = sol;
                sol = sol.sonraki;
            }
            else
            {
                secilen = sag;
                sag = sag.sonraki;
            }

            secilen.onceki = yeni_son;
            secilen.sonraki = null;

            if (yeni_son == null)
            {
                yeni_ilk = secilen;
            }
            else
            {
                yeni_son.sonraki = secilen;
            }

            yeni_son = secilen;
        }

        return yeni_ilk;
    }
}
