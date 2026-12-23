// Binary Path
namespace CompetitiveProgramming.CodeForces.BinaryPath;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8600
#pragma warning disable CS8603

using System;
using System.Text;

class Solution
{
    static string ReadNonEmptyLine()
    {
        string line;
        do { line = Console.ReadLine(); } while (line != null && line.Trim().Length == 0);
        return line;
    }

    static void Main()
    {
        long t = long.Parse(ReadNonEmptyLine());
        var sb = new StringBuilder();

        while (t-- > 0)
        {
            long n = long.Parse(ReadNonEmptyLine());

            string[] ab = ReadNonEmptyLine().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            string a, b;
            if (ab.Length >= 2)
            {
                a = ab[0];
                b = ab[1];
            }
            else
            {
                a = ab[0];
                b = ReadNonEmptyLine().Trim();
            }

            long idx = 0, cnt = 1, down = n - 1;

            while (idx < n)
            {
                if (idx + 1 < n && b[(int)idx] < a[(int)(idx + 1)]) { cnt = 1; down = idx; break; }
                else if (idx + 1 < n && b[(int)idx] == a[(int)(idx + 1)])
                {
                    down = idx;
                    while ((idx + 1 < n) && b[(int)idx] == a[(int)(idx + 1)])
                    {
                        idx++;
                        cnt++;
                    }
                    if ((idx == n - 1) || (idx + 1 < n && b[(int)idx] < a[(int)(idx + 1)])) break;
                    else { down = n - 1; cnt = 1; }
                }
                idx++;
            }

            string mn = a.Substring(0, (int)(down + 1)) + b.Substring((int)down);
            sb.AppendLine(mn);
            sb.AppendLine(cnt.ToString());
        }

        Console.Write(sb.ToString());
    }
}

#pragma warning restore CS8600
#pragma warning restore CS8603
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Binary Path");
        ResultTester.SpecialTestCase(ProblemOrigin.CodeForces, ProblemCategory.CF1300);
    }
}