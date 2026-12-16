using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class Dijkstra
    {
        private readonly StationGraph graph;
        private readonly MinHeap<int, float> open;

        private readonly float[] distances;
        private readonly int[] previous;
        private readonly int[] handles;
        private readonly bool[] settled;

        public Dijkstra(StationGraph graph)
        {
            this.graph = graph ??
                throw new ArgumentNullException(nameof(graph));

            int count = graph.Count;

            open = new MinHeap<int, float>(count);

            distances = new float[count];
            previous = new int[count];
            handles = new int[count];
            settled = new bool[count];
        }

        public int FindPath(
            int start,
            int destination,
            int[] path,
            out float totalCost)
        {
            graph.ValidateStation(start);
            graph.ValidateStation(destination);

            if (path == null)
                throw new ArgumentNullException(nameof(path));

            if (path.Length < graph.Count)
                throw new ArgumentException(
                    "Path buffer is too small.",
                    nameof(path));

            open.Clear();

            for (int i = 0; i < graph.Count; i++)
            {
                distances[i] = float.PositiveInfinity;
                previous[i] = -1;
                handles[i] = -1;
                settled[i] = false;
            }

            distances[start] = 0f;

            handles[start] = open.Enqueue(start, 0f);

            while (open.TryDequeue(
                out int current,
                out float currentCost))
            {
                handles[current] = -1;
                settled[current] = true;

                if (current == destination)
                    break;

                int edgeCount = graph.EdgeCount(current);

                for (int i = 0; i < edgeCount; i++)
                {
                    StationEdge edge =
                        graph.GetEdge(current, i);

                    int next = edge.To;

                    if (settled[next])
                        continue;

                    float alternative =
                        currentCost + edge.Cost;

                    if (alternative >= distances[next])
                        continue;

                    distances[next] = alternative;
                    previous[next] = current;

                    if (handles[next] == -1)
                    {
                        handles[next] =
                            open.Enqueue(next, alternative);
                    }
                    else
                    {
                        open.DecreaseKey(
                            handles[next], alternative);
                    }
                }
            }

            totalCost = distances[destination];

            if (float.IsPositiveInfinity(totalCost))
                return 0;

            int length = 0;
            int station = destination;

            while (station != -1)
            {
                path[length++] = station;

                station = previous[station];
            }

            int left = 0;
            int right = length - 1;

            while (left < right)
            {
                int temp = path[left];

                path[left] = path[right];
                path[right] = temp;

                left++;
                right--;
            }

            return length;
        }
    }
}