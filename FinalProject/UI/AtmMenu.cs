using System;
using FinalProject.Models;
using FinalProject.Services;

namespace FinalProject.UI
{
    internal class AtmMenu
    {
        private readonly AtmService _service;
        public AtmMenu(AtmService service) { _service = service; }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\nATM Menu: 1) Register 2) Login 0) Back");
                var c = Console.ReadLine();
                if (c == "0") break;
                try
                {
                    if (c == "1")
                    {
                        Console.Write("First name: "); var f = Console.ReadLine();
                        Console.Write("Last name: "); var l = Console.ReadLine();
                        Console.Write("National ID: "); var nid = Console.ReadLine();
                        var user = _service.Register(f ?? "", l ?? "", nid ?? "");
                        Console.WriteLine($"Registered. Your password: {user.Password}");
                    }
                    else if (c == "2")
                    {
                        Console.Write("National ID: "); var nid = Console.ReadLine();
                        Console.Write("Password: "); var pwd = Console.ReadLine();
                        var user = _service.Authenticate(nid ?? "", pwd ?? "");
                        if (user == null) { Console.WriteLine("Auth failed"); continue; }
                        Console.WriteLine($"Welcome {user.FullName()}");
                        UserSession(user);
                    }
                }
                catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            }
        }

        private void UserSession(User user)
        {
            while (true)
            {
                Console.WriteLine("\n1) Check Balance 2) Deposit 3) Withdraw 0) Logout");
                var op = Console.ReadLine();
                if (op == "0") break;
                try
                {
                    if (op == "1") _service.CheckBalance(user);
                    else if (op == "2")
                    {
                        Console.Write("Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var amount)) _service.Deposit(user, amount);
                    }
                    else if (op == "3")
                    {
                        Console.Write("Amount: ");
                        if (decimal.TryParse(Console.ReadLine(), out var amount)) _service.Withdraw(user, amount);
                    }
                }
                catch (Exception ex) { Console.WriteLine("Error: " + ex.Message); }
            }
        }
    }
}