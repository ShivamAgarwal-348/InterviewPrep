using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0198_2
    {
        public class Solution
        {
            public int Rob(int[] nums)
            {
                int amountRobbed1HouseBefore = 0;
                int amountRobbed2HouseBefore = 0;

                foreach (var num in nums)
                {
                    int currentValue = Math.Max(amountRobbed1HouseBefore, amountRobbed2HouseBefore + num);
                    amountRobbed2HouseBefore = amountRobbed1HouseBefore;
                    amountRobbed1HouseBefore = currentValue;
                }

                return amountRobbed1HouseBefore;
            }
        }

    }
}
