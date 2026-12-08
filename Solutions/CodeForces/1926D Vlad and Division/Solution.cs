// Vlad and Division
namespace CompetitiveProgramming.CodeForces.VladandDivision;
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
            Dictionary<uint, int> m = new Dictionary<uint, int>();
            long cnt = 0;

            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
            {
                uint x = uint.Parse(vals[p]);
                uint y = ~x - (1u << 31);

                if (m.ContainsKey(y) && m[y] > 0) m[y]--;
                else
                {
                    cnt++;
                    if (m.ContainsKey(x)) m[x]++;
                    else m[x] = 1;
                }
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
        StyleHelper.Title("Vlad and Division");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}