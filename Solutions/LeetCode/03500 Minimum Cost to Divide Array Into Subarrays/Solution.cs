// Minimum Cost to Divide Array Into Subarrays
namespace CompetitiveProgramming.LeetCode.MinimumCosttoDivideArrayIntoSubarrays;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution {
    public long MinimumCost(int[] nums, int[] cost, int k) {
        int n = nums.Length;
        long[] s = new long[n + 1];
        long[] c = new long[n + 1];
        for (int i = 0; i < n; ++i) {
            s[i + 1] = s[i] + nums[i];
            c[i + 1] = c[i] + cost[i];
        }

        long[] f = new long[n + 1];
        Array.Fill(f, long.MaxValue);
        f[0] = 0;
        for (int i = 1; i <= n; ++i) {
            for (int j = 0; j < i; ++j) {
                long val =
                    f[j] + s[i] * (c[i] - c[j]) + (long)k * (c[n] - c[j]);
                f[i] = Math.Min(f[i], val);
            }
        }
        return f[n];
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.MinimumCost([3,1,4], [4,6,6], 1), 110),
            ResultTester.CheckResult<long>(solution.MinimumCost([4,8,5,1,14,2,2,12,1], [7,2,8,4,2,2,1,1,2], 7), 985),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Cost to Divide Array Into Subarrays");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.HardLC, Test.TestCases());
    }
}