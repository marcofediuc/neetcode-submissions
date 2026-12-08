public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> seen = new();

        foreach (var num in nums) {
            if (seen.Contains(num)) {
                return true;
            }
            else {
                seen.Add(num);
            }
        }

        return false;
    }
}