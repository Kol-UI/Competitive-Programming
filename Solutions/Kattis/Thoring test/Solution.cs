// Thoring test
namespace CompetitiveProgramming.Kattis.Thoringtest;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        HashSet<string> ws = new HashSet<string>();
        for (int i = 0; i < n; i++)
            ws.Add(Console.ReadLine().ToLower());

        string[] words = Console.ReadLine().Split();
        bool ok = true;
        foreach (string w in words)
        {
            if (!ws.Contains(w.ToLower())) { ok = false; break; }
        }

        Console.WriteLine(ok ? "Hi, how do I look today?" : "Thore has left the chat");
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Thoring test");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}