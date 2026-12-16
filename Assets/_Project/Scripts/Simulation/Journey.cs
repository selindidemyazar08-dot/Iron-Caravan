using System;
using Game.Collections;

namespace Game.Simulation
{
    // Actor IDs index the cached view array, never a Unity reference.
    public sealed class TrainChain
    {
        readonly DoublyLinkedList<int> cars = new DoublyLinkedList<int>();
        readonly DoublyLinkedList<int> loose = new DoublyLinkedList<int>();
        readonly Node<int> passenger;
        public Node<int> First { get; private set; }
        public Node<int> Detached { get; private set; }
        public bool Split => Detached != null;
        public int Count => cars.Count();

        public TrainChain()
        {
            passenger = cars.AddLast(0);
            First = passenger;
            cars.AddLast(1);
            cars.AddLast(2);
        }

        public void InsertArmor()
        {
            if (Split) return;
            var armor = First;
            while (armor.veri != 2) armor = armor.sonraki;
            if (armor == First) First = armor.sonraki;
            cars.Remove(armor);
            cars.InsertAfter(First, 2);
        }

        public void InsertCargo()
        {
            if (!Split && Count == 3) cars.InsertAfter(passenger, 3);
        }
        public void Arrange()
        {
            if (Split) return;
            cars.SortInPlace();
            First = passenger;
        }
        public void Reverse()
        {
            if (Split) return;
            cars.Reverse();
            while (First.onceki != null) First = First.onceki;
        }

        public void SetSplit(bool cut)
        {
            if (cut == Split) return;
            if (cut)
            {
                Detached = First.sonraki;
                cars.SplitAfter(First, loose);
            }
            else
            {
                cars.Concat(loose);
                Detached = null;
            }
        }
    }

    public struct JourneyFrame
    {
        public float Position, Speed, CutAt;
        public int Tick, Route, Events;
        public bool Split, Storm, Automatic, Ambush;
    }

    public sealed class Journey
    {
        public const float Start = 159.31f;
        public const float End = 2054;
        public const int Samples = 500;
        readonly RingBuffer<JourneyFrame> compass = new RingBuffer<JourneyFrame>(Samples);
        readonly MinHeap<int, int> schedule = new MinHeap<int, int>(8);
        readonly RingQueue<int> waves = new RingQueue<int>(4);
        readonly int[] times;
        public readonly TrainChain Train = new TrainChain();
        public readonly ValleyRoutes Routes = new ValleyRoutes();
        public JourneyFrame State { get; private set; }
        public int Recorded => compass.Count();
        public bool Arrived => State.Position >= End;
        public bool Built;
        public bool Protected;
        public bool Upgraded;
        public event Action<string> Telegraph;

        public Journey(int[] ticks)
        {
            times = ticks;
            State = new JourneyFrame { Position = Start, Automatic = true };
            Schedule(0);
        }

        void Schedule(int mask)
        {
            schedule.Clear();
            waves.Clear();
            for (int i = 0; i < times.Length; i++)
                if ((mask & (1 << i)) == 0) schedule.Enqueue(i, times[i]);
        }

        public void Select(int route)
        {
            var f = State;
            if (route < -1 || route > 2 || f.Position >= 1225 || (route == 2 && !Built)) return;
            f.Automatic = route < 0;
            f.Route = f.Automatic ? Routes.Fastest(f.Storm, Built) : route;
            State = f;
        }

        public void Couple(bool cut)
        {
            var f = State;
            if (cut == f.Split || Arrived || (!cut && f.Position > f.CutAt + .05f)) return;
            Train.SetSplit(cut);
            f.Split = cut;
            f.Ambush = false;
            f.CutAt = f.Position;
            f.Speed = 0;
            State = f;
        }

        public void Step(int throttle, bool rewind)
        {
            var f = State;
            if (rewind)
            {
                if (compass.TryPopBack(out var old))
                {
                    if (f.Events != old.Events) Schedule(old.Events);
                    Train.SetSplit(old.Split);
                    State = old;
                }
                return;
            }
            if (Arrived) return;
            compass.PushBack(in f);
            f.Tick++;
            while (schedule.TryPeek(out int id, out int due) && due <= f.Tick)
            {
                schedule.Dequeue();
                f.Events |= 1 << id;
                if (id == 0 || id == 2)
                {
                    f.Storm = id == 0;
                    if (f.Automatic && f.Position < 1225) f.Route = Routes.Fastest(f.Storm, Built);
                    Telegraph?.Invoke(f.Storm ? "Salt storm   /   Main line slowed" : "Storm cleared   /   Normal speed restored");
                }
                else waves.Enqueue(id);
            }
            if (waves.TryDequeue(out _))
            {
                if (!Protected && !f.Split)
                {
                    Train.SetSplit(true);
                    f.Split = true;
                    f.Ambush = true;
                    f.CutAt = f.Position;
                    f.Speed = 0;
                    Telegraph?.Invoke("Bandit attack   /   Coupling cut");
                }
                else Telegraph?.Invoke("Bandits repelled   /   Couplings secure");
            }
            float limit = Upgraded ? 46 : 38;
            if (f.Position >= 1244 && f.Position <= 1446)
            {
                if (f.Storm && f.Route == 0) limit *= .5f;
                if (f.Route == 2) limit /= .9f;
                if (f.Route != 0) limit *= 202f / 203.60534f;
            }
            f.Speed = Math.Max(f.Split ? -10 : 0, Math.Min(limit, f.Speed + throttle * .32f));
            float floor = f.Split ? f.CutAt : Start;
            f.Position = Math.Max(floor, Math.Min(f.Split ? Math.Min(floor + 24, End - .01f) : End, f.Position + .02f * f.Speed));
            if ((f.Position == floor && f.Speed < 0) || (f.Split && f.Position >= floor + 24) || f.Position >= End)
                f.Speed = 0;
            State = f;
        }
    }
}
