using CommunityToolkit.Mvvm.Messaging;
using FilesSearcher.Abstractions;
using FilesSearcher.Helpers;
using FilesSearcher.Models;
using FilesSearcher.Services;
using FilesSearcher.ViewModels;
using FilesSearcher.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using System.Numerics;
using WinRT.Interop;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace FilesSearcher
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// The main application window. Use <c>App.Window</c> from any class that needs
        /// the window reference (for dialogs, pickers, interop, etc.).
        /// </summary>
        public static Window Window { get; private set; } = null!;

        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        /// <summary>
        /// The UI thread dispatcher. Use <c>App.DispatcherQueue</c> to marshal calls
        /// to the UI thread. Fully qualified to avoid CS0104 ambiguity with
        /// <see cref="Windows.System.DispatcherQueue"/>.
        /// </summary>
        public static Microsoft.UI.Dispatching.DispatcherQueue DispatcherQueue { get; private set; } = null!;

        /// <summary>
        /// The native window handle (HWND). Use for file pickers,
        /// <c>DataTransferManager</c>, and any WinRT interop that requires
        /// <c>InitializeWithWindow</c>.
        /// </summary>
        public static nint WindowHandle => WindowNative.GetWindowHandle(Window);

        /// <summary>
        /// Initializes the singleton application object.
        /// </summary>
        public App()
        {
            InitializeComponent();
            ConfigureServices();
        }

        private void ConfigureServices()
        {
            ServiceCollection services = new ServiceCollection();

            services.AddTransient<MainWindow>()
            .AddTransient<MainPage>()
            .AddTransient<SettingsPage>()
            .AddTransient<SavedSearchesPage>()
            .AddTransient<RecentSearchesPage>()

            .AddSingleton<FilesSearchingService>()
            .AddSingleton<SettingsService>()
            .AddSingleton<FileOperationsManager>()
            .AddSingleton<IMessenger, WeakReferenceMessenger>(sp => WeakReferenceMessenger.Default)
            .AddTransient<ILogger<FileSearchLog>, ScopedFileSearchLogger>()

            .AddSingleton<RecentSearchesPageViewModel>()
            .AddSingleton<SettingsPageViewModel>()
            .AddSingleton<SavedSearchesPageViewModel>()
            .AddSingleton<MainPageViewModel>();

            ServiceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected async override void OnLaunched(LaunchActivatedEventArgs args)
        {
            Window = ServiceProvider.GetRequiredService<MainWindow>();
            DispatcherQueue = Microsoft.UI.Dispatching.DispatcherQueue.GetForCurrentThread();

            await ServiceProvider.GetRequiredService<SettingsService>().InitializeAsync();
            await ServiceProvider.GetRequiredService<FileOperationsManager>().InitializeAsync();

            Window.Activate();
        }
    }
}
