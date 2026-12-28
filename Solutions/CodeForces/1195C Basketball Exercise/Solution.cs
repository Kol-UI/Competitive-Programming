// Basketball Exercise
namespace CompetitiveProgramming.CodeForces.BasketballExercise;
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
        long n = long.Parse(Console.ReadLine());

        long[] a = new long[n];
        string[] aVals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) a[p] = long.Parse(aVals[p]);

        long[] b = new long[n];
        string[] bVals = Console.ReadLine().Split();
        for (long p = 0; p < n; p++) b[p] = long.Parse(bVals[p]);

        long[] fa = new long[n];
        long[] fb = new long[n];
        long[] fc = new long[n];

        fa[0] = a[0];
        fb[0] = b[0];
        fc[0] = 0;

        for (long p = 1; p < n; p++)
        {
            fa[p] = a[p] + (fb[p - 1] > fc[p - 1] ? fb[p - 1] : fc[p - 1]);
            fb[p] = b[p] + (fa[p - 1] > fc[p - 1] ? fa[p - 1] : fc[p - 1]);
            fc[p] = (fa[p - 1] > fb[p - 1] ? fa[p - 1] : fb[p - 1]);
        }

        long ans = fa[n - 1] > fb[n - 1] ? fa[n - 1] : fb[n - 1];
        Console.WriteLine(ans);
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Basketball Exercise");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1400);
    }
}