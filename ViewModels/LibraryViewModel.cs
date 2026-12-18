using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDo.Models;
using GlassDo.Services;
using Microsoft.UI.Dispatching;

namespace GlassDo.ViewModels;

/// <summary>
/// ViewModel for managing the library of routines.
/// </summary>
public partial class LibraryViewModel : ObservableObject
{
    private readonly FileService _fileService;

    [ObservableProperty]
    private List<Routine> _routines = new();

    [ObservableProperty]
    private Routine? _selectedRoutine;

    [ObservableProperty]
    private bool _isLoading = true;

    public event EventHandler<Routine>? StartRoutineRequested;
    public event EventHandler<Routine>? EditRoutineRequested;

    public LibraryViewModel(FileService fileService)
    {
        _fileService = fileService;
    }

    /// <summary>
    /// Loads routines from storage.
    /// </summary>
    public async Task LoadAsync()
    {
        IsLoading = true;
        Routines = await _fileService.LoadRoutinesAsync();
        IsLoading = false;
    }

    /// <summary>
    /// Saves routines to storage.
    /// </summary>
    public async Task SaveAsync()
    {
        await _fileService.SaveRoutinesAsync(Routines);
    }

    [RelayCommand]
    private void StartRoutine(Routine routine)
    {
        StartRoutineRequested?.Invoke(this, routine);
    }

    [RelayCommand]
    private void EditRoutine(Routine routine)
    {
        EditRoutineRequested?.Invoke(this, routine);
    }

    [RelayCommand]
    private void AddRoutine()
    {
        var newRoutine = new Routine
        {
            Title = "New Routine",
            Icon = "⏱️",
            Steps = new List<RoutineStep>
            {
                new() { Title = "Step 1", DurationSeconds = 60 }
            }
        };
        
        Routines.Add(newRoutine);
        EditRoutineRequested?.Invoke(this, newRoutine);
    }

    [RelayCommand]
    public async Task DeleteRoutineAsync(Routine routine)
    {
        Routines.Remove(routine);
        
        // Force UI update
        var temp = Routines;
        Routines = new List<Routine>(temp);
        
        await SaveAsync();
    }

    /// <summary>
    /// Updates a routine in the list and saves.
    /// </summary>
    public async Task UpdateRoutineAsync(Routine routine)
    {
        var index = Routines.FindIndex(r => r.Id == routine.Id);
        if (index >= 0)
        {
            Routines[index] = routine;
        }
        else
        {
            Routines.Add(routine);
        }
        
        // Force UI update
        var temp = Routines;
        Routines = new List<Routine>(temp);
        
        await SaveAsync();
    }
}
