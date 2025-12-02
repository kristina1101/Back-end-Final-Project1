using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using FinalProject.Models;

namespace FinalProject.Repositories
{
    public class JsonRepository
    {
        private readonly string _path;
        public JsonRepository(string path) { _path = path; EnsureFile(); }

        private void EnsureFile()
        {
            if (!File.Exists(_path)) File.WriteAllText(_path, "[]");
        }

        public List<User> LoadUsers()
        {
            var json = File.ReadAllText(_path);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }

        public void SaveUsers(List<User> users)
        {
            File.WriteAllText(_path, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
        }
    }
}