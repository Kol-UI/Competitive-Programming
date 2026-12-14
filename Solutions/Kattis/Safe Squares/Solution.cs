// Safe Squares
namespace CompetitiveProgramming.Kattis.SafeSquares;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8600

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        HashSet<(int, int)> safe = new HashSet<(int, int)>();
        for (int i = 0; i < 8; i++)
            for (int j = 0; j < 8; j++)
                safe.Add((i, j));

        for (int i = 0; i < 8; i++)
        {
            string s = Console.ReadLine();

            for (int j = 0; j < 8; j++)
            {
                if (s[j] == 'R')
                {
                    for (int r = 0; r < 8; r++)
                        safe.Remove((r, j));

                    for (int c = 0; c < 8; c++)
                        safe.Remove((i, c));
                }
            }
        }

        Console.WriteLine(safe.Count);
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Safe Squares");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}