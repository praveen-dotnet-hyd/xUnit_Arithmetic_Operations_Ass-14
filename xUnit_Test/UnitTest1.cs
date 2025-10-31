using Arithmetic_Lib;
using Xunit;
namespace xUnit_Test
{
public class CalculatorTests
{
    private readonly Calculator _calculator = new();

    [Fact]
    public void SumOfTwoNumbers_ReturnsCorrectSum()
    {
        // Arrange
        int num1 = 5, num2 = 7;

        // Act
        var result = _calculator.SumOfTwoNumbers(num1, num2);

        // Assert
        Assert.Equal(12, result);
    }

    [Fact]
    public void DifferenceOfTwoNumbers_ReturnsCorrectDifference()
    {
        int num1 = 10, num2 = 6;

        var result = _calculator.DifferenceOfTwoNumbers(num1, num2);

        Assert.Equal(4, result);
    }

    [Fact]
    public void MultiplicationOfTwoNumbers_ReturnsCorrectProduct()
    {
        int num1 = 4, num2 = 5;

        var result = _calculator.MultiplicationOfTwoNumbers(num1, num2);

        Assert.Equal(20, result);
    }

    [Fact]
    public void DivideTwoNumbers_ReturnsCorrectQuotient()
    {
        int num1 = 20, num2 = 5;

        var result = _calculator.DivideTwoNumbers(num1, num2);

        Assert.Equal(4, result);
    }

    [Fact]
    public void DivideTwoNumbers_ThrowsException_WhenDividingByZero()
    {
        int num1 = 10, num2 = 0;

        Assert.Throws<DivideByZeroException>(() => _calculator.DivideTwoNumbers(num1, num2));
    }
}


}