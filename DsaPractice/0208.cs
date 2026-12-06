using System;
using System.Collections.Generic;
using System.Text;

namespace DsaPractice
{
    internal class _0208
    {
        public class Trie
        {
            public char Val { get; set; }

            public bool IsWord { get; set; }

            public Dictionary<char, Trie> Map { get; set; }

            public Trie(char val, bool isWord)
            {
                Val = val;
                IsWord = isWord;
                Map = new();
            }
        }

        public class PrefixTree
        {
            Trie root;

            public PrefixTree()
            {
                root = new('a', false);
            }

            public void Insert(string word)
            {
                var head = root;

                foreach (var c in word)
                {
                    if (!head.Map.ContainsKey(c))
                    {
                        head.Map[c] = new Trie(c, false);
                    }

                    head = head.Map[c];
                }

                head.IsWord = true;
            }

            public bool Search(string word)
            {
                var head = root;

                foreach (var c in word)
                {
                    if (!head.Map.ContainsKey(c))
                    {
                        return false;
                    }

                    head = head.Map[c];
                }

                return head.IsWord;
            }

            public bool StartsWith(string prefix)
            {
                var head = root;

                foreach (var c in prefix)
                {
                    if (!head.Map.ContainsKey(c))
                    {
                        return false;
                    }

                    head = head.Map[c];
                }

                return true; ;
            }
        }

    }
}
