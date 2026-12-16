using System;
using Game.Collections;

namespace Game.Simulation
{
    public sealed class BreadthFirstSearch
    {
        private readonly StationGraph graph;
        private readonly RingQueue<int> queue;

        private readonly bool[] visited;
        private readonly int[] previous;

        public BreadthFirstSearch(StationGraph graph)
        {
            this.graph = graph ??
                throw new ArgumentNullException(nameof(graph));

            queue = new RingQueue<int>(graph.Count);

            visited = new bool[graph.Count];
            previous = new int[graph.Count];
        }

        public int FindPath(
            int start,
            int destination,
            int[] path)
        {
            graph.ValidateStation(start);
            graph.ValidateStation(destination);

            if (path == null)
                throw new ArgumentNullException(nameof(path));

            if (path.Length < graph.Count)
                throw new ArgumentException(
                    "Path buffer is too small.",
                    nameof(path));

            for (int i = 0; i < graph.Count; i++)
            {
                visited[i] = false;
                previous[i] = -1;
            }

            visited[start] = true;

            queue.Enqueue(start);

            int pending = 1;

            while (pending > 0)
            {
                int current = queue.Dequeue();

                pending--;

                if (current == destination)
                {
                    while (pending > 0)
                    {
                        queue.Dequeue();
                        pending--;
                    }

                    break;
                }

                int edgeCount = graph.EdgeCount(current);

                for (int i = 0; i < edgeCount; i++)
                {
                    StationEdge edge =
                        graph.GetEdge(current, i);

                    int next = edge.To;

                    if (visited[next])
                        continue;

                    visited[next] = true;
                    previous[next] = current;

                    queue.Enqueue(next);

                    pending++;
                }
            }

            if (!visited[destination])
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