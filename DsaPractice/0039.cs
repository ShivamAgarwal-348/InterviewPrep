using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0039
    {
        public class Solution
        {
            public List<List<int>> CombinationSum(int[] nums, int target)
            {
                List<List<int>> result = new();
                List<int> space = new();

                DFS(nums, target, 0, result, space, 0);
                return result;
            }

            public void DFS(int[] nums, int target, int index, List<List<int>> result, List<int> space, int sum)
            {
                if (sum > target)
                {
                    return;
                }

                if (sum == target)
                {
                    result.Add(new(space));
                    return;
                }

                for (int i = index; i < nums.Length; i++)
                {
                    space.Add(nums[i]);
                    DFS(nums, target, i, result, space, sum + nums[i]);
                    space.RemoveAt(space.Count - 1);

                }
            }
        }

    }
}
