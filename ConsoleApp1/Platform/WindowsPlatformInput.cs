using System;
using System.Runtime.InteropServices;

namespace ConsoleApp1.Platform;

/// <summary>
/// Windows implementation using user32.dll / kernel32.dll P/Invoke and WinForms SendKeys.
/// </summary>
public sealed partial class WindowsPlatformInput : IPlatformInput
{
    // --- P/Invoke declarations ---

    [LibraryImport("user32.dll")]
    private static partial void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPosNative(out POINT lpPoint);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCursorPosNative(int x, int y);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GetConsoleWindow();

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindowNative(IntPtr hWnd, int nCmdShow);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetForegroundWindow();

    [LibraryImport("user32.dll", EntryPoint = "GetWindowTextW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int GetWindowText(IntPtr hWnd, Span<char> lpString, int nMaxCount);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    private const uint MOUSEEVENTF_WHEEL = 0x0800;

    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;

    // --- IPlatformInput implementation ---

    public bool GetCursorPos(out int x, out int y)
    {
        bool result = GetCursorPosNative(out POINT pt);
        x = pt.X;
        y = pt.Y;
        return result;
    }

    public void SetCursorPos(int x, int y)
    {
        SetCursorPosNative(x, y);
    }

    public void MouseLeftDown()
    {
        mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
    }

    public void MouseLeftUp()
    {
        mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
    }

    public void MouseRightDown()
    {
        mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
    }

    public void MouseRightUp()
    {
        mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
    }

    public void MouseWheel(int amount)
    {
        mouse_event(MOUSEEVENTF_WHEEL, 0, 0, unchecked((uint)amount), 0);
    }

    public void SendKeys(string keys)
    {
        System.Windows.Forms.SendKeys.SendWait(keys);
    }

    public string GetForegroundWindowTitle()
    {
        IntPtr handle = GetForegroundWindow();
        if (handle == IntPtr.Zero) return string.Empty;

        Span<char> buffer = stackalloc char[256];
        int length = GetWindowText(handle, buffer, 256);
        return length > 0 ? buffer.Slice(0, length).ToString() : string.Empty;
    }

    public void HideConsoleWindow()
    {
        var handle = GetConsoleWindow();
        ShowWindowNative(handle, SW_HIDE);
    }

    public void ShowConsoleWindow()
    {
        var handle = GetConsoleWindow();
        ShowWindowNative(handle, SW_SHOW);
    }

    public bool CheckAccessibility() => true;
}
