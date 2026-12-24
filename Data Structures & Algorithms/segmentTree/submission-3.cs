class SegmentTree {

    private class Node{
        public int Sum;
        public Node Right;
        public Node Left;
        public int LeftIndex;
        public int RightIndex;

        public Node(int sum, int leftIndex, int rightIndex){
            Sum = sum;
            LeftIndex = leftIndex;
            RightIndex = rightIndex;
            Right = null;
            Left = null;
        }
    }

    private Node root;

    public SegmentTree(int[] nums) {
        root = Build(nums, 0, nums.Length - 1);
    }

    private Node Build(int[] nums, int left, int right){
        if(left == right){
            return new Node(nums[left], left, right);
        }

        Node root = new Node(0, left, right);
        int mid = left + (right - left) / 2;

        root.Left = Build(nums, left, mid);
        root.Right = Build(nums, mid + 1, right);

        root.Sum = root.Left.Sum + root.Right.Sum;

        return root;
    }

    public void update(int index, int val) {
        UpdateHelper(root, index, val);
    }

    private void UpdateHelper(Node node, int index, int val){
        if(node.LeftIndex == node.RightIndex){
            node.Sum = val;
            return;
        }

        int mid = node.LeftIndex + (node.RightIndex - node.LeftIndex) / 2;

        if(index > mid){
            UpdateHelper(node.Right, index, val);
        }
        else{
            UpdateHelper(node.Left, index, val);
        }

        node.Sum = node.Left.Sum + node.Right.Sum;
    }

    public int query(int L, int R) {
        return QueryHelper(root, L, R);
    }

    private int QueryHelper(Node node, int left, int right){
        if(left == node.LeftIndex && right == node.RightIndex){
            return node.Sum;
        }

        int mid = node.LeftIndex + (node.RightIndex - node.LeftIndex) / 2;

        if(left > mid){
            return QueryHelper(node.Right, left, right);
        }
        else if(right <= mid){
            return QueryHelper(node.Left, left, right);
        }
        else{
            return QueryHelper(node.Left, left, mid) + QueryHelper(node.Right, mid + 1, right);
        }
    }
}
