public class Solution {
    public IList<IList<int>> Generate(int numRows) {
        IList<IList<int>> ansList = new List<IList<int>>();
        for(int row = 1; row <=numRows; row++){
            long ans = 1;
            IList<int> rowList = new List<int>();
            for(int col = 1; col <=row; col++){
                rowList.Add((int)ans);
                ans = ans *( row - col);
                ans = ans/col;
            }
            ansList.Add(rowList);
        }
        return ansList;
        
    }
}