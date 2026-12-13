using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0743
    {
        public class Solution
        {
            public int NetworkDelayTime(int[][] times, int n, int k)
            {
                Dictionary<int, List<(int, int)>> map = new();
                PriorityQueue<(int, int), int> minHeap = new();
                HashSet<int> visited = new();

                for (int i = 1; i <= n; i++)
                {
                    map[i] = new();
                }

                foreach (var edge in times)
                {
                    int u = edge[0];
                    int v = edge[1];
                    int t = edge[2];

                    map[u].Add((v, t));
                }

                minHeap.Enqueue((k, 0), 0);

                while (minHeap.Count > 0)
                {
                    (var dest, var cost) = minHeap.Dequeue();

                    if (visited.Contains(dest))
                    {
                        continue;
                    }

                    visited.Add(dest);
                    if (visited.Count == n)
                    {
                        return cost;
                    }

                    foreach (var edge in map[dest])
                    {
                        int v = edge.Item1;
                        int t = edge.Item2;

                        if (!visited.Contains(v))
                        {
                            minHeap.Enqueue((v, t + cost), t + cost);
                        }
                    }
                }

                return -1;
            }
        }

    }
}
