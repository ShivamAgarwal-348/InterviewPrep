using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0091_2
    {
        public class Solution
        {
            public int NumDecodings(string s)
            {
                int num2ValsBefore = 1;
                int num1ValBefore = 1;

                if (s[0] == '0')
                {
                    return 0;
                }

                for (int i = 1; i < s.Length; i++)
                {
                    int currentNums = 0;
                    var currentChar = s[i];
                    var previousChar = s[i - 1];

                    if (currentChar == '0' && (previousChar != '1' && previousChar != '2'))
                    {
                        return 0;
                    }
                    else if (currentChar == '0')
                    {
                        currentNums = num2ValsBefore;
                    }
                    else if (previousChar == '1' || (previousChar == '2' && int.Parse(currentChar.ToString()) < 7))
                    {
                        currentNums = num1ValBefore + num2ValsBefore;
                    }
                    else
                    {
                        currentNums = num1ValBefore;
                    }

                    num2ValsBefore = num1ValBefore;
                    num1ValBefore = currentNums;
                }

                return num1ValBefore;
            }
        }

    }
}
