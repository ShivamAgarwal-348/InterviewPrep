using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0347_2
    {
        public class Solution
        {
            public int[] TopKFrequent(int[] nums, int k)
            {
                int[] counts = new int[2001];
                List<int>[] ranks = new List<int>[2001];
                int[] res = new int[k];

                foreach (var num in nums)
                {
                    counts[num + 1000]++;
                }

                for (int i = 0; i < 2001; i++)
                {
                    ranks[i] = new();
                }


                for (int i = 0; i < 2001; i++)
                {
                    ranks[counts[i]].Add(i - 1000);
                }

                for (int i = 2000; i >= 0; i--)
                {
                    foreach (var item in ranks[i])
                    {
                        res[--k] = item;
                    }

                    if (k == 0)
                    {
                        return res;
                    }
                }

                return res;
            }
        }

    }
}
