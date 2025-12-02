using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalProject.Services
{
    public class HangmanService
    {
        private readonly List<string> _words = new List<string>
        {
            "apple","banana","orange","grape","kiwi","strawberry","pineapple","blueberry","peach","watermelon"
        };

        public int Play(int maxWrong = 6)
        {
            var rnd = new Random();
            var word = _words[rnd.Next(_words.Count)].ToLower();
            char[] display = Enumerable.Repeat('_', word.Length).ToArray();
            var wrong = new HashSet<char>();
            var correct = new HashSet<char>();

            while (true)
            {
                Console.WriteLine("\nWord: " + string.Join(" ", display));
                Console.WriteLine($"Wrong ({wrong.Count}/{maxWrong}): {string.Join(",", wrong)}");

                Console.Write("Enter a letter or guess the full word: ");
                var input = Console.ReadLine()?.Trim().ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Enter a valid input.");
                    continue;
                }

                if (input.Length == 1)
                {
                    char c = input[0];

                    if (correct.Contains(c) || wrong.Contains(c))
                    {
                        Console.WriteLine("Already tried this letter.");
                        continue;
                    }

                    if (word.Contains(c))
                    {
                        correct.Add(c);
                        for (int i = 0; i < word.Length; i++)
                            if (word[i] == c) display[i] = c;

                        if (!display.Contains('_'))
                        {
                            Console.WriteLine($"You guessed the word: {word}");
                            return maxWrong - wrong.Count + 1;
                        }
                    }
                    else
                    {
                        wrong.Add(c);
                        if (wrong.Count >= maxWrong)
                        {
                            Console.WriteLine($"You lost. The word was: {word}");
                            return 0;
                        }
                    }
                }
                else
                {
                    // guess full word
                    if (input == word)
                    {
                        Console.WriteLine($"You guessed the word: {word}");
                        return maxWrong - wrong.Count + 1; // score
                    }
                    else
                    {
                        Console.WriteLine("Wrong guess! You lost.");
                        return 0;
                    }
                }
            }
        }
    }
}