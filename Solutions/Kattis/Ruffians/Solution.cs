// Ruffians
namespace CompetitiveProgramming.Kattis.Ruffians;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;

class Solution
{
    static void Main()
    {
        int t = int.Parse(Console.ReadLine());
        for (int tc = 0; tc < t; tc++)
        {
            int[] r1 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
            int[] r2 = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            bool fail = true;
            for (int i = 0; i < r1.Length; i++)
            {
                for (int j = 0; j < r2.Length; j++)
                {
                    if (i == j) continue;
                    if (r1[i] == r2[j]) fail = false;
                }
            }

            Console.WriteLine(fail ? "NO" : "YES");
        }
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Ruffians");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}