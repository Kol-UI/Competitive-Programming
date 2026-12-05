// First Matching Character From Both Ends
namespace CompetitiveProgramming.LeetCode.FirstMatchingCharacterFromBothEnds;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int FirstMatchingIndex(string s)
    {
        int i = 0, j = s.Length - 1;
        while(i <= j){
            if(s[i] == s[j]) return i;
            i++;
            j--;
        }
        return -1;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.FirstMatchingIndex("abcacbd"), 1),
            ResultTester.CheckResult<int>(solution.FirstMatchingIndex("abc"), 1),
            ResultTester.CheckResult<int>(solution.FirstMatchingIndex("abcdab"), -1),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("First Matching Character From Both Ends");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.EasyLC, Test.TestCases());
    }
}