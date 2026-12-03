using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0091
    {
        public class Solution
        {
            public int NumDecodings(string s)
            {
                int[] decodingsCount = new int[s.Length + 1];

                decodingsCount[0] = 1;
                decodingsCount[1] = 1;

                if (s[0] == '0')
                {
                    return 0;
                }

                for (int i = 2; i < decodingsCount.Length; i++)
                {
                    int j = i - 1;

                    if (s[j] != '0' && (s[j-1] == '1' || (s[j - 1] == '2' && int.Parse(s[j].ToString()) < 7)))
                    {
                        decodingsCount[i] = decodingsCount[i - 1] + decodingsCount[i - 2];
                    }
                    else if(s[j] == '0' && (s[j - 1] == '1' || s[j - 1] == '2'))
                    {
                        decodingsCount[i] = decodingsCount[i - 2];
                    }
                    else if (s[j] != '0')
                    {
                        decodingsCount[i] = decodingsCount[i - 1];
                    }
                    else
                    {
                        return 0;
                    }
                }

                return decodingsCount[s.Length];
            }

            public int NumDecodingsRecursion(string s)
            {
                int i = s.Length - 1;
                if (s[0] == '0')
                {
                    return 0;
                }

                return Recursion(s, s.Length - 1);
            }

            public int Recursion(string s, int index)
            {
                if (index <= 0)
                {
                    return 1;
                }

                if (s[index] == '0' && (s[index - 1] == '1' || s[index - 1] == '2'))
                {
                    return Recursion(s, index - 2);
                }
                else if (s[index - 1] == '1' || (s[index - 1] == '2' && int.Parse(s[index].ToString()) < 7))
                {
                    return Recursion(s, index - 2) + Recursion(s, index - 1); ;
                }
                else if (s[index] != '0')
                {
                    return Recursion(s, index - 1);
                }
                else
                {
                    return 0;
                }

            }

            public int NumDecodingsRecursionMemoised(string s)
            {
                int i = s.Length - 1;
                int?[] cache = new int?[s.Length];
                if (s[0] == '0')
                {
                    return 0;
                }

                return RecursionMemoised(s, s.Length - 1, cache);
            }

            public int RecursionMemoised(string s, int index, int?[] cache)
            {
                if (index <= 0)
                {
                    return 1;
                }

                if (cache[index].HasValue)
                {
                    return cache[index].Value;
                }

                if (s[index] == '0' && (s[index - 1] == '1' || s[index - 1] == '2'))
                {
                    cache[index] = RecursionMemoised(s, index - 2, cache);
                }
                else if (s[index - 1] == '1' || (s[index - 1] == '2' && int.Parse(s[index].ToString()) < 7))
                {
                    cache[index] = RecursionMemoised(s, index - 2, cache) + RecursionMemoised(s, index - 1, cache); ;
                }
                else if (s[index] != '0')
                {
                    cache[index] = RecursionMemoised(s, index - 1, cache);
                }
                else
                {
                    cache[index] = 0;
                }

                return cache[index].Value;
            }

            public int NumDecodingsTwoVariables(string s)
            {
                if (s[0] == '0')
                {
                    return 0;
                }

                int decodingsCount1Before = 1;
                int decodingsCount2Before = 1;
                int currentvalue;

                for (int index = 1; index < s.Length; index++)
                {
                    if (s[index] == '0' && (s[index - 1] == '1' || s[index - 1] == '2'))
                    {
                        currentvalue = decodingsCount2Before;
                    }
                    else if (s[index - 1] == '1' || (s[index - 1] == '2' && int.Parse(s[index].ToString()) < 7))
                    {
                        currentvalue = decodingsCount2Before + decodingsCount1Before;
                    }
                    else if (s[index] != '0')
                    {
                        currentvalue = decodingsCount1Before;
                    }
                    else
                    {
                        return 0;
                    }

                    decodingsCount2Before = decodingsCount1Before;
                    decodingsCount1Before = currentvalue;
                }

                return decodingsCount1Before;
            }
        }

    }
}
