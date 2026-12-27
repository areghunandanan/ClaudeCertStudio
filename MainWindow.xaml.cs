using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using ClaudeCertStudio.ViewModels;

namespace ClaudeCertStudio;

public partial class MainWindow : Window
{
    private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
    private const int DWMWCP_ROUND = 2;
    private const int SM_CXFRAME = 32;
    private const int SM_CYFRAME = 33;
    private const int SM_CXPADDEDBORDER = 92;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    [DllImport("user32.dll")]
    private static extern int GetSystemMetricsForDpi(int index, uint dpi);

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();

        CommandBindings.Add(new CommandBinding(SystemCommands.CloseWindowCommand, (_, _) => SystemCommands.CloseWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.MinimizeWindowCommand, (_, _) => SystemCommands.MinimizeWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.MaximizeWindowCommand, (_, _) => SystemCommands.MaximizeWindow(this)));
        CommandBindings.Add(new CommandBinding(SystemCommands.RestoreWindowCommand, (_, _) => SystemCommands.RestoreWindow(this)));

        SourceInitialized += (_, _) => ApplyRoundedCorners();
        StateChanged += (_, _) => UpdateWindowStateChrome();
        DpiChanged += (_, _) => UpdateWindowStateChrome();
    }

    private void ApplyRoundedCorners()
    {
        try
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            if (hwnd == IntPtr.Zero) return;
            int pref = DWMWCP_ROUND;
            DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
        }
        catch
        {
            // Older Windows 10 builds ignore DWMWA_WINDOW_CORNER_PREFERENCE gracefully.
        }
    }

    private void UpdateWindowStateChrome()
    {
        if (WindowState == WindowState.Maximized)
        {
            MaxBtn.Command = SystemCommands.RestoreWindowCommand;
            MaxIcon.Data = (Geometry)FindResource("Icon.Restore");
            var dpi = VisualTreeHelper.GetDpi(this);
            uint d = (uint)(96 * dpi.DpiScaleX);
            double x = (GetSystemMetricsForDpi(SM_CXFRAME, d) + GetSystemMetricsForDpi(SM_CXPADDEDBORDER, d)) / dpi.DpiScaleX;
            double y = (GetSystemMetricsForDpi(SM_CYFRAME, d) + GetSystemMetricsForDpi(SM_CXPADDEDBORDER, d)) / dpi.DpiScaleY;
            RootFrame.Padding = new Thickness(x, y, x, y);
        }
        else
        {
            MaxBtn.Command = SystemCommands.MaximizeWindowCommand;
            MaxIcon.Data = (Geometry)FindResource("Icon.Square");
            RootFrame.Padding = new Thickness(0);
        }
    }
}
