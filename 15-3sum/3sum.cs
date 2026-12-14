public class Solution {
    public IList<IList<int>> ThreeSum(int[] nums) {
        IList<IList<int>> ans = new List<IList<int>>();
        Array.Sort(nums);
        for(int i = 0; i< nums.Length-2; i++){
            int k = nums.Length - 1;
            int j = i+1;
            if(i > 0 && nums[i] == nums[i-1]) continue;
            while( j < k){
                int sum = nums[i] + nums[j] + nums[k];
                if(sum == 0){
                    IList<int> temp = new List<int>();
                    temp.Add(nums[i]);
                    temp.Add(nums[j]);
                    temp.Add(nums[k]);
                    ans.Add(temp);
                    j++;
                    k--;
                    while(j<=k && nums[j] ==  nums[j-1]) j++;
                    while(j<=k && nums[k] == nums[k+1]) k--;
                }
                else if(sum < 0)   j++;
                else if(sum > 0) k--;
            }
        }
        return ans;
    }
}