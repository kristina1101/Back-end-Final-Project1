using System;

namespace FinalProject.Validators
{
    public static class InputValidator
    {
        public static bool TryReadInt(string prompt, out int value)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            return int.TryParse(s, out value);
        }

        public static bool TryReadDecimal(string prompt, out decimal value)
        {
            Console.Write(prompt);
            var s = Console.ReadLine();
            return decimal.TryParse(s, out value);
        }

        public static string ReadNonEmpty(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var s = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(s)) return s.Trim();
                Console.WriteLine("შეიყვანეთ მნიშვნელობა.");
            }
        }
    }
}