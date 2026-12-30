// Maximum Median
namespace CompetitiveProgramming.CodeForces.MaximumMedian;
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
        long k = long.Parse(first[1]);

        long[] a = new long[n];
        string[] vals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) a[p] = long.Parse(vals[p]);

        Array.Sort(a);

        long mid = n / 2;
        long res = a[mid];

        for (long p = n / 2; p + 1 < n; p++)
        {
            long diff = a[p + 1] - res;
            long dist = p + 1 - mid;
            long add = diff < (k / dist) ? diff : (k / dist);
            res += add;
            k -= add * dist;
        }

        res += (2 * k) / (n + 1);
        Console.WriteLine(res);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Maximum Median");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1400);
    }
}