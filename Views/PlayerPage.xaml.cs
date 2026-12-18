using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDo.Views;

/// <summary>
/// Player page for running a routine timer.
/// </summary>
public sealed partial class PlayerPage : Page
{
    public PlayerViewModel ViewModel => App.PlayerViewModel;

    public PlayerPage()
    {
        this.InitializeComponent();
        
        // Subscribe to events
        ViewModel.BackRequested += ViewModel_BackRequested;
        ViewModel.StepCompleted += ViewModel_StepCompleted;
        ViewModel.RoutineCompleted += ViewModel_RoutineCompleted;
        
        // Update play/pause icon
        UpdatePlayPauseIcon();
    }

    private void UpdatePlayPauseIcon()
    {
        // Play icon: &#xE768;, Pause icon: &#xE769;
        PlayPauseIcon.Glyph = ViewModel.IsRunning ? "\uE769" : "\uE768";
    }

    private void PlayPauseButton_Click(object sender, RoutedEventArgs e)
    {
        if (ViewModel.IsRunning)
        {
            ViewModel.PauseCommand.Execute(null);
        }
        else
        {
            ViewModel.StartCommand.Execute(null);
        }
        
        UpdatePlayPauseIcon();
    }

    private void PreviousButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.PreviousStepCommand.Execute(null);
    }

    private void NextButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.NextStepCommand.Execute(null);
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.BackCommand.Execute(null);
    }

    private void ViewModel_BackRequested(object? sender, EventArgs e)
    {
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(LibraryPage));
        }
    }

    private void ViewModel_StepCompleted(object? sender, EventArgs e)
    {
        // Could play a sound here
        UpdatePlayPauseIcon();
    }

    private async void ViewModel_RoutineCompleted(object? sender, EventArgs e)
    {
        UpdatePlayPauseIcon();
        
        // Show completion dialog
        var dialog = new ContentDialog
        {
            Title = "Routine Complete! 🎉",
            Content = $"You've completed {ViewModel.CurrentRoutine?.Title}",
            CloseButtonText = "Done",
            XamlRoot = this.XamlRoot
        };
        
        await dialog.ShowAsync();
        
        // Navigate back to library
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(LibraryPage));
        }
    }
}
