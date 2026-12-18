// Particles
namespace CompetitiveProgramming.CodeForces.Particles;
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
            bool allneg = true;
            long mx = -1000000007;
            long[] v = new long[n];

            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
            {
                v[p] = long.Parse(vals[p]);
                if (v[p] > 0) allneg = false;
                if (allneg && v[p] > mx) mx = v[p];
            }

            if (allneg)
            {
                Console.WriteLine(mx);
                continue;
            }

            long z = 0, a = 0;
            for (long p = 0; p < n; p++)
            {
                if (v[p] < 0) continue;
                if (p % 2 != 0) a += v[p];
                else z += v[p];
            }

            Console.WriteLine(a > z ? a : z);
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
        StyleHelper.Title("Particles");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}