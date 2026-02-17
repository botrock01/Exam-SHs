using System;
using System.Collections.Generic;
using System.IO;

namespace Exam_ШС.Core
{
    public static class FileEnumerator
    {
        public static IEnumerable<string> EnumerateAllFiles(string rootPath)
        {
            var pending = new Stack<string>();
            pending.Push(rootPath);

            while (pending.Count > 0)
            {
                string currentPath = pending.Pop();

                string[]? subDirs = null;
                string[]? files = null;

                try
                {
                    subDirs = Directory.GetDirectories(currentPath);
                }
                catch
                {
                    // Нема доступу — пропускаємо:3
                }

                try
                {
                    files = Directory.GetFiles(currentPath);
                }
                catch
                {
                    // Нема доступу — пропускаємо:Ь
                }

                if (files != null)
                {
                    foreach (var file in files)
                        yield return file;
                }

                if (subDirs != null)
                {
                    foreach (var dir in subDirs)
                        pending.Push(dir);
                }
            }
        }
    }
}