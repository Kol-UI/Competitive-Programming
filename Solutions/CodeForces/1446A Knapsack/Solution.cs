// Knapsack
namespace CompetitiveProgramming.CodeForces.Knapsack;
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
            string[] first = Console.ReadLine().Split();
            long n = long.Parse(first[0]);
            long cap = long.Parse(first[1]);

            (long, long)[] w = new (long, long)[n];
            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
                w[p] = (long.Parse(vals[p]), p + 1);

            Array.Sort(w, (x, y) =>
            {
                int cmp = x.Item1.CompareTo(y.Item1);
                if (cmp != 0) return cmp;
                return x.Item2.CompareTo(y.Item2);
            });

            List<long> res = new List<long>();
            long cs = 0;

            for (long p = 0; p < n; p++)
            {
                long cur = w[p].Item1;
                long which = w[p].Item2;
                long tst = cs + cur;

                if (2 * tst < cap) { cs += cur; res.Add(which); }
                else if (cap <= 2 * tst && tst <= cap) { cs += cur; res.Add(which); break; }
                else if (cur <= cap) { cs = cur; res = new List<long> { which }; break; }
                else { res = new List<long>(); break; }
            }

            if (cap <= 2 * cs && cs <= cap && res.Count > 0)
            {
                Console.WriteLine(res.Count);
                Console.WriteLine(string.Join(" ", res));
            }
            else
            {
                Console.WriteLine(-1);
            }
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
        StyleHelper.Title("Knapsack");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}