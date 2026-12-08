// Jeff and Periods
namespace CompetitiveProgramming.CodeForces.JeffandPeriods;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Collections.Generic;

class Solution
{
    static void Main()
    {
        long n = long.Parse(Console.ReadLine());
        SortedDictionary<long, List<long>> data = new SortedDictionary<long, List<long>>();

        string[] vals = Console.ReadLine().Split();
        for (int k = 0; k < n; k++)
        {
            long temp = long.Parse(vals[k]);
            if (data.ContainsKey(temp)) data[temp].Add(k);
            else data[temp] = new List<long> { k };
        }

        List<(long, long)> solutions = new List<(long, long)>();

        foreach (var kv in data)
        {
            long currentNum = kv.Key;
            List<long> currentVec = kv.Value;

            if (currentVec.Count == 1)
            {
                solutions.Add((currentNum, 0));
            }
            else
            {
                long testPeriod = currentVec[1] - currentVec[0];
                bool found = true;
                for (int k = 1; k < currentVec.Count; k++)
                {
                    if (currentVec[k] - currentVec[k - 1] != testPeriod) { found = false; break; }
                }
                if (found) solutions.Add((currentNum, testPeriod));
            }
        }

        Console.WriteLine(solutions.Count);
        foreach (var (a, b) in solutions)
            Console.WriteLine(a + " " + b);
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Jeff and Periods");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}