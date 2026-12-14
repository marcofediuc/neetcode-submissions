public class Solution {
    public string LongestCommonPrefix(string[] strs) {
        string lcp = strs[0];
        for (int index = 0; index < strs.Length; index++) {
            int cIndex = 0;
            string str = strs[index];

            if (lcp.Length == 0 || str == "")
                return "";

            for (; cIndex < str.Length; cIndex++) {
                char c = str[cIndex];

                if (cIndex >= lcp.Length || c != lcp[cIndex]) {
                    break;
                }
            }
            lcp = lcp.Remove(cIndex);
        }

        return lcp;
    }
}
