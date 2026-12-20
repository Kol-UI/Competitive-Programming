// Sum of Subarray Ranges
namespace CompetitiveProgramming.LeetCode.SumofSubarrayRanges;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public long SubArrayRanges(int[] nums)
    {
        Stack<int> stk = new();

        stk.Push(-1);
        long result = 0;
        for (int r = 0; r <= nums.Length; ++r)
        {
            int cur = r < nums.Length ? nums[r] : int.MaxValue;

            while (stk.Peek() != -1 && cur >= nums[stk.Peek()])
            {
                int mid = stk.Pop();
                int left = mid - stk.Peek();
                int right = r - mid;
                result += (1L * left * right * nums[mid]);
            }
            stk.Push(r);
        }
        stk.Clear();
        stk.Push(-1);
        for (int r = 0; r <= nums.Length; ++r)
        {
            int cur = r < nums.Length ? nums[r] : int.MinValue;

            while (stk.Peek() != -1 && cur <= nums[stk.Peek()])
            {
                int mid = stk.Pop();
                int left = mid - stk.Peek();
                int right = r - mid;
                result -= (1L * left * right * nums[mid]);
            }
            stk.Push(r);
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
            ResultTester.CheckResult<long>(solution.SubArrayRanges([1,2,3]), 4),
            ResultTester.CheckResult<long>(solution.SubArrayRanges([1,3,3]), 4),
            ResultTester.CheckResult<long>(solution.SubArrayRanges([4,-2,-3,4,1]), 59),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Sum of Subarray Ranges");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}