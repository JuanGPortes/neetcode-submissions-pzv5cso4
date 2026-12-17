public class Solution {
    public bool ContainsNearbyDuplicate(int[] nums, int k) {
        int n = nums.Length;
        HashSet<int> window = new HashSet<int>();
        int left = 0;

        for(int right = 0; right < n; right++){
            if(right - left > k){
                window.Remove(nums[left]);
                left++;
            }
            
            if(!window.Add(nums[right])){
                return true;
            }
        }

        return false;
    }
}