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
    private int postOrderIdx;
    private Dictionary<int, int> inorderMap;

    public TreeNode BuildTree(int[] inorder, int[] postorder) {
        postOrderIdx = postorder.Length - 1;
        inorderMap = new Dictionary<int, int>(inorder.Length);

        for(int i = 0; i < inorder.Length; i++){
            inorderMap[inorder[i]] = i;
        }

        return Build(postorder, 0, inorder.Length - 1);
    }

    private TreeNode Build(int[] postorder, int left, int right){
        if(left > right){
            return null;
        }

        int rootVal = postorder[postOrderIdx--];
        TreeNode root = new TreeNode(rootVal);

        int mid = inorderMap[rootVal];

        root.right = Build(postorder, mid + 1, right);
        root.left = Build(postorder, left, mid - 1);

        return root;
    }
}