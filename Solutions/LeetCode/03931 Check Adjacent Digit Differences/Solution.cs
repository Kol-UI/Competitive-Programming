// Check Adjacent Digit Differences
namespace CompetitiveProgramming.LeetCode.CheckAdjacentDigitDifferences;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public bool IsAdjacentDiffAtMostTwo(string s) => Enumerable.Range(0, s.Length - 1).All(i => Math.Abs(s[i] - s[i + 1]) <= 2);
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<bool>(solution.IsAdjacentDiffAtMostTwo("132"), true),
            ResultTester.CheckResult<bool>(solution.IsAdjacentDiffAtMostTwo("129"), false),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Check Adjacent Digit Differences");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.EasyLC, Test.TestCases());
    }
}