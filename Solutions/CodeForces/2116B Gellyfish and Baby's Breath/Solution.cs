// Gellyfish and Baby's Breath
namespace CompetitiveProgramming.CodeForces.GellyfishandBabysBreath;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Text;

class Solution
{
    const long MOD = 998244353;

    static long PowMod(long baseVal, long exp, long mod)
    {
        long result = 1;
        baseVal %= mod;
        while (exp > 0)
        {
            if ((exp & 1) == 1) result = result * baseVal % mod;
            baseVal = baseVal * baseVal % mod;
            exp >>= 1;
        }
        return result;
    }

    static void Main()
    {
        long t = long.Parse(Console.ReadLine());
        var sb = new StringBuilder();

        while (t-- > 0)
        {
            int n = int.Parse(Console.ReadLine());

            long[] a = new long[n];
            string[] aVals = Console.ReadLine().Split();
            for (int p = 0; p < n; p++) a[p] = long.Parse(aVals[p]);

            long[] b = new long[n];
            string[] bVals = Console.ReadLine().Split();
            for (int p = 0; p < n; p++) b[p] = long.Parse(bVals[p]);

            long mxa = -1, mxb = -1;
            int wa = -1, wb = -1;

            for (int p = 0; p < n; p++)
            {
                if (a[p] > mxa) { mxa = a[p]; wa = p; }
                if (b[p] > mxb) { mxb = b[p]; wb = p; }

                int idxa, idxb;
                if (mxa > mxb) { idxa = wa; idxb = p - wa; }
                else if (mxa < mxb) { idxa = p - wb; idxb = wb; }
                else
                {
                    long tsta = a[p - wb];
                    long tstb = b[p - wa];
                    if (tsta > tstb) { idxa = p - wb; idxb = wb; }
                    else { idxa = wa; idxb = p - wa; }
                }

                long val = (PowMod(2, a[idxa], MOD) + PowMod(2, b[idxb], MOD)) % MOD;
                sb.Append(val).Append(' ');
            }
            sb.AppendLine();
        }

        Console.Write(sb.ToString());
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Gellyfish and Baby's Breath");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}