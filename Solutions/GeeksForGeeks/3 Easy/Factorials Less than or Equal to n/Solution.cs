// Factorials Less than or Equal to n
namespace CompetitiveProgramming.GeeksForGeeks.FactorialsLessthanorEqualton;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public System.Collections.Generic.List<long> factorialNumbers(long n)
    {
        var result = new System.Collections.Generic.List<long>();

        long factorial = 1;
        long k = 1;

        while (factorial <= n)
        {
            result.Add(factorial);
            k++;

            if (factorial > n / k)
                break;

            factorial *= k;
        }

        return result;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Factorials Less than or Equal to n");
        ResultTester.SpecialTestCase(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG);
    }
}