public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length)
            return false;

        var sDict = new Dictionary<char, int>();
        var tDict = new Dictionary<char, int>();

        for (int i = 0; i < s.Length; i++) {
            sDict[s[i]] = sDict.GetValueOrDefault(s[i], 0) + 1;
            tDict[t[i]] = tDict.GetValueOrDefault(t[i], 0) + 1;
        }

        if(sDict.Count != tDict.Count) {
            return false;
        }

        foreach (var (key, value) in sDict) {
            if(!tDict.TryGetValue(key, out var tVal) || tVal != value) {
                return false;
            }
        }

        return true;
    }
}
