// Canine poetry
namespace CompetitiveProgramming.Kattis.Caninepoetry;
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
            char[] s = Console.ReadLine().ToCharArray();
            long cnt = 0;

            if (s.Length > 1 && s[1] == s[0]) { cnt++; s[1] = 'X'; }

            for (int p = 2; p < s.Length; p++)
            {
                if (s[p - 1] == s[p]) { s[p] = 'X'; cnt++; }
                else if (s[p - 2] == s[p]) { s[p] = 'X'; cnt++; }
            }

            Console.WriteLine(cnt);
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
        StyleHelper.Title("Canine poetry");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}