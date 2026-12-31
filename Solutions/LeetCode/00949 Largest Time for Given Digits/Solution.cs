// Largest Time for Given Digits
namespace CompetitiveProgramming.LeetCode.LargestTimeforGivenDigits;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public string LargestTimeFromDigits(int[] arr) 
    {
        int h = -1, m = -1;
        for(int i = 0; i < 3; i++)
        {
            int p1 = arr[i];
            HashSet<int> restIds = Enumerable.Range(0, 4).ToHashSet();
            restIds.Remove(i);
            
            for(int j = i+1; j < 4; j++)
            {
                int p2 = arr[j];
                int h1 = p1*10+p2, h2 = p2*10+p1;
                if(h1 >= 24 && h2 >= 24)
                    continue;

                restIds.Remove(j);

                int mId1 = restIds.First(), mId2 = restIds.Last();
                int maxM = 0, p3 = arr[mId1], p4 = arr[mId2];
                restIds.Add(j);
                int m1 = p3*10+p4, m2 = p4*10+p3;
                if(m1 >= 60 && m2 >= 60)
                    continue;

                int maxH = 0;
                if(h1 < 24)
                    maxH = Math.Max(maxH, h1);

                if(h2 < 24)
                    maxH = Math.Max(maxH, h2);

                if(maxH < h)
                    continue;

                if(m1 < 60)
                    maxM = Math.Max(maxM, m1);

                if(m2 < 60)
                    maxM = Math.Max(maxM, m2);

                if(h < maxH || h == maxH && m < maxM)
                {
                    h = maxH;
                    m = maxM;
                }
            }
        }

        if(h < 0 || m < 0)
            return "";

        string hS = h.ToString();
        if(hS.Length == 1)
            hS = "0"+hS;

        string mS = m.ToString();
        if(mS.Length == 1)
            mS = "0" + mS;

        return hS + ":" + mS;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<string>(solution.LargestTimeFromDigits([1,2,3,4]), "23:41"),
            ResultTester.CheckResult<string>(solution.LargestTimeFromDigits([5,5,5,5]), ""),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Largest Time for Given Digits");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}