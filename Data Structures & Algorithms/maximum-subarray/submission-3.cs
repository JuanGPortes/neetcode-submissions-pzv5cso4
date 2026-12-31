public class Solution {
    public int MaxSubArray(int[] nums) {
        if(nums == null || nums.Length < 1){
            return 0;
        }

        int maxSum = nums[0];
        int currentSum = 0;
        foreach(int num in nums){
            currentSum = Math.Max(num, currentSum + num);
            maxSum = Math.Max(maxSum, currentSum);
        }

        return maxSum;
    }
}
