// Make It Beautiful
namespace CompetitiveProgramming.CodeForces.MakeItBeautiful2118C;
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
        const long B = 63;

        long t = long.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            string[] first = Console.ReadLine().Split();
            long n = long.Parse(first[0]);
            long k = long.Parse(first[1]);

            long[] zv = new long[B];

            long beauty = 0;
            string[] vals = Console.ReadLine().Split();
            for (long p = 0; p < n; p++)
            {
                long x = long.Parse(vals[p]);
                for (long q = 0; q < B; q++)
                {
                    if (x % 2 != 0) beauty++;
                    else zv[q]++;
                    x /= 2;
                }
            }

            for (long p = 0; p < B; p++)
            {
                long add = 1L << (int)p;
                long need = k / add;
                if (need > zv[p]) need = zv[p];
                beauty += need;
                k -= need * add;
            }

            Console.WriteLine(beauty);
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
        StyleHelper.Title("Make It Beautiful");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}