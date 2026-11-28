using DynamicData;
using FilesSearcher.Models;
using FilesSearcher.ViewModels;
using Newtonsoft.Json;
using System.ComponentModel.DataAnnotations;
using System.Reactive.Linq;

namespace FilesSearcher.Services
{
    public class FileOperationsManager
    {
        public IObservable<IChangeSet<SearchOperationViewModel, DateTime>> Operations { get; }
        public SourceCache<FileSearchOperation, DateTime> SourceOperations { get; } = new SourceCache<FileSearchOperation, DateTime>(f => f.Time);

        public static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data\\Operations.dat");

        private readonly SettingsService _settingsService;
        private int _maxLogs;

        public FileOperationsManager(SettingsService settingsService)
        {
            _settingsService = settingsService;

            _settingsService.SettingsChanged += s => _maxLogs = SettingsConfiguration.ZeroToMaxValue(s.MaxLogsCount);

            Operations = SourceOperations.Connect().ObserveOn(SynchronizationContext.Current!).Transform(f => new SearchOperationViewModel(f));
        }

        public async Task InitializeAsync()
        {
            _maxLogs = SettingsConfiguration.ZeroToMaxValue(_settingsService.Configuration.MaxLogsCount);

            string directory = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
                return;
            }

            string json = await File.ReadAllTextAsync(FilePath);
            FileSearchOperation[]? operations = JsonConvert.DeserializeObject<FileSearchOperation[]>(json);
            
            if (operations != null && operations.Length > 0)
            {
                SourceOperations.AddOrUpdate(operations);
            }
        }

        public async Task CreateNewAsync(FileSearchOperation operation)
        {
            SourceOperations.AddOrUpdate(operation);

            if (SourceOperations.Count > _maxLogs)
            {
                int diff = SourceOperations.Count - _maxLogs;
                await DeleteRangeNoSaveAsync(SourceOperations.Items.OrderBy(f => f.Time).Take(diff));
            }

            await SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(FileSearchOperation operation)
        {
            try
            {
                if (operation.Mode == SearchMode.Multiple)
                {
                    File.Delete(operation.ResultFilePath);
                }
                SourceOperations.Remove(operation);
                await SaveChangesAsync();
                return true;
            }
            catch (UnauthorizedAccessException) 
            {
                return false;
            }            
        }

        private async Task DeleteRangeNoSaveAsync(IEnumerable<FileSearchOperation> operations)
        {
            using IDisposable suspend = SourceOperations.SuspendNotifications();

            foreach (FileSearchOperation operation in operations)
            {
                if (operation.Mode == SearchMode.Multiple)
                {
                    try
                    {
                        File.Delete(operation.ResultFilePath);
                    }
                    catch(UnauthorizedAccessException) { }
                }
                SourceOperations.Remove(operation);
            }
        }

        public async Task DeleteRangeAsync(IEnumerable<FileSearchOperation> operations)
        {
            await DeleteRangeNoSaveAsync(operations);
            await SaveChangesAsync();
        }

        private async Task SaveChangesAsync()
        {
            await File.WriteAllTextAsync(FilePath, JsonConvert.SerializeObject(SourceOperations.Items.ToArray()));
        }
    }
}
