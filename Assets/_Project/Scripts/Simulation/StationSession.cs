using Game.Collections;
public enum Page { Station, Train, Passengers }

public sealed class StationSession<T>
{
    sealed class Ticket
    {
        public T Actor;
        public bool Cancelled;
    }
    readonly RingQueue<Ticket> waiting = new RingQueue<Ticket>(2);
    Ticket lastTicket;
    int cancelled;
    int waitingTicks;
    public bool TickPatience(int limit, out T passenger)
    {
        passenger = default;
        if (!CanCancel || ++waitingTicks < limit) return false;
        return Cancel(out passenger);
    }
    readonly UIScreenStack<Page> history = new UIScreenStack<Page>();
    readonly MinHeap<T, int> vip = new MinHeap<T, int>(16);
    public StationSession() => history.Open(Page.Station);

    public Page Current => history.Current();
    public bool CanGoBack => history.Count() > 1;
    public int Remaining => waiting.Count() + vip.Count() - cancelled;
    public int VipCount => vip.Count();
    public bool CanCancel => !Boarding && lastTicket != null && !lastTicket.Cancelled && Remaining > 0;
    public int Aboard { get; private set; }
    public bool Boarding { get; private set; }
    public T NextPassenger
    {
        get
        {
            SkipCancelled();
            return vip.TryPeek(out var first, out _) ? first : waiting.Peek().Actor;
        }
    }
    public T LastPassenger { get; private set; }

    public void Enqueue(T passenger)
    {
        lastTicket = new Ticket { Actor = passenger };
        waiting.Enqueue(lastTicket);
    }
    void SkipCancelled()
    {
        while (waiting.Count() > 0 && waiting.Peek().Cancelled)
        {
            waiting.Dequeue();
            cancelled--;
        }
    }
    public void Priority(T passenger, int priority) => vip.Enqueue(passenger, priority);
    public bool Cancel(out T actor)
    {
        actor = default;
        if (Boarding || lastTicket == null || lastTicket.Cancelled || Remaining == 0) return false;
        actor = lastTicket.Actor;
        lastTicket.Cancelled = true;
        cancelled++;
        return true;
    }

    public bool TryStart()
    {
        if (Boarding || Remaining == 0) return false;
        Boarding = true;
        return true;
    }

    public T CompleteBoarding()
    {
        SkipCancelled();
        LastPassenger = vip.TryDequeue(out var first, out _) ? first : waiting.Dequeue().Actor;
        SkipCancelled();
        if (waiting.Count() == 0) lastTicket = null;
        Aboard++;
        Boarding = Remaining > 0;
        return LastPassenger;
    }

    public void Forward()
    {
        if (Current == Page.Passengers) return;
        history.Open(Current == Page.Station ? Page.Train : Page.Passengers);
    }

    public void Back()
    {
        history.Back();
    }
}
