using CommunityToolkit.Mvvm.Messaging;
using FilesSearcher.Abstractions;
using FilesSearcher.Extensions;
using FilesSearcher.Models;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Specialized;
using System.Diagnostics.CodeAnalysis;
using System.IO.Compression;
using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;

namespace FilesSearcher.Services
{
    public class FilesSearchingService
    {
        private readonly FileOperationsManager _fileOperationsManager;
        private readonly SettingsService _settingsService;

        public static string CurrentDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Saves");

        public FilesSearchingService(FileOperationsManager fileOperationsManager, SettingsService settingsService)
        {
            _settingsService = settingsService;
            _fileOperationsManager = fileOperationsManager;

            if (!Directory.Exists(CurrentDirectory))
            {
                Directory.CreateDirectory(CurrentDirectory);
            }
        }

        private MatchCasing _matchCasing = MatchCasing.CaseInsensitive;

        public void SetMatchCasing(MatchCasing matchCasing)
        {
            _matchCasing = matchCasing;
        }

        public async Task StartSearchingAsync(string pattern, SearchMode mode, string[] ignoreDrives, CancellationToken token = default)
        {
            ScopedFileSearchLogger logger = ScopedFileSearchLogger.Open();

            string[] allDrives = Directory.GetLogicalDrives();
            if (allDrives.Length == ignoreDrives.Length)
            {
                logger.Log(new FileSearchLog("Current operation does not make sense due to all drives are excluded from searching", severity:MessageSeverity.Error));
                return;
            }
            IEnumerable<string> drives = allDrives.Except(ignoreDrives);
            if (ignoreDrives != null && ignoreDrives.Length > 0)
            {
                logger.Log(new FileSearchLog($"Set excluded drives: {ignoreDrives.ToInlineString(", ")}"));
            }

            FileSearchOperation operation;
            if (mode == SearchMode.Multiple)
            {                
                string path = Path.Combine(CurrentDirectory, $"{Guid.NewGuid()}.txt");
                long filesCount = 0;

                await using FileStream fs = File.Create(path);
                await using StreamWriter sw = new StreamWriter(fs);

                await foreach (string file in EnumerateFilesAsync(pattern, drives, logger, token))
                {
                    if (token.IsCancellationRequested)
                    {
                        break;
                    }
                    await sw.WriteLineAsync(file);
                    filesCount++;
                }

                await DeleteExceedPreviousLargestFiles(path);

                SearchOperationStatus status = token.IsCancellationRequested ? SearchOperationStatus.Cancelled : filesCount > 0 ? SearchOperationStatus.Successed : SearchOperationStatus.Failed;
                operation = new FileSearchOperation(pattern, path, DateTime.Now, status, mode, filesCount);
            }
            else
            {
                string? file = await FindFileAsync(pattern, drives, logger, token);
                SearchOperationStatus status = token.IsCancellationRequested ? SearchOperationStatus.Cancelled : file != null ? SearchOperationStatus.Successed : SearchOperationStatus.Failed;
                operation = new FileSearchOperation(pattern, file!, DateTime.Now, status, mode, file != null ? 1 : 0);
            }

            await _fileOperationsManager.CreateNewAsync(operation);
        }

        private async ValueTask DeleteExceedPreviousLargestFiles(string recent)
        {
            if (_settingsService.Configuration.MaxLogsMemory <= 0)
            {
                return;
            }

            DirectoryInfo info = new DirectoryInfo(CurrentDirectory);

            long totalMemory = info.EnumerateFiles().Sum(f => f.Length) + new FileInfo(recent).Length;
            long memoryCap = _settingsService.Configuration.MaxLogsMemory.MegabytesToBytes();

            List<string> files = new List<string>();

            if (totalMemory > memoryCap)
            {
                IEnumerable<FileInfo> infos = info.EnumerateFiles().Where(f => f.FullName != recent).OrderByDescending(f => f.Length);
                foreach (FileInfo file in infos)
                {
                    files.Add(file.FullName);
                    totalMemory -= file.Length;

                    if (totalMemory <= memoryCap)
                    {
                        break;
                    }
                }

                await _fileOperationsManager.DeleteRangeAsync(_fileOperationsManager.SourceOperations.Items.Where(f => files.Contains(f.ResultFilePath)));
            }
        }
        
        private async IAsyncEnumerable<string> EnumerateFilesAsync(string pattern, IEnumerable<string> drives, ScopedFileSearchLogger logger, [EnumeratorCancellation] CancellationToken token = default)
        {
            EnumerationOptions enumerationOptions = new EnumerationOptions()
            {
                IgnoreInaccessible = true,
                MatchCasing = _matchCasing,
                RecurseSubdirectories = true,
                AttributesToSkip = 0
            };
            Channel<string> channel = Channel.CreateBounded<string>(new BoundedChannelOptions(32)
            {
                FullMode = BoundedChannelFullMode.Wait,
                SingleReader = true,
                SingleWriter = false
            });
            
            long filesCount = 0;
            logger.Log(new FileSearchLog($"Begin searching files matching {pattern}"));

            token.Register(() => 
            {
                logger.Log(new FileSearchLog("Operation was cancelled"));
                logger.Close();
                channel.Writer.TryComplete();
            });

            Task task = Task.WhenAll(drives.Select(drive => Task.Run(async () =>
            {
                foreach (string file in Directory.EnumerateFiles(drive, pattern, enumerationOptions))
                {
                    if (token.IsCancellationRequested)
                    {
                        break;
                    }
                    await channel.Writer.WriteAsync(file);
                    filesCount++;
                }

                logger.Log(new FileSearchLog($"Completed {drive} drive searching"));
            }))).ContinueWith(t => 
            {
                channel.Writer.TryComplete();
                if (filesCount > 0)
                {
                    logger.Log(new FileSearchLog($"Finished searching: found {filesCount} files", severity: MessageSeverity.Success));
                }
                else
                {
                    logger.Log(new FileSearchLog("Did not find any file corresponding the pattern. Make sure it is spelled correctly", severity: MessageSeverity.Error));
                }
            });

            await foreach (string file in channel.Reader.ReadAllAsync())
            {
                if (token.IsCancellationRequested)
                {
                    break;
                }

                yield return file;
            }
        }

        private async Task<string?> FindFileAsync(string pattern, IEnumerable<string> drives, ScopedFileSearchLogger logger, CancellationToken token = default)
        {
            EnumerationOptions enumerationOptions = new EnumerationOptions()
            {
                IgnoreInaccessible = true,
                MatchCasing = _matchCasing,
                RecurseSubdirectories = true,
                AttributesToSkip = 0
            };

            logger.Log(new FileSearchLog($"Begin searching file matching {pattern}"));

            token.Register(() =>
            {
                logger.Log(new FileSearchLog("Operation was cancelled"));
                logger.Close();
            });

            IEnumerable<Task<string?>> tasks = drives.Select(drive => Task.Run(async () =>
            {
                foreach (string file in Directory.EnumerateFiles(drive, "*", enumerationOptions))
                {
                    if (token.IsCancellationRequested)
                    {
                        return null;
                    }

                    if (FileSystemName.MatchesSimpleExpression(pattern, Path.GetFileName(file), _matchCasing == MatchCasing.CaseInsensitive))
                    {
                        return file;
                    }
                }

                logger.Log(new FileSearchLog($"Completed {drive} drive searching"));

                return null;
            }));

            await foreach (Task<string?> task in Task.WhenEach(tasks))
            {
                if (task.Result != null && !token.IsCancellationRequested)
                {
                    logger.Log(new FileSearchLog($"Found file: {task.Result}", true, MessageSeverity.Success));
                    logger.Close();
                    return task.Result;
                }
            }

            logger.Log(new FileSearchLog("Did not find any file corresponding the pattern.\nMake sure the pattern is spelled correctly or you have sufficient rights to the file",
            severity: MessageSeverity.Error));

            return null;
        }
    }
}
