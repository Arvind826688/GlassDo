using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Storage;
using Windows.Storage.Pickers;

namespace GlassDo.Views;

/// <summary>
/// Settings page for app preferences.
/// </summary>
public sealed partial class SettingsPage : Page
{
    public SettingsViewModel ViewModel => App.SettingsViewModel;

    public SettingsPage()
    {
        this.InitializeComponent();
        ViewModel.BackRequested += ViewModel_BackRequested;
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

    private async void ImportButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker();
        picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
        picker.FileTypeFilter.Add(".json");

        // Initialize with window handle
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSingleFileAsync();
        if (file != null)
        {
            var json = await FileIO.ReadTextAsync(file);
            var imported = App.FileService.ImportRoutinesFromJson(json);
            
            if (imported.Count > 0)
            {
                // Add to existing routines
                foreach (var routine in imported)
                {
                    App.LibraryViewModel.Routines.Add(routine);
                }
                await App.LibraryViewModel.SaveAsync();

                // Show success message
                var dialog = new ContentDialog
                {
                    Title = "Import Successful",
                    Content = $"Imported {imported.Count} routine(s).",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }
            else
            {
                var dialog = new ContentDialog
                {
                    Title = "Import Failed",
                    Content = "Could not parse the JSON file. Make sure it's a valid GlassDo export.",
                    CloseButtonText = "OK",
                    XamlRoot = this.XamlRoot
                };
                await dialog.ShowAsync();
            }
        }
    }

    private async void ExportButton_Click(object sender, RoutedEventArgs e)
    {
        var picker = new FileSavePicker();
        picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
        picker.FileTypeChoices.Add("JSON", new List<string> { ".json" });
        picker.SuggestedFileName = $"GlassDo_Routines_{DateTime.Now:yyyyMMdd}";

        // Initialize with window handle
        var hwnd = WinRT.Interop.WindowNative.GetWindowHandle(App.MainWindow);
        WinRT.Interop.InitializeWithWindow.Initialize(picker, hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file != null)
        {
            var json = App.FileService.ExportRoutinesToJson(App.LibraryViewModel.Routines);
            await FileIO.WriteTextAsync(file, json);

            var dialog = new ContentDialog
            {
                Title = "Export Successful",
                Content = $"Exported {App.LibraryViewModel.Routines.Count} routine(s) to {file.Name}",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }
}

