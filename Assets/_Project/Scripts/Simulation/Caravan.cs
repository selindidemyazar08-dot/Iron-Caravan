namespace Game.Simulation
{
    public sealed class Caravan
    {
        public readonly Journey Trip;
        public readonly Market Market;
        public readonly Canyon Canyon;
        public bool Running { get; private set; }
        public bool Settled { get; private set; }
        int boarded;
        public int Passengers => (Trip.State.LostMask & 1) == 0 ? boarded : 0;
        public int Fare { get; private set; }
        public Caravan(Journey trip, Market market) : this(trip, market, 0) {}
        Caravan(Journey trip, Market market, int mask)
        {
            Trip = trip;
            Market = market;
            Canyon = new Canyon(market, mask);
            Trip.Built = Canyon.Ready;
            if (Trip.State.Automatic) Trip.Select(-1);
        }

        // Only a settled trip can pass its assets to the next service.
        public Caravan Next(Journey fresh)
        {
            if (!Settled) throw new System.InvalidOperationException();
            fresh.Protected = Trip.Protected;
            fresh.Upgraded = Trip.Upgraded;
            Market.ResetFleet(Trip.State.LostMask);
            if (Market.HasExtra) fresh.Train.InsertCargo();
            var next = new Caravan(fresh, Market, Canyon.Mask);
            Market.ResetScore();
            return next;
        }

        public bool Depart(int passengers)
        {
            if (Running || Trip.Train.Split) return false;
            boarded = passengers;
            Market.SealManifest();
            Trip.ManifestChanged += Market.ApplyLoss;
            Running = true;
            return true;
        }

        public bool Edit(int cell)
        {
            if (Running) return false;
            bool changed = cell == -1 ? Canyon.Undo() : cell == -2 ? Canyon.Redo() : Canyon.Toggle(cell);
            if (!changed) return false;
            Trip.Built = Canyon.Ready;
            if (Trip.State.Automatic || !Canyon.Ready && Trip.State.Route == 2) Trip.Select(-1);
            return true;
        }

        public void Workshop(int action, int price, int capacity)
        {
            if (Running || Trip.Train.Split) return;
            switch (action)
            {
                case 0:
                    if (Trip.Train.Count == 3 && Market.Spend(price))
                    {
                        Trip.Train.InsertCargo();
                        Market.Expand(capacity);
                    }
                    break;
                case 1: Trip.Train.Arrange(); break;
                case 2: Trip.Train.Reverse(); break;
                case 3: if (!Trip.Protected && Market.Spend(price)) Trip.Protected = true; break;
                case 4: if (!Trip.Upgraded && Market.Spend(30)) Trip.Upgraded = true; break;
            }
        }

        public void Sell()
        {
            if (!Trip.Arrived || Settled) return;
            Settled = true;
            Trip.ManifestChanged -= Market.ApplyLoss;
            Fare = Passengers * 4 - Market.Fee(Trip.State.Route, Trip.State.Storm);
            Market.Sell();
            Market.Settle(Fare);
        }
    }
}
