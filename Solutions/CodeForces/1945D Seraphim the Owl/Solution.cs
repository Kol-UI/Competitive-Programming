// Seraphim the Owl
namespace CompetitiveProgramming.CodeForces.SeraphimtheOwl;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;

class Solution
{
    static void Main()
    {
        long t = long.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            string[] first = Console.ReadLine().Split();
            long n = long.Parse(first[0]);
            long m = long.Parse(first[1]);

            long[] a = new long[n];
            string[] aVals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) a[p] = long.Parse(aVals[p]);

            long[] b = new long[n];
            string[] bVals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) b[p] = long.Parse(bVals[p]);

            long prev = 0, rbs = 0;
            long[] f = new long[n];

            for (long p = n - 1; p >= 0; p--)
            {
                f[p] = a[p] + rbs + prev;
                rbs += b[p];
                if (a[p] <= b[p]) { rbs = 0; prev = f[p]; }
            }

            long ans = f[0];
            for (long p = 0; p < m; p++)
                if (f[p] < ans) ans = f[p];

            Console.WriteLine(ans);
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
        StyleHelper.Title("Seraphim the Owl");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}