// Counting Valleys
namespace CompetitiveProgramming.HackerRank.CountingValleys;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604
#pragma warning disable CS8600

using System.IO;
using System;

class Result
{
    public static int countingValleys(int steps, string path)
    {
        int altitude = 0;
        int valleys = 0;

        foreach (char step in path)
        {
            if (step == 'U')
            {
                altitude++;

                if (altitude == 0)
                {
                    valleys++;
                }
            }
            else if (step == 'D')
            {
                altitude--;
            }
        }

        return valleys;
    }
}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int steps = Convert.ToInt32(Console.ReadLine().Trim());

        string path = Console.ReadLine();

        int result = Result.countingValleys(steps, path);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Counting Valleys");
        ResultTester.SpecialTestCase(ProblemOrigin.HackerRank, ProblemCategory.EasyHR);
    }
}