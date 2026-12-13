// Subsequence After One Replacement
namespace CompetitiveProgramming.LeetCode.SubsequenceAfterOneReplacement;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public bool CanMakeSubsequence(string s, string t)
    {
        int n = s.Length;
        if (n > t.Length)
        return false;
        int exact = 0;
        int changed = 0;
        foreach (char ch in t)
        {
            if (changed == n)
            return true;
            if (s[changed] == ch) ++changed;
            int candidate = exact +1;
            if (changed < candidate) changed = candidate;
            if (s[exact] == ch) ++exact;
        }
        return changed == n;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<bool>(solution.CanMakeSubsequence("cat", "chat"), true),
            ResultTester.CheckResult<bool>(solution.CanMakeSubsequence("plane", "apple"), false)
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Subsequence After One Replacement");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}