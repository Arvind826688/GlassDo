using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GlassDo.Models;
using GlassDo.Services;

namespace GlassDo.ViewModels;

/// <summary>
/// ViewModel for application settings.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly FileService _fileService;

    [ObservableProperty]
    private double _opacity = 1.0;

    [ObservableProperty]
    private bool _alwaysOnTop = false;

    [ObservableProperty]
    private bool _minimizeToTray = true;

    [ObservableProperty]
    private bool _runOnStartup = false;

    [ObservableProperty]
    private bool _playSoundOnStepComplete = true;

    [ObservableProperty]
    private bool _autoStartNextStep = true;

    // Overlay mode settings
    [ObservableProperty]
    private bool _isCompactMode = false;

    [ObservableProperty]
    private string _overlayPosition = "TopLeft";

    // Theme settings
    [ObservableProperty]
    private bool _isDarkTheme = true;

    public string[] OverlayPositionOptions { get; } = new[] 
    { 
        "TopLeft", "TopRight", "BottomLeft", "BottomRight" 
    };

    public event EventHandler<double>? OpacityChanged;
    public event EventHandler<bool>? AlwaysOnTopChanged;
    public event EventHandler? BackRequested;

    public SettingsViewModel(FileService fileService)
    {
        _fileService = fileService;
    }

    /// <summary>
    /// Loads settings from storage.
    /// </summary>
    public async Task LoadAsync()
    {
        var settings = await _fileService.LoadSettingsAsync();
        
        Opacity = settings.Opacity;
        AlwaysOnTop = settings.AlwaysOnTop;
        MinimizeToTray = settings.MinimizeToTray;
        RunOnStartup = settings.RunOnStartup;
        PlaySoundOnStepComplete = settings.PlaySoundOnStepComplete;
        AutoStartNextStep = settings.AutoStartNextStep;
        IsCompactMode = settings.IsCompactMode;
        OverlayPosition = settings.OverlayPosition;
        IsDarkTheme = settings.IsDarkTheme;
    }

    /// <summary>
    /// Saves settings to storage.
    /// </summary>
    public async Task SaveAsync()
    {
        var settings = new AppSettings
        {
            Opacity = Opacity,
            AlwaysOnTop = AlwaysOnTop,
            MinimizeToTray = MinimizeToTray,
            RunOnStartup = RunOnStartup,
            PlaySoundOnStepComplete = PlaySoundOnStepComplete,
            AutoStartNextStep = AutoStartNextStep,
            IsCompactMode = IsCompactMode,
            OverlayPosition = OverlayPosition,
            IsDarkTheme = IsDarkTheme
        };

        await _fileService.SaveSettingsAsync(settings);
    }

    partial void OnOpacityChanged(double value)
    {
        OpacityChanged?.Invoke(this, value);
        _ = SaveAsync();
    }

    partial void OnAlwaysOnTopChanged(bool value)
    {
        AlwaysOnTopChanged?.Invoke(this, value);
        _ = SaveAsync();
    }

    partial void OnMinimizeToTrayChanged(bool value)
    {
        _ = SaveAsync();
    }

    partial void OnRunOnStartupChanged(bool value)
    {
        SetStartupRegistry(value);
        _ = SaveAsync();
    }

    private void SetStartupRegistry(bool enable)
    {
        try
        {
            var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            
            if (key != null)
            {
                if (enable)
                {
                    var exePath = Environment.ProcessPath ?? "";
                    key.SetValue("GlassDo", $"\"{exePath}\"");
                }
                else
                {
                    key.DeleteValue("GlassDo", false);
                }
                key.Close();
            }
        }
        catch { /* Ignore registry errors */ }
    }

    partial void OnPlaySoundOnStepCompleteChanged(bool value)
    {
        _ = SaveAsync();
    }

    partial void OnAutoStartNextStepChanged(bool value)
    {
        _ = SaveAsync();
    }

    partial void OnOverlayPositionChanged(string value)
    {
        _ = SaveAsync();
    }

    partial void OnIsDarkThemeChanged(bool value)
    {
        _ = SaveAsync();
    }

    [RelayCommand]
    private void Back()
    {
        BackRequested?.Invoke(this, EventArgs.Empty);
    }
}

