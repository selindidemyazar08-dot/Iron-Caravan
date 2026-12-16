using System.Collections.Generic;
using Game.Collections;

namespace Game.Simulation
{
    public readonly struct Offer
    {
        public readonly CargoItem Item;
        public readonly int Price, Rarity;
        public Offer(string name, int weight, int price, int sale, int rarity)
        {
            Item = new CargoItem(name, weight, sale);
            Price = price;
            Rarity = rarity;
        }
    }

    public sealed class Market
    {
        public readonly Offer[] Rows;
        public readonly Offer[] Hold;
        public readonly Inventory Inventory = new Inventory();
        public int Money { get; private set; } = 240;
        public int Count { get; private set; }
        public int Capacity { get; private set; }
        public int Score { get; private set; }
        public Market(Offer[] offers, int capacity)
        {
            Rows = offers;
            Capacity = capacity;
            Hold = new Offer[offers.Length];
        }
        public void Expand(int weight) => Capacity = System.Math.Min(100, Capacity + weight);
        public bool Spend(int cost)
        {
            if (cost < 0 || Money < cost) return false;
            Money -= cost;
            return true;
        }

        public void Order(int column)
        {
            MergeSort.SortInPlace(Rows, Comparer<Offer>.Create((a, b) =>
                column == 0 ? a.Price.CompareTo(b.Price) : column == 1 ?
                a.Item.Weight.CompareTo(b.Item.Weight) : a.Rarity.CompareTo(b.Rarity)));
        }

        public bool Owns(string name)
        {
            for (int i = 0; i < Count; i++) if (Hold[i].Item.Name == name) return true;
            return false;
        }

        public bool Buy(Offer row)
        {
            if (Count == Hold.Length || Owns(row.Item.Name) ||
               Inventory.yuk_ogren() + row.Item.Weight > Capacity || !Spend(row.Price)) return false;
            Inventory.yük_ekle(row.Item.Weight);
            Hold[Count++] = row;
            InsertionSort.SortInPlace(Hold, Comparer<Offer>.Create((a, b) =>
                (a.Item.Name == null ? int.MaxValue : a.Item.Weight)
                .CompareTo(b.Item.Name == null ? int.MaxValue : b.Item.Weight)));
            return true;
        }

        public void AutoLoad()
        {
            var goods = new CargoItem[Rows.Length - Count];
            int i = 0;
            foreach (var row in Rows) if (!Owns(row.Item.Name)) goods[i++] = row.Item;
            var loaded = new CargoItem[i];
            var result = GreedyAutoLoad.Load(goods, Capacity - Inventory.yuk_ogren(), loaded);
            for (i = 0; i < result.LoadedCount; i++)
                foreach (var row in Rows) if (row.Item.Name == loaded[i].Name) Buy(row);
        }

        public void Sell()
        {
            while (Count > 0)
            {
                var row = Hold[--Count];
                Money += row.Item.Value;
                Score += row.Item.Value - row.Price;
                Inventory.yük_cıkar(row.Item.Weight);
                Hold[Count] = default;
            }
        }

        internal void Settle(int amount)
        {
            Money += amount;
            Score += amount;
        }
        internal void ResetScore() => Score = 0;

        // Compare distinct freight itineraries for the same manifest.
        // The intermediate depots pay a fraction of the full terminal margin.
        public readonly struct FreightRoute
        {
            public readonly int Destination, Line, Profit;
            public FreightRoute(int destination, int line, int profit)
            {
                Destination = destination; Line = line; Profit = profit;
            }
        }

        public FreightRoute[] BestRoutes(bool built, bool storm, int[] margins)
        {
            int margin = 0;
            for (int i = 0; i < Count; i++) margin += Hold[i].Item.Value - Hold[i].Price;
            if (Count == 0) margin = Rows[0].Item.Value - Rows[0].Price;
            int lines = built ? 3 : 2;
            var plans = new FreightRoute[3 * lines];
            int next = 0;
            plans[next++] = new FreightRoute(1, 0, margin * margins[1] / 100 - 2);
            for (int line = 0; line < lines; line++)
            {
                int fee = Fee(line, storm);
                if (line > 0) plans[next++] = new FreightRoute(line + 1, line, margin * margins[line + 1] / 100 - fee);
                plans[next++] = new FreightRoute(4, line, margin * margins[4] / 100 - fee);
                plans[next++] = new FreightRoute(5, line, margin - fee);
            }
            var top = new FreightRoute[5];
            HeapPartialSort.SelectTopK(plans, 5, top,
                Comparer<FreightRoute>.Create((a, b) => b.Profit.CompareTo(a.Profit)));
            return top;
        }

        public static int Fee(int route, bool storm) => route == 2 ? 1 : route == 1 ? 5 : storm ? 12 : 3;
        public int Rank(int[] scores)
        {
            HybridQuickSort.SortInPlace(scores);
            int rank = 1;
            for (int i = scores.Length - 1; i >= 0 && scores[i] > Score; i--) rank++;
            return rank;
        }
    }
}
