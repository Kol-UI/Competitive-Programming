// Not Sitting
namespace CompetitiveProgramming.CodeForces.NotSitting;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Collections.Generic;
using System.Text;

class Solution
{
    static void Main()
    {
        long t = long.Parse(Console.ReadLine());
        var sb = new StringBuilder();

        while (t-- > 0)
        {
            string[] first = Console.ReadLine().Split();
            long n = long.Parse(first[0]);
            long m = long.Parse(first[1]);

            List<long> v = new List<long>();

            for (long row = 1; row <= n; row++)
            {
                for (long col = 1; col <= m; col++)
                {
                    long da = (row - 1) + (col - 1);
                    long db = (row - 1) + (m - col);
                    long dc = (n - row) + (col - 1);
                    long dd = (n - row) + (m - col);

                    long mx = da > db ? da : db;
                    if (dc > mx) mx = dc;
                    if (dd > mx) mx = dd;

                    v.Add(mx);
                }
            }

            v.Sort();
            for (int p = 0; p < v.Count; p++)
                sb.Append(v[p]).Append(' ');
            sb.AppendLine();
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
        StyleHelper.Title("Not Sitting");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}