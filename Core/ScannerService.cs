using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Exam_ШС.Core
{
    public class ScannerService
    {
        private readonly IEnumerable<string> _forbiddenWords;
        private readonly CancellationToken _token;
        private readonly PauseToken _pauseToken;

        private int _totalFilesScanned;

        public int TotalFilesScanned => _totalFilesScanned;

        public ConcurrentDictionary<string, int> GlobalWordStats { get; } =
            new(StringComparer.OrdinalIgnoreCase);

        public ConcurrentBag<string> InfectedFiles { get; } = new();

        private readonly string _outputDirectory;

        public ScannerService(
    IEnumerable<string> forbiddenWords,
    string outputDirectory,
    PauseToken pauseToken,
    CancellationToken token)
        {
            _forbiddenWords = forbiddenWords;
            _outputDirectory = outputDirectory;
            _pauseToken = pauseToken;
            _token = token;
        }



        public void StartScan(IEnumerable<DriveInfo> drives)
        {
            ParallelOptions options = new()
            {
                CancellationToken = _token,
                MaxDegreeOfParallelism = Environment.ProcessorCount
            };

            foreach (var drive in drives)
            {
                Parallel.ForEach(
                    FileEnumerator.EnumerateAllFiles(drive.RootDirectory.FullName),
                    options,
                    file =>
                    {
                        _pauseToken.WaitIfPaused();

                        options.CancellationToken.ThrowIfCancellationRequested();

                        Interlocked.Increment(ref _totalFilesScanned);

                        if (FileProcessor.TryProcessFile(
                            file,
                            _forbiddenWords,
                            out int matches,
                            out var stats))
                        {
                            InfectedFiles.Add(file);

                            FileResultHandler.HandleFile(
                                file,
                                _forbiddenWords,
                                _outputDirectory);

                            foreach (var pair in stats)
                            {
                                GlobalWordStats.AddOrUpdate(
                                    pair.Key,
                                    pair.Value,
                                    (_, oldValue) => oldValue + pair.Value);
                            }
                        }
                    });
            }
        }
    }
}