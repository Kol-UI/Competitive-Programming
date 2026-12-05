// Co-growing Sequence
namespace CompetitiveProgramming.CodeForces.CogrowingSequence;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8600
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
            long n = long.Parse(Console.ReadLine());
            var vals = new List<long>();
            string line;
            while (vals.Count < n)
            {
                line = Console.ReadLine();
                if (line == null) break;
                foreach (var tok in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                    vals.Add(long.Parse(tok));
            }

            long prev = vals[0];
            sb.Append("0 ");
            for (int p = 1; p < n; p++)
            {
                long x = vals[p];
                long y = prev & (~x);
                prev = x ^ y;
                sb.Append(y).Append(' ');
            }
            sb.AppendLine();
        }

        Console.Write(sb.ToString());
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8600
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Co-growing Sequence");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}