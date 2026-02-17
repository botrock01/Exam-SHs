using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Exam_ШС.Core;
using Exam_ШС.Utils;

namespace Exam_ШС
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (!SingleInstanceGuard.TryAcquire())
            {
                Console.WriteLine("Програма вже запущена.");
                return;
            }

            if (args.Contains("--nogui"))
            {
                RunHeadless(args);
                return;
            }

            var provider = new ForbiddenWordsProvider();
            provider.LoadFromConsole();

            var words = provider.GetWords();

            if (words.Count == 0)
            {
                Console.WriteLine("Список слів порожній.");
                return;
            }

            Console.WriteLine("Введіть папку для збереження результатів:");
            string outputDir = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(outputDir))
            {
                Console.WriteLine("Некоректна папка.");
                return;
            }

            var drives = DriveManager.GetReadyDrives();

            using CancellationTokenSource cts = new();
            var pauseToken = new PauseToken();

            var scanner = new ScannerService(words, outputDir, pauseToken, cts.Token);

            Task scanTask = Task.Run(() =>
            {
                scanner.StartScan(drives);
            });

            Console.WriteLine("S - пауза | R - продовжити | Q - зупинити");

            while (!scanTask.IsCompleted)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.S)
                    {
                        pauseToken.Pause();
                        Console.WriteLine("Пауза...");
                    }

                    if (key.Key == ConsoleKey.R)
                    {
                        pauseToken.Resume();
                        Console.WriteLine("Продовження...");
                    }

                    if (key.Key == ConsoleKey.Q)
                    {
                        cts.Cancel();
                        break;
                    }
                }

                Console.Title = $"Проскановано файлів: {scanner.TotalFilesScanned}";
                Thread.Sleep(100);
            }

            try
            {
                scanTask.Wait();
            }
            catch
            {
                Console.WriteLine("Сканування зупинено.");
            }

            ReportService.GenerateReport(
                outputDir,
                scanner.InfectedFiles,
                scanner.GlobalWordStats.ToDictionary(x => x.Key, x => x.Value),
                scanner.TotalFilesScanned);

            Console.WriteLine("\n=== Результати ===");
            Console.WriteLine($"Проскановано файлів: {scanner.TotalFilesScanned}");
            Console.WriteLine($"Знайдено заражених файлів: {scanner.InfectedFiles.Count}");

            Console.WriteLine("Топ-10 слів:");

            foreach (var pair in scanner.GlobalWordStats
                         .OrderByDescending(x => x.Value)
                         .Take(10))
            {
                Console.WriteLine($"{pair.Key} : {pair.Value}");
            }

            Console.WriteLine("Готово.");
            Console.ReadKey();
        }

        static void RunHeadless(string[] args)
        {
            Console.WriteLine("CLI режим запущено");

            if (args.Length < 2 || !File.Exists(args[1]))
            {
                Console.WriteLine("Не вказано файл із забороненими словами.");
                return;
            }

            var provider = new ForbiddenWordsProvider();
            provider.LoadFromFile(args[1]);

            var words = provider.GetWords();

            string outputDir = "ScanResults";

            using CancellationTokenSource cts = new();
            var pauseToken = new PauseToken();

            var scanner = new ScannerService(words, outputDir, pauseToken, cts.Token);

            var drives = DriveManager.GetReadyDrives();

            scanner.StartScan(drives);

            ReportService.GenerateReport(
                outputDir,
                scanner.InfectedFiles,
                scanner.GlobalWordStats.ToDictionary(x => x.Key, x => x.Value),
                scanner.TotalFilesScanned);

            Console.WriteLine("CLI сканування завершено.");
        }
    }
}