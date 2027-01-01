// Minimum Area Rectangle
namespace CompetitiveProgramming.LeetCode.MinimumAreaRectangle;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int MinAreaRect(int[][] points)
    {
        Dictionary<int, List<int>> h = new ();
        for (int i = 0; i < points.Length; i++)
        {
            int x = points[i][0];
            if (h.ContainsKey(x))
                h[x].Add(points[i][1]);
            else
                h[x] = [points[i][1]];
        }

        int min = -1;        
        for (int i = 0; i < points.Length - 1; i++)
        {
            int x1 = points[i][0];
            int y1 = points[i][1];
            var l1 = h[x1];

            if(l1.Count > 1)
            {
                for (int j = i + 1; j < points.Length; j++)
                {
                    int x2 = points[j][0];
                    int y2 = points[j][1];

                    if(x1 == x2 || y1 == y2)
                        continue;

                    var l2 = h[x2];
                    if (l2.Count > 1 && l1.Contains(y2) && l2.Contains(y1))
                    {
                        int s = (x2 - x1) * (y2 - y1);
                        if (s < 0) s = -s;
                        if (min > s || min < 0) min = s;   
                    }
                }
            }
        }

        return min > 0 ? min : 0;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Area Rectangle");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}