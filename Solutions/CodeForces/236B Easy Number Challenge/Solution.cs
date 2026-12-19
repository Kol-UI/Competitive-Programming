// Easy Number Challenge
namespace CompetitiveProgramming.CodeForces.EasyNumberChallenge;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;

class Solution
{
    static void Main()
    {
        const long modNumber = 1073741824;
        string[] input = Console.ReadLine().Split();
        int a = int.Parse(input[0]);
        int b = int.Parse(input[1]);
        int c = int.Parse(input[2]);

        long maxProd = (long)a * b * c;

        long[] divisors = new long[maxProd + 1];
        divisors[1] = 1;
        for (long k = 2; k <= maxProd; k++) divisors[k] = 2;
        for (long k = 2; k <= maxProd / 2; k++)
        {
            for (long m = 2 * k; m <= maxProd; m += k)
                divisors[m]++;
        }

        long totalSum = 0;
        for (int first = 1; first <= a; first++)
        {
            for (int second = 1; second <= b; second++)
            {
                for (int third = 1; third <= c; third++)
                {
                    long currentNumber = (long)first * second * third;
                    totalSum += divisors[currentNumber];
                    totalSum %= modNumber;
                }
            }
        }

        Console.WriteLine(totalSum);
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Easy Number Challenge");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}