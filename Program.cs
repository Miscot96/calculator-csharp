using System;

namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            InputHandler input = new InputHandler();

            while (true)
            {
                Console.WriteLine("\n--- Calculator ---");

                double num1 = input.GetNumber("Enter the first number: ");
                string operation = input.GetOperation();
                double num2 = input.GetNumber("Enter the second number: ");

                double result = 0;

                switch (operation)
                {
                    case "+":
                        result = calculator.Add(num1, num2);
                        break;

                    case "-":
                        result = calculator.Subtract(num1, num2);
                        break;
                        
                    case "*":
                        result = calculator.Multiply(num1, num2);
                        break;

                    case "/":
                        result = calculator.Divide(num1, num2);
                        break;

                    default:
                        Console.WriteLine("Invalid operation. Please try again.");
                        continue;
                }
                if (result % 1 == 0)
                    Console.WriteLine($"Result: {(int)result}");
                else
                    Console.WriteLine($"Result: {result:F2}");

                Console.WriteLine("Press Q to quit or Enter to continue...");
                string? choice = Console.ReadLine();
                
                if (choice?.Trim().ToLower() == "q")
                    break;
            }
        }
    }
}