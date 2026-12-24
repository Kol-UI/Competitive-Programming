// Total Appeal of A String
namespace CompetitiveProgramming.LeetCode.TotalAppealofAString;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public long AppealSum(string s)
    {
        int[] pos = new int['z'-'a'+1];
        long sum = 0;
        long prevSum = 0;
        for(int i=0; i<s.Length; i++)
        {
            int ch = s[i];
            int prevChIndex = pos[ch-'a'];
            long sumTmp = 1 + prevSum + i - prevChIndex;
            pos[ch-'a'] = i+1;
            prevSum = sumTmp;
            sum += sumTmp;
        }

        return sum;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.AppealSum("abbca"), 28),
            ResultTester.CheckResult<long>(solution.AppealSum("code"), 20),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Total Appeal of A String");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.HardLC, Test.TestCases());
    }
}