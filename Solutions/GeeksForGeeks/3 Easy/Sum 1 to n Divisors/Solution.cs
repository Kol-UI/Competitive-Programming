// Sum 1 to n Divisors
namespace CompetitiveProgramming.GeeksForGeeks.Easy.SumOnetonDivisors;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public long sumOfDivisors(long n)
    {
        long total = 0;
        long i = 1;

        while (i <= n)
        {
            long q = n / i;
            long last = n / q;
            long count = last - i + 1;
            long sumRange = (i + last) * count / 2;
            total += sumRange * q;
            i = last + 1;
        }

        return total;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.sumOfDivisors(4), 15),
            ResultTester.CheckResult<long>(solution.sumOfDivisors(5), 21),
            ResultTester.CheckResult<long>(solution.sumOfDivisors(1), 1),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Sum 1 to n Divisors");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyLC, Test.TestCases());
    }
}