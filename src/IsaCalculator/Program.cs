using System.Globalization;
using IsaCalculator.Core;

Console.WriteLine("=== Isa Calculator ===");
Console.Write("What's your name? ");
var name = Console.ReadLine()?.Trim();
Console.WriteLine($"Welcome, {(string.IsNullOrEmpty(name) ? "friend" : name)}!");

while (true)
{
    PrintMenu();
    var option = Console.ReadLine()?.Trim();

    try
    {
        switch (option)
        {
            case "1":
                ShowResult(Calculator.Add(ReadNumber("First number: "), ReadNumber("Second number: ")));
                break;
            case "2":
                ShowResult(Calculator.Subtract(ReadNumber("First number: "), ReadNumber("Second number: ")));
                break;
            case "3":
                ShowResult(Calculator.Multiply(ReadNumber("First number: "), ReadNumber("Second number: ")));
                break;
            case "4":
                ShowResult(Calculator.Divide(ReadNumber("Dividend: "), ReadNumber("Divisor: ")));
                break;
            case "5":
                ShowResult(Calculator.SquareRoot(ReadNumber("Number: ")));
                break;
            case "6":
                var bmi = BmiCalculator.Calculate(ReadNumber("Weight (kg): "), ReadNumber("Height (m): "));
                Console.WriteLine($"Your BMI is {bmi:F1} ({BmiCalculator.Classify(bmi)}).");
                break;
            case "7":
            case null: // end of input (e.g. Ctrl+Z / piped input)
                Console.WriteLine("Thanks for using Isa Calculator. Goodbye!");
                return;
            default:
                Console.WriteLine("Invalid option. Please choose a number from 1 to 7.");
                break;
        }
    }
    catch (Exception ex) when (ex is DivideByZeroException or ArgumentOutOfRangeException)
    {
        Console.WriteLine($"Error: {ex.Message.Split(" (Parameter")[0]}");
    }
    catch (EndOfStreamException)
    {
        Console.WriteLine();
        return;
    }
}

static void PrintMenu()
{
    Console.WriteLine();
    Console.WriteLine("1. Add");
    Console.WriteLine("2. Subtract");
    Console.WriteLine("3. Multiply");
    Console.WriteLine("4. Divide");
    Console.WriteLine("5. Square root");
    Console.WriteLine("6. Body Mass Index (BMI)");
    Console.WriteLine("7. Exit");
    Console.Write("Choose an option: ");
}

// Keeps asking until the user types a valid number (accepts "3.5" and "3,5").
static double ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        if (input is null)
            throw new EndOfStreamException("No more input.");

        var normalized = input.Trim().Replace(',', '.');
        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            return value;

        Console.WriteLine("That's not a valid number, try again.");
    }
}

static void ShowResult(double result) => Console.WriteLine($"Result: {result}");
