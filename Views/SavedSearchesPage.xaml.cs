using FilesSearcher.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Windows.Input;
using Windows.Foundation;
using Windows.Foundation.Collections;
using WinRT;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace FilesSearcher.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class SavedSearchesPage : Page
    {
        public SavedSearchesPageViewModel ViewModel { get; }    

        public SavedSearchesPage()
        {
            InitializeComponent();

            ViewModel = App.ServiceProvider.GetRequiredService<SavedSearchesPageViewModel>();
            DataContext = ViewModel;
        }

        private void DoubleTapOpenFile(object sender, DoubleTappedRoutedEventArgs e)
        {
            App.Current.Resources["OpenFileCommand"].As<ICommand>().Execute(sender.As<FrameworkElement>().DataContext
            .As<SearchOperationViewModel>().Operation.ResultFilePath);
        }
    }
}
