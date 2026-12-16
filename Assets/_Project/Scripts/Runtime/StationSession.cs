internal enum Page { Station, Train, Passengers }

internal sealed class StationSession<T>
{
    readonly RingQueue<T> waiting = new RingQueue<T>(2);
    readonly ArrayStack<Page> history = new ArrayStack<Page>(2);

    public Page Current { get; private set; }
    public bool CanGoBack => history.Count() > 0;
    public int Remaining => waiting.Count();
    public int Aboard { get; private set; }
    public bool Boarding { get; private set; }
    public T NextPassenger => waiting.Peek();
    public T LastPassenger { get; private set; }

    public void Enqueue(T passenger) => waiting.Enqueue(passenger);

    public bool TryStart()
    {
        if (Boarding || Remaining == 0) return false;
        Boarding = true;
        return true;
    }

    public T CompleteBoarding()
    {
        LastPassenger = waiting.Dequeue();
        Aboard++;
        Boarding = Remaining > 0;
        return LastPassenger;
    }

    public void Forward()
    {
        if (Current == Page.Passengers) return;
        history.Push(Current);
        Current = Current == Page.Station ? Page.Train : Page.Passengers;
    }

    public void Back()
    {
        if (history.TryPop(out var previous)) Current = previous;
    }
}
