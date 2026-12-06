    using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0128
    {
        public class Solution
        {
            public int LongestConsecutive(int[] nums)
            {
                HashSet<int> set = new(nums);
                int maxCount = 0;
                Queue<int> queue = new();

                while (set.Count > 0)
                {
                    var node = set.First();
                    int count = 0;
                    queue.Enqueue(node);

                    while (queue.Count > 0)
                    {
                        var element = queue.Dequeue();

                        if (set.Contains(element))
                        {
                            count++;
                            set.Remove(element);
                            queue.Enqueue(element - 1);
                            queue.Enqueue(element + 1);
                        }
                    }

                    maxCount = Math.Max(maxCount, count);

                }

                return maxCount;
            }
        }

    }
}
