using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0207
    {
        public class Solution
        {
            public bool CanFinish(int numCourses, int[][] prerequisites)
            {
                Dictionary<int, HashSet<int>> map = new();
                Queue<int> queue = new();
                HashSet<int> visited = new();

                for (int i = 0; i < numCourses; i++)
                {
                    map[i] = new();
                }

                foreach (var prerequisite in prerequisites)
                {
                    map[prerequisite[0]].Add(prerequisite[1]);
                }

                foreach (var pair in map)
                {
                    if (pair.Value.Count == 0)
                    {
                        queue.Enqueue(pair.Key);
                    }
                }

                while (queue.Count > 0)
                {
                    var element = queue.Dequeue();

                    if (!map.ContainsKey(element))
                    {
                        continue;
                    }

                    map.Remove(element);

                    foreach (var key in map.Keys)
                    {
                        map[key].Remove(element);

                        if (map[key].Count == 0)
                        {
                            queue.Enqueue(key);
                            map.Remove(element);
                        }

                    }
                }

                return map.Count == 0;

            }
        }
    }
}
