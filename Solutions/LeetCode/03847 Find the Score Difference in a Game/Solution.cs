// Find the Score Difference in a Game
namespace CompetitiveProgramming.LeetCode.FindtheScoreDifferenceinaGame;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int ScoreDifference(int[] nums)
    {
        int sum1 = 0;
        int sum2 = 0;
        bool p1 = true;

        for (int i = 0; i < nums.Length; i++)
        {
            if (nums[i]%2 == 1)
            {
                p1 = !p1;
            }
            if ((i+1)%6 == 0)
            {
                p1 = !p1;
            }
            if (p1)
            {
                sum1 += nums[i];
            }
            else
            {
                sum2 += nums[i];
            }
        }
        return sum1 - sum2;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.ScoreDifference([1,2,3]), 0),
            ResultTester.CheckResult<int>(solution.ScoreDifference([1]), -1),
            ResultTester.CheckResult<int>(solution.ScoreDifference([2,4,2,1,2,1]), 4),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Find the Score Difference in a Game");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}