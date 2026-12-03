public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length == 0) {
            return 0;
        }

        HashSet<int> seen = new HashSet<int>(nums);
        int highestConsecutive = 0;

        foreach (var num in seen) {
            int count = 0;

            if(!seen.Contains(num - 1)) {
                int currentNum = num;
                int currentStreak = 1;

                while(seen.Contains(currentNum + 1)) {
                    currentNum++;
                    currentStreak++;
                }

                highestConsecutive = Math.Max(highestConsecutive, currentStreak);
            }
        }

        return highestConsecutive;
    }
}
