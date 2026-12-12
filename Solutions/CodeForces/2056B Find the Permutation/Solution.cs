// Find the Permutation
namespace CompetitiveProgramming.CodeForces.FindthePermutation;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604
#pragma warning disable CS8600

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
            long n = long.Parse(Console.ReadLine());
            long[] v = new long[n];

            for (long p = 0; p < n; p++)
            {
                string s = Console.ReadLine();
                long dist = 0;
                for (long u = 0; u < s.Length; u++)
                {
                    if (s[(int)u] == '0' && u < p) dist++;
                    if (s[(int)u] == '1' && u > p) dist++;
                }
                v[n - 1 - dist] = p + 1;
            }

            for (long p = 0; p < n; p++) sb.Append(v[p]).Append(' ');
            sb.AppendLine();
        }

        Console.Write(sb.ToString());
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
        StyleHelper.Title("Find the Permutation");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}