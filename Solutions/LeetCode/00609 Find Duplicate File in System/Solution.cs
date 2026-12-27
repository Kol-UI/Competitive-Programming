// Find Duplicate File in System
namespace CompetitiveProgramming.LeetCode.FindDuplicateFileinSystem;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public IList<IList<string>> FindDuplicate(string[] paths)
    {
        Dictionary<string, List<string>> map = new();
        foreach(var path in paths)
        {
            var arr = path.Split(' ');
            var folder = arr[0];
            for(int i = 1;i<arr.Length;i++)
            {
                var arr1 = arr[i].Split('(');
                var filename = arr1[0];
                var content = arr1[1].Split(')')[0];
                map.TryAdd(content, new List<string>());
                map[content].Add($"{folder}/{filename}");
            }
        }
        return map.Values.Where(x=>x.Count>1).Cast<IList<string>>().ToList();
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Find Duplicate File in System");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}