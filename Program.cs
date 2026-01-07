using System;
using WarehouseManagementSystem.UI;

namespace WarehouseManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.InputEncoding = System.Text.Encoding.UTF8;

                ConsoleUI ui = new ConsoleUI();
                ui.Run();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("═══════════════════════════════════════");
                Console.WriteLine("  errorrr");
                Console.WriteLine("═══════════════════════════════════════");
                Console.ResetColor();
                Console.WriteLine($"\nErorr details: {ex.Message}");
                Console.WriteLine($"\nLocated: {ex.StackTrace}");
                Console.WriteLine("\n═══════════════════════════════════════");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nPress any key to exit    ...");
                Console.ResetColor();
                Console.ReadKey();
                Environment.Exit(1);
            }
        }
    }
}