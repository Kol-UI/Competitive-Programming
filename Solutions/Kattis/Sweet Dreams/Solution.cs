// Sweet Dreams
namespace CompetitiveProgramming.Kattis.SweetDreams;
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
        string[] first = Console.ReadLine().Split();
        long xb = long.Parse(first[0]);
        long yb = long.Parse(first[1]);

        long md = 1000000000;
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            string[] xy = Console.ReadLine().Split();
            long x = long.Parse(xy[0]);
            long y = long.Parse(xy[1]);

            long d = (x - xb) * (x - xb) + (y - yb) * (y - yb);
            if (d < md) md = d;
        }

        Console.WriteLine(md <= 64 ? "NO" : "YES");
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Sweet Dreams");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}