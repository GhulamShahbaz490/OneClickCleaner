using System.Windows;

namespace WPFApplication.Services;

public class WindowService
{
    public void Minimize()
    {
        if (Application.Current.MainWindow is { } w)
            w.WindowState = WindowState.Minimized;
    }

    public void ToggleMaximize()
    {
        if (Application.Current.MainWindow is { } w)
            w.WindowState = w.WindowState == WindowState.Maximized
                ? WindowState.Normal
                : WindowState.Maximized;
    }

    public void Close()
    {
        Application.Current.MainWindow?.Close();
    }

    public void DragMove()
    {
        if (Application.Current.MainWindow is { } w)
        {
            try
            {
                if (w.WindowState == WindowState.Maximized)
                    w.WindowState = WindowState.Normal;
                w.DragMove();
            }
            catch { }
        }
    }

    public bool IsMaximized =>
        Application.Current.MainWindow?.WindowState == WindowState.Maximized;
}
