using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0763
    {
        public class Solution
        {
            public List<int> PartitionLabels(string s)
            {
                int[] lastAppearance = new int[26];
                List<int> res = new();

                for (int i = 0; i < s.Length; i++)
                {
                    lastAppearance[s[i] - 'a'] = i;
                }

                int prevCount = -1;

                int lastCount = -1;

                for (int i = 0; i < s.Length; i++)
                {
                    if (i > lastCount)
                    {
                        lastCount = lastAppearance[s[i] - 'a'];
                    }
                    if (lastCount == i)
                    {
                        res.Add(lastCount - prevCount);
                        prevCount = lastCount;
                    }

                    lastCount = Math.Max(lastCount, lastAppearance[s[i] - 'a']);
                }

                return res;
            }
        }

    }
}
