using GlassDo.Models;
using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

namespace GlassDo.Views;

/// <summary>
/// Library page showing all available routines.
/// </summary>
public sealed partial class LibraryPage : Page
{
    public LibraryViewModel ViewModel => App.LibraryViewModel;

    public LibraryPage()
    {
        this.InitializeComponent();
        
        ViewModel.StartRoutineRequested += ViewModel_StartRoutineRequested;
        ViewModel.EditRoutineRequested += ViewModel_EditRoutineRequested;
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        await ViewModel.LoadAsync();
        
        // Show empty state if no routines
        EmptyState.Visibility = ViewModel.Routines.Count == 0 
            ? Visibility.Visible 
            : Visibility.Collapsed;
    }

    private void Card_PointerEntered(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Border border)
        {
            border.Scale = new System.Numerics.Vector3(1.01f, 1.01f, 1f);
        }
    }

    private void Card_PointerExited(object sender, PointerRoutedEventArgs e)
    {
        if (sender is Border border)
        {
            border.Scale = new System.Numerics.Vector3(1f, 1f, 1f);
        }
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Routine routine })
        {
            ViewModel.StartRoutineCommand.Execute(routine);
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Routine routine })
        {
            ViewModel.EditRoutineCommand.Execute(routine);
        }
    }

    private async void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: Routine routine })
        {
            // Confirm deletion
            var dialog = new ContentDialog
            {
                Title = "Delete Routine?",
                Content = $"Are you sure you want to delete \"{routine.Title}\"?",
                PrimaryButtonText = "Delete",
                CloseButtonText = "Cancel",
                XamlRoot = this.XamlRoot
            };

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                await ViewModel.DeleteRoutineAsync(routine);
                
                // Update empty state
                EmptyState.Visibility = ViewModel.Routines.Count == 0 
                    ? Visibility.Visible 
                    : Visibility.Collapsed;
            }
        }
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.AddRoutineCommand.Execute(null);
    }

    private void ViewModel_StartRoutineRequested(object? sender, Routine routine)
    {
        App.PlayerViewModel.LoadRoutine(routine);
        
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(PlayerPage));
        }
    }

    private void ViewModel_EditRoutineRequested(object? sender, Routine routine)
    {
        App.EditRoutineViewModel.LoadRoutine(routine);
        
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(EditRoutinePage));
        }
    }
}
