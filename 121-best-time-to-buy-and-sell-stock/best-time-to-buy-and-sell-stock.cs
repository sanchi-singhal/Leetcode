public class Solution {
    public int MaxProfit(int[] prices) {
        int profit = 0;
        int buy = prices[0];
        for(int i = 1; i< prices.Length; i++){
            int cost = prices[i] - buy;
            profit = Math.Max(profit, cost);
            buy = Math.Min(buy, prices[i]);
        }
        return profit;
        
    }
}