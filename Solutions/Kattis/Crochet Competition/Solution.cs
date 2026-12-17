// Crochet Competition
namespace CompetitiveProgramming.Kattis.CrochetCompetition;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static string[] day = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

    static int Parse(string s)
    {
        string[] parts = s.Split();
        string d = parts[0];
        string[] hm = parts[1].Split(':');
        int hr = int.Parse(hm[0]);
        int mn = int.Parse(hm[1]);
        return Array.IndexOf(day, d) * 60 * 24 + hr * 60 + mn;
    }

    static void Main()
    {
        int start = Parse(Console.ReadLine());
        int end = Parse(Console.ReadLine());

        int diff = (end - start) % (60 * 24 * 7);
        if (diff < 0) diff += 60 * 24 * 7;

        if (diff == 0)
        {
            Console.WriteLine("7 days");
            return;
        }

        int d = diff / (60 * 24);
        int h = (diff / 60) % 24;
        int m = diff % 60;

        List<string> ret = new List<string>();

        if (d > 0) ret.Add(d + " day" + (d > 1 ? "s" : ""));
        if (h > 0) ret.Add(h + " hour" + (h > 1 ? "s" : ""));
        if (m > 0) ret.Add(m + " minute" + (m > 1 ? "s" : ""));

        if (ret.Count <= 2)
            Console.WriteLine(string.Join(" and ", ret));
        else
            Console.WriteLine(string.Join(", ", ret));
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Crochet Competition");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}