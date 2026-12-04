// Minimum Flips to Make Binary String Coherent
namespace CompetitiveProgramming.LeetCode.MinimumFlipstoMakeBinaryStringCoherent;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int MinFlips(string s)
    {
        if (s.Length < 4) return MinFlips4(s);
        var count = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] == '1') count++;
        }
        if (count <= 1) return 0;
        var result = Math.Min(s.Length - count, count - 1);
        if (s[0] == '1' && s[s.Length - 1] == '1') result = Math.Min(result, count - 2);
        return result;
    }

    private int MinFlips4(string s)
    {
        if (s == "011" || s == "110") return 1;
        return 0;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.MinFlips("1010"), 1),
            ResultTester.CheckResult<int>(solution.MinFlips("0110"), 1),
            ResultTester.CheckResult<int>(solution.MinFlips("1000"), 0),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Flips to Make Binary String Coherent");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}