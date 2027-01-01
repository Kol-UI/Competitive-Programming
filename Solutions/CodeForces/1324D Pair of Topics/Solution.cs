// Pair of Topics
namespace CompetitiveProgramming.CodeForces.PairofTopics;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        long n = long.Parse(Console.ReadLine());

        long[] a = new long[n];
        string[] aVals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) a[p] = long.Parse(aVals[p]);

        long[] b = new long[n];
        string[] bVals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) b[p] = long.Parse(bVals[p]);

        List<long> dp = new List<long>();
        List<long> dn = new List<long>();

        for (long p = 0; p < n; p++)
        {
            long diff = a[p] - b[p];
            if (diff > 0) dp.Add(diff);
            else dn.Add(diff);
        }

        dn.Sort();
        dp.Sort();
        dp.Reverse();

        long lenpos = dp.Count;
        long cnt = lenpos * (lenpos - 1) / 2;
        long idx = 0;

        for (int k = 0; k < dn.Count; k++)
        {
            long cur = dn[k];
            while (idx < dp.Count && cur + dp[(int)idx] > 0) idx++;
            cnt += idx;
        }

        Console.WriteLine(cnt);
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Pair of Topics");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1400);
    }
}