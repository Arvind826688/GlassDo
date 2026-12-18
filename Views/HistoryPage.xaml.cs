using GlassDo.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace GlassDo.Views;

/// <summary>
/// History page showing completed routines.
/// </summary>
public sealed partial class HistoryPage : Page
{
    public HistoryViewModel ViewModel { get; }

    public HistoryPage()
    {
        ViewModel = new HistoryViewModel(App.FileService);
        this.InitializeComponent();
    }

    private async void Page_Loaded(object sender, RoutedEventArgs e)
    {
        LoadingRing.IsActive = true;
        await ViewModel.LoadAsync();
        
        HistoryList.ItemsSource = ViewModel.GroupedHistory;
        
        // Update stats
        TodayCountText.Text = ViewModel.TotalCompletedToday.ToString();
        TodayTimeText.Text = ViewModel.TotalTimeToday.TotalHours >= 1
            ? ViewModel.TotalTimeToday.ToString(@"h\:mm")
            : ViewModel.TotalTimeToday.ToString(@"m\:ss");

        // Show empty state if no history
        EmptyState.Visibility = ViewModel.GroupedHistory.Count == 0 
            ? Visibility.Visible 
            : Visibility.Collapsed;
        
        LoadingRing.IsActive = false;
    }
}
