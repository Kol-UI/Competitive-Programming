// Exact Change
namespace CompetitiveProgramming.Kattis.ExactChange;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        List<int> p = new List<int> { 1, 5, 15, 30, 150 };
        List<int> idx = new List<int> { 0, 1, 2, 3, 4 };
        int[] cnt = new int[5];

        int n = int.Parse(Console.ReadLine());

        while (n > 0)
        {
            while (p[p.Count - 1] > n)
            {
                p.RemoveAt(p.Count - 1);
                idx.RemoveAt(idx.Count - 1);
            }
            n -= p[p.Count - 1];
            cnt[idx[idx.Count - 1]]++;
        }

        Console.WriteLine(string.Join(" ", cnt));
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Exact Change");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}