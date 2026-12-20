// Count Digits in Number
namespace CompetitiveProgramming.GeeksForGeeks.Easy.CountDigitsinNumber;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public int countDigits(int n)
    {
        int count = 0;

        do
        {
            count++;
            n /= 10;
        }
        while (n != 0);

        return count;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.countDigits(1567), 4),
            ResultTester.CheckResult<int>(solution.countDigits(99999), 5),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Count Digits in Number");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.HardGFG, Test.TestCases());
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.HardGFG, Test.TestCases());
    }
}