using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0139
    {
        public class Solution
        {
            public bool WordBreak(string s, List<string> wordDict)
            {
                return Recursion(s, wordDict, s.Length);
            }

            public bool Recursion(string s, List<string> wordDict, int index)
            {
                if (index == 0)
                {
                    return true;
                }

                bool ans = false;

                foreach (var word in wordDict)
                {
                    int n = word.Length;

                    if (n > index)
                    {
                        continue;
                    }

                    if (s.AsSpan(0, index).EndsWith(word))
                    {
                        ans = ans || Recursion(s, wordDict, index - n);
                        if (ans)
                        {
                            return ans;
                        }
                    }
                }

                return ans;
            }

            public bool WordBreak(string s, List<string> wordDict)
            {
                bool?[] CanBreak = new bool?[s.Length + 1];
                CanBreak[0] = true;

                return RecursionMemoised(s, wordDict, CanBreak, s.Length);
            }

            public bool RecursionMemoised(string s, List<string> wordDict, bool?[] CanBreak, int index)
            {
                if (CanBreak[index].HasValue)
                {
                    return CanBreak[index].Value;
                }

                foreach (var word in wordDict)
                {
                    int n = word.Length;
                    bool ans = false;

                    if (n > index)
                    {
                        continue;
                    }

                    if (s.AsSpan(0, index).EndsWith(word))
                    {
                        ans = RecursionMemoised(s, wordDict, CanBreak, index - n);
                        if (ans)
                        {
                            return true;
                        }
                    }
                }

                CanBreak[index] = false;
                return false;
            }

            public bool WordBreak(string s, List<string> wordDict)
            {
                bool[] CanBreak = new bool[s.Length + 1];
                CanBreak[0] = true;

                for (int i = 1; i <= s.Length; i++)
                {
                    foreach (var word in wordDict)
                    {
                        int n = word.Length;

                        if (n > i)
                        {
                            continue;
                        }

                        if (s.AsSpan(0, i).EndsWith(word))
                        {
                            CanBreak[i] = CanBreak[i - n];
                            if (CanBreak[i])
                            {
                                break;
                            }
                        }
                    }
                }

                return CanBreak[s.Length];
            }            
        }

    }
}
