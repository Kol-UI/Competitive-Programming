// Longest Non-Decreasing Subarray After Replacing at Most One Element
namespace CompetitiveProgramming.LeetCode.LongestNonDecreasingSubarrayAfterReplacingatMostOneElement;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int LongestSubarray(int[] nums)
    {
        int n = nums.Length;
        int result = 1, pre = 0;
        int l = 0;
        while (l < n)
        {
            int r = l;
            while (r + 1 < n && nums[r] <= nums[r + 1])
            {
                r++;
            }
            int length = r - l + 1;
            result = Math.Max(result, Math.Min(n, length + 1));
            if (l > 0 && (pre == 1 || length == 1 || nums[l - 2] <= nums[l] ||
                          nums[l - 1] <= nums[l + 1])){
                result = Math.Max(result, pre + length);
            }
            pre = length;
            l = r + 1;
        }
        return result;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Longest Non-Decreasing Subarray After Replacing at Most One Element");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}