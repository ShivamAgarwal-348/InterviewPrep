using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0567
    {
        public class Solution
        {
            public bool CheckInclusion(string s1, string s2)
            {
                int[] charCounts = new int[26];
                int mismatchCount = 0;

                foreach (var s in s1)
                {
                    int number = s - 'a';

                    if (charCounts[number]++ == 0)
                    {
                        mismatchCount++;
                    }
                }

                int l = 0;
                int r = 0;
                int n = s1.Length;

                while (r < s2.Length)
                {
                    if (r - l >= n)
                    {
                        int number = s2[l++] - 'a';
                        if (charCounts[number] == 0)
                        {
                            mismatchCount++;
                        }
                        else if (charCounts[number] == -1)
                        {
                            mismatchCount--;
                        }

                        charCounts[number]++;
                    }

                    int numberR = s2[r++] - 'a';
                    if (charCounts[numberR] == 0)
                    {
                        mismatchCount++;
                    }
                    else if (charCounts[numberR] == 1)
                    {
                        mismatchCount--;
                    }

                    charCounts[numberR]--;

                    if (mismatchCount == 0)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

    }
}
