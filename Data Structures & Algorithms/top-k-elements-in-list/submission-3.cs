public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        var count = new Dictionary<int,int>();

        foreach (var n in nums) {
            if (count.ContainsKey(n)) {
                count[n]++;
            }
            else {
                count[n] = 1;
            }
        }

        return count.OrderByDescending(kv => kv.Value).Select(kv => kv.Key).Take(k).ToArray();
    }
}
