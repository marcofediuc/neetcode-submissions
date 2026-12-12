public class Solution {
    public bool IsAnagram(string s, string t) {
        if (s.Length != t.Length) return false;

        var counts = CountChars(s);

        foreach(char c in t) {
            if (!counts.ContainsKey(c) || counts[c] == 0) return false;
            else counts[c]--;

            
        }

        return true;
    }

    public Dictionary<char, int> CountChars(string s) {
        Dictionary<char, int> dict = new();

        foreach(char c in s) {
            if (!dict.ContainsKey(c)) {
                dict.Add(c, 1);
            } else {
                dict[c]++;
            }
        }

        return dict;
    }
}
