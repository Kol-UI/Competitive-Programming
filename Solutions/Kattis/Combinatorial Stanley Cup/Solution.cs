// Combinatorial Stanley Cup
namespace CompetitiveProgramming.Kattis.CombinatorialStanleyCup;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;

class Solution
{
    static void Main()
    {
        long n = long.Parse(Console.ReadLine());
        Console.WriteLine(1L << System.Numerics.BitOperations.PopCount((ulong)n));
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Combinatorial Stanley Cup");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}