using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using FinalProject.Models;

namespace FinalProject.Repositories
{
    public class CsvRepository
    {
        private readonly string _path;

        public CsvRepository(string path)
        {
            _path = path;
            Ensure();
        }

        private void Ensure()
        {
            if (!File.Exists(_path))
                File.WriteAllText(_path, "Name,HighScore,LastPlayed\n");
        }

        public void SaveOrUpdateScore(string name, int score)
        {
            var lines = File.ReadAllLines(_path).ToList();
            var header = lines.First();
            var rows = lines.Skip(1).Select(l => l.Split(',')).ToList();

            var existing = rows.FirstOrDefault(r => r[0] == name);
            if (existing != null)
            {
                int prev = int.TryParse(existing[1], out var p) ? p : 0;
                if (score > prev)
                    existing[1] = score.ToString();

                existing[2] = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);

                var newData = rows.Select(r => string.Join(",", r));
                File.WriteAllText(_path, header + "\n" + string.Join("\n", newData));
            }
            else
            {
                var entry = $"{name},{score},{DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture)}";
                File.AppendAllText(_path, entry + "\n");
            }
        }

        public List<GameRecord> GetTop(int n = 10)
        {
            return File.ReadAllLines(_path)
                .Skip(1)
                .Select(l => l.Split(','))
                .Where(a => a.Length >= 3)
                .Select(a => new GameRecord
                {
                    Name = a[0],
                    HighScore = int.TryParse(a[1], out var score) ? score : 0,
                    LastPlayed = DateTime.TryParse(a[2], out var dt) ? dt : DateTime.MinValue
                })
                .OrderByDescending(g => g.HighScore)
                .Take(n)
                .ToList();
        }
    }
}
