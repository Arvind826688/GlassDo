using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDo.Models;
using GlassDo.Services;

namespace GlassDo.ViewModels;

/// <summary>
/// ViewModel for routine history display.
/// </summary>
public partial class HistoryViewModel : ObservableObject
{
    private readonly FileService _fileService;

    [ObservableProperty]
    private List<RoutineHistory> _allHistory = new();

    [ObservableProperty]
    private List<HistoryGroup> _groupedHistory = new();

    [ObservableProperty]
    private bool _isLoading = true;

    [ObservableProperty]
    private string _filterRoutineId = "";

    [ObservableProperty]
    private int _totalCompletedToday = 0;

    [ObservableProperty]
    private TimeSpan _totalTimeToday = TimeSpan.Zero;

    public HistoryViewModel(FileService fileService)
    {
        _fileService = fileService;
    }

    public async Task LoadAsync()
    {
        IsLoading = true;
        AllHistory = await _fileService.LoadHistoryAsync();
        GroupHistory();
        CalculateStats();
        IsLoading = false;
    }

    private void GroupHistory()
    {
        var today = DateTime.Today;
        var grouped = AllHistory
            .GroupBy(h => GetDateGroup(h.CompletedAt.Date, today))
            .OrderBy(g => GetGroupOrder(g.Key))
            .Select(g => new HistoryGroup
            {
                DateGroup = g.Key,
                Items = g.OrderByDescending(h => h.CompletedAt).ToList()
            })
            .ToList();

        GroupedHistory = grouped;
    }

    private static string GetDateGroup(DateTime date, DateTime today)
    {
        if (date == today) return "Today";
        if (date == today.AddDays(-1)) return "Yesterday";
        if (date > today.AddDays(-7)) return "This Week";
        if (date > today.AddDays(-30)) return "This Month";
        return date.ToString("MMMM yyyy");
    }

    private static int GetGroupOrder(string group)
    {
        return group switch
        {
            "Today" => 0,
            "Yesterday" => 1,
            "This Week" => 2,
            "This Month" => 3,
            _ => 4
        };
    }

    private void CalculateStats()
    {
        var today = DateTime.Today;
        var todayHistory = AllHistory.Where(h => h.CompletedAt.Date == today).ToList();
        
        TotalCompletedToday = todayHistory.Count;
        TotalTimeToday = TimeSpan.FromTicks(todayHistory.Sum(h => h.Duration.Ticks));
    }

    [RelayCommand]
    private async Task ClearHistory()
    {
        AllHistory.Clear();
        GroupedHistory.Clear();
        await _fileService.SaveHistoryAsync(new List<RoutineHistory>());
        CalculateStats();
    }
}

/// <summary>
/// Represents a group of history items by date.
/// </summary>
public class HistoryGroup
{
    public string DateGroup { get; set; } = "";
    public List<RoutineHistory> Items { get; set; } = new();
}
