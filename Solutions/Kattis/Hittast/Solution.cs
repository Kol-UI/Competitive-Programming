// Hittast
namespace CompetitiveProgramming.Kattis.Hittast;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;
using System.Collections.Generic;

class Solution
{
    const int mxN = 100005;
    const long INF = long.MaxValue / 4;

    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        long n = long.Parse(first[0]);
        long m = long.Parse(first[1]);

        long[] price = new long[n];
        string[] priceVals = Console.ReadLine().Split();
        for (int i = 0; i < n; i++) price[i] = long.Parse(priceVals[i]);

        List<(long v, long w)>[] aadj = new List<(long, long)>[n];
        List<(long v, long w)>[] badj = new List<(long, long)>[n];
        for (int i = 0; i < n; i++)
        {
            aadj[i] = new List<(long, long)>();
            badj[i] = new List<(long, long)>();
        }

        for (int i = 0; i < m; i++)
        {
            string[] vals = Console.ReadLine().Split();
            long u = long.Parse(vals[0]) - 1;
            long v = long.Parse(vals[1]) - 1;
            long wa = long.Parse(vals[2]);
            long wb = long.Parse(vals[3]);

            aadj[u].Add((v, wa));
            aadj[v].Add((u, wa));
            badj[u].Add((v, wb));
            badj[v].Add((u, wb));
        }

        long[] dista = new long[n];
        long[] distb = new long[n];
        for (int i = 0; i < n; i++)
        {
            dista[i] = INF;
            distb[i] = INF;
        }

        dista[0] = 0;
        distb[n - 1] = 0;

        var pq = new PriorityQueue<(long d, long u), long>();
        pq.Enqueue((0, 0), 0);

        while (pq.Count > 0)
        {
            var (d, u) = pq.Dequeue();
            if (dista[u] < d) continue;

            foreach (var (v, w) in aadj[u])
            {
                if (dista[v] > dista[u] + w)
                {
                    dista[v] = dista[u] + w;
                    pq.Enqueue((dista[v], v), dista[v]);
                }
            }
        }

        pq.Enqueue((0, n - 1), 0);

        while (pq.Count > 0)
        {
            var (d, u) = pq.Dequeue();
            if (distb[u] < d) continue;

            foreach (var (v, w) in badj[u])
            {
                if (distb[v] > distb[u] + w)
                {
                    distb[v] = distb[u] + w;
                    pq.Enqueue((distb[v], v), distb[v]);
                }
            }
        }

        long ans = INF;
        for (int i = 0; i < n; i++)
        {
            long cand = dista[i] + distb[i] + price[i];
            if (cand < ans) ans = cand;
        }

        Console.WriteLine(ans);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Hittast");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}