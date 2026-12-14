// And It's Non-Zero
namespace CompetitiveProgramming.CodeForces.AndItsNonZero;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;

class Solution
{
    static long F(long num, long idx)
    {
        long pow = 1L << (int)idx;
        long a = num / (2 * pow);
        long b = num % (2 * pow);
        long c = b - pow + 1;
        return a * pow + (c > 0 ? c : 0);
    }

    static void Main()
    {
        const long B = 30;
        long t = long.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            string[] lr = Console.ReadLine().Split();
            long left = long.Parse(lr[0]);
            long right = long.Parse(lr[1]);

            long cnt = 0;
            for (long p = 0; p < B; p++)
            {
                long tmp = F(right, p) - F(left - 1, p);
                if (tmp > cnt) cnt = tmp;
            }

            Console.WriteLine((right - left + 1) - cnt);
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
        StyleHelper.Title("And It's Non-Zero");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}