// Drawing Book
namespace CompetitiveProgramming.HackerRank.DrawingBook;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

using System;
class Result
{
    public static int pageCount(int n, int p)
    {
        int fromFront = p / 2;
        int fromBack = n / 2 - p / 2;

        return Math.Min(fromFront, fromBack);
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Drawing Book");
        ResultTester.SpecialTestCase(ProblemOrigin.HackerRank, ProblemCategory.EasyHR);
    }
}