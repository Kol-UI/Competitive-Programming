// Additive Primes
namespace CompetitiveProgramming.Kattis.AdditivePrimes;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8604

using System;

class Solution
{
    static bool Isp(long x)
    {
        if (x <= 5)
            return x == 2 || x == 3 || x == 5;
        if (x % 2 == 0) return false;
        for (long i = 3; i * i <= x; i += 2)
            if (x % i == 0) return false;
        return true;
    }

    static void Main()
    {
        long n = long.Parse(Console.ReadLine());

        if (!Isp(n))
        {
            Console.WriteLine("COMPOSITE");
            return;
        }

        long s = 0;
        while (n > 0)
        {
            s += n % 10;
            n /= 10;
        }

        if (!Isp(s))
            Console.WriteLine("PRIME, BUT NOT ADDITIVE");
        else
            Console.WriteLine("ADDITIVE PRIME");
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Additive Primes");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}