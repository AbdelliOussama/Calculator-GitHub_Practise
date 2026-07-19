using System;

class Program
{
    static void Main()
    {
        bool continueCalculating = true;
        while (continueCalculating)
        {
            DisplayMenu();
            string? input = Console.ReadLine();
            string choice = input?.Trim() ?? string.Empty;

            if (choice == "5")
            {
                continueCalculating = false;
                continue;
            }

            char operation = '\0';
            bool validChoice = false;
            switch (choice)
            {
                case "1":
                    operation = '+';
                    validChoice = true;
                    break;
                case "2":
                    operation = '-';
                    validChoice = true;
                    break;
                case "3":
                    operation = '*';
                    validChoice = true;
                    break;
                case "4":
                    operation = '/';
                    validChoice = true;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
                    validChoice = false;
                    break;
            }

            if (!validChoice)
            {
                continue;
            }

            double num1 = GetNumberInput("Enter first number: ");
            double num2 = GetNumberInput("Enter second number: ");
            double result = Calculate(num1, num2, operation);
            DisplayResult(result);
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("Simple Calculator");
        Console.WriteLine("=================");
        Console.WriteLine("Choose an operation:");
        Console.WriteLine("1. Addition (+)");
        Console.WriteLine("2. Subtraction (-)");
        Console.WriteLine("3. Multiplication (*)");
        Console.WriteLine("4. Division (/)");
        Console.WriteLine("5. Exit");
        Console.Write("Enter your choice (1-5): ");
        Console.Out.Flush();
    }

    static double GetNumberInput(string prompt)
    {
        double number;
        bool validInput;
        do
        {
            Console.Write(prompt);
            Console.Out.Flush();
            string? numInput = Console.ReadLine();
            validInput = double.TryParse(numInput, out number);
            if (!validInput)
            {
                Console.WriteLine("Invalid input. Please enter a valid number.");
            }
        } while (!validInput);
        return number;
    }

    static double Calculate(double num1, double num2, char operation)
    {
        return operation switch
        {
            '+' => Add(num1, num2),
            '-' => Subtract(num1, num2),
            '*' => Multiply(num1, num2),
            '/' => Divide(num1, num2),
            _ => throw new ArgumentException("Invalid operation"),
        };
    }

    static double Add(double a, double b) => a + b;
    static double Subtract(double a, double b) => a - b;
    static double Multiply(double a, double b) => a * b;
    static double Divide(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("Error: Division by zero.");
            return 0;
        }
        return a / b;
    }

    static void DisplayResult(double result)
    {
        Console.WriteLine($"Result: {result}");
    }
}