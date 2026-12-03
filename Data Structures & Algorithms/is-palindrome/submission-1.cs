public class Solution {
    public bool IsPalindrome(string s) {
        int left = 0;
        

        var sb = new StringBuilder();
        
        foreach(var c in s) {
            if(char.IsLetterOrDigit(c)) sb.Append(char.ToLower(c));
        }

        string cleaned = sb.ToString();
        int right = cleaned.Length -1;

        while(left < right) {
            if(cleaned[left] != cleaned[right]) {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
