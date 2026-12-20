// Digits in Factorial
namespace CompetitiveProgramming.GeeksForGeeks.Easy.DigitsinFactorial;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public int digitsInFactorial(int n)
    {
        double sum = 0;

        for (int i = 2; i <= n; i++)
        {
            sum += Math.Log10(i);
        }

        return (int)Math.Floor(sum) + 1;
    }
}

class Solution2
{
    public int digitsInFactorial(int n)
    {
        if (n < 2)
        {
            return 1;
        }

        double digits = n * Math.Log10(n / Math.E) + Math.Log10(Math.Tau * n) / 2.0;

        return (int)Math.Floor(digits) + 1;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        Solution2 solution2 = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.digitsInFactorial(5), 3),
            ResultTester.CheckResult<int>(solution.digitsInFactorial(120), 199),
            ResultTester.CheckResult<int>(solution2.digitsInFactorial(5), 3),
            ResultTester.CheckResult<int>(solution2.digitsInFactorial(120), 199),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Digits in Factorial");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
    }
}