using GlassDo.Models;
using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GlassDo.Views;

/// <summary>
/// Compact library page for overlay mode.
/// </summary>
public sealed partial class CompactLibraryPage : Page
{
    private DispatcherTimer? _clockTimer;

    public LibraryViewModel ViewModel => App.LibraryViewModel;

    public CompactLibraryPage()
    {
        this.InitializeComponent();
        SetupClock();
    }

    private void SetupClock()
    {
        UpdateTime();
        
        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _clockTimer.Tick += (s, e) => UpdateTime();
        _clockTimer.Start();
    }

    private void UpdateTime()
    {
        var now = DateTime.Now;
        TimeDisplay.Text = now.ToString("h:mm");
        DateDisplay.Text = now.ToString("dddd, MMMM d");
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadAsync();
        
        // Show only due routines in compact mode
        var dueRoutines = ViewModel.Routines
            .Where(r => r.IsDueToday)
            .Take(5) // Show max 5 routines
            .ToList();
        
        RoutinesList.ItemsSource = dueRoutines;
    }

    private void Routine_Tapped(object sender, TappedRoutedEventArgs e)
    {
        if (sender is Border { Tag: Routine routine })
        {
            App.PlayerViewModel.LoadRoutine(routine);
            App.PlayerViewModel.StartCommand.Execute(null);
            
            if (App.MainWindow is MainWindow mainWindow)
            {
                // Navigate compact mode frame to player
                mainWindow.NavigateCompactTo(typeof(CompactPlayerPage));
            }
        }
    }
}
