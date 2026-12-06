using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0036
    {
        public class Solution
        {
            public bool IsValidSudoku(char[][] board)
            {
                int rows = 9;
                int cols = 9;

                for (int i = 0; i < rows; i++)
                {
                    HashSet<char> set = new();

                    for (int j = 0; j < cols; j++)
                    {
                        if (board[i][j] != '.' && set.Contains(board[i][j]))
                        {
                            return false;
                        }

                        set.Add(board[i][j]);
                    }
                }

                for (int i = 0; i < rows; i++)
                {
                    HashSet<char> set = new();

                    for (int j = 0; j < cols; j++)
                    {
                        if (board[j][i] != '.' && set.Contains(board[j][i]))
                        {
                            return false;
                        }

                        set.Add(board[j][i]);
                    }
                }

                for (int i = 0; i < rows; i++)
                {
                    HashSet<char> set = new();

                    for (int j = 0; j < cols; j++)
                    {
                        var val = board[3 * (i%3) + j/3][3 * (i/3) + j%3];

                        if (val != '.' && set.Contains(val))
                        {
                            return false;
                        }

                        set.Add(val);
                    }
                }

                return true;
            }
        }

    }
}
