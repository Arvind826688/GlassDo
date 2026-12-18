using GlassDo.Services;
using GlassDo.ViewModels;
using Microsoft.UI.Xaml;

namespace GlassDo;

/// <summary>
/// Application entry point.
/// </summary>
public partial class App : Application
{
    private Window? _window;

    // Shared services (simple DI)
    public static FileService FileService { get; } = new();
    public static LibraryViewModel LibraryViewModel { get; private set; } = null!;
    public static PlayerViewModel PlayerViewModel { get; } = new();
    public static SettingsViewModel SettingsViewModel { get; private set; } = null!;
    public static EditRoutineViewModel EditRoutineViewModel { get; } = new();

    public App()
    {
        this.InitializeComponent();
        
        // Initialize ViewModels with services
        LibraryViewModel = new LibraryViewModel(FileService);
        SettingsViewModel = new SettingsViewModel(FileService);
        
        // Add error handling
        this.UnhandledException += App_UnhandledException;
    }

    private void App_UnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"Unhandled exception: {e.Exception}");
        e.Handled = true;
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }

    public static Window? MainWindow => ((App)Current)._window;
}
