// Lucky Numbers Easy
namespace CompetitiveProgramming.CodeForces.LuckyNumbersEasy;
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
        int numDigits = 1 + (int)Math.Log10(n);

        if (numDigits % 2 == 1)
        {
            for (int k = 0; k < (numDigits + 1) / 2; k++) Console.Write("4");
            for (int k = 0; k < (numDigits + 1) / 2; k++) Console.Write("7");
            Console.WriteLine();
        }
        else
        {
            long upperBound = 0;
            for (int k = 0; k < numDigits / 2; k++) upperBound = 10 * upperBound + 7;
            for (int k = 0; k < numDigits / 2; k++) upperBound = 10 * upperBound + 4;

            if (n > upperBound)
            {
                numDigits += 2;
                for (int k = 0; k < (numDigits + 1) / 2; k++) Console.Write("4");
                for (int k = 0; k < (numDigits + 1) / 2; k++) Console.Write("7");
                Console.WriteLine();
            }
            else
            {
                int[] digits = new int[numDigits];
                for (int k = 0; k < numDigits / 2; k++) digits[k] = 4;
                for (int k = numDigits / 2; k < numDigits; k++) digits[k] = 7;

                long minSuperlucky = upperBound;

                Array.Sort(digits);
                do
                {
                    long testNumber = 0;
                    for (int k = 0; k < numDigits; k++) testNumber = 10 * testNumber + digits[k];
                    if (testNumber >= n && testNumber < minSuperlucky) minSuperlucky = testNumber;
                } while (NextPermutation(digits));

                Console.WriteLine(minSuperlucky);
            }
        }
    }

    static bool NextPermutation(int[] a)
    {
        int i = a.Length - 2;
        while (i >= 0 && a[i] >= a[i + 1]) i--;
        if (i < 0) return false;

        int j = a.Length - 1;
        while (a[j] <= a[i]) j--;
        int tmp = a[i]; a[i] = a[j]; a[j] = tmp;

        Array.Reverse(a, i + 1, a.Length - i - 1);
        return true;
    }
}

#pragma warning restore CS8604
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Lucky Numbers Easy");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}