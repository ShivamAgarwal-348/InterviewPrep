using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0347
    {
        public class Solution
        {
            public int[] TopKFrequent(int[] nums, int k)
            {
                int[,] arr = new int[2001, 2];
                PriorityQueue<int, int> minHeap = new();
                int[] ans = new int[k];


                foreach (var num in nums)
                {
                    arr[num + 1000, 0]++;
                    arr[num + 1000, 1] = num;
                }

                for (int i = 0; i < 2001; i++)
                {
                    minHeap.Enqueue(arr[i, 1], -arr[i, 0]);
                }

                for (int i = 0; i < k; i++)
                {
                    ans[i] = minHeap.Dequeue();
                }

                return ans;
            }
        }
    }
}
