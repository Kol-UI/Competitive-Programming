// Absolute Zero
namespace CompetitiveProgramming.CodeForces.AbsoluteZero;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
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
            string[] vals = Console.ReadLine().Split();

            bool odd = false, even = false;
            for (long p = 0; p < n; p++)
            {
                long x = long.Parse(vals[p]);
                if (x % 2 != 0) odd = true;
                else even = true;
            }

            if (odd && even)
            {
                sb.AppendLine("-1");
                continue;
            }

            sb.AppendLine((30 + (even ? 1 : 0)).ToString());
            for (int p = 29; p >= 0; p--)
            {
                sb.Append(1L << p).Append(' ');
            }
            if (even) sb.Append("1");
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
        StyleHelper.Title("Absolute Zero");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}