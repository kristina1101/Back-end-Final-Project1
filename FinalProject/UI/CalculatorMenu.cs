using System;

namespace FinalProject.UI
{
    internal class CalculatorMenu
    {
        private readonly Services.CalculatorService _service;
        public CalculatorMenu(Services.CalculatorService service) { _service = service; }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\nCalculator - Enter two numbers or 'b' to go back.");
                Console.Write("First number: ");
                var s = Console.ReadLine();
                if (s == "b") break;
                if (!double.TryParse(s, out double a)) { Console.WriteLine("Invalid number"); continue; }
                Console.Write("Second number: ");
                if (!double.TryParse(Console.ReadLine(), out double b)) { Console.WriteLine("Invalid number"); continue; }
                Console.Write("Operation (+ - * /): ");
                var op = Console.ReadLine();
                try
                {
                    double result;
                    if (op == "+")
                        result = _service.Add(a, b);
                    else if (op == "-")
                        result = _service.Subtract(a, b);
                    else if (op == "*")
                        result = _service.Multiply(a, b);
                    else if (op == "/")
                        result = _service.Divide(a, b);
                    else
                        throw new InvalidOperationException("Invalid operator");
                    Console.WriteLine($"Result: {result}");
                }
                catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            }
        }
    }
}