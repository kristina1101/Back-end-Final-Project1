using System;
using System.Collections.Generic;
using System.Linq;
using FinalProject.Models;
using FinalProject.Repositories;
using FinalProject.Utils;

namespace FinalProject.Services
{
    public class AtmService
    {
        private readonly JsonRepository _repo;
        private readonly string _logPath;

        public AtmService(JsonRepository repo, string logPath)
        {
            _repo = repo;
            _logPath = logPath;
        }

        public User Register(string first, string last, string nationalId)
        {
            var users = _repo.LoadUsers();
            if (users.Any(u => u.NationalId == nationalId)) throw new InvalidOperationException("NationalId exists.");
            int id = users.Any() ? users.Max(u => u.Id) + 1 : 1;
            var pwd = new Random().Next(1000, 9999).ToString();
            var user = new User { Id = id, FirstName = first, LastName = last, NationalId = nationalId, Password = pwd, Balance = 0m };
            users.Add(user);
            _repo.SaveUsers(users);
            return user;
        }

        public User Authenticate(string nationalId, string password)
        {
            var users = _repo.LoadUsers();
            return users.FirstOrDefault(u => u.NationalId == nationalId && u.Password == password);
        }

        public void CheckBalance(User user)
        {
            Console.WriteLine($"Balance: {user.Balance} GEL");
            var rec = new TransactionRecord { User = user.FullName(), Action = "CheckBalance", Amount = 0, BalanceAfter = user.Balance, Timestamp = DateTime.UtcNow };
            Logger.LogJson(_logPath, rec);
        }

        public void Deposit(User user, decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount > 0");
            user.Balance += amount;
            SaveUser(user);
            Logger.LogJson(_logPath, new TransactionRecord { User = user.FullName(), Action = "Deposit", Amount = amount, BalanceAfter = user.Balance, Timestamp = DateTime.UtcNow });
        }

        public void Withdraw(User user, decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount > 0");
            if (user.Balance < amount) throw new InvalidOperationException("Insufficient funds");
            user.Balance -= amount;
            SaveUser(user);
            Logger.LogJson(_logPath, new TransactionRecord { User = user.FullName(), Action = "Withdraw", Amount = amount, BalanceAfter = user.Balance, Timestamp = DateTime.UtcNow });
        }

        private void SaveUser(User user)
        {
            var users = _repo.LoadUsers();
            var idx = users.FindIndex(u => u.Id == user.Id);
            if (idx >= 0) users[idx] = user;
            else users.Add(user);
            _repo.SaveUsers(users);
        }
    }
}