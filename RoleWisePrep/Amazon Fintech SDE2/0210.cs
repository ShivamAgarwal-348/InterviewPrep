using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0210
    {
        public class Solution
        {
            public int[] FindOrder(int numCourses, int[][] prerequisites)
            {
                Dictionary<int, List<int>> adjList = new();
                int[] prerequisiteCount = new int[numCourses];
                List<int> solution = new();
                Queue<int> queue = new();

                foreach (var prerequisite in prerequisites)
                {
                    if (!adjList.ContainsKey(prerequisite[1]))
                    {
                        adjList[prerequisite[1]] = new();
                    }

                    prerequisiteCount[prerequisite[0]]++;
                    adjList[prerequisite[1]].Add(prerequisite[0]);
                }

                for (int i = 0; i < numCourses; i++)
                {
                    if (prerequisiteCount[i] == 0)
                    {
                        queue.Enqueue(i);
                    }
                }

                while (queue.Count > 0)
                {
                    var prerequisite = queue.Dequeue();

                    solution.Add(prerequisite);

                    if (!adjList.ContainsKey(prerequisite))
                    {
                        continue;
                    }

                    var list = adjList[prerequisite];

                    foreach (var course in list)
                    {
                        prerequisiteCount[course]--;

                        if (prerequisiteCount[course] == 0)
                        {
                            queue.Enqueue(course);
                        }
                    }
                }

                if (solution.Count < numCourses)
                {
                    return new int[0];
                }

                return solution.ToArray();
            }
        }

    }
}
