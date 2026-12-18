// Permutation Game
namespace CompetitiveProgramming.CodeForces.PermutationGame;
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
            long k = long.Parse(first[1]);
            long pb = long.Parse(first[2]);
            long ps = long.Parse(first[3]);

            long[] m = new long[n + 1];
            string[] mVals = Console.ReadLine().Split();
            for (long p = 1; p <= n; p++) m[p] = long.Parse(mVals[p - 1]);

            long[] a = new long[n + 1];
            string[] aVals = Console.ReadLine().Split();
            for (long p = 1; p <= n; p++) a[p] = long.Parse(aVals[p - 1]);

            long idxb = pb, csb = 0, kb = k, scoreb = 0;
            do
            {
                long cand = csb + kb * a[idxb];
                if (cand > scoreb) scoreb = cand;
                csb += a[idxb];
                kb--;
                idxb = m[idxb];
            } while (kb > 0 && idxb != pb);

            long idxs = ps, css = 0, ks = k, scores = 0;
            do
            {
                long cand = css + ks * a[idxs];
                if (cand > scores) scores = cand;
                css += a[idxs];
                ks--;
                idxs = m[idxs];
            } while (ks > 0 && idxs != ps);

            if (scoreb == scores) Console.WriteLine("Draw");
            else Console.WriteLine(scoreb > scores ? "Bodya" : "Sasha");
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
        StyleHelper.Title("Permutation Game");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}