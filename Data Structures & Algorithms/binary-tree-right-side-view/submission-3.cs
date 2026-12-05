/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public List<int> RightSideView(TreeNode root) {
        var result = new List<int>();
        if(root == null){
            return result;
        }

        var stack = new Stack<(TreeNode node, int depth)>();
        stack.Push((root, 0));

        while(stack.Count > 0){
            var current = stack.Pop();

            if(current.depth == result.Count){
                result.Add(current.node.val);
            }

            if(current.node.left != null){
                stack.Push((current.node.left, current.depth + 1));
            }
            if(current.node.right != null){
                stack.Push((current.node.right, current.depth + 1));
            }
        }

        return result;
    }
}
