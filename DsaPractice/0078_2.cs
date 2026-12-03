using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0078_2
    {
        public class Solution
        {
            public List<List<int>> Subsets(int[] nums)
            {
                var result = new List<List<int>>();
                List<int> stack = new();

                DFS(nums, 0, stack, result);
                return result;
            }

            public void DFS(int[] nums, int index, List<int> stack, List<List<int>> result)
            {
                if (index == nums.Length)
                {
                    result.Add(new List<int>(stack));
                    return;
                }

                stack.Add(nums[index]);
                DFS(nums, index + 1, stack, result);
                stack.RemoveAt(stack.Count - 1);

                DFS(nums, index + 1, stack, result);
            }
        }

    }
}
