using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDo.Models;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace GlassDo.ViewModels;

/// <summary>
/// ViewModel for the active routine player / timer engine.
/// </summary>
public partial class PlayerViewModel : ObservableObject
{
    private DispatcherTimer? _timer;
    private int _remainingSeconds;
    private int _currentStepIndex;
    private DateTime _startTime;
    private int _stepsCompleted;

    public int CurrentStepIndex => _currentStepIndex;

    [ObservableProperty]
    private Routine? _currentRoutine;

    [ObservableProperty]
    private RoutineStep? _currentStep;

    [ObservableProperty]
    private string _timeDisplay = "00:00";

    [ObservableProperty]
    private double _progressValue = 0;

    [ObservableProperty]
    private double _totalProgressValue = 0;

    [ObservableProperty]
    private bool _isRunning = false;

    [ObservableProperty]
    private bool _isPaused = false;

    [ObservableProperty]
    private int _stepNumber = 0;

    [ObservableProperty]
    private int _totalSteps = 0;

    [ObservableProperty]
    private string _stepProgressText = "";

    public event EventHandler? RoutineCompleted;
    public event EventHandler? StepCompleted;
    public event EventHandler? BackRequested;

    /// <summary>
    /// Initializes the player with a routine to run.
    /// </summary>
    public void LoadRoutine(Routine routine)
    {
        CurrentRoutine = routine;
        TotalSteps = routine.Steps.Count;
        _currentStepIndex = 0;
        _stepsCompleted = 0;
        TotalProgressValue = 0;
        _startTime = DateTime.Now;

        if (routine.Steps.Count > 0)
        {
            LoadStep(0);
        }
    }

    private void LoadStep(int index)
    {
        if (CurrentRoutine == null || index >= CurrentRoutine.Steps.Count)
        {
            return;
        }

        _currentStepIndex = index;
        CurrentStep = CurrentRoutine.Steps[index];
        _remainingSeconds = CurrentStep.DurationSeconds;
        StepNumber = index + 1;
        StepProgressText = $"Step {StepNumber} of {TotalSteps}";
        ProgressValue = 0;
        
        UpdateTimeDisplay();
    }

    private void UpdateTimeDisplay()
    {
        var time = TimeSpan.FromSeconds(_remainingSeconds);
        TimeDisplay = _remainingSeconds >= 3600 
            ? time.ToString(@"h\:mm\:ss") 
            : time.ToString(@"mm\:ss");
    }

    [RelayCommand]
    private void Start()
    {
        if (_timer == null)
        {
            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;
        }

        _timer.Start();
        IsRunning = true;
        IsPaused = false;
    }

    [RelayCommand]
    private void Pause()
    {
        _timer?.Stop();
        IsRunning = false;
        IsPaused = true;
    }

    [RelayCommand]
    private void Resume()
    {
        Start();
    }

    [RelayCommand]
    private void Stop()
    {
        _timer?.Stop();
        IsRunning = false;
        IsPaused = false;

        if (CurrentRoutine != null)
        {
            LoadRoutine(CurrentRoutine);
        }
    }

    [RelayCommand]
    private void NextStep()
    {
        if (CurrentRoutine == null) return;

        _stepsCompleted++;

        if (_currentStepIndex < CurrentRoutine.Steps.Count - 1)
        {
            LoadStep(_currentStepIndex + 1);
            
            // Calculate total progress
            var completedSeconds = CurrentRoutine.Steps
                .Take(_currentStepIndex)
                .Sum(s => s.DurationSeconds);
            var totalSeconds = CurrentRoutine.Steps.Sum(s => s.DurationSeconds);
            TotalProgressValue = (double)completedSeconds / totalSeconds * 100;

            if (IsRunning)
            {
                Start();
            }
        }
        else
        {
            // Routine complete
            CompleteRoutine();
        }
    }

    [RelayCommand]
    private void PreviousStep()
    {
        if (CurrentRoutine == null) return;

        if (_currentStepIndex > 0)
        {
            LoadStep(_currentStepIndex - 1);
            
            // Calculate total progress
            var completedSeconds = CurrentRoutine.Steps
                .Take(_currentStepIndex)
                .Sum(s => s.DurationSeconds);
            var totalSeconds = CurrentRoutine.Steps.Sum(s => s.DurationSeconds);
            TotalProgressValue = (double)completedSeconds / totalSeconds * 100;

            if (IsRunning)
            {
                Start();
            }
        }
    }

    [RelayCommand]
    private void Back()
    {
        Stop();
        BackRequested?.Invoke(this, EventArgs.Empty);
    }

    private void Timer_Tick(object? sender, object e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
            UpdateTimeDisplay();

            // Update step progress
            if (CurrentStep != null && CurrentStep.DurationSeconds > 0)
            {
                var elapsed = CurrentStep.DurationSeconds - _remainingSeconds;
                ProgressValue = (double)elapsed / CurrentStep.DurationSeconds * 100;

                // Update total progress
                if (CurrentRoutine != null)
                {
                    var completedSeconds = CurrentRoutine.Steps
                        .Take(_currentStepIndex)
                        .Sum(s => s.DurationSeconds) + elapsed;
                    var totalSeconds = CurrentRoutine.Steps.Sum(s => s.DurationSeconds);
                    TotalProgressValue = (double)completedSeconds / totalSeconds * 100;
                }
            }
        }
        else
        {
            // Step complete
            StepCompleted?.Invoke(this, EventArgs.Empty);
            
            if (CurrentStep?.AutoAdvance == true)
            {
                NextStep();
            }
            else
            {
                _timer?.Stop();
                IsRunning = false;
            }
        }
    }

    private async void CompleteRoutine()
    {
        _timer?.Stop();
        IsRunning = false;
        IsPaused = false;
        TotalProgressValue = 100;
        ProgressValue = 100;
        _stepsCompleted = TotalSteps;

        // Save to history
        if (CurrentRoutine != null)
        {
            var duration = DateTime.Now - _startTime;
            var historyEntry = new RoutineHistory
            {
                RoutineId = CurrentRoutine.Id,
                RoutineTitle = CurrentRoutine.Title,
                RoutineIcon = CurrentRoutine.Icon,
                CompletedAt = DateTime.Now,
                Duration = duration,
                StepsCompleted = _stepsCompleted,
                TotalSteps = TotalSteps
            };

            await App.FileService.AddHistoryEntryAsync(historyEntry);

            // Update routine's LastCompletedDate
            CurrentRoutine.LastCompletedDate = DateTime.Now;
            await App.LibraryViewModel.UpdateRoutineAsync(CurrentRoutine);
        }

        RoutineCompleted?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Cleans up resources.
    /// </summary>
    public void Dispose()
    {
        _timer?.Stop();
        if (_timer != null)
        {
            _timer.Tick -= Timer_Tick;
        }
    }
}

