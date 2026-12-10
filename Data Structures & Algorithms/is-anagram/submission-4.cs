public class Solution {
    public bool IsAnagram(string s, string t) {
        if (CountChars(s).OrderBy(x => x.Key).SequenceEqual(CountChars(t).OrderBy(x => x.Key))){
            return true;
        }
        else return false;

    }

    public Dictionary<char, int> CountChars(string s) {
        Dictionary<char, int> dict = new();

        foreach(char c in s) {
            if(dict.ContainsKey(c)) {
                dict[c] += 1;
            }

            else {
                dict[c] = 1;
            }
        }

        return dict;
    }
}
