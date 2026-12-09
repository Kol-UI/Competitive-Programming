// Match Substring After Replacement
namespace CompetitiveProgramming.LeetCode.MatchSubstringAfterReplacement;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        int n = s.Length;
        int m = sub.Length;
        Dictionary<char, HashSet<char>> mapping = new Dictionary<char, HashSet<char>>();
        foreach (char[] p in mappings)
        {
            if (!mapping.ContainsKey(p[0]))
            {
                mapping[p[0]] = new HashSet<char>();
            }
            mapping[p[0]].Add(p[1]);
        }
        for (int i = 0; i < n - m + 1; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (s[i + j] != sub[j] &&
                    (!mapping.ContainsKey(sub[j]) ||
                     !mapping[sub[j]].Contains(s[i + j])))
                     {
                    break;
                }
                if (j == m - 1)
                {
                    return true;
                }
            }
        }
        return false;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<bool>(solution.MatchReplacement("fool3e7bar", "leet", [['e','3'],['t','7'],['t','8']]), true),
            ResultTester.CheckResult<bool>(solution.MatchReplacement("fooleetbar", "f00l", [['o','0']]), false),
            ResultTester.CheckResult<bool>(solution.MatchReplacement("Fool33tbaR", "leetd", [['e','3'],['t','7'],['t','8'],['d','b'],['p','b']]), true),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Match Substring After Replacement");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.HardLC, Test.TestCases());
    }
}