// Reorder Data in Log Files
namespace CompetitiveProgramming.LeetCode.ReorderDatainLogFiles;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public string[] ReorderLogFiles(string[] logs) => logs.Where(IsLetterLog).OrderBy(Content).ThenBy(Identifer).Concat(logs.Where(IsDigitLog)).ToArray();
    private static bool IsLetterLog(string log) => char.IsLetter(log[log.IndexOf(' ') + 1]);
    private static bool IsDigitLog(string log) => char.IsDigit(log[log.IndexOf(' ') + 1]);
    private static string Content(string log) => log[(log.IndexOf(' ') + 1)..];
    private static string Identifer(string log) => log[..log.IndexOf(' ')];
}

public class Test
{
    public static bool[] TestCases()
    {
        Solution solution = new();
        bool[] results =
        [
            ResultTester.CheckResult<string[]>(solution.ReorderLogFiles(["dig1 8 1 5 1","let1 art can","dig2 3 6","let2 own kit dig","let3 art zero"]), ["let1 art can","let3 art zero","let2 own kit dig","dig1 8 1 5 1","dig2 3 6"]),
            ResultTester.CheckResult<string[]>(solution.ReorderLogFiles(["a1 9 2 3 1","g1 act car","zo4 4 7","ab1 off key dog","a8 act zoo"]), ["g1 act car","a8 act zoo","ab1 off key dog","a1 9 2 3 1","zo4 4 7"]),
        ];
        return results;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Reorder Data in Log Files");
        ResultTester.CheckCurrentSolution(ProblemOrigin.LeetCode, ProblemCategory.MediumLC, Test.TestCases());
    }
}