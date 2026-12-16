using System;

public class ObjectPool<T> where T : class
{
    private readonly ArrayStack<T> havuz;
    private readonly Func<T> olustur;

    public ObjectPool(Func<T> olustur, int kapasite = 16)
    {
        if (olustur == null)
            throw new ArgumentNullException(nameof(olustur));

        if (kapasite <= 0)
            throw new ArgumentOutOfRangeException(nameof(kapasite));

        this.olustur = olustur;
        havuz = new ArrayStack<T>(kapasite);

        for (int i = 0; i < kapasite; i++)
        {
            havuz.Push(olustur());
        }
    }

    public T Get()
    {
        if (havuz.TryPop(out T nesne))
            return nesne;

        return olustur();
    }

    public void Release(T nesne)
    {
        if (nesne == null)
            throw new ArgumentNullException(nameof(nesne));

        havuz.Push(nesne);
    }

    public int Count()
    {
        return havuz.Count();
    }
}