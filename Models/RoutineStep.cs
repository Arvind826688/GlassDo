using System.Text.Json.Serialization;

namespace GlassDo.Models;

/// <summary>
/// Represents a single step within a routine.
/// </summary>
public class RoutineStep
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("durationSeconds")]
    public int DurationSeconds { get; set; } = 60;

    [JsonPropertyName("autoAdvance")]
    public bool AutoAdvance { get; set; } = true;

    /// <summary>
    /// Gets the duration formatted as MM:SS
    /// </summary>
    [JsonIgnore]
    public string DurationDisplay => TimeSpan.FromSeconds(DurationSeconds).ToString(@"mm\:ss");
}
