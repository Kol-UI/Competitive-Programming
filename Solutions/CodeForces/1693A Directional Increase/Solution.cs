// Directional Increase
namespace CompetitiveProgramming.CodeForces.DirectionalIncrease;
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
            long[] a = new long[n];
            bool ans = true;

            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
            {
                a[p] = long.Parse(vals[p]);
                if (p > 0) a[p] += a[p - 1];
                if (a[p] < 0) ans = false;
            }

            if (a[n - 1] != 0) ans = false;

            bool zero = false;
            for (long p = 0; ans && p < n; p++)
            {
                if (a[p] != 0 && zero) ans = false;
                else if (a[p] == 0) zero = true;
            }

            Console.WriteLine(ans ? "Yes" : "No");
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
        StyleHelper.Title("Directional Increase");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}