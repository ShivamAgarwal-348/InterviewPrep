using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection.Metadata;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0146_2
    {
        public class LRUCache
        {
            public class DoublyLinkedListNode
            {
                public int key;
                public int val;
                public DoublyLinkedListNode next;
                public DoublyLinkedListNode prev;

                public DoublyLinkedListNode()
                {
                }

                public DoublyLinkedListNode(int key, int val)
                {
                    this.key = key;
                    this.val = val;
                }
            }

            public class DoublyLinkedList
            {
                public DoublyLinkedListNode first = new();
                public DoublyLinkedListNode last = new();
                public Dictionary<int, DoublyLinkedListNode> map = new();
                int capacity;

                public DoublyLinkedList(int capacity)
                {
                    first.next = last;
                    last.prev = first;
                    this.capacity = capacity;
                }

                public int Get(int key)
                {
                    DoublyLinkedListNode node;

                    if (map.ContainsKey(key))
                    {
                        node = map[key];

                        var previousNode = node.prev;
                        var nextNode = node.next;

                        previousNode.next = nextNode;
                        nextNode.prev = previousNode;

                        node.prev = last.prev;
                        last.prev.next = node;

                        node.next = last;
                        last.prev = node;
                    }
                    else
                    {
                        return -1;
                    }

                    return node.val;
                }

                public void Add(int key, int value)
                {
                    DoublyLinkedListNode node = new DoublyLinkedListNode(key, value);

                    if (map.ContainsKey(key))
                    {
                        node = map[key];

                        var previousNode = node.prev;
                        var nextNode = node.next;

                        previousNode.next = nextNode;
                        nextNode.prev = previousNode;

                        node.prev = last.prev;
                        last.prev.next = node;

                        node.next = last;
                        last.prev = node;
                        node.val = value;
                    }
                    else
                    {
                        if (map.Count >= capacity)
                        {
                            map.Remove(first.next.key);

                            first.next.next.prev = first;
                            first.next = first.next.next;


                        }

                        node.prev = last.prev;
                        last.prev.next = node;

                        node.next = last;
                        last.prev = node;

                        map[key] = node;
                    }
                }
            }

            DoublyLinkedList linkedList;

            public LRUCache(int capacity)
            {
                linkedList = new(capacity);
            }

            public int Get(int key)
            {
                return linkedList.Get(key);
            }

            public void Put(int key, int value)
            {
                linkedList.Add(key, value);
            }
        }

    }
}
