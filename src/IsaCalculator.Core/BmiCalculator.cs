namespace IsaCalculator.Core;

public enum BmiCategory
{
    Underweight,
    Normal,
    Overweight,
    Obese
}

/// <summary>
/// Body Mass Index (BMI) using the WHO adult categories.
/// </summary>
public static class BmiCalculator
{
    /// <param name="weightKg">Weight in kilograms (must be greater than 0).</param>
    /// <param name="heightM">Height in meters (must be greater than 0).</param>
    /// <returns>BMI = weight / height².</returns>
    public static double Calculate(double weightKg, double heightM)
    {
        if (weightKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Weight must be greater than 0.");
        if (heightM <= 0)
            throw new ArgumentOutOfRangeException(nameof(heightM), "Height must be greater than 0.");

        return weightKg / (heightM * heightM);
    }

    public static BmiCategory Classify(double bmi) => bmi switch
    {
        < 18.5 => BmiCategory.Underweight,
        < 25 => BmiCategory.Normal,
        < 30 => BmiCategory.Overweight,
        _ => BmiCategory.Obese
    };
}
