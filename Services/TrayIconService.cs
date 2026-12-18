using System.Runtime.InteropServices;

namespace GlassDo.Services;

/// <summary>
/// Win32 system tray icon implementation.
/// </summary>
public class TrayIconService : IDisposable
{
    private const int WM_USER = 0x0400;
    private const int WM_TRAYICON = WM_USER + 1;
    private const int WM_LBUTTONDBLCLK = 0x0203;
    private const int WM_RBUTTONUP = 0x0205;
    
    private const int NIF_MESSAGE = 0x01;
    private const int NIF_ICON = 0x02;
    private const int NIF_TIP = 0x04;
    private const int NIM_ADD = 0x00;
    private const int NIM_DELETE = 0x02;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NOTIFYICONDATA
    {
        public int cbSize;
        public IntPtr hWnd;
        public int uID;
        public int uFlags;
        public int uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA pnid);

    [DllImport("user32.dll")]
    private static extern IntPtr LoadIcon(IntPtr hInstance, IntPtr lpIconName);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr LoadImage(IntPtr hInst, string lpszName, uint uType, int cx, int cy, uint fuLoad);
    
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);
    
    private const uint IMAGE_ICON = 1;
    private const uint LR_LOADFROMFILE = 0x0010;
    private const uint LR_DEFAULTSIZE = 0x0040;

    private NOTIFYICONDATA _notifyIconData;
    private IntPtr _hIcon;
    private bool _isVisible;
    private IntPtr _hwnd;
    private Action? _onShowRequested;
    private Action? _onExitRequested;

    public event EventHandler? ShowRequested;
    public event EventHandler? ExitRequested;

    public void Initialize(IntPtr hwnd, string tooltip = "GlassDo")
    {
        _hwnd = hwnd;
        
        // Try to load icon from GlassDo.ico file
        var iconPath = Path.Combine(AppContext.BaseDirectory, "GlassDo.ico");
        if (File.Exists(iconPath))
        {
            _hIcon = LoadImage(IntPtr.Zero, iconPath, IMAGE_ICON, 16, 16, LR_LOADFROMFILE);
        }
        
        if (_hIcon == IntPtr.Zero)
        {
            // Fallback: Try to extract from exe
            var exePath = Environment.ProcessPath ?? "";
            _hIcon = ExtractIcon(IntPtr.Zero, exePath, 0);
        }
        
        if (_hIcon == IntPtr.Zero)
        {
            // Use default application icon
            _hIcon = LoadIcon(IntPtr.Zero, (IntPtr)32512); // IDI_APPLICATION
        }

        _notifyIconData = new NOTIFYICONDATA
        {
            cbSize = Marshal.SizeOf<NOTIFYICONDATA>(),
            hWnd = hwnd,
            uID = 1,
            uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP,
            uCallbackMessage = WM_TRAYICON,
            hIcon = _hIcon,
            szTip = tooltip
        };
    }

    public void Show()
    {
        if (!_isVisible)
        {
            Shell_NotifyIcon(NIM_ADD, ref _notifyIconData);
            _isVisible = true;
        }
    }

    public void Hide()
    {
        if (_isVisible)
        {
            Shell_NotifyIcon(NIM_DELETE, ref _notifyIconData);
            _isVisible = false;
        }
    }

    public void ProcessMessage(IntPtr wParam, IntPtr lParam)
    {
        var msg = lParam.ToInt32();
        
        if (msg == WM_LBUTTONDBLCLK)
        {
            // Double-click - show window
            ShowRequested?.Invoke(this, EventArgs.Empty);
        }
        else if (msg == WM_RBUTTONUP)
        {
            // Right-click - for now just show window
            // A proper context menu would require more Win32 interop
            ShowRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Dispose()
    {
        Hide();
        if (_hIcon != IntPtr.Zero)
        {
            DestroyIcon(_hIcon);
            _hIcon = IntPtr.Zero;
        }
    }
}
