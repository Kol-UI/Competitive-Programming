// Number of Intersecting Interval Pairs II
namespace CompetitiveProgramming.LeetCode.NumberofIntersectingIntervalPairsII;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

using System;

public class Solution
{
    public long CountIntersectingIntervals(int[][] intervals)
    {
        Array.Sort(intervals, (x, y) => x[0] - y[0]);
        long totalIntersectingIntervals = 0;
        for (int i = 0; i < intervals.Length - 1; ++i)
        {
            int index = SearchUpperBoundInsertionIndex(intervals, i + 1, intervals[i][1]);
            totalIntersectingIntervals += index - i - 1;
        }
        return totalIntersectingIntervals;
    }

    private static int SearchUpperBoundInsertionIndex(int[][] intervals, int startIndex, int target)
    {
        int left = startIndex;
        int right = intervals.Length - 1;

        while (left <= right)
        {
            int middle = left + (right - left) / 2;
            if (intervals[middle][0] <= target)
            {
                left = middle + 1;
            }
            else
            {
                right = middle - 1;
            }
        }
        return left;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<long>(solution.CountIntersectingIntervals([[1,2],[2,3],[3,4]]), 2),
            ResultTester.CheckResult<long>(solution.CountIntersectingIntervals([[1,5],[2,4],[3,6]]), 3),
            ResultTester.CheckResult<long>(solution.CountIntersectingIntervals([[1,2],[3,4],[5,6]]), 0),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Number of Intersecting Interval Pairs II");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}