// Longest Univalue Path
namespace CompetitiveProgramming.LeetCode.LongestUnivaluePath;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    int res = 0;
    public int LongestUnivaluePath(TreeNode root)
    {
        Helper(root);
        return res;
    }
  
    int Helper(TreeNode t)
    {
        if (t == null) return 0;
        int left = Helper(t.left);
        int right = Helper(t.right);
        int leftPath = 0;
        int rightPath = 0;
        if (t.left != null && t.val == t.left.val)
        leftPath = left + 1;
        if (t.right != null && t.val == t.right.val)
        rightPath = right + 1;

        res = Math.Max(res, leftPath + rightPath);        
        return Math.Max(leftPath, rightPath);
        
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Longest Univalue Path");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}