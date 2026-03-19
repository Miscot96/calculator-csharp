using System;
using System.Collections.Generic;
using System.Text;

namespace CalculatorApp
{
    internal class InputHandler
    {
        public double GetNumber(string message)
        {
            double number;

            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine();

                if (double.TryParse(input, out number))
                {
                    return number;
                }
                Console.WriteLine("Invalid number. Please try again.");
            }
        }

        public string GetOperation()
        {
            while (true)
            {
                Console.Write("Choose operation (+, -, *, /): ");
                string operation = Console.ReadLine();

                if (operation == "+" || operation == "-" || operation == "*" || operation == "/")
                {
                    return operation;
                }

                Console.WriteLine("Invalid operation. Please choose +, -, * or /.");
            }
        }
    }
}
