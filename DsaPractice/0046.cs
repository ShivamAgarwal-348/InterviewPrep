using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Text;

namespace DsaPractice
{
    internal class _0046
    {
        public class Solution
        {
            public List<List<int>> Permute(int[] nums)
            {
                HashSet<int> set = new HashSet<int>();
                List<List<int>> result = new();
                List<int> list = new();
                DFS(nums, set, result, list);
                return result;
            }

            public void DFS(int[] nums, HashSet<int> set, List<List<int>> result, List<int> list)
            {
                if (list.Count == nums.Length)
                {
                    result.Add(new List<int>(list));
                    return;
                }

                foreach (var num in nums)
                {
                    if (set.Contains(num))
                        continue;

                    list.Add(num);
                    set.Add(num);
                    DFS(nums, set, result, list);
                    set.Remove(num);
                    list.RemoveAt(list.Count - 1);
                }
            }
        }

    }
}
