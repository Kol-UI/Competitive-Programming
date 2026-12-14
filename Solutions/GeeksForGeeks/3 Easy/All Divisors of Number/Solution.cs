// All Divisors of Number
namespace CompetitiveProgramming.GeeksForGeeks.Easy.AllDivisorsofNumber;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public List<int> getDivisors(int n)
    {
        var small = new List<int>();
        var large = new List<int>();

        for (int i = 1; (long)i * i <= n; i++)
        {
            if (n % i == 0)
            {
                small.Add(i);
                if (i != n / i)
                {
                    large.Add(n / i);
                }
            }
        }

        large.Reverse();
        small.AddRange(large);
        return small;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<List<int>>(solution.getDivisors(20), [1, 2, 4, 5, 10, 20]),
            ResultTester.CheckResult<List<int>>(solution.getDivisors(21191), [1, 21191]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("All Divisors of Number");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
    }
}