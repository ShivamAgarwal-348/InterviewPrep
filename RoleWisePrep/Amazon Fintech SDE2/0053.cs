using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0053
    {
        public class Solution
        {
            public int MaxSubArray(int[] nums)
            {
                int sum = 0;
                int maxSum = int.MinValue;

                foreach (var num in nums)
                {
                    sum += num;
                    sum = Math.Max(sum, num);

                    maxSum = Math.Max(sum, maxSum);
                }

                return maxSum;
            }
        }

    }
}
