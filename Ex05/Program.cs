using System;
using System.Threading;

namespace Ex05_DownloadManager
{
    public class DownloadCompletedEventArgs : EventArgs
    {
        public string FileName { get; }
        public TimeSpan Duration { get; }
        public DownloadCompletedEventArgs(string fileName, TimeSpan duration)
        { FileName = fileName; Duration = duration; }
    }

    public class DownloadManager
    {
        public event EventHandler<DownloadCompletedEventArgs> DownloadCompleted;

        public void StartDownload(string fileName, int simulatedSeconds)
        {
            Console.WriteLine($"[DownloadManager] Iniciando download de '{fileName}'...");
            var start = DateTime.Now;

            for (int i = 1; i <= simulatedSeconds; i++)
            {
                Thread.Sleep(1000);
                int percent = (int)((double)i / simulatedSeconds * 100);
                Console.Write($"\r  Progresso: [{new string('#', percent / 5),-20}] {percent}%");
            }

            Console.WriteLine();
            DownloadCompleted?.Invoke(this, new DownloadCompletedEventArgs(fileName, DateTime.Now - start));
        }
    }

    class Program
    {
        static void OnDownloadCompleted(object sender, DownloadCompletedEventArgs e)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✔  Download concluído!");
            Console.ResetColor();
            Console.WriteLine($"   Arquivo : {e.FileName}");
            Console.WriteLine($"   Duração : {e.Duration.TotalSeconds:F1}s");
        }

        static void Main(string[] args)
        {
            var manager = new DownloadManager();
            manager.DownloadCompleted += OnDownloadCompleted;

            Console.WriteLine("=== Gerenciador de Downloads ===\n");
            Console.Write("Nome do arquivo: ");
            string fileName = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(fileName)) fileName = "arquivo.zip";

            Console.Write("Tempo simulado (1-10s): ");
            int.TryParse(Console.ReadLine(), out int seconds);
            seconds = Math.Clamp(seconds, 1, 10);

            Console.WriteLine();
            manager.StartDownload(fileName, seconds);
        }
    }
}
