// Modular Inverse
namespace CompetitiveProgramming.GeeksForGeeks.ModularInverse;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public int modInverse(int n, int m)
    {
        if (m == 1)
            return -1;

        long a = n % m;
        long b = m;
        if (a < 0)
            a += m;

        long x0 = 1;
        long x1 = 0;

        while (b != 0)
        {
            long q = a / b;
            (a, b) = (b, a - q * b);
            (x0, x1) = (x1, x0 - q * x1);
        }

        if (a != 1)
            return -1;

        long x = x0 % m;
        if (x < 0)
            x += m;

        return (int)x;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.modInverse(3, 11), 4),
            ResultTester.CheckResult<int>(solution.modInverse(10, 17), 12),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Modular Inverse");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
    }
}