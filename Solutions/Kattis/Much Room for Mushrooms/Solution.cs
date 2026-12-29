// Much Room for Mushrooms
namespace CompetitiveProgramming.Kattis.MuchRoomforMushrooms;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;

class Solution
{
    static void Main()
    {
        string[] input = Console.ReadLine().Split();
        int r = int.Parse(input[0]);
        int c = int.Parse(input[1]);

        if (c == 1)
        {
            Console.WriteLine(1);
            return;
        }

        if (r > 2)
        {
            Console.WriteLine(-1);
            return;
        }

        if (r == 1)
            Console.WriteLine((c + 2) / 3);
        else
            Console.WriteLine((c + 2) / 2);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Much Room for Mushrooms");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}