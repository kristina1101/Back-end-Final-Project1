using System;

namespace FinalProject.Utils
{
    public static class RandomProvider
    {
        private static readonly Random _rnd = new Random();
        public static int Next(int min, int max) => _rnd.Next(min, max);
    }
}