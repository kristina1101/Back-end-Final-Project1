using System;
using FinalProject.UI;

class Program
{
    static void Main()
    {
        var menu = new MainMenu();
        menu.Run();
        Console.WriteLine("Goodbye!");
    }
}