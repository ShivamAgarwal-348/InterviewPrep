using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0684
    {
        public class Solution
        {
            public int[] FindRedundantConnection(int[][] edges)
            {
                Dictionary<int, List<int>> adjList = new();
                int[] ans = new int[2];
                
                for (int i = 1; i <= edges.Length; i++)
                {
                    adjList[i] = new();
                }

                for (int i = 0; i < edges.Length; i++)
                {
                    if (BFS(adjList, edges[i][0], edges[i][1]))
                    {
                        ans = edges[i];
                    }

                    adjList[edges[i][0]].Add(edges[i][1]);
                    adjList[edges[i][1]].Add(edges[i][0]);
                }

                return ans;
            }

            public bool BFS(Dictionary<int, List<int>> adjList, int a, int b)
            {
                Queue<int> queue = new();
                HashSet<int> visited = new();
                queue.Enqueue(a);

                while (queue.Count > 0)
                {
                    var node = queue.Dequeue();
                    visited.Add(node);

                    if (node == b)
                    {
                        return true;
                    }

                    foreach (var item in adjList[node])
                    {
                        if (visited.Contains(item))
                        {
                            continue;
                        }
                        queue.Enqueue(item);
                    }
                }

                return false;
            }

            public int[] FindRedundantConnectionUnion(int[][] edges)
            {
                int n = edges.Length;
                int[] root = new int[n + 1];
                int[] rank = new int[n + 1];

                for (int i = 1; i <= n; i++)
                {
                    root[i] = i;
                }

                foreach (var edge in edges)
                {
                    int a = edge[0];
                    int b = edge[1];

                    int rootA = FindRoot(root, a);
                    int rootB = FindRoot(root, b);

                    if (rootA == rootB)
                    {
                        return edge;
                    }
                    
                    if (rank[rootA] < rank[rootB])
                    {
                        root[rootB] = root[rootA];
                    }
                    else if (rank[rootA] > rank[rootB])
                    {
                        root[rootA] = root[rootB];
                    }
                    else
                    {
                        root[rootA] = root[rootB];
                        rank[rootA]++;
                    }
                }

                return edges[0];
            }

            public int FindRoot(int[] root, int a)
            {
                while (root[a] != a)
                {
                    a = root[a]; 
                }

                return a;
            }
        }

    }
}
