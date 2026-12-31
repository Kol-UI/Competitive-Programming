// Maximum Profit from Valid Topological Order in DAG
namespace CompetitiveProgramming.LeetCode.MaximumProfitfromValidTopologicalOrderinDAG;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int MaxProfit(int n, int[][] edges, int[] score)
    {
        int[] pre = new int[n];
        foreach (var e in edges)
        {
            pre[e[1]] |= 1 << e[0];
        }

        int[] f = new int[1 << n];
        System.Array.Fill(f, -1);
        f[0] = 0;
        for (int s = 0; s < (1 << n); ++s)
        {
            if (f[s] == -1)
            {
                continue;
            }
            int pos = System.Numerics.BitOperations.PopCount((uint)s) + 1;
            for (int v = 0; v < n; ++v)
            {
                if (((s >> v) & 1) == 1 || (s & pre[v]) != pre[v])
                {
                    continue;
                }
                int t = s | (1 << v);
                f[t] = System.Math.Max(f[t], f[s] + pos * score[v]);
            }
        }
        return f[(1 << n) - 1];
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.MaxProfit(2, [[0,1]], [2,3]), 8),
            ResultTester.CheckResult<int>(solution.MaxProfit(3, [[0,1],[0,2]], [1,6,3]), 25),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Maximum Profit from Valid Topological Order in DAG");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.HardLC, Test.TestCases());
    }
}