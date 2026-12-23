using System;
using System.Collections.Generic;
using System.Text;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0236
    {
        
        public class TreeNode {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int x) { val = x; }
        }
        
        public class Solution
        {
            public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
            {
                Stack<TreeNode> stackP = new();
                Stack<TreeNode> stackQ = new();

                FindNode(root, p, stackP);
                FindNode(root, q, stackQ);

                var arrP = stackP.ToArray().Reverse().ToArray();
                var arrQ = stackQ.ToArray().Reverse().ToArray();

                int length = Math.Min(arrP.Length, arrQ.Length);

                for (int i = 1; i < length; i++)
                {
                    if (arrQ[i].val != arrP[i].val)
                    {
                        Console.WriteLine(arrP[i - 1].val);
                        return arrP[i - 1];
                    }
                }

                return arrQ[length - 1];
            }

            public bool FindNode(TreeNode root, TreeNode val, Stack<TreeNode> stack)
            {
                if (root is null)
                {
                    return false;
                }

                stack.Push(root);

                if (root.val == val.val)
                {
                    return true;
                }
                else if (FindNode(root.left, val, stack))
                {
                    return true;
                }
                else if (FindNode(root.right, val, stack))
                {
                    return true;
                }
                else
                {
                    stack.Pop();
                    return false;
                }
            }
        }
    }
}
