using System.Text.Json.Serialization;

namespace GlassDo.Models;

/// <summary>
/// Represents a completed routine execution for history tracking.
/// </summary>
public class RoutineHistory
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("routineId")]
    public Guid RoutineId { get; set; }

    [JsonPropertyName("routineTitle")]
    public string RoutineTitle { get; set; } = string.Empty;

    [JsonPropertyName("routineIcon")]
    public string RoutineIcon { get; set; } = "⏱️";

    [JsonPropertyName("completedAt")]
    public DateTime CompletedAt { get; set; } = DateTime.Now;

    [JsonPropertyName("duration")]
    public TimeSpan Duration { get; set; }

    [JsonPropertyName("stepsCompleted")]
    public int StepsCompleted { get; set; }

    [JsonPropertyName("totalSteps")]
    public int TotalSteps { get; set; }

    /// <summary>
    /// Display-friendly date string.
    /// </summary>
    [JsonIgnore]
    public string DateDisplay
    {
        get
        {
            var today = DateTime.Today;
            var completedDate = CompletedAt.Date;

            if (completedDate == today)
                return "Today";
            if (completedDate == today.AddDays(-1))
                return "Yesterday";
            if (completedDate > today.AddDays(-7))
                return completedDate.ToString("dddd"); // Day name
            
            return completedDate.ToString("MMM dd, yyyy");
        }
    }

    /// <summary>
    /// Display-friendly time string.
    /// </summary>
    [JsonIgnore]
    public string TimeDisplay => CompletedAt.ToString("h:mm tt");

    /// <summary>
    /// Display-friendly duration string.
    /// </summary>
    [JsonIgnore]
    public string DurationDisplay => Duration.TotalHours >= 1
        ? Duration.ToString(@"h\:mm\:ss")
        : Duration.ToString(@"mm\:ss");

    /// <summary>
    /// Completion percentage.
    /// </summary>
    [JsonIgnore]
    public int CompletionPercent => TotalSteps > 0 
        ? (int)Math.Round((double)StepsCompleted / TotalSteps * 100) 
        : 0;
}
