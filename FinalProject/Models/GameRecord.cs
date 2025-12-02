using System;

namespace FinalProject.Models
{
    public class GameRecord
    {
        public string Name { get; set; } = "";
        public int HighScore { get; set; }
        public DateTime LastPlayed { get; set; } = DateTime.UtcNow;
    }
}