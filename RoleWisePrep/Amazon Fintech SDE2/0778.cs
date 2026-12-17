using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0778
    {
        public class Solution
        {
            List<(int, int)> directions = new()
            {
                (1, 0),
                (-1, 0),
                (0, 1),
                (0, -1)
            };

            public int SwimInWater(int[][] grid)
            {
                PriorityQueue<(int, int, int), int> minHeap = new();
                HashSet<(int, int)> visited = new(); 
                int rows = grid.Length;
                int cols = grid[0].Length;

                minHeap.Enqueue((0, 0, 0), 0);

                return BFS(grid, rows, cols, minHeap, visited);
            }

            public int BFS(int[][] grid, int rows, int cols, PriorityQueue<(int, int, int), int> minHeap, HashSet<(int, int)> visited)
            {
                while (minHeap.Count > 0)
                {
                    (var x, var y, var cost) = minHeap.Dequeue();

                    if (visited.Contains((x, y)))
                    {
                        continue;
                    }

                    visited.Add((x, y));

                    if (x == rows - 1 && y == cols - 1)
                    {
                        return cost;
                    }

                    foreach (var direction in directions)
                    {
                        var xUpdated = x + direction.Item1;
                        var yUpdated = y + direction.Item2;

                        if (xUpdated >= 0 && yUpdated >= 0 && xUpdated < rows && yUpdated < cols)
                        {
                            if (visited.Contains((xUpdated, yUpdated)))
                            {
                                continue;
                            }

                            var costUpdated = Math.Max(cost, Math.Max(grid[x][y], grid[xUpdated][yUpdated]));
                            minHeap.Enqueue((xUpdated, yUpdated, costUpdated), costUpdated);
                        }

                    }
                }

                return -1;
            }
        }
    }
}
