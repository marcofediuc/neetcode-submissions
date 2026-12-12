public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> seen = new();
        var missing = 0;

        for (int i = 0; i < nums.Length; i++) {

           missing = target - nums[i];

           if (seen.ContainsKey(missing)) {
                return [seen[missing], i];
           }
           else {
            seen.Add(nums[i], i);
           }

        }

        return [0];
    }
}
