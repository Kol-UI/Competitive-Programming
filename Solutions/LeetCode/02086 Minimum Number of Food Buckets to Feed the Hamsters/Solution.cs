// Minimum Number of Food Buckets to Feed the Hamsters
namespace CompetitiveProgramming.LeetCode.MinimumNumberofFoodBucketstoFeedtheHamsters;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution {
    public int MinimumBuckets(string hamsters) {
        var min_buckets = 0;
        for(int i = 0; i < hamsters.Length; i++) {
            if(hamsters[i] == '.')
                continue;

            if(!CanFeed(hamsters, i))
                return -1;

            if(i < hamsters.Length - 2 && hamsters[i + 1] == '.' && hamsters[i + 2] == 'H')
                i += 2;

            min_buckets++;
        }

        return min_buckets;
    }

    private bool CanFeed(string hamsters, int idx) {
        return (idx > 0 && hamsters[idx - 1] == '.') 
            || (idx < hamsters.Length - 1 && hamsters[idx + 1] == '.');
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.MinimumBuckets("H..H"), 2),
            ResultTester.CheckResult<int>(solution.MinimumBuckets(".H.H."), 1),
            ResultTester.CheckResult<int>(solution.MinimumBuckets(".HHH."), -1),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Minimum Number of Food Buckets to Feed the Hamsters");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}