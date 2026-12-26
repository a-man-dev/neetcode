public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        var result = nums.Select(_ => 1).ToArray();

        var prefix = 1;
        for(var i = 0; i < nums.Length; i++) {
            result[i] = prefix;
            prefix *= nums[i];
        }

        var postfix = 1;
        for(var i = nums.Length - 1; i > -1; i--) {
            result[i] *= postfix;
            postfix *= nums[i];
        }

        return result;


    }
}
