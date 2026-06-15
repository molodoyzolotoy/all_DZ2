using ConsoleLibraryApp.Data;
using ConsoleLibraryApp.Services;

using System;
using ConsoleLibraryApp.Data;
using ConsoleLibraryApp.Services;

namespace ConsoleLibraryApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();
            }

            using (var context = new AppDbContext())
            {
                var ui = new ConsoleUI(context);
                ui.Run();
            }

            Console.WriteLine("До свидания!");
        }
    }
}