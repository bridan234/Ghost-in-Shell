using System;

namespace ConsoleApp1.Platform;

/// <summary>
/// Abstracts platform-specific input simulation (mouse, keyboard, window management).
/// </summary>
public interface IPlatformInput
{
    // Mouse operations
    bool GetCursorPos(out int x, out int y);
    void SetCursorPos(int x, int y);
    void MouseLeftDown();
    void MouseLeftUp();
    void MouseRightDown();
    void MouseRightUp();
    void MouseWheel(int amount);

    // Keyboard operations
    void SendKeys(string keys);

    // Window operations
    string GetForegroundWindowTitle();
    void HideConsoleWindow();
    void ShowConsoleWindow();

    // Platform checks
    bool CheckAccessibility();
}
