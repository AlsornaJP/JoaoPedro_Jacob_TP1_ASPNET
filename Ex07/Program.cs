using System;
using System.IO;

namespace Ex07_SafeInvoke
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

            Console.WriteLine("=== Teste 1: Delegate nulo ===");
            Action<string> logAll = null;
            logAll?.Invoke("Teste com delegate nulo");
            Console.WriteLine("✔ Nenhuma exceção com delegate nulo.\n");

            Console.WriteLine("=== Teste 2: Três métodos encadeados ===");
            logAll += logger.LogToConsole;
            logAll += logger.LogToFile;
            logAll += logger.LogToDatabase;
            logAll?.Invoke("Log via ?.Invoke() – sistema funcionando");

            Console.WriteLine("\n=== Teste 3: Delegate esvaziado ===");
            logAll -= logger.LogToConsole;
            logAll -= logger.LogToFile;
            logAll -= logger.LogToDatabase;
            logAll?.Invoke("Esta mensagem não deve aparecer");
            Console.WriteLine("✔ Nenhuma exceção após remover todos os métodos.");
        }
    }
}
