// Lost On Campus
namespace CompetitiveProgramming.Kattis.LostOnCampus;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8601

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        int m = int.Parse(first[0]);
        int n = int.Parse(first[1]);

        string[] grid = new string[n];
        for (int i = 0; i < n; i++) grid[i] = Console.ReadLine();

        var q = new PriorityQueue<(int d, int i, int j), int>();

        const int INF = 100000;

        int[][] dist = new int[n][];
        for (int i = 0; i < n; i++)
        {
            dist[i] = new int[m];
            for (int j = 0; j < m; j++) dist[i][j] = INF;
        }

        var exits = new List<(int, int)>();

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (grid[i][j] == '*')
                {
                    q.Enqueue((0, i, j), 0);
                    dist[i][j] = 0;
                }
                if (grid[i][j] == 'E')
                {
                    exits.Add((i, j));
                }
            }
        }

        int[] di = { -1, 1, 0, 0 };
        int[] dj = { 0, 0, -1, 1 };

        while (q.Count > 0)
        {
            var (d, i, j) = q.Dequeue();
            if (dist[i][j] < d) continue;

            for (int k = 0; k < 4; k++)
            {
                int ni = i + di[k];
                int nj = j + dj[k];
                if (ni < 0 || ni >= n || nj < 0 || nj >= m) continue;
                if (grid[ni][nj] == '#') continue;

                int w = grid[ni][nj] == 'D' ? 1 : 0;

                if (dist[ni][nj] > dist[i][j] + w)
                {
                    dist[ni][nj] = dist[i][j] + w;
                    q.Enqueue((dist[ni][nj], ni, nj), dist[ni][nj]);
                }
            }
        }

        int ans = INF;
        foreach (var (ei, ej) in exits)
            if (dist[ei][ej] < ans) ans = dist[ei][ej];

        if (ans >= INF) Console.WriteLine("NOT POSSIBLE");
        else Console.WriteLine(ans);
    }
}

#pragma warning restore CS8601
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Lost On Campus");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}