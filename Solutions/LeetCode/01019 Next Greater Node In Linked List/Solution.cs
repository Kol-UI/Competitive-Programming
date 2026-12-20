// Next Greater Node In Linked List
namespace CompetitiveProgramming.LeetCode.NextGreaterNodeInLinkedList;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Solution
{
    public int[] NextLargerNodes(ListNode head)
    {
        var values = new List<int>();
        ListNode curr = head;
        while (curr != null)
        {
            values.Add(curr.val);
            curr = curr.next;
        }

        int n = values.Count;
        int[] answer = new int[n];
        var stack = new Stack<int>();

        for (int i = n - 1; i >= 0; i--)
        {
            while (stack.Count > 0 && values[stack.Peek()] <= values[i])  stack.Pop();
            
            answer[i] = stack.Count > 0 ? values[stack.Peek()] : 0;

            stack.Push(i);
        }

        return answer;
    }
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Next Greater Node In Linked List");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}