// Chocolate stack
namespace CompetitiveProgramming.HackerEarth.Chocolatestack;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8600

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


public class HelloWorld
{
    static public void Main()
    {
        String line;
        line = Console.ReadLine();
        int N = Convert.ToInt32(line);
        line = Console.ReadLine();
        int[] C = new int[N];
        C = line.Split().Select(str => int.Parse(str)).ToArray();

        int[] out_ = solution(N, C);
        Console.Out.WriteLine(string.Join(" ", out_.Select(x => x.ToString()).ToArray()));
    }
    
    static int[] solution(int N, int[] C)
    {
        var stack = new Stack<int>();
        var result = new List<int>();

        foreach (int c in C)
        {
            if (c > 0)
            {
                stack.Push(c);
            }
            else
            {
                result.Add(stack.Pop());
            }
        }

        return result.ToArray();
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Chocolate stack");
        ResultTester.SpecialTestCase(ProblemOrigin.HackerEarth, ProblemCategory.EasyHE);
    }
}