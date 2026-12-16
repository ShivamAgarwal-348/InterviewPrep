using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0056
    {
        public class Solution
        {
            public int[][] Merge(int[][] intervals)
            {
                Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));
                List<int[]> res = new List<int[]>();

                int start = -1;
                int end = -1;

                foreach (var interval in intervals)
                {
                    if (start == -1 && end == -1)
                    {
                        start = interval[0];
                        end = interval[1];
                    }

                    if (start == interval[0])
                    {
                        end = int.Max(end, interval[1]);
                    }
                    else if (interval[0] <= end)
                    {
                        end = int.Max(end, interval[1]);
                    }
                    else
                    {
                        res.Add(new int[] { start, end });
                        start = interval[0];
                        end = interval[1];
                    }
                }

                if (start != -1 && end != -1)
                {
                    res.Add(new int[] { start, end });
                }

                return res.ToArray();
            }
        }

    }
}
