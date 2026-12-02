// Isolation Intrusion
namespace CompetitiveProgramming.Kattis.IsolationIntrusion;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;

class Solution
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int[] w = new int[3];
        for (int i = 0; i < 3; i++) w[i] = int.Parse(Console.ReadLine());

        Array.Sort(w);

        if (w[0] + n < w[1])
            Console.WriteLine(w[0] + n);
        else
            Console.WriteLine("impossible");
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Isolation Intrusion");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}