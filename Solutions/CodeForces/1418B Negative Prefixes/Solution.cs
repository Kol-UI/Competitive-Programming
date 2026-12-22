// Negative Prefixes
namespace CompetitiveProgramming.CodeForces.NegativePrefixes;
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
        long t = long.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            long n = long.Parse(Console.ReadLine());

            long[] v = new long[n];
            string[] vVals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) v[p] = long.Parse(vVals[p]);

            int[] locked = new int[n];
            string[] lVals = Console.ReadLine().Split();
            List<long> vl = new List<long>();
            List<long> vu = new List<long>();

            for (long p = 0; p < n; p++)
            {
                locked[p] = int.Parse(lVals[p]);
                if (locked[p] != 0) vl.Add(v[p]);
                else vu.Add(v[p]);
            }

            vu.Sort();
            vu.Reverse();

            int a = 0, b = 0;
            for (long p = 0; p < n; p++)
            {
                long val = locked[p] != 0 ? vl[a++] : vu[b++];
                Console.Write(val + " ");
            }
            Console.WriteLine();
        }
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Negative Prefixes");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}