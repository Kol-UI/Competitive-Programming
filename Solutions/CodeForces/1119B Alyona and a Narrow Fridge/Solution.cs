// Alyona and a Narrow Fridge
namespace CompetitiveProgramming.CodeForces.AlyonaandaNarrowFridge;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;

class Solution
{
    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        long n = long.Parse(first[0]);
        long h = long.Parse(first[1]);

        long[] a = new long[n];
        string[] vals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) a[p] = long.Parse(vals[p]);

        long[] v = new long[n];
        int size = 0;
        long best = 0;

        for (long p = 0; p < n; p++)
        {
            v[size++] = a[p];
            Array.Sort(v, 0, size);

            long sum = 0;
            for (long q = p % 2; q <= p; q += 2) sum += v[q];

            if (sum <= h) best = p + 1;
            else break;
        }

        Console.WriteLine(best);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Alyona and a Narrow Fridge");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}