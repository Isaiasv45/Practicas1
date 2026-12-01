# Isa Calculator

[![CI](https://github.com/Isaiasv45/isa-calculator/actions/workflows/ci.yml/badge.svg)](https://github.com/Isaiasv45/isa-calculator/actions/workflows/ci.yml)
![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)
![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp)

A console calculator written in C# / .NET 8. It does basic arithmetic, square roots and Body Mass Index (BMI), and it keeps asking until the input is valid.

I built it to practice clean project structure: the math lives in a class library with no console code, so it is covered by unit tests, and the console app only handles input and output.

## Features
- Add, subtract, multiply, divide
- Square root
- BMI with WHO categories (Underweight / Normal / Overweight / Obese)
- Input validation: rejects non-numbers, accepts both `3.5` and `3,5`
- Clear errors for division by zero, negative square roots and non-positive weight or height

## Example
```text
=== Isa Calculator ===
What's your name? Isa
Welcome, Isa!

Choose an option: 4
Dividend: 10
Divisor: 0
Error: Cannot divide by zero.

Choose an option: 6
Weight (kg): 70
Height (m): 1.75
Your BMI is 22.9 (Normal).
```

## Project structure
```
src/IsaCalculator.Core/    Calculator and BmiCalculator (pure logic, no I/O)
src/IsaCalculator/         Console app: menu and input validation
tests/IsaCalculator.Tests/ xUnit tests (27 cases)
.github/workflows/ci.yml   Builds and runs the tests on every push
```

## Run it
Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download).
```bash
dotnet run --project src/IsaCalculator
dotnet test
```

## What I practiced
- Separating business logic from the user interface
- Unit testing with xUnit (`[Fact]`, `[Theory]`, `[InlineData]`)
- Handling exceptions and validating user input
- Continuous integration with GitHub Actions
