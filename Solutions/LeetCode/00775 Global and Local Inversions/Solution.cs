// Global and Local Inversions
namespace CompetitiveProgramming.LeetCode.GlobalandLocalInversions;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public bool IsIdealPermutation(int[] nums)
    {
        int max = int.MinValue;
        for (int i = 0; i < nums.Length - 1; i++)
        {
            if (nums[i] > nums[i + 1])
            {
                if (nums[i + 1] < max) return false;
            }
            else if (nums[i + 1] < max)
            return false;
            max = Math.Max(max, nums[i]);
        }
        return true;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Global and Local Inversions");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}