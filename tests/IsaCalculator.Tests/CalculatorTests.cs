using IsaCalculator.Core;

namespace IsaCalculator.Tests;

public class CalculatorTests
{
    [Theory]
    [InlineData(2, 3, 5)]
    [InlineData(-4, 1.5, -2.5)]
    [InlineData(0, 0, 0)]
    public void Add_ReturnsSum(double a, double b, double expected) =>
        Assert.Equal(expected, Calculator.Add(a, b), precision: 10);

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(3, 5, -2)]
    public void Subtract_ReturnsDifference(double a, double b, double expected) =>
        Assert.Equal(expected, Calculator.Subtract(a, b), precision: 10);

    [Theory]
    [InlineData(3, 4, 12)]
    [InlineData(-2, 5, -10)]
    [InlineData(7, 0, 0)]
    public void Multiply_ReturnsProduct(double a, double b, double expected) =>
        Assert.Equal(expected, Calculator.Multiply(a, b), precision: 10);

    [Theory]
    [InlineData(10, 4, 2.5)]
    [InlineData(-9, 3, -3)]
    [InlineData(0, 5, 0)]
    public void Divide_ReturnsQuotient(double a, double b, double expected) =>
        Assert.Equal(expected, Calculator.Divide(a, b), precision: 10);

    [Fact]
    public void Divide_ByZero_Throws() =>
        Assert.Throws<DivideByZeroException>(() => Calculator.Divide(5, 0));

    [Theory]
    [InlineData(16, 4)]
    [InlineData(0, 0)]
    [InlineData(2, 1.4142135624)]
    public void SquareRoot_ReturnsRoot(double value, double expected) =>
        Assert.Equal(expected, Calculator.SquareRoot(value), precision: 10);

    [Fact]
    public void SquareRoot_OfNegative_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Calculator.SquareRoot(-1));
}
