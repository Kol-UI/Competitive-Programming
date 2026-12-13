// Space Race
namespace CompetitiveProgramming.Kattis.SpaceRace;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604
#pragma warning disable CS8600

using System;
using System.Globalization;

class Solution
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        double d = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

        string win = null;
        double best = 0;

        for (int i = 0; i < n; i++)
        {
            string[] parts = Console.ReadLine().Split();
            string name = parts[0];
            double v = double.Parse(parts[1], CultureInfo.InvariantCulture);
            double r = double.Parse(parts[2], CultureInfo.InvariantCulture);

            double t = d / v;
            double rat = r / t;
            double score = v / rat;

            if (score > best)
            {
                best = score;
                win = name;
            }
        }

        Console.WriteLine(win);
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
        StyleHelper.Title("Space Race");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}