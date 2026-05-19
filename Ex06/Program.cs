using System;
using System.IO;

namespace Ex06_Logger
{
    public class Logger
    {
        private static readonly string LogFilePath = "log.txt";

        public void LogToConsole(string message)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[CONSOLE] {DateTime.Now:HH:mm:ss} | {message}");
            Console.ResetColor();
        }

        public void LogToFile(string message)
        {
            File.AppendAllText(LogFilePath, $"[FILE] {DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
            Console.WriteLine($"[FILE]    Gravado em '{LogFilePath}'");
        }

        public void LogToDatabase(string message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[DATABASE] INSERT INTO Logs VALUES ('{DateTime.Now:yyyy-MM-dd HH:mm:ss}', '{message}')");
            Console.ResetColor();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var logger = new Logger();

            Action<string> logAll = logger.LogToConsole;
            logAll += logger.LogToFile;
            logAll += logger.LogToDatabase;

            Console.WriteLine("=== Sistema de Log Multicast ===\n");
            Console.Write("Digite a mensagem de log: ");
            string message = Console.ReadLine() ?? "Mensagem padrão";

            Console.WriteLine("\n--- Enviando para todos os destinos ---\n");
            logAll(message);
        }
    }
}
