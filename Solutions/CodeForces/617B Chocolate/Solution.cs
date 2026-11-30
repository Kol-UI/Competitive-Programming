// Chocolate
namespace CompetitiveProgramming.CodeForces.Chocolate;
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
        int n = int.Parse(Console.ReadLine());
        List<long> pos = new List<long>();

        string[] vals = Console.ReadLine().Split();
        for (int p = 0; p < n; p++)
        {
            int x = int.Parse(vals[p]);
            if (x == 1) pos.Add(p);
        }

        long total = pos.Count == 0 ? 0 : 1;
        for (int p = 1; p < pos.Count; p++)
            total *= (pos[p] - pos[p - 1]);

        Console.WriteLine(total);
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Chocolate");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}