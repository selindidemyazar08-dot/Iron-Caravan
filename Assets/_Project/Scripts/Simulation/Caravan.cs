namespace Game.Simulation
{
    public sealed class Caravan
    {
        public readonly Journey Trip;
        public readonly Market Market;
        public readonly Canyon Canyon = new Canyon();
        public bool Running { get; private set; }
        public bool Settled { get; private set; }
        public bool Rails { get; private set; }
        public int Passengers { get; private set; }
        public int Fare { get; private set; }
        public Caravan(Journey trip, Market market) { Trip = trip; Market = market; }

        // Only a settled trip can pass its assets to the next service.
        public Caravan Next(Journey fresh)
        {
            if (!Settled) throw new System.InvalidOperationException();
            fresh.Protected = Trip.Protected;
            fresh.Upgraded = Trip.Upgraded;
            if (Trip.Train.Count == 4) fresh.Train.InsertCargo();
            var next = new Caravan(fresh, Market) { Rails = Rails };
            for (int i = 0; i < 4; i++)
                if ((Canyon.Mask & (1 << i)) != 0) next.Edit(i);
            Market.ResetScore();
            return next;
        }

        public bool Depart(int passengers)
        {
            if (Running || Trip.Train.Split) return false;
            Passengers = passengers;
            Running = true;
            return true;
        }

        public void BuyRails()
        {
            if (!Running && !Rails && Market.Spend(12)) Rails = true;
        }

        public void Edit(int cell)
        {
            if (!Rails || Running) return;
            if (cell == -1) Canyon.Undo();
            else if (cell == -2) Canyon.Redo();
            else Canyon.Toggle(cell);
            Trip.Built = Canyon.Ready;
            if (Trip.State.Automatic || !Canyon.Ready && Trip.State.Route == 2) Trip.Select(-1);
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
            Fare = Passengers * 4 - Market.Fee(Trip.State.Route, Trip.State.Storm);
            Market.Sell();
            Market.Settle(Fare);
        }
    }
}
