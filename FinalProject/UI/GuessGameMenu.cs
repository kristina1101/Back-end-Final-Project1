using System;
using FinalProject.Repositories;
using FinalProject.Services;

namespace FinalProject.UI
{
    internal class GuessGameMenu
    {
        private readonly GuessGameService _service;
        private readonly CsvRepository _csvRepo;
        public GuessGameMenu(GuessGameService service, CsvRepository csvRepo)
        {
            _service = service;
            _csvRepo = csvRepo;
        }

        public void Run()
        {
            Console.Write("Your name: ");
            var name = Console.ReadLine() ?? "Player";
            Console.WriteLine("Choose difficulty: 1)Easy(1-15) 2)Medium(1-25) 3)Hard(1-50)");
            var d = Console.ReadLine();
            int max = d == "2" ? 25 : d == "3" ? 50 : 15;
            int score = _service.Play(max);
            Console.WriteLine($"Score: {score}");
            _csvRepo.SaveOrUpdateScore(name, score);
            Console.WriteLine("Top players:");
            foreach (var r in _csvRepo.GetTop()) Console.WriteLine($"{r.Name} - {r.HighScore}");
        }
    }
}