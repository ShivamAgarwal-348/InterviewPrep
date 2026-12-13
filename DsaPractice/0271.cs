using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0271
    {
        public class Solution
        {

            public string Encode(IList<string> strs)
            {
                StringBuilder encodedString = new();

                foreach (var s in strs)
                {
                    int count = s.Length;
                    encodedString.Append(count.ToString() + '*' + s);   
                }

                return encodedString.ToString();
            }

            public List<string> Decode(string s)
            {
                List<string> res = new();
                int i = 0;

                while (i < s.Length)
                {
                    int j = i;

                    while (s[j] != '*')
                    {
                        j++;
                    }

                    int count = int.Parse(s.AsSpan(i, j - i));

                    res.Add(s.AsSpan(j + 1, count).ToString());

                    i = j + 1 + count;

                }

                return res;
            }
        }

    }
}
