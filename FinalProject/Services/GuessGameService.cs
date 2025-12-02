using System;
using FinalProject.Utils;

namespace FinalProject.Services
{
    public class GuessGameService
    {
        public int Play(int maxNumber, int maxAttempts = 10)
        {
            int secret = RandomProvider.Next(1, maxNumber + 1);
            int attempts = 0;
            while (attempts < maxAttempts)
            {
                attempts++;
                Console.Write($"Attempt {attempts}/{maxAttempts} (1-{maxNumber}): ");
                if (!int.TryParse(Console.ReadLine(), out int guess))
                {
                    Console.WriteLine("Invalid input, try again.");
                    continue;
                }
                if (guess == secret)
                {
                    Console.WriteLine($"You won in {attempts} attempts!");
                    return maxAttempts - attempts + 1;
                }
                Console.WriteLine(guess < secret ? "Too low." : "Too high.");
            }
            Console.WriteLine($"You lost. Secret was {secret}.");
            return 0;
        }
    }
}