// Cost of the Array
namespace CompetitiveProgramming.CodeForces.CostoftheArray;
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

            long[] a = new long[n];
            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++) a[p] = long.Parse(vals[p]);

            k /= 2;

            long res = k + 1;

            if (n == 2 * k)
            {
                for (int p = 1; p < n; p += 2)
                {
                    if (a[p] == (p + 1) / 2) continue;
                    res = (p + 1) / 2;
                    break;
                }
            }
            else
            {
                res = 2;
                for (int p = 1; p <= n - 2 * k + 1; p++)
                {
                    if (a[p] != 1) { res = 1; break; }
                }
            }

            Console.WriteLine(res);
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
        StyleHelper.Title("Cost of the Array");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}