// Divisible Game
namespace CompetitiveProgramming.LeetCode.DivisibleGame;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int DivisibleGame(int[] nums)
    {
        const int MOD = 1000000007;
        var divisors = new HashSet<int>();

        foreach (var num in nums)
        {
            for (int d = 2; d * d <= num; d++)
            {
                if (num % d == 0)
                {
                    divisors.Add(d);
                    divisors.Add(num / d);
                }
            }
            if (num > 1) divisors.Add(num);
        }

        long bestDiff = long.MinValue;
        int bestK = int.MaxValue;
        if (divisors.Count == 0)
        {
            divisors.Add(2);
        }

        foreach (var k in divisors)
        {
            long currentSum = 0, maxSum = long.MinValue;
            foreach (var num in nums)
            {
                long val = (num % k == 0) ? num : -num;
                currentSum = Math.Max(val, currentSum + val);
                maxSum = Math.Max(maxSum, currentSum);
            }

            if (maxSum > bestDiff || (maxSum == bestDiff && k < bestK))
            {
                bestDiff = maxSum;
                bestK = k;
            }
        }

        return (int)(((bestDiff * bestK) % MOD + MOD) % MOD);
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.DivisibleGame([1,4,6,8]), 36),
            ResultTester.CheckResult<int>(solution.DivisibleGame([2,1,2]), 6),
            ResultTester.CheckResult<int>(solution.DivisibleGame([1]), 1000000005),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Divisible Game");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}