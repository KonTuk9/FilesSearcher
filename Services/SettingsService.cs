using CommunityToolkit.WinUI;
using FilesSearcher.Helpers;
using FilesSearcher.Models;
using Microsoft.UI.System;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Newtonsoft.Json;

namespace FilesSearcher.Services
{
    public class SettingsService
    {
        public event Action<SettingsConfiguration>? SettingsChanged;

        public SettingsConfiguration Configuration { get; set; } = null!;
        private static string FilePath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data\\Preferences.dat");

        public async Task InitializeAsync()
        {
            string directory = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
            if (!File.Exists(FilePath))
            {
                File.Create(FilePath).Close();
                Configuration = new SettingsConfiguration();
                return;
            }

            string json = await File.ReadAllTextAsync(FilePath);
            Configuration = JsonConvert.DeserializeObject<SettingsConfiguration>(json) ?? new SettingsConfiguration();

            await QueueUIThemeChange();
        }

        public async Task ToggleThemeAsync()
        {
            Configuration.DarkThemeEnabled = !Configuration.DarkThemeEnabled;
            await SaveChangesAsync();

            await QueueUIThemeChange();
        }

        private Task QueueUIThemeChange()
        {
            return App.DispatcherQueue.EnqueueAsync(() => ThemeHelper.ChangeTheme(Configuration.DarkThemeEnabled ? ElementTheme.Dark : ElementTheme.Light));
        }

        public async Task SetMaxLogsCountAsync(int amount)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(amount, 0);
            Configuration.MaxLogsCount = amount;
            await SaveChangesAsync();
        }

        public async Task SetMaxLogsMemoryAsync(long amount)
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(amount, 0);
            Configuration.MaxLogsMemory = amount;
            await SaveChangesAsync();
        }

        private async Task SaveChangesAsync()
        {
            string json = JsonConvert.SerializeObject(Configuration);
            await File.WriteAllTextAsync(FilePath, json);
            SettingsChanged?.Invoke(Configuration);
        }
    }
}
