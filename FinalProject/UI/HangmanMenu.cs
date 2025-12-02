using System;
using FinalProject.Repositories;
using FinalProject.Services;

namespace FinalProject.UI
{
    internal class HangmanMenu
    {
        private readonly HangmanService _service;
        private readonly XmlRepository _xmlRepo;
        public HangmanMenu(HangmanService service, XmlRepository xmlRepo)
        {
            _service = service;
            _xmlRepo = xmlRepo;
        }

        public void Run()
        {
            Console.Write("Your name: ");
            var name = Console.ReadLine() ?? "Player";
            int score = _service.Play();
            Console.WriteLine($"Score: {score}");
            _xmlRepo.SaveOrUpdate(name, score);
            Console.WriteLine("Top players:");
            foreach (var r in _xmlRepo.GetTop()) Console.WriteLine($"{r.Name} - {r.HighScore}");
        }
    }
}