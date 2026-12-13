public class ArrayQueue<T>
{
    T[] elemanlar;
    int eleman_sayisi = 0;
    int head = 0;
    int tail = 0;
    public ArrayQueue(int kapasite)
    {
        if (kapasite <= 0)
        {
            throw new System.ArgumentOutOfRangeException();
        }
        elemanlar = new T[kapasite];
    }
    public void Enqueue(T eleman)
    {
        if (eleman_sayisi == elemanlar.Length)
        {
            int yeni_kapasite = elemanlar.Length * 2;
            T[] yeni_dizi = new T[yeni_kapasite];
            for (int i = 0; i < eleman_sayisi; i++)
            {
                int eski_index = (head + i) % elemanlar.Length;
                yeni_dizi[i] = elemanlar[eski_index];
            }
            elemanlar = yeni_dizi;
            head = 0;
            tail = eleman_sayisi;
        }
        elemanlar[tail] = eleman;
        tail = (tail + 1) % elemanlar.Length;
        eleman_sayisi++;
    }
    public T Dequeue()
    {
        if (eleman_sayisi == 0)
        {
            throw new System.InvalidOperationException();
        }
        T ilk_eleman = elemanlar[head];
        elemanlar[head] = default;
        head = (head + 1) % elemanlar.Length;
        eleman_sayisi--;
        return ilk_eleman;
    }
    public T Peek()
    {
        if (eleman_sayisi == 0)
        {
            throw new System.InvalidOperationException();
        }
        return elemanlar[head];
    }
    public int Count()
    {
        return eleman_sayisi;
    }
    public void Clear()
    {
        System.Array.Clear(elemanlar, 0, elemanlar.Length);
        head = 0;
        tail = 0;
        eleman_sayisi = 0;
    }
    public bool TryDequeue(out T eleman)
    {
        if (eleman_sayisi == 0)
        {
            eleman = default;
            return false;

        }
        eleman = Dequeue();
        return true;
    }
}

