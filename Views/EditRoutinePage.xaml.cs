using GlassDo.Models;
using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace GlassDo.Views;

/// <summary>
/// Page for editing a routine.
/// </summary>
public sealed partial class EditRoutinePage : Page
{
    public EditRoutineViewModel ViewModel => App.EditRoutineViewModel;

    public EditRoutinePage()
    {
        this.InitializeComponent();
        
        ViewModel.SaveRequested += ViewModel_SaveRequested;
        ViewModel.CancelRequested += ViewModel_CancelRequested;

        this.Loaded += EditRoutinePage_Loaded;
    }

    private void EditRoutinePage_Loaded(object sender, RoutedEventArgs e)
    {
        // Set day toggle states based on ViewModel
        MonToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Monday);
        TueToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Tuesday);
        WedToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Wednesday);
        ThuToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Thursday);
        FriToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Friday);
        SatToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Saturday);
        SunToggle.IsChecked = ViewModel.IsDaySelected(DayOfWeek.Sunday);
    }

    private void IconGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IconGrid.SelectedItem is string icon)
        {
            ViewModel.Icon = icon;
        }
    }

    private void AddStepButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.AddStepCommand.Execute(null);
    }

    private void DeleteStepButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: RoutineStep step })
        {
            ViewModel.RemoveStepCommand.Execute(step);
        }
    }

    private void DayToggle_Click(object sender, RoutedEventArgs e)
    {
        if (sender is ToggleButton { Tag: string dayName })
        {
            if (Enum.TryParse<DayOfWeek>(dayName, out var day))
            {
                ViewModel.ToggleDay(day);
            }
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.SaveCommand.Execute(null);
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.CancelCommand.Execute(null);
    }

    private async void ViewModel_SaveRequested(object? sender, Routine routine)
    {
        await App.LibraryViewModel.UpdateRoutineAsync(routine);
        
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(LibraryPage));
        }
    }

    private void ViewModel_CancelRequested(object? sender, EventArgs e)
    {
        if (App.MainWindow is MainWindow mainWindow)
        {
            mainWindow.NavigateTo(typeof(LibraryPage));
        }
    }
}

