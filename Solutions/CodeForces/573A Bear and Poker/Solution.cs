// Bear and Poker
namespace CompetitiveProgramming.CodeForces.BearandPoker;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8600

using System;
using System.Collections.Generic;

class Solution
{
    static long GetMinFactor(long input)
    {
        while (input != 0 && input % 2 == 0) input /= 2;
        while (input != 0 && input % 3 == 0) input /= 3;
        return input;
    }

    static long[] ReadLongs(long count)
    {
        var result = new List<long>();
        while (result.Count < count)
        {
            string line = Console.ReadLine();
            if (line == null) break;
            foreach (var tok in line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
                result.Add(long.Parse(tok));
        }
        return result.ToArray();
    }

    static void Main()
    {
        long n = long.Parse(Console.ReadLine().Trim());
        long[] nums = ReadLongs(n);

        long minFactor = 0;
        bool possible = true;

        for (long p = 0; p < n; p++)
        {
            long currentFactor = GetMinFactor(nums[p]);
            if (minFactor == 0) minFactor = currentFactor;
            else if (currentFactor != minFactor) { possible = false; break; }
        }

        Console.WriteLine(possible ? "Yes" : "No");
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Bear and Poker");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}