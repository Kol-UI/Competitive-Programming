// Password Strength
namespace CompetitiveProgramming.LeetCode.PasswordStrength;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution {
    public int PasswordStrength(string password) {
        HashSet<char> distinct = new HashSet<char>();
        int points = 0;
        foreach (var ch in password){
            if (distinct.Contains(ch)){
                continue;
            }
            distinct.Add(ch);
            if (ch >= 'a' && ch <= 'z'){
                points++;
            }else if (ch >= 'A' && ch <= 'Z'){
                points += 2;
            }else if (ch >= '0' && ch <= '9'){
                points += 3;
            }else{
                points += 5;
            }
        }
        return points;
    }
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<int>(solution.PasswordStrength("aA1!"), 11),
            ResultTester.CheckResult<int>(solution.PasswordStrength("bbB11#"), 11),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Password Strength");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}