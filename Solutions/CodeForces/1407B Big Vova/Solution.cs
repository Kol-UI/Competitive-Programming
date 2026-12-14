// Big Vova
namespace CompetitiveProgramming.CodeForces.BigVova;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static long Gcd(long a, long b) => b == 0 ? a : Gcd(b, a % b);

    static void Main()
    {
        long t = long.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            long n = long.Parse(Console.ReadLine());
            List<long> a = new List<long>();
            List<long> b = new List<long>();

            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) a.Add(long.Parse(vals[p]));

            long last = 0;
            while (a.Count > 0)
            {
                long best = 0, argbest = 0;
                foreach (long it in a)
                {
                    long test = Gcd(last, it);
                    if (test >= best) { best = test; argbest = it; }
                }

                b.Add(argbest);
                a.Remove(argbest);
                last = Gcd(last, argbest);
            }

            Console.WriteLine(string.Join(" ", b));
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
        StyleHelper.Title("Big Vova");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}