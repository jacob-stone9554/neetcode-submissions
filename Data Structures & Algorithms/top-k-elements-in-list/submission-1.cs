public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var counts = new Dictionary<int, int>();

        // loop over nums, get each number and its frequency in a dictionary
        foreach (int num in nums) {
            counts[num] = counts.GetValueOrDefault(num) + 1;
        }

        // index = frequency, value = numbers with that frequency
        var buckets = new List<int>[nums.Length + 1];

        // loop through kvps in counts, each index is frequency of a given value
        foreach (var (num, freq) in counts) {
            buckets[freq] ??= new List<int>();
            buckets[freq].Add(num);
        }

        var result = new List<int>();

        // we want to grab the top k frequency entries out of the bucket of all nums
        for(int freq = buckets.Length - 1; freq > 0 && result.Count < k; freq--) {
            if(buckets[freq] == null) {
                continue;
            }

            foreach (int num in buckets[freq]) {
                result.Add(num);
                if(result.Count == k) break;
            }
        }

        return result.ToArray();
    }
}
