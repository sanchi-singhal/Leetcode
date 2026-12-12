public class Solution {
    public IList<int> SpiralOrder(int[][] matrix) {
        int n = matrix.Length;
        int m = matrix[0].Length;
        int left = 0;
        int right = m-1;
        int top = 0;
        int bottom = n-1;
        IList<int> ans = new List<int>();
        while(left <= right && top <= bottom){
            for(int i = left; i <=right; i++){
                ans.Add(matrix[top][i]);
            }
            top++;
            for(int i = top; i<= bottom; i++){
                ans.Add(matrix[i][right]);
            }
            right--;
            if(top <= bottom){
            for(int i = right; i>=left; i--){
                ans.Add(matrix[bottom][i]);
            }
            bottom--;
            }
            if(left<=right){
            for(int i = bottom; i>=top; i--){
                ans.Add(matrix[i][left]);
            }
            left++;
            }

        }
        Console.WriteLine(string.Join(" ", ans));
        return ans;
        
    }
}