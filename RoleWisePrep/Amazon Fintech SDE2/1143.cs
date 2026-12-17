using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _1143
    {
        public class Solution
        {
            public int LongestCommonSubsequence(string text1, string text2)
            {
                int[] previousRow = new int[text1.Length + 1];

                for (int i = text2.Length - 1; i >= 0; i--)
                {
                    int[] currentRow = new int[text1.Length + 1];

                    for (int j = text1.Length - 1; j >= 0; j--)
                    {
                        if (text1[j] == text2[i])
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
