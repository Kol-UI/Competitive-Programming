// OR in Matrix
namespace CompetitiveProgramming.CodeForces.ORinMatrix;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602

using System;

class Solution
{
    static void Main()
    {
        string[] first = Console.ReadLine().Split();
        int m = int.Parse(first[0]);
        int n = int.Parse(first[1]);

        int[,] A = new int[m, n];
        int[,] B = new int[m, n];

        for (int row = 0; row < m; row++)
        {
            string[] vals = Console.ReadLine().Split();
            for (int col = 0; col < n; col++)
            {
                B[row, col] = int.Parse(vals[col]);
                A[row, col] = 1;
            }
        }

        for (int bRow = 0; bRow < m; bRow++)
        {
            for (int bCol = 0; bCol < n; bCol++)
            {
                if (B[bRow, bCol] == 0)
                {
                    for (int aRow = 0; aRow < m; aRow++) A[aRow, bCol] = 0;
                    for (int aCol = 0; aCol < n; aCol++) A[bRow, aCol] = 0;
                }
            }
        }

        bool possible = true;

        for (int bRow = 0; bRow < m && possible; bRow++)
        {
            for (int bCol = 0; bCol < n && possible; bCol++)
            {
                if (B[bRow, bCol] == 1)
                {
                    bool isValid = false;
                    for (int aRow = 0; aRow < m; aRow++)
                    {
                        if (A[aRow, bCol] == 1) { isValid = true; break; }
                    }
                    if (isValid) continue;

                    for (int aCol = 0; aCol < n; aCol++)
                    {
                        if (A[bRow, aCol] == 1) { isValid = true; break; }
                    }
                    if (!isValid) possible = false;
                }
            }
        }

        if (!possible)
        {
            Console.WriteLine("NO");
        }
        else
        {
            Console.WriteLine("YES");
            for (int aRow = 0; aRow < m; aRow++)
            {
                for (int aCol = 0; aCol < n; aCol++)
                {
                    Console.Write(A[aRow, aCol] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}

#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("OR in Matrix");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}