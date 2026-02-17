using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Exam_ШС.Core
{
    public class ForbiddenWordsProvider
    {
        private readonly HashSet<string> _words = new(StringComparer.OrdinalIgnoreCase);

        public void LoadFromConsole()
        {
            Console.WriteLine("Введіть заборонені слова через кому:");
            var input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return;

            var words = input.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var word in words)
                _words.Add(word.Trim());
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                return;

            var lines = File.ReadAllLines(path);

            foreach (var line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                    _words.Add(line.Trim());
            }
        }

        public IReadOnlyCollection<string> GetWords() => _words;
    }
}