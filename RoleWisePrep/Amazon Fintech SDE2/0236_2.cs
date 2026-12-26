using System.Net.Http.Headers;

namespace RoleWisePrep.Amazon_Fintech_SDE2
{
    internal class _0236_2
    {
        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int x) { val = x; }
        }

        public class Solution
        {
            public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
            {
                List<TreeNode> list = new();
                List<TreeNode> listP = new();
                List<TreeNode> listQ = new();

                DFS(root, p, q, list, listP, listQ);
                int minLength = Math.Min(listP.Count, listQ.Count);
                Console.WriteLine(minLength);

                for (int i = 1; i < minLength; i++)
                {
                    if (listP.ElementAt(i) != listQ.ElementAt(i))
                    {
                        return listP.ElementAt(i - 1);
                    }
                }

                return list.ElementAt(minLength - 1);
            }

            public void DFS(TreeNode root, TreeNode p, TreeNode q, List<TreeNode> list, List<TreeNode> listP, List<TreeNode> listQ)
            {
                if (root is null)
                {
                    return;
                }

                list.Add(root);

                if (root.val == p.val)
                {
                    listP = list.ToList();
                }

                if (root.val == q.val)
                {
                    listQ = list.ToList();
                }

                DFS(root.left, p, q, list, listP, listQ);
                DFS(root.right, p, q, list, listP, listQ);

                list.RemoveAt(list.Count - 1);
            }
        }
    }
}
