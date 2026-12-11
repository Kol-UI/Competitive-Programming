// Replace Elements in an Array
namespace CompetitiveProgramming.LeetCode.ReplaceElementsinanArray;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        Dictionary<int, int> mpp = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
        {
            mpp[nums[i]] = i;
        }

        foreach (int[] it in operations)
        {
            int oldVal = it[0];
            int newVal = it[1];
            int idx = mpp[oldVal];
            mpp.Remove(oldVal);
            mpp[newVal] = idx;
            nums[idx] = newVal;
        }

        return nums;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int[]>(solution.ArrayChange([1,2,4,6], [[1,3],[4,7],[6,1]]), [3,2,7,1]),
            ResultTester.CheckResult<int[]>(solution.ArrayChange([1,2], [[1,3],[2,1],[3,2]]), [2,1]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Replace Elements in an Array");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}