// Geezer Scripts
namespace CompetitiveProgramming.Kattis.GeezerScripts;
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
        long A = long.Parse(first[0]);
        long H = long.Parse(first[1]);

        string[] second = Console.ReadLine().Split();
        int n = int.Parse(second[0]);
        int m = int.Parse(second[1]);

        List<(long v, long a, long h)>[] adj = new List<(long, long, long)>[n];
        for (int i = 0; i < n; i++) adj[i] = new List<(long, long, long)>();

        for (int i = 0; i < m; i++)
        {
            string[] vals = Console.ReadLine().Split();
            long u = long.Parse(vals[0]) - 1;
            long v = long.Parse(vals[1]) - 1;
            long a = long.Parse(vals[2]);
            long h = long.Parse(vals[3]);
            adj[u].Add((v, a, h));
        }

        long[] maxh = new long[n];
        maxh[0] = H;

        var pq = new PriorityQueue<(long hp, long u), long>();
        pq.Enqueue((H, 0), -H);

        while (pq.Count > 0)
        {
            var (hp, u) = pq.Dequeue();
            if (maxh[u] > hp) continue;

            foreach (var (v, a, h) in adj[u])
            {
                long needattack = (h + A - 1) / A;

                if (hp - (needattack - 1) * a > 0)
                {
                    long nhp = hp - (needattack - 1) * a;

                    if (maxh[v] < nhp)
                    {
                        maxh[v] = nhp;
                        pq.Enqueue((maxh[v], v), -maxh[v]);
                    }
                }
            }
        }

        if (maxh[n - 1] == 0)
            Console.WriteLine("Oh no");
        else
            Console.WriteLine(maxh[n - 1]);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Geezer Scripts");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}