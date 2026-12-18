using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _1143_2
    {
        public class Solution
        {
            public int LongestCommonSubsequence(string text1, string text2)
            {
                int m = text1.Length;
                int n = text2.Length;
                int[,] dp = new int[m + 1, n + 1];

                for (int i = m - 1; i >= 0; i--)
                {
                    for (int j = n - 1; j >= 0; j--)
                    {
                        if (text1[i] == text2[j])
                        {
                            dp[i, j] = 1 + dp[i + 1, j + 1];
                        }
                        else
                        {
                            dp[i, j] = Math.Max(dp[i + 1, j], dp[i, j + 1]);

                        }
                    }
                }

                return dp[0, 0];
            }

            public class Solution1
            {
                public int LongestCommonSubsequence(string text1, string text2)
                {
                    int m = text1.Length;
                    int n = text2.Length;
                    int[] previousRow = new int[n + 1];

                    for (int i = m - 1; i >= 0; i--)
                    {
                        int[] currentRow = new int[n + 1];

                        for (int j = n - 1; j >= 0; j--)
                        {
                            if (text1[i] == text2[j])
                            {
                                currentRow[j] = 1 + previousRow[j + 1];
                            }
                            else
                            {
                                currentRow[j] = Math.Max(currentRow[j + 1], previousRow[j]);

                            }
                        }

                        previousRow = currentRow;
                    }

                    return previousRow[0];
                }
            }
        }

    }
}
