using Game.Collections;

namespace Game.Simulation
{
    public sealed class ValleyRoutes
    {
        readonly int[] path = new int[6];
        readonly Dijkstra[] planners = new Dijkstra[4];
        readonly BreadthFirstSearch direct;

        public ValleyRoutes()
        {
            for (int i = 0; i < 4; i++)
            {
                var graph = new StationGraph(6, 3);
                graph.AddEdge(0, 1, 1085);
                graph.AddEdge(1, 4, 202, (i & 1) != 0 ? 2 : 1);
                graph.AddEdge(1, 2, 102);
                graph.AddEdge(2, 4, 102);
                graph.AddEdge(4, 5, 608);
                if (i >= 2)
                {
                    graph.AddEdge(1, 3, 102, .9f);
                    graph.AddEdge(3, 4, 102, .9f);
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
        readonly TrackEditHistory edits = new TrackEditHistory();
        public int Mask { get; private set; }
        public bool CanUndo => edits.CanUndo();
        public bool CanRedo => edits.CanRedo();
        public bool Ready => Mask == 15;
        public void Toggle(int cell)
        {
            if ((uint)cell >= 4) throw new System.ArgumentOutOfRangeException();
            edits.Do(new Rail(this, 1 << cell));
        }
        public void Undo() => edits.Undo();
        public void Redo() => edits.Redo();

        sealed class Rail : IEditorCommand
        {
            readonly Canyon map;
            readonly int bit;
            public Rail(Canyon map, int bit) { this.map = map; this.bit = bit; }
            public void Execute() => map.Mask ^= bit;
            public void Undo() => Execute();
        }
    }
}
