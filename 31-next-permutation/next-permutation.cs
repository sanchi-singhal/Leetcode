public class Solution {
    public void NextPermutation(int[] nums) {
        int ind = -1;
        for(int j = nums.Length - 2; j >= 0; j--){
            if(nums[j] < nums[j+1]){
                ind = j;
                break;
            }
        }
        Console.WriteLine(string.Join(" ", nums));
        if(ind == -1){
            Array.Reverse(nums);
            return;
        }
        for(int j = nums.Length - 1; j> ind; j--){
            if(nums[j] > nums[ind]){
                (nums[j], nums[ind]) = (nums[ind], nums[j]);
                break;
            }
        }
        Array.Reverse(nums, ind + 1 , nums.Length - ind -1);
        
    }
}