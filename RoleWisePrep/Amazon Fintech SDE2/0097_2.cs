using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0097_2
    {
        public class Solution
        {
            public bool IsInterleave(string s1, string s2, string s3)
            {
                int m = s1.Length;
                int n = s2.Length;
                bool[,] dp = new bool[m + 1, n + 1];
                dp[m, n] = true;

                if (m + n != s3.Length)
                {
                    return false;
                }

                for (int i = m; i >= 0; i--)
                {
                    for (int j = n; j >= 0; j--)
                    {
                        if (i < m)
                        {
                            if (s3[i + j] == s1[i] && dp[i + 1, j])
                            {
                                dp[i, j] = true;
                                continue;
                            }

                            
                        }

                        if(j < n)
                        {
                            if (s3[i + j] == s2[j] && dp[i, j + 1])
                            {
                                dp[i, j] = true;
                                continue;
                            }
                        }
                    }
                }

                return dp[0, 0];
            }
        }

        public class Solution1
        {
            public bool IsInterleave(string s1, string s2, string s3)
            {
                int m = s1.Length;
                int n = s2.Length;
                bool[] previousRow = new bool[n + 1];

                if (m + n != s3.Length)
                {
                    return false;
                }

                for (int i = m; i >= 0; i--)
                {
                    bool[] currentRow = new bool[n + 1];

                    if (i == m)
                    {
                        currentRow[n] = true;
                    }

                    for (int j = n; j >= 0; j--)
                    {
                        if (j < n)
                        {
                            if (s3[i + j] == s2[j] && currentRow[j + 1])
                            {
                                currentRow[j] = true;
                                continue;
                            }
                        }

                        if (i < m)
                        {
                            if (s3[i + j] == s1[i] && previousRow[j])
                            {
                                currentRow[j] = true;
                                continue;
                            }
                        }
                    }

                    previousRow = currentRow;
                }

                return previousRow[0];
            }
        }

    }
}
