using System;

class Program
{
    const string Title = "PROFESSIONAL CONSOLE CALCULATOR";
    const int BoxWidth = 52;

    static void Main()
    {
        bool running = true;
        while (running)
        {
            DisplayMenu();
            string? input = Console.ReadLine();
            string choice = input?.Trim() ?? string.Empty;

            if (choice == "5")
            {
                PrintSeparator();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("|  Thank you for using the calculator. Goodbye!    |");
                Console.ResetColor();
                PrintSeparator();
                break;
            }

            char operation = '\0';
            bool valid = false;
            switch (choice)
            {
                case "1": operation = '+'; valid = true; break;
                case "2": operation = '-'; valid = true; break;
                case "3": operation = '*'; valid = true; break;
                case "4": operation = '/'; valid = true; break;
                default:
                    PrintError("Invalid choice. Please select a number between 1 and 5.");
                    continue;
            }

            double num1 = GetNumberInput("  Enter the first number  : ");
            double num2 = GetNumberInput("  Enter the second number : ");
            double result = Calculate(num1, num2, operation);
            DisplayResult(num1, num2, operation, result);
        }
    }

    static void DisplayMenu()
    {
        Console.Clear();
        PrintSeparator();
        Console.ForegroundColor = ConsoleColor.Green;
        int inner = BoxWidth - 2;
        int left = (inner - Title.Length) / 2;
        if (left < 1) left = 1;
        string centered = Title.PadLeft(left + Title.Length).PadRight(inner);
        Console.WriteLine($"|{centered}|");
        Console.ResetColor();
        PrintSeparator();
        Console.WriteLine("|  Please choose an operation:                        |");
        Console.WriteLine("|                                                    |");
        Console.WriteLine("|    [1]  Addition         (+)                       |");
        Console.WriteLine("|    [2]  Subtraction      (-)                       |");
        Console.WriteLine("|    [3]  Multiplication   (*)                       |");
        Console.WriteLine("|    [4]  Division         (/)                       |");
        Console.WriteLine("|    [5]  Exit                                      |");
        Console.WriteLine("|                                                    |");
        PrintSeparator();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("  Your choice (1-5): ");
        Console.ResetColor();
    }

    static void PrintSeparator()
    {
        Console.WriteLine(new string('+', BoxWidth));
    }

    static double GetNumberInput(string prompt)
    {
        double number;
        bool valid;
        do
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write(prompt);
            Console.ResetColor();
            string? raw = Console.ReadLine();
            valid = double.TryParse(raw, out number);
            if (!valid)
            {
                PrintError("  Invalid input. Please enter a valid number.");
            }
        } while (!valid);
        return number;
    }

    static double Calculate(double a, double b, char op)
    {
        return op switch
        {
            '+' => Add(a, b),
            '-' => Subtract(a, b),
            '*' => Multiply(a, b),
            '/' => Divide(a, b),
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
            PrintError("  Division by zero is undefined. Returning 0.");
            return 0;
        }
        return a / b;
    }

    static void DisplayResult(double a, double b, char op, double result)
    {
        int inner = BoxWidth - 2;
        string expression = $"  {a} {op} {b} = {result}";
        if (expression.Length > inner)
        {
            expression = expression.Substring(0, inner);
        }
        else
        {
            expression = expression.PadRight(inner);
        }
        PrintSeparator();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"|{expression}|");
        Console.ResetColor();
        PrintSeparator();
        Console.WriteLine();
    }

    static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}