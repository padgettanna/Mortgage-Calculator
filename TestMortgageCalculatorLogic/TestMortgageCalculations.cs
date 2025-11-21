using Shouldly;
using MortgageCalculatorLogic;
namespace TestMortgageCalculatorLogic;

public class TestMortgageCalculations
{
    [Fact]
    public void TestCalculateInterest()
    {
        //arrange
        var mcl = new MortgageCalculations();

        //act
        var result = mcl.CalculateInterest(2.2);

        //assert
        result.ShouldNotBe(double.MinValue);
        result.ShouldBeGreaterThan(0.0);
    }
}
