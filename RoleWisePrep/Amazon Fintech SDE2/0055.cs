using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0055
    {
        public class Solution
        {
            public bool CanJump(int[] nums)
            {
                int n = nums.Length;
                bool[] dp = new bool[n];

                dp[0] = true;

                for (int i = 1; i < n; i++)
                {
                    for (int j = i - 1; j >= 0; j--)
                    {
                        if (dp[j] && i - j <= nums[j])
                        {
                            dp[i] = true;
                            break;
                        }
                    }
                }

                return dp[n - 1];
            }

            public class Solution1
            {
                public bool CanJump(int[] nums)
                {
                    int n = nums.Length;
                    int j = 1;

                    for (int i = 0; i < n - 1; i++)
                    {
                        if (i >= j)
                        {
                            return false;
                        }

                        int reachable = i + nums[i];

                        while (j <= reachable)
                        {
                            j++;
                            if (j >= n - 1)
                            {
                                return true;
                            }
                        }
                    }

                    return false;
                }
            }

        }

    }
}
