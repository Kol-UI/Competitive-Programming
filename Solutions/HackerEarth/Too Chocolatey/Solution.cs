// Too Chocolatey
namespace CompetitiveProgramming.HackerEarth.TooChocolatey;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8600

using System;
using System.Linq;


public class HelloWorld
{
    static public void Main()
    {
        String line;
        line = Console.ReadLine();
        int T = Convert.ToInt32(line);

        for(int t_i = 0; t_i < T; t_i++)
        {
            line = Console.ReadLine();
            int n = Convert.ToInt32(line);
            line = Console.ReadLine();
            int[] arr = new int[n];
            arr = line.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(str => int.Parse(str)).ToArray();

            String out_ = solve(n, arr);
            Console.Out.WriteLine(out_);

        }
    }

    static String solve(int n, int[] arr)
    {
        long alex = 0;
        long bob = 0;
        bool alexTurn = true;

        var groups = arr.GroupBy(x => x).OrderByDescending(g => g.Key);

        foreach (var group in groups)
        {
            int takes = Math.Min(group.Count(), 2);

            for (int i = 0; i < takes; i++)
            {
                if (alexTurn)
                {
                    alex += group.Key;
                }
                else
                {
                    bob += group.Key;
                }

                alexTurn = !alexTurn;
            }
        }

        return alex > bob ? "Alex" : "Bob";
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Too Chocolatey");
        ResultTester.SpecialTestCase(ProblemOrigin.HackerEarth, ProblemCategory.EasyHE);
    }
}