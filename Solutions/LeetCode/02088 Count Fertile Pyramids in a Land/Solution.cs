// Count Fertile Pyramids in a Land
namespace CompetitiveProgramming.LeetCode.CountFertilePyramidsinaLand;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int CountPyramids(int[][] grid) {
        int m = grid.Length, n = grid[0].Length;
        int[][] f = new int [m][];
        for (int i = 0; i < m; i++) {
            f[i] = new int[n];
        }
        int ans = 0;

        for (int i = m - 1; i >= 0; --i) {
            for (int j = 0; j < n; ++j) {
                if (grid[i][j] == 0) {
                    f[i][j] = -1;
                } else if (i == m - 1 || j == 0 || j == n - 1) {
                    f[i][j] = 0;
                } else {
                    f[i][j] = Math.Min(Math.Min(f[i + 1][j - 1], f[i + 1][j]),
                                       f[i + 1][j + 1]) +
                              1;
                    ans += f[i][j];
                }
            }
        }

        for (int i = 0; i < m; ++i) {
            for (int j = 0; j < n; ++j) {
                if (grid[i][j] == 0) {
                    f[i][j] = -1;
                } else if (i == 0 || j == 0 || j == n - 1) {
                    f[i][j] = 0;
                } else {
                    f[i][j] = Math.Min(Math.Min(f[i - 1][j - 1], f[i - 1][j]),
                                       f[i - 1][j + 1]) +
                              1;
                    ans += f[i][j];
                }
            }
        }

        return ans;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.CountPyramids([[0,1,1,0],[1,1,1,1]]), 2),
            ResultTester.CheckResult<int>(solution.CountPyramids([[1,1,1],[1,1,1]]), 2),
            ResultTester.CheckResult<int>(solution.CountPyramids([[1,1,1,1,0],[1,1,1,1,1],[1,1,1,1,1],[0,1,0,0,1]]), 13),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Count Fertile Pyramids in a Land");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.HardLC, Test.TestCases());
    }
}