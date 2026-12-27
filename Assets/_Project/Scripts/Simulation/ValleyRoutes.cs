using Game.Collections;

namespace Game.Simulation
{
    public sealed class ValleyRoutes
    {
        public const int Fork = 1000, Merge = 1700, Lock = Fork - 19;
        public static float Length(int route) => route == 1 ? 777.6281f : route == 2 ? 767.3383f : Merge - Fork;
        public static float Distance(float progress, int route)
        {
            float fraction = System.Math.Clamp((progress - Fork) / (Merge - Fork), 0f, 1f);
            return progress + fraction * (Length(route) - (Merge - Fork));
        }

        readonly int[] path = new int[6];
        readonly Dijkstra[] planners = new Dijkstra[4];
        readonly BreadthFirstSearch direct;

        public ValleyRoutes()
        {
            for (int i = 0; i < 4; i++)
            {
                var graph = new StationGraph(6, 3);
                graph.AddEdge(0, 1, 841);
                graph.AddEdge(1, 4, 700, (i & 1) != 0 ? 2 : 1);
                graph.AddEdge(1, 2, 389);
                graph.AddEdge(2, 4, 389);
                graph.AddEdge(4, 5, 354);
                if (i >= 2)
                {
                    graph.AddEdge(1, 3, 384, .9f);
                    graph.AddEdge(3, 4, 384, .9f);
                }
                planners[i] = new Dijkstra(graph);
                if (i == 0) direct = new BreadthFirstSearch(graph);
            }
        }

        public int FewestStops() => direct.FindPath(0, 5, path) - 1;
        public int Fastest(bool storm, bool built)
        {
            planners[(storm ? 1 : 0) + (built ? 2 : 0)].FindPath(0, 5, path, out _);
            return path[2] == 4 ? 0 : path[2] - 1;
        }
    }

    public sealed class Canyon
    {
        public const int Price = 25;
        readonly Market wallet;
        public Canyon() {}
        internal Canyon(Market market, int mask) { wallet = market; Mask = mask; }
        readonly TrackEditHistory edits = new TrackEditHistory();
        public int Mask { get; private set; }
        public bool CanUndo => edits.CanUndo();
        public bool CanRedo => edits.CanRedo();
        public bool Ready => Mask == 15;
        public bool Toggle(int cell)
        {
            if ((uint)cell >= 4) throw new System.ArgumentOutOfRangeException();
            var rail = new Rail(this, 1 << cell);
            if (!rail.CanApply) return false;
            edits.Do(rail);
            return true;
        }
        public bool Undo()
        {
            if (!(edits.PendingUndo is Rail rail) || !rail.CanApply) return false;
            edits.Undo();
            return true;
        }
        public bool Redo()
        {
            if (!(edits.PendingRedo is Rail rail) || !rail.CanApply) return false;
            edits.Redo();
            return true;
        }

        sealed class Rail : IEditorCommand
        {
            readonly Canyon map;
            readonly int bit;
            public Rail(Canyon map, int bit) { this.map = map; this.bit = bit; }
            bool Placed => (map.Mask & bit) != 0;
            public bool CanApply => Placed || map.wallet == null || map.wallet.Money >= Price;
            public void Execute()
            {
                if (map.wallet != null)
                {
                    if (Placed) map.wallet.RefundRail();
                    else if (!map.wallet.Spend(Price)) return;
                }
                map.Mask ^= bit;
            }
            public void Undo() => Execute();
        }
    }
}
