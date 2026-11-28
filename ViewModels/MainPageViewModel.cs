using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using DynamicData.Binding;
using FilesSearcher.Models;
using FilesSearcher.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using System.Collections;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reactive.Linq;
using System.Windows.Input;

namespace FilesSearcher.ViewModels
{
    /// <summary>
    /// Sample ViewModel using CommunityToolkit.Mvvm source generators.
    /// Uses <see cref="ObservableProperty"/> for change notification and
    /// <see cref="RelayCommand"/> for command binding.
    /// </summary>
    public partial class MainPageViewModel : ObservableObject, IRecipient<FileSearchLog>
    {
        public ObservableCollection<FileSearchLog> Logs { get; } = new ObservableCollection<FileSearchLog>();

        private readonly FilesSearchingService _searchingService;
        public MainPageViewModel(IMessenger messenger)
        {
            messenger.RegisterAll(this);
            _searchingService = App.ServiceProvider.GetRequiredService<FilesSearchingService>();
            Logs.CollectionChanged += (s, e) => OnPropertyChanged(nameof(HasNoOutput));
        }

        public void Receive(FileSearchLog message)
        {
            App.DispatcherQueue.TryEnqueue(() => Logs.Add(message));
        }

        public string[] Drives => Directory.GetLogicalDrives();
        public string SearchButtonText => IsLoading ? "Stop searching" : "Start searching";
        public ICommand CurrentSearchCommand => IsLoading ? CancelSearchingCommand : StartSearchingCommand;
        public bool CanSearch => !string.IsNullOrWhiteSpace(SearchPattern) && SearchPattern.Contains('.');
        public bool HasNoOutput => Logs.Count == 0;

        public int CurrentSearchMode
        {
            get { return field; }
            set { SetProperty(ref field, value); }
        } = 0;

        public bool IsLoading
        {
            get { return field; }
            set { SetProperty(ref field, value); OnPropertyChanged(nameof(SearchButtonText)); OnPropertyChanged(nameof(CurrentSearchCommand)); }
        }

        public bool IsCaseSensitive
        {
            get { return field; }
            set { SetProperty(ref field, value); _searchingService.SetMatchCasing(value ? MatchCasing.CaseSensitive : MatchCasing.CaseInsensitive); }
        }

        public string SearchPattern
        {
            get { return field; }
            set { SetProperty(ref field, value); OnPropertyChanged(nameof(CanSearch)); }
        } = string.Empty;

        [AllowNull]
        private CancellationTokenSource _searchCancel;

        [RelayCommand]
        private async Task StartSearching(ListView listView)
        {
            IList<object> drives = listView.SelectedItems ?? Array.Empty<string>();
            _searchCancel = new CancellationTokenSource();
            IsLoading = true;
            _searchCancel.Token.Register(() => IsLoading = false);

            await _searchingService.StartSearchingAsync(SearchPattern, (SearchMode)CurrentSearchMode, drives.Cast<string>().ToArray(), _searchCancel.Token);

            IsLoading = false;
        }

        [RelayCommand]
        private void CancelSearching()
        {
            _searchCancel.Cancel();
        }        

        [RelayCommand]
        private void ClearOutput()
        {
            Logs.Clear();
        }
    }
}
