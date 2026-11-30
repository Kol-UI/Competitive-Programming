// Count of Unfinished Tasks After Each Shift
namespace CompetitiveProgramming.LeetCode.CountofUnfinishedTasksAfterEachShift;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int[] CountTasks(int[] tasks, int[] shifts)
    {
        int m = tasks.Length;

        long[] pref = new long[m + 1];
        for (int i = 0; i < m; i++)
            pref[i + 1] = pref[i] + tasks[i];

        int[] ans = new int[shifts.Length];

        int idx = 0;
        long leftover = 0;

        for (int i = 0; i < shifts.Length; i++)
        {
            long total = pref[idx] + leftover + shifts[i];

            int ub = UpperBound(pref, total);

            if (ub == m + 1)
            {
                idx = 0;
                leftover = 0;
                ans[i] = 0;
            } 
            else
            {
                idx = ub - 1;
                ans[i] = m - idx;
                leftover = total - pref[idx];
            }
        }

        return ans;
    }

    private int UpperBound(long[] arr, long target)
    {
        int l = 0, r = arr.Length;
        while (l < r) {
            int mid = l + (r - l) / 2;
            if (arr[mid] <= target)
                l = mid + 1;
            else
                r = mid;
        }
        return l;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int[]>(solution.CountTasks([1,4,4], [9,1,4]), [0,2,1]),
            ResultTester.CheckResult<int[]>(solution.CountTasks([2,3,4], [20,4,5]), [0,2,0]),
            ResultTester.CheckResult<int[]>(solution.CountTasks([4,2], [3,6,1]), [2,0,2]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Count of Unfinished Tasks After Each Shift");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}