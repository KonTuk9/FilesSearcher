using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DynamicData;
using DynamicData.Binding;
using FilesSearcher.Interop;
using FilesSearcher.Models;
using FilesSearcher.Services;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Reactive.Linq;
using System.Windows;

namespace FilesSearcher.ViewModels
{
    public enum RecentOperationSortBy
    {
        Date,
        Name,
        FilesCount,
        Mode,
        Status
    }

    public partial class RecentSearchesPageViewModel : ObservableObject
    {
        public ReadOnlyObservableCollection<SearchOperationViewModel> Operations => _operations;
        private ReadOnlyObservableCollection<SearchOperationViewModel> _operations;

        private readonly FileOperationsManager _operationsManager;
        
        public RecentSearchesPageViewModel(FileOperationsManager operationsManager)
        {
            _operationsManager = operationsManager;    

            operationsManager.Operations.Filter(GetFilter()).SortAndBind(out _operations, GetSorting()).Subscribe(_ => OnPropertyChanged(nameof(HasNoOperations)));
        }

        private IObservable<SortExpressionComparer<SearchOperationViewModel>> GetSorting()
        {
            return this.WhenPropertyChanged(f => f.SelectedSorting).Select(_ => 
            {
                return (RecentOperationSortBy)SelectedSorting switch
                {
                    RecentOperationSortBy.Date => SortExpressionComparer<SearchOperationViewModel>.Descending(f => f.Operation.Time),
                    RecentOperationSortBy.Name => SortExpressionComparer<SearchOperationViewModel>.Ascending(f => f.Operation.Pattern).ThenByDescending(f => f.Operation.Time),
                    RecentOperationSortBy.FilesCount => SortExpressionComparer<SearchOperationViewModel>.Descending(f => f.Operation.FilesCount).ThenByDescending(f => f.Operation.Time),
                    RecentOperationSortBy.Mode => SortExpressionComparer<SearchOperationViewModel>.Ascending(f => f.Operation.Mode).ThenByDescending(f => f.Operation.Time),
                    RecentOperationSortBy.Status => SortExpressionComparer<SearchOperationViewModel>.Ascending(f => f.Operation.Status).ThenByDescending(f => f.Operation.Time),
                    _ => throw new NotImplementedException()
                };
            });
        }

        private IObservable<Func<SearchOperationViewModel, bool>> GetFilter()
        {
            return this.WhenPropertyChanged(f => f.SearchText).Select(_ => 
            {
                return (Func<SearchOperationViewModel, bool>)(string.IsNullOrWhiteSpace(SearchText) ? f => true : f => f.Operation.Pattern.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            });
        }

        public bool HasNoOperations => Operations.Count == 0;

        public int SelectedSorting
        {
            get { return field; }
            set { SetProperty(ref field, value); }
        }

        public string SearchText
        {
            get { return field; }
            set { SetProperty(ref field, value); }
        } = string.Empty;

        [RelayCommand]
        private async Task DeleteOperation(FileSearchOperation operation)
        {
            await _operationsManager.DeleteAsync(operation);
        }
    }
}
