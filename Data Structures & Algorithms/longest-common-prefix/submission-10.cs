public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        var first = strs[0];

        for (int i = 0; i < first.Length; i++) {
            foreach (var str in strs) {
                if (i == str.Length || str[i] != first[i]) return first[..i];
            }            
        }

        return first;
    }
}