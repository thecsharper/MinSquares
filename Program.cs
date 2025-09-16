var solution = new Solution();

// Test cases
Console.WriteLine($"Minimum squares for 13: {solution.MinSquares(13)}"); // 2 (9 + 4)
Console.WriteLine($"Minimum squares for 27: {solution.MinSquares(27)}"); // 3 (9 + 9 + 9)
Console.WriteLine($"Minimum squares for 1: {solution.MinSquares(1)}");  // 1 (1)
Console.WriteLine($"Minimum squares for 16: {solution.MinSquares(16)}"); // 1 (16)

public class Solution
{
    public int MinSquares(int n)
    {
        if (n <= 0) throw new ArgumentException("Input must be a positive integer.");

        // DP array to store minimum number of squares
        var dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue); // Initialize with infinity
        dp[0] = 0; // Base case: 0 squares for sum 0

        // Try all possible square numbers
        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j * j <= i; j++)
            {
                int square = j * j;
                if (dp[i - square] != int.MaxValue)
                {
                    dp[i] = Math.Min(dp[i], dp[i - square] + 1);
                }
            }
        }

        return dp[n];
    }
}