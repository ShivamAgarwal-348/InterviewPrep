using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0322_2
    {
        public class Solution
        {
            public int CoinChange(int[] coins, int amount)
            {
                int[] fewestCoins = new int[amount + 1];
                Array.Fill(fewestCoins, amount + 1);
                fewestCoins[0] = 0;

                for (int i = 1; i <= amount; i++)
                {
                    foreach (var coin in coins)
                    {
                        if (coin > i)
                        {
                            continue;
                        }

                        fewestCoins[i] = Math.Min(fewestCoins[i], fewestCoins[i - coin] + 1);
                    }
                }

                return fewestCoins[amount] == amount + 1 ? -1 : fewestCoins[amount];
            }
        }

    }
}
