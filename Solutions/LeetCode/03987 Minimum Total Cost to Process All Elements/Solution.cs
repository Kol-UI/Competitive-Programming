// Minimum Total Cost to Process All Elements
namespace CompetitiveProgramming.LeetCode.MinimumTotalCosttoProcessAllElements;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution {
    public int MinimumCost(int[] nums, int k) {
        var count = 0L;
        var curr = (long)k;
        for (int i = 0; i < nums.Length; i++)
        {
            if (curr >= nums[i])
            {
                curr -= nums[i];
            }
            else
            {
                var val = nums[i] - curr;
                var count0 = val / (long)k;
                if (val % (long)k > 0) count0++;
                curr = (curr + count0 * k - nums[i]) % 1_000_000_007;
                count += count0;
                count %= 1_000_000_007;
            }
        }
        var result = (int)(((count + 1) * count / 2) % 1_000_000_007);
        return result;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.MinimumCost([1,2,3,4], 4), 3),
            ResultTester.CheckResult<int>(solution.MinimumCost([1,1,7,14], 4), 15),
            ResultTester.CheckResult<int>(solution.MinimumCost([1,2,3,4], 10), 0),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Total Cost to Process All Elements");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}