// Armstrong Numbers
namespace CompetitiveProgramming.GeeksForGeeks.ArmstrongNumbers;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public bool armstrongNumber(int n)
    {
        int digitCount = n.ToString().Length;
        long sum = 0;
        int temp = n;

        while (temp > 0)
        {
            int digit = temp % 10;
            long power = 1;
            for (int i = 0; i < digitCount; i++)
            {
                power *= digit;
            }
            sum += power;
            temp /= 10;
        }

        return sum == n;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<bool>(solution.armstrongNumber(153), true),
            ResultTester.CheckResult<bool>(solution.armstrongNumber(1634), true),
            ResultTester.CheckResult<bool>(solution.armstrongNumber(100), false),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Armstrong Numbers");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
    }
}