public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int n = nums.Length;
        int[] ans = GC.AllocateUninitializedArray<int>(n * 2);
        ReadOnlySpan<int> src = nums;
        src.CopyTo(ans.AsSpan(0, n));
        src.CopyTo(ans.AsSpan(n, n));
        return ans;
    }
}