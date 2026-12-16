public class UIScreenStack<T>
{
    private readonly ArrayStack<T> ekranlar =
        new ArrayStack<T>(16);

    public void Open(T ekran)
    {
        ekranlar.Push(ekran);
    }

    public bool Back()
    {
        if (ekranlar.Count() <= 1)
            return false;

        return ekranlar.TryPop(out _);
    }

    public T Current()
    {
        return ekranlar.Peek();
    }

    public int Count()
    {
        return ekranlar.Count();
    }

    public void Clear()
    {
        ekranlar.Clear();
    }
}