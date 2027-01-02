// Cloudy Days
namespace CompetitiveProgramming.HackerEarth.CloudyDays;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

using System;
using System.IO;
using System.Collections.Generic;

public class Program
{
    static public void Main()
    {
        var reader = new StreamReader(Console.OpenStandardInput());
        var tokens = reader.ReadToEnd().Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        int pos = 0;

        int n = int.Parse(tokens[pos++]);
        int m = int.Parse(tokens[pos++]);
        int fuel = int.Parse(tokens[pos++]);
        int start = int.Parse(tokens[pos++]);

        var adj = new List<int>[n + 1];
        for (int i = 1; i <= n; i++) adj[i] = new List<int>();

        for (int i = 0; i < m; i++)
        {
            int u = int.Parse(tokens[pos++]);
            int v = int.Parse(tokens[pos++]);
            adj[u].Add(v);
            adj[v].Add(u);
        }

        int[] dist = new int[n + 1];
        for (int i = 0; i <= n; i++) dist[i] = -1;

        var queue = new Queue<int>();
        queue.Enqueue(start);
        dist[start] = 0;
        int count = 0;

        while (queue.Count > 0)
        {
            int cur = queue.Dequeue();
            count++;
            if (dist[cur] == fuel) continue;

            foreach (int next in adj[cur])
            {
                if (dist[next] == -1)
                {
                    dist[next] = dist[cur] + 1;
                    queue.Enqueue(next);
                }
            }
        }

        Console.WriteLine(count);
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Cloudy Days");
        ResultTester.SpecialTestCase(ProblemOrigin.HackerEarth, ProblemCategory.EasyHE);
    }
}