namespace IsaCalculator.Core;

/// <summary>
/// Pure arithmetic operations. No console I/O here, so every method is easy to unit test.
/// </summary>
public static class Calculator
{
    public static double Add(double a, double b) => a + b;

    public static double Subtract(double a, double b) => a - b;

    public static double Multiply(double a, double b) => a * b;

    /// <exception cref="DivideByZeroException">When <paramref name="divisor"/> is 0.</exception>
    public static double Divide(double dividend, double divisor)
    {
        if (divisor == 0)
            throw new DivideByZeroException("Cannot divide by zero.");

        return dividend / divisor;
    }

    /// <exception cref="ArgumentOutOfRangeException">When <paramref name="value"/> is negative.</exception>
    public static double SquareRoot(double value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Cannot take the square root of a negative number.");

        return Math.Sqrt(value);
    }
}
