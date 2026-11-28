using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FilesSearcher.Abstractions;
using FilesSearcher.Models;
using FilesSearcher.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Text;

namespace FilesSearcher.ViewModels
{
    public partial class SettingsPageViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;

        public SettingsPageViewModel(SettingsService settingsService)
        {
            _settingsService = settingsService;

            _darkThemeEnabled = _settingsService.Configuration.DarkThemeEnabled;
            _maxLogs = _settingsService.Configuration.MaxLogsCount.ToString();
            _maxLogsMemory = _settingsService.Configuration.MaxLogsMemory.ToString();
        }

        public string DirectoryPath => FilesSearchingService.CurrentDirectory;
        public string OperationsFilePath => FileOperationsManager.FilePath;
        public string Version => $"Version : {Assembly.GetEntryAssembly()!.GetName().Version}";

        private bool _darkThemeEnabled;
        public bool DarkThemeEnabled
        {
            get { return _darkThemeEnabled; }
            set { SetProperty(ref _darkThemeEnabled, value); Task.Run(_settingsService.ToggleThemeAsync); }
        }

        private string _maxLogs;
        public string MaxLogs
        {
            get { return _maxLogs; }
            set { SetProperty(ref _maxLogs, value); Task.Run(() => _settingsService.SetMaxLogsCountAsync(ReturnZeroIfString<int>(value))); }
        }

        private string _maxLogsMemory;
        public string MaxLogsMemory
        {
            get { return _maxLogsMemory; }
            set { SetProperty(ref _maxLogsMemory, value); Task.Run(() => _settingsService.SetMaxLogsMemoryAsync(ReturnZeroIfString<long>(value))); }
        }

        private T ReturnZeroIfString<T>(string value) where T : struct, INumber<T>
        {
            T.TryParse(value, CultureInfo.CurrentCulture, out T result);
            return result;
        }
    }
}
