using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDo.Models;

namespace GlassDo.ViewModels;

/// <summary>
/// ViewModel for editing a routine.
/// </summary>
public partial class EditRoutineViewModel : ObservableObject
{
    [ObservableProperty]
    private Routine _routine = new();

    [ObservableProperty]
    private string _title = "";

    [ObservableProperty]
    private string _icon = "⏱️";

    [ObservableProperty]
    private List<RoutineStep> _steps = new();

    [ObservableProperty]
    private RoutineStep? _selectedStep;

    [ObservableProperty]
    private bool _isRecurring = false;

    [ObservableProperty]
    private List<DayOfWeek> _recurringDays = new();

    public event EventHandler<Routine>? SaveRequested;
    public event EventHandler? CancelRequested;

    private static readonly string[] AvailableIcons = new[]
    {
        "⏱️", "🌅", "🍅", "💪", "📚", "🧘", "☕", "🎯", "✅", "🔥",
        "🌙", "⚡", "🎵", "💡", "🏃", "🧠", "💼", "🎨", "📝", "🌟"
    };

    public string[] Icons => AvailableIcons;

    /// <summary>
    /// Loads a routine for editing.
    /// </summary>
    public void LoadRoutine(Routine routine)
    {
        Routine = routine;
        Title = routine.Title;
        Icon = routine.Icon;
        Steps = new List<RoutineStep>(routine.Steps);
        IsRecurring = routine.IsRecurring;
        RecurringDays = new List<DayOfWeek>(routine.RecurringDays);
    }

    public void ToggleDay(DayOfWeek day)
    {
        var newDays = new List<DayOfWeek>(RecurringDays);
        if (newDays.Contains(day))
            newDays.Remove(day);
        else
            newDays.Add(day);
        
        RecurringDays = newDays;
    }

    public bool IsDaySelected(DayOfWeek day) => RecurringDays.Contains(day);

    [RelayCommand]
    private void AddStep()
    {
        var newStep = new RoutineStep
        {
            Title = $"Step {Steps.Count + 1}",
            DurationSeconds = 60,
            AutoAdvance = true
        };

        Steps = new List<RoutineStep>(Steps) { newStep };
    }

    [RelayCommand]
    private void RemoveStep(RoutineStep step)
    {
        var newSteps = new List<RoutineStep>(Steps);
        newSteps.Remove(step);
        Steps = newSteps;
    }

    [RelayCommand]
    private void MoveStepUp(RoutineStep step)
    {
        var index = Steps.IndexOf(step);
        if (index > 0)
        {
            var newSteps = new List<RoutineStep>(Steps);
            newSteps.RemoveAt(index);
            newSteps.Insert(index - 1, step);
            Steps = newSteps;
        }
    }

    [RelayCommand]
    private void MoveStepDown(RoutineStep step)
    {
        var index = Steps.IndexOf(step);
        if (index < Steps.Count - 1)
        {
            var newSteps = new List<RoutineStep>(Steps);
            newSteps.RemoveAt(index);
            newSteps.Insert(index + 1, step);
            Steps = newSteps;
        }
    }

    [RelayCommand]
    private void Save()
    {
        Routine.Title = Title;
        Routine.Icon = Icon;
        Routine.Steps = Steps;
        Routine.IsRecurring = IsRecurring;
        Routine.RecurringDays = RecurringDays;
        
        SaveRequested?.Invoke(this, Routine);
    }

    [RelayCommand]
    private void Cancel()
    {
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }
}

