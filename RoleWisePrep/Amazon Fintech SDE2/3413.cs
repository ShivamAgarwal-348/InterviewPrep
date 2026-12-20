using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _3413
    {
        public class Solution
        {
            public long MaximumCoins(int[][] coins, int k)
            {
                Dictionary<int, int[]> startMap = new();
                Dictionary<int, int[]> endMap = new();
                Queue<(int, int)> queue = new();

                int[] numberOfBagsForCoins = new int[1001];
                long maxAns = 0;

                foreach (var coin in coins)
                {
                    startMap[coin[0]] = coin;
                    endMap[coin[1]] = coin;
                }

                foreach (var coin in coins)
                {
                    if (startMap.ContainsKey(coin[0]))
                    {
                        queue.Enqueue((coin[0] - 1, coin[1] + 1));
                    }

                    while (queue.Count > 0)
                    {
                        var node = queue.Dequeue();

                        if (startMap.ContainsKey(node.Item2))
                        {
                            var c = startMap[node.Item2];
                            numberOfBagsForCoins[c[2]] += c[1] - c[0] + 1;

                            startMap.Remove(c[0]);
                            endMap.Remove(c[1]);

                            queue.Enqueue((c[0] - 1, c[1] + 1));
                        }

                        if (endMap.ContainsKey(node.Item1))
                        {
                            var c = endMap[node.Item1];
                            numberOfBagsForCoins[c[2]] += c[1] - c[0] + 1;

                            startMap.Remove(c[0]);
                            endMap.Remove(c[1]);

                            queue.Enqueue((c[0] - 1, c[1] + 1));
                        }
                    }

                    long ans = 0;
                    int count = 0;

                    for (int i = 1000; i >= 0; i--)
                    {
                        long currentBagValue = i;
                        int numBags = numberOfBagsForCoins[i];

                        if (count + numBags >= k)
                        {
                            ans += currentBagValue * (k - count);
                            break;
                        }
                        else
                        {
                            ans += currentBagValue * numBags;
                            count += numBags;
                        }
                    }

                    Array.Fill(numberOfBagsForCoins, 0);

                    maxAns = Math.Max(ans, maxAns);
                }

                return maxAns;
            }
        }

        public class Solution1
        {
            public long MaximumCoins(int[][] coins, int k)
            {
                Array.Sort(coins, (a, b) => a[0].CompareTo(b[0]));
                int[] numberOfBagsForCoins = new int[1001];
                long maxAns = 0;

                for (int i = 0; i <= coins.Length; i++)
                {

                    if (i > 0 && (i == coins.Length || coins[i][0] != coins[i - 1][1]))
                    {
                        long ans = 0;
                        int count = 0;

                        for (int j = 1000; j >= 0; j--)
                        {
                            long currentBagValue = j;
                            int numBags = numberOfBagsForCoins[j];

                            if (count + numBags >= k)
                            {
                                ans += currentBagValue * (k - count);
                                break;
                            }
                            else if (numBags != 0)
                            {
                                ans += currentBagValue * numBags;
                                count += numBags;
                            }
                        }

                        Array.Fill(numberOfBagsForCoins, 0);

                        maxAns = Math.Max(ans, maxAns);
                    }

                    if (i != coins.Length)
                    {
                        numberOfBagsForCoins[coins[i][2]] = coins[i][1] - coins[i][0] + 1;
                    }
                }

                return maxAns;
            }
        }

        public class Solution2
        {
            public long MaximumCoins(int[][] coins, int k)
            {
                Array.Sort(coins, (a, b) => a[0].CompareTo(b[0]));
                var reversedArr = coins.Reverse().Select(coin => new int[] { -coin[1], -coin[0], coin[2] }).ToArray();

                return Math.Max(MaxCoinsInWindow(coins, k), MaxCoinsInWindow(reversedArr, k));
            }

            public long MaxCoinsInWindow(int[][] coins, int k)
            {
                long maxAns = 0;
                int nextRange = 0;
                long totalCoinsInWindow = 0;

                for (int i = 0; i < coins.Length; i++)
                {
                    int windowEnd = coins[i][0] + k - 1;

                    while (nextRange < coins.Length && coins[nextRange][1] <= windowEnd)
                    {
                        totalCoinsInWindow += Math.Abs((long)coins[nextRange][2]) * (long)(coins[nextRange][1] - coins[nextRange][0] + 1);
                        nextRange++;
                    }

                    long partialWindow = 0;

                    if (nextRange < coins.Length && windowEnd >= coins[nextRange][0])
                    {
                        partialWindow = Math.Abs((long)coins[nextRange][2]) * (long)(windowEnd - coins[nextRange][0] + 1);
                    }

                    maxAns = Math.Max(maxAns, totalCoinsInWindow + partialWindow);

                    totalCoinsInWindow -= Math.Abs((long)coins[i][2]) * (long)(coins[i][1] - coins[i][0] + 1);
                }

                return maxAns;
            }
        }
    }
}
