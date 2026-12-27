public class ArrayStack<T>
{
    T[] elemanlar;
    int eleman_sayisi = 0;
    public ArrayStack(int kapasite)
    {

        if (kapasite <= 0)
        {
            throw new System.ArgumentOutOfRangeException();
        }
        elemanlar = new T[kapasite];
    }
    public void Push(T eleman)
    {
        if (eleman_sayisi >= elemanlar.Length)
        {
            int yeni_kapasite = elemanlar.Length * 2;
            T[] yeni_dizi = new T[yeni_kapasite];
            for (int i = 0; i < eleman_sayisi; i++)
            {
                yeni_dizi[i] = elemanlar[i];
            }
            elemanlar = yeni_dizi;
        }
        elemanlar[eleman_sayisi] = eleman;
        eleman_sayisi++;
    }
    public T Pop()
    {
        if (eleman_sayisi == 0)
        {
            throw new System.InvalidOperationException();
        }
        T son_eleman = elemanlar[eleman_sayisi - 1];
        eleman_sayisi--;
        elemanlar[eleman_sayisi] = default;
        return son_eleman;
    }
    public T Peek()
    {
        if (eleman_sayisi == 0)
        {
            throw new System.InvalidOperationException();
        }
        T son_eleman = elemanlar[eleman_sayisi - 1];
        return son_eleman;
    }
    public int Count()
    {
        return eleman_sayisi;
    }
    public void Clear()
    {
        System.Array.Clear(elemanlar, 0, eleman_sayisi);
        eleman_sayisi = 0;
    }
    public bool TryPop(out T eleman)
    {
        if (eleman_sayisi == 0)
        {
            eleman = default;
            return false;
        }
        eleman = Pop();
        return true;
    }
}
