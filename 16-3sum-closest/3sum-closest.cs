public class Solution {
    public int ThreeSumClosest(int[] nums, int target) {
        int n = nums.Length;
        int minDiff = int.MaxValue;
        int ans = int.MinValue;
        nums.Sort();
        for(int i = 0; i< n;i++){
            int j = i+1;
            int k = n-1;
            while(j<k){
                int tempSum = nums[i] + nums[j] + nums[k];
                // Console.WriteLine($"{nums[i]}, {nums[j]}, {nums[k]}");
                int close = Math.Abs(target - tempSum);
                if(close < minDiff){
                    // Console.WriteLine($"{nums[i]}, {nums[j]}, {nums[k]}");
                    ans = tempSum;
                    // Console.WriteLine(ans);
                    minDiff = close;
                }
                if(tempSum < target) j++;
                else if(tempSum > target) k--;
                else{
                    return target;
                }
            }
        }
        return ans;


        
    }
}