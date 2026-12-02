// Fractional Sequence
namespace CompetitiveProgramming.Kattis.FractionalSequence;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;

class Solution
{
    static long Gcd(long a, long b) => b == 0 ? a : Gcd(b, a % b);

    static void Main()
    {
        long n = long.Parse(Console.ReadLine());

        long i = 1;
        while (i < n)
        {
            n -= i;
            i++;
        }

        long top = i * i + n - 1;
        long bot = i;

        long w = top / bot;
        top %= bot;

        if (top == 0)
        {
            Console.WriteLine(w);
            return;
        }

        long g = Gcd(top, bot);
        top /= g;
        bot /= g;

        Console.WriteLine(w + " " + top + "/" + bot);
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Fractional Sequence");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}