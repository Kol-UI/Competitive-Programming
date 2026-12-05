// 1709
namespace CompetitiveProgramming.CodeForces.CF1709;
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
        var sb = new System.Text.StringBuilder();

        while (t-- > 0)
        {
            long n = long.Parse(Console.ReadLine());

            long[] a = Array.ConvertAll(Console.ReadLine().Split(), long.Parse);
            long[] b = Array.ConvertAll(Console.ReadLine().Split(), long.Parse);

            var w = new List<(long, long)>();

            for (long p = 0; p < n; p++)
            {
                for (long q = 0; q < n - 1; q++)
                {
                    if (a[q] <= a[q + 1]) continue;
                    long tmp = a[q]; a[q] = a[q + 1]; a[q + 1] = tmp;
                    w.Add((1, q + 1));
                }
            }

            for (long p = 0; p < n; p++)
            {
                for (long q = 0; q < n - 1; q++)
                {
                    if (b[q] <= b[q + 1]) continue;
                    long tmp = b[q]; b[q] = b[q + 1]; b[q + 1] = tmp;
                    w.Add((2, q + 1));
                }
            }

            for (long p = 0; p < n; p++)
            {
                if (a[p] <= b[p]) continue;
                long tmp = a[p]; a[p] = b[p]; b[p] = tmp;
                w.Add((3, p + 1));
            }

            sb.AppendLine(w.Count.ToString());
            foreach (var (x, y) in w)
                sb.AppendLine(x + " " + y);
        }

        Console.Write(sb.ToString());
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("1709");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}