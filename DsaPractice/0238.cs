using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0238
    {
        public class Solution
        {
            public int[] ProductExceptSelf(int[] nums)
            {
                long product = 1;
                int[] output = new int[nums.Length];

                bool containsZero = false;

                foreach (var num in nums)
                {
                    if (num == 0 && containsZero)
                    {
                        return output;
                    }
                    else if (num == 0)
                    {
                        containsZero = true;
                        continue;
                    }

                    product *= num;
                }

                for (int i = 0; i < output.Length; i++)
                {
                    if (containsZero)
                    {
                        if (nums[i] == 0)
                        {
                            output[i] = (int)product;
                        }

                        continue;
                    }

                    output[i] = (int)(product / nums[i]);
                }

                return output;
            }

            public int[] ProductExceptSelfNonDivision(int[] nums)
            {
                int[] output = new int[nums.Length];
                Array.Fill(output, 1);
                int prefixProduct = 1;
                int postfixProduct = 1;

                for (int i = 1; i < nums.Length; i++)
                {
                    prefixProduct *= nums[i - 1];
                    output[i] *= prefixProduct;

                    postfixProduct *= nums[nums.Length - i];
                    output[nums.Length - 1 - i] *= postfixProduct;
                }

                return output;
            }
        }

    }
}
