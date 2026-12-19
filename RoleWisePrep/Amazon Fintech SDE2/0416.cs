using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0416
    {
        public class Solution
        {
            public bool CanPartition(int[] nums)
            {
                int sum = nums.Sum();

                if (sum % 2 == 1)
                {
                    return false;
                }
                else
                {
                    sum /= 2;
                }

                Array.Sort(nums);

                int[,] knapsack = new int[nums.Length, sum + 1];

                for (int i = 0; i < nums.Length; i++)
                {
                    for (int j = 1; j <= sum; j++)
                    {
                        int currentElement = nums[i];

                        if (i == 0)
                        {
                            if (currentElement <= j)
                            {
                                knapsack[i, j] = currentElement;
                            }
                            if (knapsack[i, j] == sum)
                            {
                                return true;
                            }
                            continue;
                        }

                        int previousElement = knapsack[i - 1, j];
                        int currentBest = 0;

                        if (j - currentElement >= 0)
                        {
                            currentBest = currentElement + knapsack[i - 1, j - currentElement];
                        }


                        knapsack[i, j] = Math.Max(previousElement, currentBest);

                        if (knapsack[i, j] == sum)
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
