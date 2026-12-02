// Photo Encoding
namespace CompetitiveProgramming.Kattis.PhotoEncoding;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;
using System.Collections.Generic;
using System.Linq;

class Solution
{
    static void Main()
    {
        int m = int.Parse(Console.ReadLine());

        Dictionary<int, List<(int, int)>> avail = new Dictionary<int, List<(int, int)>>();

        for (int r = 0; r <= 200; r++)
        {
            for (int c = 0; c <= 200; c++)
            {
                int d = r + c;
                if (!avail.ContainsKey(d))
                    avail[d] = new List<(int, int)>();
                avail[d].Add((r, c));
            }
        }

        foreach (var k in avail.Keys.ToList())
        {
            avail[k] = avail[k].OrderBy(t => -Math.Max(t.Item1, t.Item2)).ToList();
        }

        int ans = 0;
        for (int i = 0; i < m; i++)
        {
            int d = int.Parse(Console.ReadLine());
            var (r, c) = avail[d][avail[d].Count - 1];
            avail[d].RemoveAt(avail[d].Count - 1);
            ans = Math.Max(ans, Math.Max(r, c) + 1);
        }

        Console.WriteLine(ans);
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Photo Encoding");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}