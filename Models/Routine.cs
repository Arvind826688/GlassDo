using System.Text.Json.Serialization;

namespace GlassDo.Models;

/// <summary>
/// Represents a complete routine with multiple steps.
/// </summary>
public class Routine
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("icon")]
    public string Icon { get; set; } = "⏱️";

    [JsonPropertyName("steps")]
    public List<RoutineStep> Steps { get; set; } = new();

    // Recurring routine fields
    [JsonPropertyName("isRecurring")]
    public bool IsRecurring { get; set; } = false;

    [JsonPropertyName("recurringDays")]
    public List<DayOfWeek> RecurringDays { get; set; } = new();

    [JsonPropertyName("scheduledTime")]
    public TimeSpan? ScheduledTime { get; set; }

    [JsonPropertyName("lastCompletedDate")]
    public DateTime? LastCompletedDate { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets the total duration of all steps combined.
    /// </summary>
    [JsonIgnore]
    public TimeSpan TotalDuration => TimeSpan.FromSeconds(Steps.Sum(s => s.DurationSeconds));

    /// <summary>
    /// Gets the total duration formatted as HH:MM:SS or MM:SS
    /// </summary>
    [JsonIgnore]
    public string TotalDurationDisplay
    {
        get
        {
            var total = TotalDuration;
            return total.TotalHours >= 1 
                ? total.ToString(@"h\:mm\:ss") 
                : total.ToString(@"mm\:ss");
        }
    }

    /// <summary>
    /// Gets how many steps are in this routine.
    /// </summary>
    [JsonIgnore]
    public int StepCount => Steps.Count;

    /// <summary>
    /// Checks if this recurring routine is due today.
    /// </summary>
    [JsonIgnore]
    public bool IsDueToday
    {
        get
        {
            if (!IsRecurring) return true;
            
            // Check if today is a scheduled day
            if (RecurringDays.Count > 0 && !RecurringDays.Contains(DateTime.Today.DayOfWeek))
                return false;

            // Check if already completed today
            if (LastCompletedDate?.Date == DateTime.Today)
                return false;

            return true;
        }
    }

    /// <summary>
    /// Gets the recurring schedule display text.
    /// </summary>
    [JsonIgnore]
    public string RecurringDisplay
    {
        get
        {
            if (!IsRecurring) return string.Empty;
            
            if (RecurringDays.Count == 0 || RecurringDays.Count == 7)
                return "Daily";
            
            if (RecurringDays.Count == 5 && 
                !RecurringDays.Contains(DayOfWeek.Saturday) && 
                !RecurringDays.Contains(DayOfWeek.Sunday))
                return "Weekdays";

            if (RecurringDays.Count == 2 && 
                RecurringDays.Contains(DayOfWeek.Saturday) && 
                RecurringDays.Contains(DayOfWeek.Sunday))
                return "Weekends";

            return string.Join(", ", RecurringDays.Select(d => d.ToString()[..3]));
        }
    }
}
