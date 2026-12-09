// Minimum Average Difference
namespace CompetitiveProgramming.LeetCode.MinimumAverageDifference;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        if (nums.Length <= 1) return 0;

        long sum = 0;
        foreach (var n in nums)
        {
            sum += n;
        }

        long minDifference = int.MaxValue;
        var index = 0;

        long leftSum = 0;

        for (int i = 0; i < nums.Length - 1; i++)
        {
            leftSum += nums[i];
            long rightSum = sum - leftSum;

            long difference = Math.Abs((leftSum / (i + 1)) - (rightSum / (nums.Length - i - 1)));
            if (difference < minDifference)
            {
                minDifference = difference;
                index = i;
            }
        }

        leftSum += nums[^1];

        if (leftSum / nums.Length < minDifference)
        {
            index = nums.Length - 1;
        }

        return index;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.MinimumAverageDifference([2,5,3,9,5,3]), 3),
            ResultTester.CheckResult<int>(solution.MinimumAverageDifference([0]), 0),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Average Difference");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}