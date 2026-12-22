// Mean And Median of Array
namespace CompetitiveProgramming.GeeksForGeeks.Easy.MeanAndMedianofArray;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution
{
    public int mean(int[] arr)
    {
        long sum = 0;

        foreach (int value in arr)
        {
            sum += value;
        }

        return (int)(sum / arr.Length);
    }

    public int median(int[] arr)
    {
        int[] sorted = (int[])arr.Clone();
        Array.Sort(sorted);

        int middle = sorted.Length / 2;

        if (sorted.Length % 2 == 1)
        {
            return sorted[middle];
        }

        return (int)(((long)sorted[middle - 1] + sorted[middle]) / 2);
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Mean And Median of Array");
        ResultTester.SpecialTestCase(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG);
    }
}