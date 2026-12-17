using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0994
    {
        public class Solution
        {
            public List<(int, int)> directions = new List<(int, int)>()
            {
                (1, 0), (0, 1), (-1, 0), (0, -1)
            };

            public int OrangesRotting(int[][] grid)
            {
                Queue<(int, int)> queue = new();
                int rows = grid.Length;
                int cols = grid[0].Length;
                HashSet<(int, int)> freshFruits = new();


                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        if (grid[i][j] == 1)
                        {
                            freshFruits.Add((i, j));
                        }
                        else if (grid[i][j] == 2)
                        {
                            queue.Enqueue((i, j));
                        }
                    }
                }

                return BFS(rows, cols, queue, freshFruits);
            }

            public int BFS(int rows, int cols, Queue<(int, int)> queue, HashSet<(int, int)> freshFruits)
            {
                int iterations = 0;

                while (queue.Count > 0)
                {
                    int count = queue.Count;
                    bool rotted = false;

                    for (int i = 0; i < count; i++)
                    {
                        (var x, var y) = queue.Dequeue();

                        foreach (var direction in directions)
                        {
                            int updatedX = x + direction.Item1;
                            int updatedY = y + direction.Item2;

                            if (updatedX >= 0 && updatedY >= 0 && updatedX < rows && updatedY < cols && freshFruits.Contains((updatedX, updatedY)))
                            {
                                freshFruits.Remove((updatedX, updatedY));
                                queue.Enqueue((updatedX, updatedY));
                                rotted = true;
                            }
                        }
                    }

                    if (rotted)
                    {
                        iterations++;
                    }
                }

                return freshFruits.Count == 0 ? iterations : -1;
            }
        }

    }
}
