public class Solution {
    public int SubarraySum(int[] nums, int k) {
        Dictionary<int, int> map = new Dictionary<int, int>();
        map[0] = 1;
        int ct = 0;
        int preSum = 0;
        for(int i = 0; i< nums.Length; i++){
            preSum = preSum + nums[i];
            int remove = preSum- k;
            if(map.ContainsKey(remove))
                ct += map[remove];
            if(map.ContainsKey(preSum))
                map[preSum]++;
            else
                map[preSum] = 1;
        }
        return ct;
        
    }
}