// pspspsps
namespace CompetitiveProgramming.CodeForces.pspspsps;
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
            long n = long.Parse(Console.ReadLine());
            char[] s = Console.ReadLine().ToCharArray();

            if (s[0] == 's') s[0] = '.';
            if (s[s.Length - 1] == 'p') s[s.Length - 1] = '.';

            bool fs = false, fp = false;
            for (int p = 0; p < s.Length && !(fs && fp); p++)
            {
                if (s[p] == 's') fs = true;
                else if (s[p] == 'p') fp = true;
            }

            Console.WriteLine(fs && fp ? "NO" : "YES");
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
        StyleHelper.Title("pspspsps");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}