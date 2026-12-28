// Arithmetic Number
namespace CompetitiveProgramming.GeeksForGeeks.Easy.ArithmeticNumber;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public bool inSequence(int a, int b, int c)
    {
        if (c == 0)
        {
            return a == b;
        }

        long diff = (long)b - a;

        return diff % c == 0 && diff / c >= 0;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<bool>(solution.inSequence(1, 3, 2), true),
            ResultTester.CheckResult<bool>(solution.inSequence(1, 2, 3), false),
            ResultTester.CheckResult<bool>(solution.inSequence(1, 2, 4), false),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Arithmetic Number");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.EasyLC, Test.TestCases());
    }
}