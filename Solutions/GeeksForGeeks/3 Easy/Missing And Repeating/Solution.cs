// Missing And Repeating
namespace CompetitiveProgramming.GeeksForGeeks.Easy.MissingAndRepeating;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

using System;
using System.Collections.Generic;

class Solution
{
    public List<int> findTwoElement(int[] arr)
    {
        long d1 = 0;
        long d2 = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            long value = arr[i];
            long expected = i + 1;

            d1 += value - expected;
            d2 += value * value - expected * expected;
        }

        long sum = d2 / d1;
        long repeating = (d1 + sum) / 2;
        long missing = repeating - d1;

        return new List<int> { (int)repeating, (int)missing };
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<List<int>>(solution.findTwoElement([2, 2]), [2, 1]),
            ResultTester.CheckResult<List<int>>(solution.findTwoElement([1, 3, 3]), [3, 2]),
            ResultTester.CheckResult<List<int>>(solution.findTwoElement([4, 3, 6, 2, 1, 1]), [1, 5]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Missing And Repeating");
        ResultTester.CheckCurrentSolution(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG, Test.TestCases());
    }
}