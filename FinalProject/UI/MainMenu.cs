using System;
using FinalProject.Repositories;
using FinalProject.Services;

namespace FinalProject.UI
{
    internal class MainMenu
    {
        private readonly CalculatorService _calculator = new CalculatorService();
        private readonly GuessGameService _guessGame = new GuessGameService();
        private readonly HangmanService _hangman = new HangmanService();
        private readonly JsonRepository _jsonRepo;
        private readonly CsvRepository _csvRepo;
        private readonly XmlRepository _xmlRepo;
        private readonly AtmService _atmService;

        public MainMenu()
        {
            var basePath = AppContext.BaseDirectory;
            var dataFolder = System.IO.Path.Combine(basePath, "Data");
            System.IO.Directory.CreateDirectory(dataFolder);

            _jsonRepo = new JsonRepository(System.IO.Path.Combine(dataFolder, "users.json"));
            _csvRepo = new CsvRepository(System.IO.Path.Combine(dataFolder, "scores.csv"));
            _xmlRepo = new XmlRepository(System.IO.Path.Combine(dataFolder, "hangman.xml"));
            _atmService = new AtmService(_jsonRepo, System.IO.Path.Combine(dataFolder, "atm_log.json"));
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n--- Final Project ---");
                Console.WriteLine("1) Calculator");
                Console.WriteLine("2) Guess Number");
                Console.WriteLine("3) Hangman");
                Console.WriteLine("4) ATM");
                Console.WriteLine("0) Exit");
                Console.Write("Choose Option (Number 0-4): ");
                var c = Console.ReadLine();
                if (c == "0") break;
                try
                {
                    switch (c)
                    {
                        case "1": new CalculatorMenu(_calculator).Run(); break;
                        case "2": new GuessGameMenu(_guessGame, _csvRepo).Run(); break;
                        case "3": new HangmanMenu(_hangman, _xmlRepo).Run(); break;
                        case "4": new AtmMenu(_atmService).Run(); break;
                        default: Console.WriteLine("Invalid choice"); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}