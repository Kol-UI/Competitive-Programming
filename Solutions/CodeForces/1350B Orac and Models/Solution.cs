// Orac and Models
namespace CompetitiveProgramming.CodeForces.OracandModels;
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
            long n = long.Parse(Console.ReadLine());

            long[] s = new long[n + 1];
            string[] vals = Console.ReadLine().Split();
            for (long p = 1; p <= n; p++) s[p] = long.Parse(vals[p - 1]);

            long[] a = new long[n + 1];
            for (long p = 1; p <= n; p++) a[p] = 1;

            long mx = 1;
            for (long p = 1; p <= n; p++)
            {
                for (long q = 2 * p; q <= n; q += p)
                {
                    if (s[p] < s[q])
                    {
                        if (a[p] + 1 > a[q]) a[q] = a[p] + 1;
                        if (a[q] > mx) mx = a[q];
                    }
                }
            }

            Console.WriteLine(mx);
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
        StyleHelper.Title("Orac and Models");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1400);
    }
}