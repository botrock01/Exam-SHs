using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Exam_ШС.Core
{
    public static class ReportService
    {
        public static void GenerateReport(
            string outputDirectory,
            IEnumerable<string> infectedFiles,
            Dictionary<string, int> wordStats,
            int totalFilesScanned)
        {
            string reportPath = Path.Combine(outputDirectory, "scan_report.txt");

            using StreamWriter writer = new(reportPath);

            writer.WriteLine("=== ЗВІТ СКАНУВАННЯ ===");
            writer.WriteLine($"Дата: {DateTime.Now}");
            writer.WriteLine($"Проскановано файлів: {totalFilesScanned}");
            writer.WriteLine($"Файлів із забороненими словами: {infectedFiles.Count()}");
            writer.WriteLine();

            writer.WriteLine("=== СПИСОК ФАЙЛІВ ===");
            foreach (var file in infectedFiles)
            {
                try
                {
                    FileInfo info = new(file);
                    writer.WriteLine($"{file} | Розмір: {info.Length} байт");
                }
                catch
                {
                    writer.WriteLine($"{file} | Розмір: недоступний");
                }
            }

            writer.WriteLine();
            writer.WriteLine("=== ТОП-10 ЗАБОРОНЕНИХ СЛІВ ===");

            var top10 = wordStats
                .OrderByDescending(x => x.Value)
                .Take(10);

            foreach (var pair in top10)
            {
                writer.WriteLine($"{pair.Key} : {pair.Value}");
            }

            writer.WriteLine();
            writer.WriteLine("=== ВСЯ СТАТИСТИКА ===");

            foreach (var pair in wordStats.OrderByDescending(x => x.Value))
            {
                writer.WriteLine($"{pair.Key} : {pair.Value}");
            }
        }
    }
}