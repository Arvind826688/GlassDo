using GlassDo.Views;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Composition.SystemBackdrops;
using WinRT.Interop;
using System.Runtime.InteropServices;

namespace GlassDo;

/// <summary>
/// Main application window with Mica backdrop, sidebar navigation, and compact overlay mode.
/// </summary>
public sealed partial class MainWindow : Window
{
    // Win32 API for true window transparency
    [DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
    
    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
    
    [DllImport("user32.dll")]
    private static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey, byte bAlpha, uint dwFlags);

    // Window subclassing for tray icon messages
    [DllImport("comctl32.dll", SetLastError = true)]
    private static extern bool SetWindowSubclass(IntPtr hWnd, SubclassProc pfnSubclass, IntPtr uIdSubclass, IntPtr dwRefData);

    [DllImport("comctl32.dll", SetLastError = true)]
    private static extern bool RemoveWindowSubclass(IntPtr hWnd, SubclassProc pfnSubclass, IntPtr uIdSubclass);

    [DllImport("comctl32.dll", SetLastError = true)]
    private static extern IntPtr DefSubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam);

    // Popup menu APIs for tray icon right-click
    [DllImport("user32.dll")]
    private static extern IntPtr CreatePopupMenu();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool AppendMenu(IntPtr hMenu, uint uFlags, uint uIDNewItem, string lpNewItem);

    [DllImport("user32.dll")]
    private static extern int TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

    [DllImport("user32.dll")]
    private static extern bool DestroyMenu(IntPtr hMenu);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT { public int X; public int Y; }

    private delegate IntPtr SubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData);
    
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_LAYERED = 0x80000;
    private const uint LWA_ALPHA = 0x2;
    private const int WM_USER = 0x0400;
    private const int WM_TRAYICON = WM_USER + 1;
    private const int WM_LBUTTONUP = 0x0202;
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONUP = 0x0205;
    private const int WM_COMMAND = 0x0111;
    private const uint MF_STRING = 0x0000;
    private const uint TPM_RIGHTBUTTON = 0x0002;
    private const uint TPM_RETURNCMD = 0x0100;
    private const int ID_TRAY_SHOW = 1001;
    private const int ID_TRAY_EXIT = 1002;

    private AppWindow? _appWindow;
    private OverlappedPresenter? _presenter;
    private DispatcherTimer? _clockTimer;
    private bool _isCompactMode = false;
    private string _currentNavItem = "Library";
    private IntPtr _hwnd;
    private Services.TrayIconService? _trayIcon;
    private SubclassProc? _subclassProc;

    // Window size constants
    private const int NormalWidth = 900;
    private const int NormalHeight = 650;
    private const int CompactWidth = 300;
    private const int CompactHeight = 450;

    public MainWindow()
    {
        this.InitializeComponent();
        
        try
        {
            SetupWindow();
            SetupMicaBackdrop();
            SetupTitleBar();
            SetupClock();
            SetupTrayIcon();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Window setup failed: {ex}");
        }
        
        // Navigate to library on startup
        ContentFrame.Navigate(typeof(LibraryPage));
        UpdateNavSelection("Library");
        
        // Handle window closing for minimize to tray
        this.Closed += MainWindow_Closed;
        
        // Load initial settings
        _ = LoadSettingsAsync();
    }

    private void SetupTrayIcon()
    {
        _trayIcon = new Services.TrayIconService();
        _trayIcon.Initialize(_hwnd, "GlassDo - Double-click to show");
        
        // Install window subclass to handle tray icon messages
        _subclassProc = new SubclassProc(WindowSubclassProc);
        SetWindowSubclass(_hwnd, _subclassProc, IntPtr.Zero, IntPtr.Zero);
    }

    private IntPtr WindowSubclassProc(IntPtr hWnd, uint uMsg, IntPtr wParam, IntPtr lParam, IntPtr uIdSubclass, IntPtr dwRefData)
    {
        if (uMsg == WM_TRAYICON)
        {
            int mouseMsg = lParam.ToInt32();
            if (mouseMsg == WM_LBUTTONDBLCLK || mouseMsg == WM_LBUTTONUP)
            {
                DispatcherQueue.TryEnqueue(() => ShowFromTray());
                return IntPtr.Zero;
            }
            else if (mouseMsg == WM_RBUTTONUP)
            {
                ShowTrayContextMenu();
                return IntPtr.Zero;
            }
        }
        return DefSubclassProc(hWnd, uMsg, wParam, lParam);
    }

    private void ShowTrayContextMenu()
    {
        IntPtr hMenu = CreatePopupMenu();
        AppendMenu(hMenu, MF_STRING, ID_TRAY_SHOW, "Show GlassDo");
        AppendMenu(hMenu, MF_STRING, ID_TRAY_EXIT, "Exit");

        GetCursorPos(out POINT pt);
        SetForegroundWindow(_hwnd);
        
        int cmd = TrackPopupMenu(hMenu, TPM_RIGHTBUTTON | TPM_RETURNCMD, pt.X, pt.Y, 0, _hwnd, IntPtr.Zero);
        DestroyMenu(hMenu);

        if (cmd == ID_TRAY_SHOW)
        {
            DispatcherQueue.TryEnqueue(() => ShowFromTray());
        }
        else if (cmd == ID_TRAY_EXIT)
        {
            DispatcherQueue.TryEnqueue(() => ExitApplication());
        }
    }

    public void ExitApplication()
    {
        CleanupAndExit();
        Application.Current.Exit();
    }

    private void MainWindow_Closed(object sender, WindowEventArgs args)
    {
        // If minimize to tray is enabled, hide window instead of closing
        if (App.SettingsViewModel.MinimizeToTray)
        {
            args.Handled = true;
            HideToTray();
        }
        else
        {
            CleanupAndExit();
        }
    }

    private void CleanupAndExit()
    {
        // Remove window subclass
        if (_subclassProc != null)
        {
            RemoveWindowSubclass(_hwnd, _subclassProc, IntPtr.Zero);
        }
        // Clean up tray icon
        _trayIcon?.Dispose();
    }

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    
    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;
    private const int SW_RESTORE = 9;

    private void HideToTray()
    {
        _trayIcon?.Show();
        ShowWindow(_hwnd, SW_HIDE);
    }

    public void ShowFromTray()
    {
        _trayIcon?.Hide();
        ShowWindow(_hwnd, SW_RESTORE);
        _appWindow?.Show();
    }

    private void SetupWindow()
    {
        _hwnd = WindowNative.GetWindowHandle(this);
        var windowId = Win32Interop.GetWindowIdFromWindow(_hwnd);
        _appWindow = AppWindow.GetFromWindowId(windowId);
        _presenter = _appWindow?.Presenter as OverlappedPresenter;

        if (_appWindow != null)
        {
            _appWindow.Resize(new Windows.Graphics.SizeInt32(NormalWidth, NormalHeight));
            _appWindow.Title = "GlassDo";
            
            // Set window icon for taskbar and title bar
            try
            {
                var iconPath = Path.Combine(AppContext.BaseDirectory, "GlassDo.ico");
                if (File.Exists(iconPath))
                {
                    _appWindow.SetIcon(iconPath);
                }
            }
            catch { /* Ignore icon errors */ }
        }

        // Enable layered window for transparency control
        int exStyle = GetWindowLong(_hwnd, GWL_EXSTYLE);
        SetWindowLong(_hwnd, GWL_EXSTYLE, exStyle | WS_EX_LAYERED);
        SetLayeredWindowAttributes(_hwnd, 0, 255, LWA_ALPHA); // Start fully opaque
    }

    private void SetupMicaBackdrop()
    {
        // Use DesktopAcrylic for true see-through transparency
        SystemBackdrop = new DesktopAcrylicBackdrop();
    }

    private void SetupTitleBar()
    {
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(DragRegion);
    }

    private void SetupClock()
    {
        UpdateDateTime();
        
        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(30)
        };
        _clockTimer.Tick += (s, e) => UpdateDateTime();
        _clockTimer.Start();
    }

    private void UpdateDateTime()
    {
        var now = DateTime.Now;
        DateTimeDisplay.Text = now.ToString("ddd, MMM d  •  h:mm tt");
    }


    private async Task LoadSettingsAsync()
    {
        await App.SettingsViewModel.LoadAsync();
        
        ApplyOpacity(App.SettingsViewModel.Opacity);
        ApplyAlwaysOnTop(App.SettingsViewModel.AlwaysOnTop);
        ApplyTheme(App.SettingsViewModel.IsDarkTheme);
        
        // Check if should start in compact mode
        if (App.SettingsViewModel.IsCompactMode)
        {
            ToggleCompactMode(true);
        }
        
        App.SettingsViewModel.OpacityChanged += (s, opacity) => ApplyOpacity(opacity);
        App.SettingsViewModel.AlwaysOnTopChanged += (s, onTop) => ApplyAlwaysOnTop(onTop);
    }

    private double _targetOpacity = 1.0;

    private void ApplyOpacity(double opacity)
    {
        _targetOpacity = opacity;
        // Use Win32 for true window transparency (0-255 alpha value)
        byte alpha = (byte)(opacity * 255);
        SetLayeredWindowAttributes(_hwnd, 0, alpha, LWA_ALPHA);
    }

    private void RootGrid_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        // When mouse enters, show at full opacity for easy interaction
        SetLayeredWindowAttributes(_hwnd, 0, 255, LWA_ALPHA);
    }

    private void RootGrid_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
    {
        // When mouse leaves, return to user-set transparency level
        byte alpha = (byte)(_targetOpacity * 255);
        SetLayeredWindowAttributes(_hwnd, 0, alpha, LWA_ALPHA);
    }

    private void ApplyAlwaysOnTop(bool alwaysOnTop)
    {
        if (_presenter != null)
        {
            _presenter.IsAlwaysOnTop = alwaysOnTop;
        }
    }

    private void UpdateNavSelection(string navItem)
    {
        _currentNavItem = navItem;
        
        // Reset all nav button backgrounds
        NavLibrary.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        NavHistory.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        NavSettings.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        
        // Highlight selected
        var selectedBrush = (SolidColorBrush)Application.Current.Resources["GlassBackgroundBrush"];
        switch (navItem)
        {
            case "Library":
                NavLibrary.Background = selectedBrush;
                break;
            case "History":
                NavHistory.Background = selectedBrush;
                break;
            case "Settings":
                NavSettings.Background = selectedBrush;
                break;
        }
    }

    #region Navigation Events

    private void NavLibrary_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(LibraryPage));
        UpdateNavSelection("Library");
    }

    private void NavHistory_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(HistoryPage));
        UpdateNavSelection("History");
    }

    private void NavSettings_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(SettingsPage));
        UpdateNavSelection("Settings");
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        ContentFrame.Navigate(typeof(SettingsPage));
        UpdateNavSelection("Settings");
    }

    private void ThemeButton_Click(object sender, RoutedEventArgs e)
    {
        // Toggle theme
        App.SettingsViewModel.IsDarkTheme = !App.SettingsViewModel.IsDarkTheme;
        ApplyTheme(App.SettingsViewModel.IsDarkTheme);
    }

    private void ApplyTheme(bool isDark)
    {
        // Update the app's theme
        if (Content is FrameworkElement rootElement)
        {
            rootElement.RequestedTheme = isDark ? ElementTheme.Dark : ElementTheme.Light;
        }

        // Update theme icon
        ThemeIcon.Glyph = isDark ? "\uE793" : "\uE706"; // Moon or Sun icon
    }

    #endregion

    #region Compact Mode

    private void PinButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleCompactMode(true);
    }

    private void UnpinButton_Click(object sender, RoutedEventArgs e)
    {
        ToggleCompactMode(false);
    }

    private void ToggleCompactMode(bool compact)
    {
        _isCompactMode = compact;
        
        if (compact)
        {
            // Switch to compact mode
            NormalModeGrid.Visibility = Visibility.Collapsed;
            CompactModeGrid.Visibility = Visibility.Visible;
            
            // Resize window
            _appWindow?.Resize(new Windows.Graphics.SizeInt32(CompactWidth, CompactHeight));
            
            // Move to overlay position (top-left by default)
            var position = App.SettingsViewModel.OverlayPosition;
            MoveToOverlayPosition(position);
            
            // Always on top in compact mode
            if (_presenter != null)
            {
                _presenter.IsAlwaysOnTop = true;
            }
            
            // Set title bar for compact mode
            SetTitleBar(CompactDragRegion);
            
            // Navigate compact frame to library
            CompactContentFrame.Navigate(typeof(CompactLibraryPage));
            
            // Update pin icon
            PinIcon.Glyph = "\uE77A"; // Unpin icon
        }
        else
        {
            // Switch to normal mode
            CompactModeGrid.Visibility = Visibility.Collapsed;
            NormalModeGrid.Visibility = Visibility.Visible;
            
            // Resize window
            _appWindow?.Resize(new Windows.Graphics.SizeInt32(NormalWidth, NormalHeight));
            
            // Center window
            CenterWindow();
            
            // Restore always on top setting
            ApplyAlwaysOnTop(App.SettingsViewModel.AlwaysOnTop);
            
            // Set title bar for normal mode
            SetTitleBar(DragRegion);
            
            // Update pin icon
            PinIcon.Glyph = "\uE718"; // Pin icon
        }
        
        // Save mode preference
        App.SettingsViewModel.IsCompactMode = compact;
        _ = App.SettingsViewModel.SaveAsync();
    }

    /// <summary>
    /// Navigate the compact mode frame to a specific page type.
    /// </summary>
    public void NavigateCompactTo(Type pageType)
    {
        CompactContentFrame.Navigate(pageType);
    }

    private void MoveToOverlayPosition(string position)
    {
        if (_appWindow == null) return;

        var displayArea = DisplayArea.GetFromWindowId(
            Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)),
            DisplayAreaFallback.Primary
        );
        
        var workArea = displayArea.WorkArea;
        int x = 20, y = 20;

        switch (position)
        {
            case "TopLeft":
                x = 20;
                y = 20;
                break;
            case "TopRight":
                x = workArea.Width - CompactWidth - 20;
                y = 20;
                break;
            case "BottomLeft":
                x = 20;
                y = workArea.Height - CompactHeight - 20;
                break;
            case "BottomRight":
                x = workArea.Width - CompactWidth - 20;
                y = workArea.Height - CompactHeight - 20;
                break;
        }

        _appWindow.Move(new Windows.Graphics.PointInt32(x, y));
    }

    private void CenterWindow()
    {
        if (_appWindow == null) return;

        var displayArea = DisplayArea.GetFromWindowId(
            Win32Interop.GetWindowIdFromWindow(WindowNative.GetWindowHandle(this)),
            DisplayAreaFallback.Primary
        );
        
        var workArea = displayArea.WorkArea;
        var x = (workArea.Width - NormalWidth) / 2;
        var y = (workArea.Height - NormalHeight) / 2;

        _appWindow.Move(new Windows.Graphics.PointInt32(x, y));
    }

    #endregion

    #region Public Methods

    public void SetAlwaysOnTop(bool value) => ApplyAlwaysOnTop(value);
    public double GetOpacity() => RootGrid.Opacity;
    public void SetOpacity(double value) => ApplyOpacity(value);

    public void NavigateTo(Type pageType, object? parameter = null)
    {
        if (_isCompactMode)
        {
            CompactContentFrame.Navigate(pageType, parameter);
        }
        else
        {
            ContentFrame.Navigate(pageType, parameter);
            
            // Update nav selection based on page type
            if (pageType == typeof(LibraryPage))
                UpdateNavSelection("Library");
            else if (pageType == typeof(HistoryPage))
                UpdateNavSelection("History");
            else if (pageType == typeof(SettingsPage))
                UpdateNavSelection("Settings");
        }
    }

    public void NavigateToPlayer()
    {
        if (_isCompactMode)
        {
            CompactContentFrame.Navigate(typeof(PlayerPage));
        }
        else
        {
            ContentFrame.Navigate(typeof(PlayerPage));
        }
    }

    #endregion
}
