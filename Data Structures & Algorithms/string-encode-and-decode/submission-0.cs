public class Solution {

    public string Encode(IList<string> strs) {
        StringBuilder sb = new StringBuilder();

        foreach (var str in strs) {
            sb.Append(str.Length).Append('#').Append(str);
        }

        return sb.ToString();
    }

    public List<string> Decode(string s) {
        var result = new List<string>();

        int i = 0;

        while (i < s.Length) {
            int sep = s.IndexOf('#', i);
            int length = int.Parse(s.Substring(i, sep - i));
            result.Add(s.Substring(sep + 1, length));
            i = sep + 1 + length;
        }

        return result;
    }
}
