using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Exam_ШС.Core
{
    public static class FileResultHandler
    {
        public static void HandleFile(
            string originalPath,
            IEnumerable<string> forbiddenWords,
            string outputDirectory)
        {
            try
            {
                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);

                string fileName = Path.GetFileName(originalPath);

                string copiedPath = Path.Combine(outputDirectory, fileName);
                string cleanedPath = Path.Combine(
                    outputDirectory,
                    Path.GetFileNameWithoutExtension(fileName) + "_cleaned" +
                    Path.GetExtension(fileName));

                File.Copy(originalPath, copiedPath, true);

                string content = File.ReadAllText(originalPath);

                foreach (var word in forbiddenWords)
                {
                    content = ReplaceInsensitive(content, word, "*******");
                }

                File.WriteAllText(cleanedPath, content);
            }
            catch{}
        }

        private static string ReplaceInsensitive(
            string text,
            string word,
            string replacement)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                text,
                word,
                replacement,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        }
    }
}