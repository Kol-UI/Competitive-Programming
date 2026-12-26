// Average Sleep Time
namespace CompetitiveProgramming.CodeForces.AverageSleepTime;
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
        string[] first = Console.ReadLine().Split();
        long n = long.Parse(first[0]);
        long k = long.Parse(first[1]);

        double total = 0;
        string[] vals = Console.ReadLine().Split();

        for (long p = 1; p <= n; p++)
        {
            double x = double.Parse(vals[p - 1], CultureInfo.InvariantCulture);

            double multA = k < n - k + 1 ? k : n - k + 1;
            double multB = p < n - p + 1 ? p : n - p + 1;
            double mult = multA < multB ? multA : multB;

            total += mult * x;
        }

        double average = total / (n - k + 1);
        Console.WriteLine(average.ToString("F7", CultureInfo.InvariantCulture));
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Average Sleep Time");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}