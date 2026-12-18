// Longest Arithmetic Sequence After Changing At Most One Element
namespace CompetitiveProgramming.LeetCode.LongestArithmeticSequenceAfterChangingAtMostOneElement;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int LongestArithmetic(int[] nums)
    {
        int n = nums.Length;
        int[] gaps = new int[n - 1];
        int result = 0;
        for(int i = 0; i < n - 1; i++)
        {
            gaps[i] = nums[i + 1] - nums[i];
        }
        int left = 0;
        while(left < n - 1)
        {
            int inflection = -1;
            int right = left + 1;
            int gap = gaps[left];
            int change = 0;
            while(right < n - 1 && (gaps[right] == gap || inflection == -1))
            {
                if(gaps[right] != gap) 
                {
                    change = gaps[right] - gap;
                    if(right + 1 < n - 1) gaps[right + 1] += change;
                    inflection = right;
                }
                right++;
            }
            result = Math.Max(result, right - left + 1);
            left = inflection == -1 ? n - 1 : inflection;
            if(left + 1 < n - 1) gaps[left + 1] -= change;
        }
        Array.Reverse(gaps);
        left = 0;
        while(left < n - 1)
        {
            int inflection = -1;
            int right = left + 1;
            int gap = gaps[left];
            int change = 0;
            while(right < n - 1 && (gaps[right] == gap || inflection == -1))
            {
                if(gaps[right] != gap) 
                {
                    change = gaps[right] - gap;
                    if(right + 1 < n - 1) gaps[right + 1] += change;
                    inflection = right;
                }
                right++;
            }
            result = Math.Max(result, right - left + 1);
            left = inflection == -1 ? n - 1 : inflection;
            if(left + 1 < n - 1) gaps[left + 1] -= change;
        }
        return result;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.LongestArithmetic([9,7,5,10,1]), 5),
            ResultTester.CheckResult<int>(solution.LongestArithmetic([1,2,6,7]), 3),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Longest Arithmetic Sequence After Changing At Most One Element");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}