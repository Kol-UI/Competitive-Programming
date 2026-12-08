// Remove the Ends
namespace CompetitiveProgramming.CodeForces.RemovetheEnds;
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
            List<long> v = new List<long>();
            long cs = 0;

            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
            {
                long x = long.Parse(vals[p]);
                if ((cs >= 0 && x > 0) || (cs <= 0 && x < 0)) cs += x;
                else { v.Add(cs); cs = x; }
            }
            v.Add(cs);

            for (int p = 0; p < v.Count; p++)
            {
                if (v[p] < 0) continue;
                v[p] += (p >= 2 ? v[p - 2] : 0);
            }

            for (int p = v.Count - 1; p >= 0; p--)
            {
                if (v[p] > 0) continue;
                v[p] += (p + 2 < v.Count ? v[p + 2] : 0);
            }

            long ans = 0;
            for (int p = 0; p < v.Count; p++)
            {
                long tst;
                if (v[p] > 0) tst = v[p] - (p + 1 < v.Count ? v[p + 1] : 0);
                else tst = -v[p] + (p > 0 ? v[p - 1] : 0);
                if (tst > ans) ans = tst;
            }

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
        StyleHelper.Title("Remove the Ends");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}