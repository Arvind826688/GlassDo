using System.Text.Json.Serialization;

namespace GlassDo.Models;

/// <summary>
/// Application settings that persist between sessions.
/// </summary>
public class AppSettings
{
    [JsonPropertyName("opacity")]
    public double Opacity { get; set; } = 1.0;

    [JsonPropertyName("alwaysOnTop")]
    public bool AlwaysOnTop { get; set; } = false;

    [JsonPropertyName("minimizeToTray")]
    public bool MinimizeToTray { get; set; } = true;

    [JsonPropertyName("runOnStartup")]
    public bool RunOnStartup { get; set; } = false;

    [JsonPropertyName("playSoundOnStepComplete")]
    public bool PlaySoundOnStepComplete { get; set; } = true;

    [JsonPropertyName("autoStartNextStep")]
    public bool AutoStartNextStep { get; set; } = true;

    // Normal mode window settings
    [JsonPropertyName("windowWidth")]
    public double WindowWidth { get; set; } = 900;

    [JsonPropertyName("windowHeight")]
    public double WindowHeight { get; set; } = 650;

    [JsonPropertyName("windowX")]
    public double WindowX { get; set; } = -1;

    [JsonPropertyName("windowY")]
    public double WindowY { get; set; } = -1;

    // Compact overlay mode settings
    [JsonPropertyName("isCompactMode")]
    public bool IsCompactMode { get; set; } = false;

    [JsonPropertyName("overlayPosition")]
    public string OverlayPosition { get; set; } = "TopLeft"; // TopLeft, TopRight, BottomLeft, BottomRight

    [JsonPropertyName("overlayWidth")]
    public int OverlayWidth { get; set; } = 300;

    [JsonPropertyName("overlayHeight")]
    public int OverlayHeight { get; set; } = 450;

    [JsonPropertyName("overlayX")]
    public double OverlayX { get; set; } = 20;

    [JsonPropertyName("overlayY")]
    public double OverlayY { get; set; } = 20;

    // Sidebar settings
    [JsonPropertyName("sidebarExpanded")]
    public bool SidebarExpanded { get; set; } = true;

    [JsonPropertyName("selectedNavItem")]
    public string SelectedNavItem { get; set; } = "Library";

    // Theme settings
    [JsonPropertyName("isDarkTheme")]
    public bool IsDarkTheme { get; set; } = true;
}

