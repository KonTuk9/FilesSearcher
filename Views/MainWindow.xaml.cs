using FilesSearcher.Views;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Graphics;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace FilesSearcher
{
    /// <summary>
    /// The application window. This hosts a Frame that displays pages. Add your
    /// UI and logic to MainPage.xaml / MainPage.xaml.cs instead of here so you
    /// can use Page features such as navigation events and the Loaded lifecycle.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            ExtendsContentIntoTitleBar = true;

            string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets/AppIcon.ico");
            AppWindow.SetIcon(iconPath);
            AppTitleBar.IconSource = new ImageIconSource()
            {
                ImageSource = new BitmapImage(new Uri(iconPath))
            };

            SetTitleBar(AppTitleBar);

            // Navigate the root frame to the main page on startup.
            frame.Navigate(typeof(MainPage));
            navigationView.SelectionChanged += OnSelectionChanged;
        }

        private void OnSelectionChanged(Microsoft.UI.Xaml.Controls.NavigationView sender, Microsoft.UI.Xaml.Controls.NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItem is FrameworkElement element)
            {
                navigationView.Header = element.Tag;
                frame.Navigate(element.Tag switch
                {
                    "Home" => typeof(MainPage),
                    "Recent" => typeof(RecentSearchesPage),
                    "Saved" => typeof(SavedSearchesPage),
                    "Settings" => typeof(SettingsPage),
                    _ => throw new ArgumentException()
                });
            }
        }
    }
}
