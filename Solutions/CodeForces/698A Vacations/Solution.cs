// Vacations
namespace CompetitiveProgramming.CodeForces.Vacations;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8600

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        const int N = 3;
        const int INF = 10000;

        int n = int.Parse(Console.ReadLine().Trim());

        var vals = new List<int>();
        while (vals.Count < n)
        {
            string line = Console.ReadLine();
            if (line == null) break;
            foreach (var tok in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                vals.Add(int.Parse(tok));
        }

        int[][] dp = new int[N][];
        for (int i = 0; i < N; i++)
            dp[i] = new int[n + 1];

        for (int p = 1; p <= n; p++)
        {
            int a = vals[p - 1];
            dp[0][p] = 1 + Math.Min(dp[0][p - 1], Math.Min(dp[1][p - 1], dp[2][p - 1]));
            dp[1][p] = (a == 0 || a == 1) ? INF : Math.Min(dp[0][p - 1], dp[2][p - 1]);
            dp[2][p] = (a == 0 || a == 2) ? INF : Math.Min(dp[0][p - 1], dp[1][p - 1]);
        }

        Console.WriteLine(Math.Min(dp[0][n], Math.Min(dp[1][n], dp[2][n])));
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Title");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1400);
    }
}