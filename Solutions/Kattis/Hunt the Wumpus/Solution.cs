// Hunt the Wumpus
namespace CompetitiveProgramming.Kattis.HunttheWumpus;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8600
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static int Dst(string a, string b)
    {
        int x1 = a[0] - '0';
        int y1 = a[1] - '0';
        int x2 = b[0] - '0';
        int y2 = b[1] - '0';
        return Math.Abs(x1 - x2) + Math.Abs(y1 - y2);
    }

    static void Main()
    {
        int s = int.Parse(Console.ReadLine());
        List<string> locs = new List<string>();

        while (locs.Count < 4)
        {
            s = s + (s / 13) + 15;
            string nm = (s % 100).ToString("D2");
            if (!locs.Contains(nm))
                locs.Add(nm);
        }

        int ans = 0;
        while (locs.Count > 0)
        {
            string x = Console.ReadLine();
            ans++;

            int mni = 2000;
            foreach (string l in locs)
                mni = Math.Min(mni, Dst(x, l));

            if (mni == 0)
            {
                Console.WriteLine("You hit a wumpus!");
                locs.Remove(x);
                if (locs.Count == 0) break;
            }

            mni = 2000;
            foreach (string l in locs)
                mni = Math.Min(mni, Dst(x, l));

            Console.WriteLine(mni);
        }

        Console.WriteLine("Your score is " + ans + " moves.");
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8600
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Hunt the Wumpus");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}