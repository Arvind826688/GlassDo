using System.Text.Json;
using System.Text.Json.Serialization;

namespace GlassDo.Services;

/// <summary>
/// Service for persisting data to JSON files in the user's AppData folder.
/// </summary>
public class FileService
{
    private readonly string _appDataPath;
    private readonly string _routinesFilePath;
    private readonly string _settingsFilePath;
    private readonly string _historyFilePath;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    public FileService()
    {
        _appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GlassDo"
        );
        
        _routinesFilePath = Path.Combine(_appDataPath, "routines.json");
        _settingsFilePath = Path.Combine(_appDataPath, "settings.json");
        _historyFilePath = Path.Combine(_appDataPath, "history.json");

        // Ensure directory exists
        Directory.CreateDirectory(_appDataPath);
    }

    /// <summary>
    /// Loads all saved routines from disk.
    /// </summary>
    public async Task<List<Models.Routine>> LoadRoutinesAsync()
    {
        try
        {
            if (!File.Exists(_routinesFilePath))
            {
                return GetDefaultRoutines();
            }

            var json = await File.ReadAllTextAsync(_routinesFilePath);
            return JsonSerializer.Deserialize<List<Models.Routine>>(json, JsonOptions) ?? new();
        }
        catch
        {
            return GetDefaultRoutines();
        }
    }

    /// <summary>
    /// Saves all routines to disk.
    /// </summary>
    public async Task SaveRoutinesAsync(List<Models.Routine> routines)
    {
        var json = JsonSerializer.Serialize(routines, JsonOptions);
        await File.WriteAllTextAsync(_routinesFilePath, json);
    }

    /// <summary>
    /// Loads application settings from disk.
    /// </summary>
    public async Task<Models.AppSettings> LoadSettingsAsync()
    {
        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                return new Models.AppSettings();
            }

            var json = await File.ReadAllTextAsync(_settingsFilePath);
            return JsonSerializer.Deserialize<Models.AppSettings>(json, JsonOptions) ?? new();
        }
        catch
        {
            return new Models.AppSettings();
        }
    }

    /// <summary>
    /// Saves application settings to disk.
    /// </summary>
    public async Task SaveSettingsAsync(Models.AppSettings settings)
    {
        var json = JsonSerializer.Serialize(settings, JsonOptions);
        await File.WriteAllTextAsync(_settingsFilePath, json);
    }

    /// <summary>
    /// Loads routine history from disk.
    /// </summary>
    public async Task<List<Models.RoutineHistory>> LoadHistoryAsync()
    {
        try
        {
            if (!File.Exists(_historyFilePath))
            {
                return new List<Models.RoutineHistory>();
            }

            var json = await File.ReadAllTextAsync(_historyFilePath);
            return JsonSerializer.Deserialize<List<Models.RoutineHistory>>(json, JsonOptions) ?? new();
        }
        catch
        {
            return new List<Models.RoutineHistory>();
        }
    }

    /// <summary>
    /// Saves routine history to disk.
    /// </summary>
    public async Task SaveHistoryAsync(List<Models.RoutineHistory> history)
    {
        var json = JsonSerializer.Serialize(history, JsonOptions);
        await File.WriteAllTextAsync(_historyFilePath, json);
    }

    /// <summary>
    /// Adds a new history entry and saves to disk.
    /// </summary>
    public async Task AddHistoryEntryAsync(Models.RoutineHistory entry)
    {
        var history = await LoadHistoryAsync();
        history.Insert(0, entry); // Add to beginning (most recent first)
        await SaveHistoryAsync(history);
    }

    /// <summary>
    /// Returns a set of default routines for first-time users.
    /// </summary>
    private static List<Models.Routine> GetDefaultRoutines()
    {
        return new List<Models.Routine>
        {
            new()
            {
                Title = "Morning Routine",
                Icon = "🌅",
                Steps = new List<Models.RoutineStep>
                {
                    new() { Title = "Stretch", DurationSeconds = 300 },
                    new() { Title = "Meditation", DurationSeconds = 600 },
                    new() { Title = "Review Goals", DurationSeconds = 180 }
                }
            },
            new()
            {
                Title = "Pomodoro Focus",
                Icon = "🍅",
                Steps = new List<Models.RoutineStep>
                {
                    new() { Title = "Deep Work", DurationSeconds = 1500 },
                    new() { Title = "Short Break", DurationSeconds = 300 }
                }
            },
            new()
            {
                Title = "Quick Exercise",
                Icon = "💪",
                Steps = new List<Models.RoutineStep>
                {
                    new() { Title = "Warm Up", DurationSeconds = 120 },
                    new() { Title = "Push-ups", DurationSeconds = 60 },
                    new() { Title = "Squats", DurationSeconds = 60 },
                    new() { Title = "Plank", DurationSeconds = 60 },
                    new() { Title = "Cool Down", DurationSeconds = 120 }
                }
            }
        };
    }

    /// <summary>
    /// Exports routines to a JSON string for sharing.
    /// </summary>
    public string ExportRoutinesToJson(List<Models.Routine> routines)
    {
        return JsonSerializer.Serialize(routines, new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });
    }

    /// <summary>
    /// Imports routines from a JSON string.
    /// </summary>
    public List<Models.Routine> ImportRoutinesFromJson(string json)
    {
        try
        {
            var routines = JsonSerializer.Deserialize<List<Models.Routine>>(json, JsonOptions);
            if (routines != null)
            {
                // Assign new IDs to avoid conflicts
                foreach (var routine in routines)
                {
                    routine.Id = Guid.NewGuid();
                    routine.LastCompletedDate = null;
                }
                return routines;
            }
        }
        catch
        {
            // Return empty list on error
        }
        return new List<Models.Routine>();
    }

    /// <summary>
    /// Exports routines to a file.
    /// </summary>
    public async Task ExportRoutinesToFileAsync(List<Models.Routine> routines, string filePath)
    {
        var json = ExportRoutinesToJson(routines);
        await File.WriteAllTextAsync(filePath, json);
    }

    /// <summary>
    /// Imports routines from a file.
    /// </summary>
    public async Task<List<Models.Routine>> ImportRoutinesFromFileAsync(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return new List<Models.Routine>();

            var json = await File.ReadAllTextAsync(filePath);
            return ImportRoutinesFromJson(json);
        }
        catch
        {
            return new List<Models.Routine>();
        }
    }
}

