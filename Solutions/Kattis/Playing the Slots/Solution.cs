// Playing the Slots
namespace CompetitiveProgramming.Kattis.PlayingtheSlots;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;
#pragma warning disable CS8602
#pragma warning disable CS8604

using System;
using System.Globalization;

class Solution
{
    struct Point
    {
        public double X, Y;
        public Point(double x = 0, double y = 0) { X = x; Y = y; }
        public static Point operator -(Point a, Point b) => new Point(a.X - b.X, a.Y - b.Y);
        public double Cross(Point p) => X * p.Y - Y * p.X;
        public double Dist() => Math.Sqrt(X * X + Y * Y);
    }

    static double LineDist(Point a, Point b, Point p)
    {
        if ((p.X == a.X && p.Y == a.Y) || (p.X == b.X && p.Y == b.Y)) return 0.0;
        return (b - a).Cross(p - a) / (b - a).Dist();
    }

    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        Point[] poly = new Point[n];

        for (int i = 0; i < n; i++)
        {
            string[] xy = Console.ReadLine().Split();
            poly[i] = new Point(
                double.Parse(xy[0], CultureInfo.InvariantCulture),
                double.Parse(xy[1], CultureInfo.InvariantCulture));
        }

        double ans = 1e10;

        for (int i = 0; i < n; i++)
        {
            Point p = poly[i];
            Point q = poly[(i + 1) % n];

            double md = 0.0;
            for (int j = 0; j < n; j++)
            {
                md = Math.Max(md, Math.Abs(LineDist(p, q, poly[j])));
            }
            ans = Math.Min(ans, md);
        }

        Console.WriteLine(ans.ToString("F6", CultureInfo.InvariantCulture));
    }
}

#pragma warning restore CS8604
#pragma warning restore CS8602
public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Playing the Slots");
        ResultTester.SpecialTestCase(ProblemOrigin.Kattis, ProblemCategory.EasyKAT);
    }
}