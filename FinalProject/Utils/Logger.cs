using System;
using System.IO;
using FinalProject.Models;
using System.Text.Json;
using System.Collections.Generic;

namespace FinalProject.Utils
{
    public static class Logger
    {
        public static void LogJson<T>(string path, T entry)
        {
            List<T> list;
            if (!File.Exists(path)) list = new List<T>();
            else
            {
                var json = File.ReadAllText(path);
                try { list = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>(); }
                catch { list = new List<T>(); }
            }
            list.Add(entry);
            File.WriteAllText(path, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
        }

        public static void AppendText(string path, string text)
        {
            File.AppendAllText(path, text + Environment.NewLine);
        }
    }
}