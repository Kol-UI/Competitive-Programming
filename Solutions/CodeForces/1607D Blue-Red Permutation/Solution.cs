// Blue-Red Permutation
namespace CompetitiveProgramming.CodeForces.BlueRedPermutation;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604
#pragma warning disable CS8600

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
            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) v[p] = long.Parse(vals[p]);

            string s = Console.ReadLine();

            List<long> b = new List<long>();
            List<long> r = new List<long>();

            for (long p = 0; p < n; p++)
            {
                if (s[(int)p] == 'B') b.Add(v[p]);
                else r.Add(v[p]);
            }

            b.Sort();
            r.Sort();

            bool res = true;

            for (int p = 1; p <= b.Count; p++)
            {
                if (p > b[p - 1]) { res = false; break; }
            }

            if (res)
            {
                for (int p = (int)b.Count + 1; p <= n; p++)
                {
                    if (p < r[p - (int)b.Count - 1]) { res = false; break; }
                }
            }

            Console.WriteLine(res ? "YES" : "NO");
        }
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Blue-Red Permutation");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}