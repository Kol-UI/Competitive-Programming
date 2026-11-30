// Maximum Value of an Alternating Sequence
namespace CompetitiveProgramming.LeetCode.MaximumValueofanAlternatingSequence;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public long MaximumValue(int n, int s, int m) => n == 1 ? s : (long)s - (n - 2) / 2 + n / 2 * (long)m;
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.MaximumValue(4, 3, 5), 12),
            ResultTester.CheckResult<long>(solution.MaximumValue(2, 4, 3), 7),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Maximum Value of an Alternating Sequence");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}