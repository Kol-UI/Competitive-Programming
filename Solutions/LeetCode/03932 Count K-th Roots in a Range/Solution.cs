// Count K-th Roots in a Range
namespace CompetitiveProgramming.LeetCode.CountKthRootsinaRange;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    private bool IsValid(int val, int k, int target)
    {
        if(val == 0)
            return true;

        while(target >= val && k > 0)
        {
            target /= val;
            k--;
        }

        return k == 0;
    }

    private int GetValid(int target, int k)
    {
        int low = 0, high = target, res = -1;
        while(low <= high)
        {
            int mid = low + (high-low)/2;
            if(IsValid(mid, k, target))
            {
                res = mid;
                low = mid+1;
            }
            else
                high = mid-1;
        }

        return res;
    }
    
    public int CountKthRoots(int l, int r, int k)
    {
        int low = GetValid(l, k), high = GetValid(r, k);

        int res = high-low;
        if((int)Math.Pow(low, k) == l)
            res++;

        return res;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.CountKthRoots(1, 9, 3), 2),
            ResultTester.CheckResult<int>(solution.CountKthRoots(8, 30, 2), 3)
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Count K-th Roots in a Range");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}