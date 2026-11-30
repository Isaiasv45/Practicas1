using IsaCalculator.Core;

namespace IsaCalculator.Tests;

public class BmiCalculatorTests
{
    [Fact]
    public void Calculate_ReturnsWeightOverHeightSquared() =>
        Assert.Equal(22.86, BmiCalculator.Calculate(70, 1.75), precision: 2);

    [Theory]
    [InlineData(0, 1.75)]
    [InlineData(-5, 1.75)]
    [InlineData(70, 0)]
    [InlineData(70, -1.6)]
    public void Calculate_WithNonPositiveInput_Throws(double weight, double height) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BmiCalculator.Calculate(weight, height));

    [Theory]
    [InlineData(17.0, BmiCategory.Underweight)]
    [InlineData(18.5, BmiCategory.Normal)]
    [InlineData(24.9, BmiCategory.Normal)]
    [InlineData(25.0, BmiCategory.Overweight)]
    [InlineData(29.9, BmiCategory.Overweight)]
    [InlineData(30.0, BmiCategory.Obese)]
    public void Classify_UsesWhoThresholds(double bmi, BmiCategory expected) =>
        Assert.Equal(expected, BmiCalculator.Classify(bmi));
}
