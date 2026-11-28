using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DynamicData;
using DynamicData.Binding;
using FilesSearcher.Models;
using FilesSearcher.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Text;

namespace FilesSearcher.ViewModels
{
    public enum SavedOperationSortBy
    {
        Date,
        Name,
        FilesCount,
        Status
    }

    public partial class SavedSearchesPageViewModel : ObservableObject
    {
        public ReadOnlyObservableCollection<SearchOperationViewModel> Saves => _saves;
        private ReadOnlyObservableCollection<SearchOperationViewModel> _saves;

        private readonly FileOperationsManager _operationsManager;

        public SavedSearchesPageViewModel(FileOperationsManager operationsManager)
        {
            _operationsManager = operationsManager;
            operationsManager.Operations.Filter(GetFilter()).SortAndBind(out _saves, GetSorting()).Subscribe(_ => OnPropertyChanged(nameof(HasNoSaves)));
        }

        private IObservable<SortExpressionComparer<SearchOperationViewModel>> GetSorting()
        {
            return this.WhenPropertyChanged(f => f.SelectedSorting).Select(_ =>
            {
                return (SavedOperationSortBy)SelectedSorting switch
                {
                    SavedOperationSortBy.Date => SortExpressionComparer<SearchOperationViewModel>.Descending(f => f.Operation.Time),
                    SavedOperationSortBy.Name => SortExpressionComparer<SearchOperationViewModel>.Ascending(f => f.Operation.Pattern).ThenByDescending(f => f.Operation.Time),
                    SavedOperationSortBy.FilesCount => SortExpressionComparer<SearchOperationViewModel>.Descending(f => f.Operation.FilesCount).ThenByDescending(f => f.Operation.Time),
                    SavedOperationSortBy.Status => SortExpressionComparer<SearchOperationViewModel>.Ascending(f => f.Operation.Status).ThenByDescending(f => f.Operation.Time),
                    _ => throw new NotImplementedException()
                };
            });
        }

        private IObservable<Func<SearchOperationViewModel, bool>> GetFilter()
        {
            return this.WhenPropertyChanged(f => f.SearchText).Select(_ => 
            {
                return (Func<SearchOperationViewModel, bool>)(f => f.Operation.Mode == SearchMode.Multiple && f.Operation.Pattern.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            });
        }

        public bool HasNoSaves => Saves.Count == 0;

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
