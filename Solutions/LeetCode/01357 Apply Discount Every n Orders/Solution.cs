// Apply Discount Every n Orders
namespace CompetitiveProgramming.LeetCode.ApplyDiscountEverynOrders;
using CompetitiveProgramming.Helpers;
using CompetitiveProgramming.Models;
using CompetitiveProgramming.TestDrivenDevelopment;

public class Cashier
{
    private int _customerCount = 0;
    private int _n;
    private int _discount;
    private IDictionary<int, int> _productPrices;

    public Cashier(int n, int discount, int[] products, int[] prices)
    {
        (_n, _discount) = (n, discount);
        _productPrices = products
            .Zip(prices, (prod, price) => (prod, price))
            .ToDictionary(x => x.Item1, x => x.Item2);
    }
        
    
    public double GetBill(int[] product, int[] amount)
    {
        _customerCount++;

        var totalPrice = product
            .Zip(amount, (p, a) => _productPrices[p] * a)
            .Sum();

        return _customerCount % _n == 0 ? ApplyDiscount(totalPrice) : totalPrice;
    }

    private double ApplyDiscount(double price) => price * ((100.0 - _discount) / 100.0);
}

public class TestSolution : BaseSolution
{
    public override void GetResult()
    {
        StyleHelper.Space();
        StyleHelper.Title("Title");
        ResultTester.SpecialTestCase(ProblemOrigin.LeetCode, ProblemCategory.MediumLC);
    }
}