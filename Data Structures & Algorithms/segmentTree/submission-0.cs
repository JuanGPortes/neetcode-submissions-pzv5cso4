class SegmentTree {
    
    private int[] _nums;

    public SegmentTree(int[] nums) {
        _nums = (int[])nums.Clone();
    }

    public void update(int index, int val) {
        _nums[index] = val; 
    }

    public int query(int L, int R) {
        int rangeSum = 0;
        for(int i = L; i <= R; i++){
            rangeSum += _nums[i];
        }

        return rangeSum;
    }
}
