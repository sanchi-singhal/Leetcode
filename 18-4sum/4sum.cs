public class Solution {
    public IList<IList<int>> FourSum(int[] nums, int target) {
        IList<IList<int>> ans = new List<IList<int>>();
        int n = nums.Length;
        nums.Sort();
        for(int i = 0; i < n; i++){
            if(i > 0 && nums[i] == nums[i-1]) continue;
            for(int j = i+1; j < n; j++){
                if( j> i+1 && nums[j] == nums[j-1]) continue;
                int k = j+1;
                int l = n-1;
                while(k < l){
                    long sum = (long)nums[i] + (long)nums[j] + (long)nums[k] + (long)nums[l];
                    if(sum > target) l--;
                    else if(sum < target) k++;
                    else{
                        IList<int> temp = new List<int>();
                        temp.Add(nums[i]);
                        temp.Add(nums[j]);
                        temp.Add(nums[k]);
                        temp.Add(nums[l]);
                        ans.Add(temp);
                        k++;
                        l--;
                        while(k< l && nums[k] == nums[k-1]) k++;
                        while(k < l && nums[l] == nums[l+1]) l--;
                    } 
                }
            }
        }
        return ans;
        
    }
}