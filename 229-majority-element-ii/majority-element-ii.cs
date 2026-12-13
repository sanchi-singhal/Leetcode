public class Solution {
    public IList<int> MajorityElement(int[] nums) {
        int n = nums.Length/3;
        IList<int> ans = new List<int>();
        Dictionary<int, int> dict = new Dictionary<int, int>();
        foreach(int i in nums){
            if(dict.ContainsKey(i)){
                dict[i]++;
            }
            else{
                dict[i] = 1;
            }
        }
        foreach(var item in dict){
            if(item.Value > n){
                ans.Add(item.Key);
            }
        }
        return ans;
        
    }
}