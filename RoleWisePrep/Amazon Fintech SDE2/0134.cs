using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0134
    {
        public class Solution
        {
            public int CanCompleteCircuit(int[] gas, int[] cost)
            {
                int n = gas.Length;
                int[] differences = new int[n * 2];

                for (int i = 0; i < n; i++)
                {
                    int difference = gas[i] - cost[i];
                    differences[i] = difference;
                    differences[i + n] = difference;
                }

                int l = 0;
                int r = 0;
                int sum = 0;

                while (r < 2*n)
                {
                    sum += differences[r++];

                    while (sum < 0)
                    {
                        sum -= differences[l++];
                    }

                    if (r - l == n)
                    {
                        return l;
                    }
                }

                return -1;
            }
        }

    }
}
