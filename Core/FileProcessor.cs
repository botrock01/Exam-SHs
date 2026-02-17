using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Exam_ШС.Core
{
    public class FileProcessor
    {
        public static bool TryProcessFile(
            string filePath,
            IEnumerable<string> forbiddenWords,
            out int totalMatches,
            out Dictionary<string, int> wordStats)
        {
            totalMatches = 0;
            wordStats = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            try
            {
                string content = File.ReadAllText(filePath);

                foreach (var word in forbiddenWords)
                {
                    int count = CountOccurrences(content, word);

                    if (count > 0)
                    {
                        wordStats[word] = count;
                        totalMatches += count;
                    }
                }

                return totalMatches > 0;
            }
            catch
            {
                return false; 
            }
        }

        private static int CountOccurrences(string text, string word)
        {
            int count = 0;
            int index = 0;

            while ((index = text.IndexOf(word, index, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                count++;
                index += word.Length;
            }

            return count;
        }
    }
}