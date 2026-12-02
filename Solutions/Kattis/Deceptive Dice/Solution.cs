// Deceptive Dice
namespace CompetitiveProgramming.Kattis.DeceptiveDice;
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
        int n = int.Parse(first[0]);
        int k = int.Parse(first[1]);

        double[] opt = new double[k];

        for (int i = 0; i < k; i++)
        {
            double sm = 0.0;
            for (int j = 1; j <= n; j++)
            {
                double prv = i == 0 ? 0.0 : opt[i - 1];
                if (j > prv) sm += j;
                else sm += prv;
            }
            opt[i] = sm / (double)n;
        }

        Console.WriteLine(opt[k - 1].ToString("F15", CultureInfo.InvariantCulture));
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Deceptive Dice");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}