// Compute Decimal Representation
namespace CompetitiveProgramming.LeetCode.ComputeDecimalRepresentation;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int[] DecimalRepresentation(int n) 
    {
        var nStr = n.ToString();
        var result = new List<int>(nStr.Length);
        var place = (int)Math.Pow(10, nStr.Length - 1);

        for (var i = 0; i < nStr.Length; i++, place /= 10)
        {
            if (nStr[i] == '0')
            {
                continue;
            }

            result.Add((nStr[i] - '0') * place);
        }

        return result.ToArray();
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int[]>(solution.DecimalRepresentation(537), [500,30,7]),
            ResultTester.CheckResult<int[]>(solution.DecimalRepresentation(6), [6]),
            ResultTester.CheckResult<int[]>(solution.DecimalRepresentation(102), [100,2]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Compute Decimal Representation");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.EasyLC, Test.TestCases());
    }
}