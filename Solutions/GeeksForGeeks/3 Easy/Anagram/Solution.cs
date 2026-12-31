// Anagram
namespace CompetitiveProgramming.GeeksForGeeks.Easy.Anagram;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

class Solution 
{
    public bool areAnagrams(string s1, string s2) 
    {
        if (s1.Length != s2.Length)
        {
            return false;
        }

        int[] compteurs = new int[26];

        for (int i = 0; i < s1.Length; i++)
        {
            compteurs[s1[i] - 'a']++;
            compteurs[s2[i] - 'a']--;
        }

        foreach (int c in compteurs)
        {
            if (c != 0)
            {
                return false;
            }
        }

        return true;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Anagram");
        ResultTester.SpecialTestCase(ProblemOrigin.GeeksForGeeks, ProblemCategory.EasyGFG);
    }
}