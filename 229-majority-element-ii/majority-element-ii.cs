public class Solution {
    public IList<int> MajorityElement(int[] nums) {
        int ct1 = 0;
        int ct2 = 0;
        IList<int> ans = new List<int>();
        int el1 = int.MinValue;
        int el2 = int.MinValue;
        foreach(int i in nums){
            if(ct1 == 0 && i != el2){
                ct1++;
                el1 = i;
            }
            else if(ct2 == 0 && i != el1){
                ct2++;
                el2 = i;
            }
            else if(i == el1) ct1++;
            else if(i == el2) ct2 ++;
            else{
                ct1--;
                ct2--;
            }
        }
        int mini = nums.Length/3;
        ct1 = 0;
        ct2 = 0;
        foreach(int i in nums){
            if(i == el1) ct1++;
            if(i == el2) ct2++;
        }
        if(ct1 > mini) ans.Add(el1);
        if(ct2 > mini) ans.Add(el2);
        return ans;

    }
}