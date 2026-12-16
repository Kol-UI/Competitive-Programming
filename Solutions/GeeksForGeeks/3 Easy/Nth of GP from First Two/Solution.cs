// Nth of GP from First Two
namespace CompetitiveProgramming.GeeksForGeeks.Easy.NthofGPfromFirstTwo;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public int termOfGP(int a, int b, int n)
    {
        if (n == 1)
        {
            return a;
        }

        if (a == 0)
        {
            return 0;
        }

        double ratio = (double)b / a;
        double term = a * Math.Pow(ratio, n - 1);
        double nearest = Math.Round(term);

        if (Math.Abs(term - nearest) < 1e-9 * Math.Max(1.0, Math.Abs(term)))
        {
            return (int)nearest;
        }

        return (int)Math.Floor(term);
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Nth of GP from First Two");
        ResultTester.SpecialTestCase(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG);
    }
}