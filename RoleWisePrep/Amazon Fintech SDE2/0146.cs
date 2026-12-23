using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0146
    {
        public class LRUCache
        {
            LinkedList<(int, int)> linkedList;
            int capacity;
            Dictionary<int, LinkedListNode<(int, int)>> map;

            public LRUCache(int capacity)
            {
                this.linkedList = new();
                map = new();
                this.capacity = capacity;
            }

            public int Get(int key)
            {
                if (!map.ContainsKey(key))
                {
                    return -1;
                }

                var node = map[key];
                linkedList.Remove(node);
                linkedList.AddLast(node);

                return node.Value.Item2;
            }

            public void Put(int key, int value)
            {
                LinkedListNode<(int, int)> node;

                if (!map.ContainsKey(key))
                {
                    if (linkedList.Count == capacity)
                    {
                        var removedNode = linkedList.First();
                        linkedList.Remove(removedNode);
                        map.Remove(removedNode.Item1);
                    }

                    node = new LinkedListNode<(int, int)>((key, value));
                    map[key] = node;
                }
                else
                {
                    node = map[key];
                    node.Value = (key, value);
                    linkedList.Remove(node);
                }

                linkedList.AddLast(node);
            }
        }

    }
}
