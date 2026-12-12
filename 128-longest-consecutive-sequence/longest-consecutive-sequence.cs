public class Solution {
    public int LongestConsecutive(int[] nums) {
        int ct = 0;
        int maxLen = 0;
        HashSet<int> set = new HashSet<int>(nums);
        foreach(int num in set){
            if(!set.Contains(num - 1)){
                ct = 1;
                int el = num;
                while(set.Contains(el+1)){
                    ct++;;
                    el++;
                }
                maxLen =Math.Max(ct, maxLen);
            }
        }
        return maxLen;
        
    }
}