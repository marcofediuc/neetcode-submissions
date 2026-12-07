public class Solution {
    public int[] GetConcatenation(int[] nums) {
        int[] nums2 = nums;

        return nums.Concat(nums2).ToArray();
    }
}