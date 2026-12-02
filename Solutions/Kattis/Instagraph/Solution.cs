// Instagraph
namespace CompetitiveProgramming.Kattis.Instagraph;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        int n = int.Parse(first[0]);
        int m = int.Parse(first[1]);

        HashSet<(int, int)> isadj = new HashSet<(int, int)>();
        List<int>[] radj = new List<int>[n];
        for (int i = 0; i < n; i++) radj[i] = new List<int>();

        for (int i = 0; i < m; i++)
        {
            string[] uv = Console.ReadLine().Split();
            int u = int.Parse(uv[0]) - 1;
            int v = int.Parse(uv[1]) - 1;

            if (u == v) continue;
            isadj.Add((u, v));
            radj[v].Add(u);
        }

        int ans = 0;
        int ansi = 1;

        for (int i = 0; i < n; i++)
        {
            int sz = 0;
            foreach (int j in radj[i])
            {
                if (!isadj.Contains((i, j))) sz++;
            }
            if (sz > ans)
            {
                ans = sz;
                ansi = i + 1;
            }
        }

        Console.WriteLine(ansi + " " + ans);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Instagraph");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}