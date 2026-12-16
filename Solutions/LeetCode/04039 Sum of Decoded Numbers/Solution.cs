// Sum of Decoded Numbers
namespace CompetitiveProgramming.LeetCode.SumofDecodedNumbers;

using System.Numerics;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    private const int MOD = 1_000_000_007;
    public int SumDecoded(long[] nums) => (int)(nums.Select(m => new
    {
        width = (int)char.GetNumericValue(m.ToString()[^1]),
        chars = Math.Floor(m / 10D).ToString().ToCharArray()
    }).
    Select(m => new
    {
        x = int.Parse(new string([..m.chars.Take(m.width)])),
        y = int.Parse(new string([..m.chars.Skip(m.width)]))
    }).
    Sum(m => (long)(BigInteger.ModPow(m.x, m.y, MOD) % MOD)) % MOD);
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.SumDecoded([231]), 8),
            ResultTester.CheckResult<int>(solution.SumDecoded([2522,2101]), 1649),
            ResultTester.CheckResult<int>(solution.SumDecoded([2301]), 73741817),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Sum of Decoded Numbers");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}