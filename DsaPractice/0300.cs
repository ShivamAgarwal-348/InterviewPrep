using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0300
    {
        public class Solution
        {
            public int LengthOfLIS(int[] nums)
            {
                int[,] counts = new int[nums.Length, 2];
                int maxCount = 1;

                counts[0, 0] = nums[0];
                counts[0, 1] = 1;

                for (int i = 1; i < nums.Length; i++)
                {
                    int count = 1;

                    for (int j = 0; j < i; j++)
                    {
                        if (counts[j, 0] < nums[i])
                        {
                            count = Math.Max(count, 1 + counts[j, 1]);
                        }
                    }

                    counts[i, 0] = nums[i];
                    counts[i, 1] = count;
                    maxCount = Math.Max(count, maxCount);
                }

                return maxCount;
            }

            public int LengthOfLISRecursion(int[] nums)
            {
                int maxCount = 1;

                for (int i = 0; i < nums.Length; i++)
                {
                    maxCount = Math.Max(maxCount, Recursion(nums, i, nums[i]));
                }

                return maxCount;
            }

            public int Recursion(int[] nums, int index, int n)
            {
                if (index == -1)
                {
                    return 1;
                }

                if (nums[index] >= n)
                {
                    return Recursion(nums, index - 1, n);
                }
                else
                {
                    return Math.Max(Recursion(nums, index - 1, n), Recursion(nums, index - 1, nums[index]) + 1);
                }
            }

            public int LengthOfLISMemoised(int[] nums)
            {
                int maxCount = 1;
                int?[] cache = new int?[nums.Length];

                for (int i = 0; i < nums.Length; i++)
                {
                    maxCount = Math.Max(maxCount, RecursionMemoised(nums, i, nums[i], cache));
                }

                return maxCount;
            }

            public int RecursionMemoised(int[] nums, int index, int n, int?[] cache)
            {
                if (index == -1)
                {
                    return 1;
                }

                if (!cache[index].HasValue)
                {
                    cache[index] = RecursionMemoised(nums, index - 1, nums[index], cache);
                }

                if (nums[index] >= n)
                {
                    return RecursionMemoised(nums, index - 1, n, cache);
                }
                else
                {
                    return Math.Max(RecursionMemoised(nums, index - 1, n, cache),
                                    cache[index].Value + 1);
                }
            }
        }

    }
}
