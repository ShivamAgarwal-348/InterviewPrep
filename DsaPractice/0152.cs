using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Schema;

namespace DsaPractice
{
    internal class _0152
    {
        public class Solution
        {
            public int MaxProduct1(int[] nums)
            {
                int n = nums.Length;
                int[,] products = new int[n, 2];
                int maxProduct = int.MinValue;

                for (int i = 0; i < n; i++)
                {
                    if (i == 0)
                    {
                        products[i, 0] = nums[i];
                        products[i, 1] = nums[i];

                        maxProduct = Math.Max(maxProduct, products[i, 0]);
                        continue;
                    }

                    int self = nums[i];
                    int product1 = products[i - 1, 0] * self;
                    int product2 = products[i - 1, 1] * self;

                    products[i, 0] = Math.Max(self, Math.Max(product1, product2));
                    products[i, 1] = Math.Min(self, Math.Min(product1, product2));

                    maxProduct = Math.Max(maxProduct, products[i, 0]);
                }

                return maxProduct;
            }

            // 1. Two variables
            public int MaxProduct(int[] nums)
            {
                int maxVal = nums[0];
                int minVal = nums[0];
                int maxProduct = nums[0];

                for (int i = 1; i < nums.Length; i++)
                {
                    int self = nums[i];
                    int updatedMaxVal = maxVal * self;
                    int updatedMinVal = minVal * self;

                    maxVal = Math.Max(Math.Max(self, updatedMaxVal), updatedMinVal);
                    minVal = Math.Min(Math.Min(self, updatedMaxVal), updatedMinVal);

                    maxProduct = Math.Max(maxProduct, maxVal);
                }

                return maxProduct;
            }

            // 2. Plain recursion
            public int MaxProductRecursion(int[] nums)
            {
                return ExtremesEndingAt(nums, nums.Length - 1).maxProduct;
            }

            public (int largest, int smallest, int maxProduct) ExtremesEndingAt(int[] nums, int index)
            {
                int self = nums[index];

                if (index == 0)
                {
                    return (self, self, self);
                }

                var previous = ExtremesEndingAt(nums, index - 1);

                int updatedLargest = previous.largest * self;
                int updatedSmallest = previous.smallest * self;

                previous.largest = Math.Max(Math.Max(self, updatedLargest), updatedSmallest);
                previous.smallest = Math.Min(Math.Min(self, updatedLargest), updatedSmallest);

                previous.maxProduct = Math.Max(previous.maxProduct, previous.largest);

                return previous;
            }

            // 3. Memoised
            public int MaxProductMemoised(int[] nums)
            {

            }

            public (int largest, int smallest) ExtremesEndingAtMemoised(int[] nums, int index, (int largest, int smallest)?[] cache)
            {

            }
        }

    }
}
