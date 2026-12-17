// Melting Snow
namespace CompetitiveProgramming.Kattis.MeltingSnow;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;
using System.Globalization;

class Solution
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        double s = double.Parse(input[0], CultureInfo.InvariantCulture);
        double p = double.Parse(input[1], CultureInfo.InvariantCulture);

        p = 1 - p / 100;
        double ans = s / (1 - p);

        Console.WriteLine(ans.ToString(CultureInfo.InvariantCulture));
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Melting Snow");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}