using System;

namespace Game.Simulation
{
    public readonly struct StationEdge
    {
        public readonly int To;
        public readonly float Length;
        public readonly float WeatherFactor;

        public StationEdge(
            int to,
            float length,
            float weatherFactor)
        {
            To = to;
            Length = length;
            WeatherFactor = weatherFactor;
        }

        public float Cost => Length * WeatherFactor;
    }

    public sealed class StationGraph
    {
        private readonly StationEdge[][] edges;
        private readonly int[] edgeCounts;

        public int Count => edges.Length;

        public StationGraph(
            int stationCount,
            int maxEdgesPerStation)
        {
            if (stationCount <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(stationCount));

            if (maxEdgesPerStation <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(maxEdgesPerStation));

            edges = new StationEdge[stationCount][];
            edgeCounts = new int[stationCount];

            for (int i = 0; i < stationCount; i++)
            {
                edges[i] =
                    new StationEdge[maxEdgesPerStation];
            }
        }

        public void ValidateStation(int station)
        {
            if (station < 0 || station >= Count)
                throw new ArgumentOutOfRangeException(
                    nameof(station));
        }

        public void AddEdge(
            int from,
            int to,
            float length = 1f,
            float weatherFactor = 1f)
        {
            ValidateStation(from);
            ValidateStation(to);

            if (length <= 0 ||
                float.IsNaN(length) ||
                float.IsInfinity(length))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(length));
            }

            if (weatherFactor <= 0 ||
                float.IsNaN(weatherFactor) ||
                float.IsInfinity(weatherFactor))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(weatherFactor));
            }

            if (float.IsInfinity(length * weatherFactor))
                throw new ArgumentOutOfRangeException(
                    nameof(weatherFactor));

            if (edgeCounts[from] == edges[from].Length)
                throw new InvalidOperationException(
                    "Station edge capacity exceeded.");

            edges[from][edgeCounts[from]++] =
                new StationEdge(to, length, weatherFactor);
        }

        public int EdgeCount(int station)
        {
            ValidateStation(station);

            return edgeCounts[station];
        }

        public StationEdge GetEdge(
            int station,
            int index)
        {
            ValidateStation(station);

            if (index < 0 ||
                index >= edgeCounts[station])
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index));
            }

            return edges[station][index];
        }
    }
}