using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0402
    {
        public class Solution
        {
            public string RemoveKdigits(string num, int k)
            {
                Stack<int> stack = new();
                int removals = 0;

                for (int i = 0; i < num.Length; i++)
                {
                    int currentElement = num[i] - '0';

                    while (stack.Count > 0)
                    {
                        int previousElement = stack.Peek();

                        if (removals < k && currentElement < previousElement)
                        {
                            stack.Pop();
                            removals++;
                        }
                        else
                        {
                            break;
                        }
                    }

                    if (stack.Count == 0 && currentElement == 0)
                    {
                        continue;
                    }

                    stack.Push(currentElement);
                }

                while (removals < k && stack.Count > 0)
                {
                    stack.Pop();
                    removals++;
                }

                StringBuilder str = new();

                while (stack.Count > 0)
                {
                    str.Append(stack.Pop());
                }

                var res = str.ToString();

                if (res == string.Empty)
                {
                    res = "0";
                }

                var a = res.Reverse();
                res = string.Join("", a);

                return res;
            }
        }
    }
}
