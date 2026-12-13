using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0078_3
    {
        public class Solution
        {
            public List<List<int>> Subsets(int[] nums)
            {
                List<List<int>> result = new();
                DFS(nums, result, new List<int>(), 0);
                return result;
            }

            public void DFS(int[] nums, List<List<int>> result, List<int> stack, int index)
            {
                if (index == nums.Length)
                {
                    result.Add(new List<int>(stack));
                    return;
                }

                stack.Add(nums[index]);
                DFS(nums, result, stack, index + 1);
                stack.RemoveAt(stack.Count - 1);

                DFS(nums, result, stack, index + 1);
            }
        }

    }
}
