// Maximum Product of Three Elements After One Replacement
namespace CompetitiveProgramming.LeetCode.MaximumProductofThreeElementsAfterOneReplacement;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public long MaxProduct(int[] nums)
    {
        for (int i = 0; i < nums.Length; i++)
            nums[i] = Math.Abs(nums[i]);
        
        Array.Sort(nums, (a, b) => b.CompareTo(a));

        int[] top3 = nums[0..3];

        return (long)top3[0] * top3[1] * 100_000;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.MaxProduct([-5,7,0]), 3500000),
            ResultTester.CheckResult<long>(solution.MaxProduct([-4,-2,-1,-3]), 1200000),
            ResultTester.CheckResult<long>(solution.MaxProduct([0,10,0]), 0),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Maximum Product of Three Elements After One Replacement");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}