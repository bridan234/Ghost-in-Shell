using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ConsoleApp1.Platform;

/// <summary>
/// macOS implementation using CoreGraphics P/Invoke for mouse and AppleScript for keyboard.
/// </summary>
public sealed class MacPlatformInput : IPlatformInput
{
    // --- CoreGraphics P/Invoke ---

    private const string CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";
    private const string AppKit = "/System/Library/Frameworks/AppKit.framework/AppKit";

    // CGEventType values
    private const uint kCGEventLeftMouseDown = 1;
    private const uint kCGEventLeftMouseUp = 2;
    private const uint kCGEventRightMouseDown = 3;
    private const uint kCGEventRightMouseUp = 4;
    private const uint kCGEventMouseMoved = 5;
    private const uint kCGEventScrollWheel = 22;

    // CGMouseButton
    private const uint kCGMouseButtonLeft = 0;
    private const uint kCGMouseButtonRight = 1;

    // CGEventTapLocation
    private const uint kCGHIDEventTap = 0;

    [DllImport(CoreGraphics)]
    private static extern IntPtr CGEventCreateMouseEvent(
        IntPtr source, uint mouseType, CGPoint mouseCursorPosition, uint mouseButton);

    [DllImport(CoreGraphics)]
    private static extern IntPtr CGEventCreateScrollWheelEvent(
        IntPtr source, uint units, uint wheelCount, int wheel1);

    [DllImport(CoreGraphics)]
    private static extern void CGEventPost(uint tapLocation, IntPtr eventRef);

    [DllImport(CoreGraphics)]
    private static extern void CFRelease(IntPtr cf);

    [DllImport(CoreGraphics)]
    private static extern CGPoint CGEventGetLocation(IntPtr eventRef);

    [DllImport(CoreGraphics)]
    private static extern IntPtr CGEventCreate(IntPtr source);

    [DllImport(CoreGraphics)]
    private static extern void CGWarpMouseCursorPosition(CGPoint newCursorPosition);

    [DllImport(CoreGraphics)]
    private static extern uint CGMainDisplayID();

    [StructLayout(LayoutKind.Sequential)]
    private struct CGPoint
    {
        public double X;
        public double Y;

        public CGPoint(double x, double y) { X = x; Y = y; }
    }

    // --- IPlatformInput implementation ---

    public bool GetCursorPos(out int x, out int y)
    {
        try
        {
            IntPtr evt = CGEventCreate(IntPtr.Zero);
            if (evt == IntPtr.Zero) { x = 0; y = 0; return false; }
            CGPoint loc = CGEventGetLocation(evt);
            CFRelease(evt);
            x = (int)loc.X;
            y = (int)loc.Y;
            return true;
        }
        catch
        {
            x = 0; y = 0;
            return false;
        }
    }

    public void SetCursorPos(int x, int y)
    {
        CGWarpMouseCursorPosition(new CGPoint(x, y));
        // Post a mouse-moved event so the OS updates properly
        IntPtr moveEvt = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventMouseMoved, new CGPoint(x, y), kCGMouseButtonLeft);
        if (moveEvt != IntPtr.Zero)
        {
            CGEventPost(kCGHIDEventTap, moveEvt);
            CFRelease(moveEvt);
        }
    }

    public void MouseLeftDown()
    {
        GetCursorPos(out int x, out int y);
        IntPtr evt = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventLeftMouseDown, new CGPoint(x, y), kCGMouseButtonLeft);
        if (evt != IntPtr.Zero) { CGEventPost(kCGHIDEventTap, evt); CFRelease(evt); }
    }

    public void MouseLeftUp()
    {
        GetCursorPos(out int x, out int y);
        IntPtr evt = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventLeftMouseUp, new CGPoint(x, y), kCGMouseButtonLeft);
        if (evt != IntPtr.Zero) { CGEventPost(kCGHIDEventTap, evt); CFRelease(evt); }
    }

    public void MouseRightDown()
    {
        GetCursorPos(out int x, out int y);
        IntPtr evt = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventRightMouseDown, new CGPoint(x, y), kCGMouseButtonRight);
        if (evt != IntPtr.Zero) { CGEventPost(kCGHIDEventTap, evt); CFRelease(evt); }
    }

    public void MouseRightUp()
    {
        GetCursorPos(out int x, out int y);
        IntPtr evt = CGEventCreateMouseEvent(IntPtr.Zero, kCGEventRightMouseUp, new CGPoint(x, y), kCGMouseButtonRight);
        if (evt != IntPtr.Zero) { CGEventPost(kCGHIDEventTap, evt); CFRelease(evt); }
    }

    public void MouseWheel(int amount)
    {
        // kCGScrollEventUnitLine = 1
        IntPtr evt = CGEventCreateScrollWheelEvent(IntPtr.Zero, 1, 1, amount / 120);
        if (evt != IntPtr.Zero) { CGEventPost(kCGHIDEventTap, evt); CFRelease(evt); }
    }

    public void SendKeys(string keys)
    {
        // Translate SendKeys-style key strings into AppleScript keystrokes/key codes.
        string script = TranslateToAppleScript(keys);
        if (!string.IsNullOrEmpty(script))
        {
            RunAppleScript(script);
        }
    }

    public string GetForegroundWindowTitle()
    {
        try
        {
            string script = "tell application \"System Events\" to get name of first application process whose frontmost is true";
            var output = RunAppleScriptCapture(script);
            return output?.Trim() ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }

    public void HideConsoleWindow()
    {
        // On macOS, minimize the Terminal window
        try
        {
            RunAppleScript("tell application \"System Events\" to set miniaturized of front window of (first application process whose frontmost is true) to true");
        }
        catch { /* best effort */ }
    }

    public void ShowConsoleWindow()
    {
        try
        {
            RunAppleScript("tell application \"Terminal\" to activate");
        }
        catch { /* best effort */ }
    }

    public bool CheckAccessibility()
    {
        try
        {
            IntPtr evt = CGEventCreate(IntPtr.Zero);
            if (evt == IntPtr.Zero) return false;
            CFRelease(evt);
            return true;
        }
        catch { return false; }
    }

    // --- AppleScript helpers ---

    private static string TranslateToAppleScript(string sendKeysStr)
    {
        // Handle common SendKeys patterns with AppleScript equivalents.
        // Modifiers: ^ = Cmd (on Mac maps to Cmd for IDE shortcuts), % = Option, + = Shift
        // Special keys: {ENTER}, {TAB}, {BACKSPACE}, {ESC}, {HOME}, {END}, {LEFT}, {RIGHT}, etc.

        // Compound sequences like "^c" → Cmd+C, "^v" → Cmd+V
        // On macOS, Ctrl shortcuts in Windows map to Cmd shortcuts

        if (string.IsNullOrEmpty(sendKeysStr))
            return string.Empty;

        // Handle special key patterns
        return sendKeysStr switch
        {
            "^c" => KeyStroke("c", "command down"),
            "^v" => KeyStroke("v", "command down"),
            "^x" => KeyStroke("x", "command down"),
            "^z" => KeyStroke("z", "command down"),
            "^y" => KeyStroke("z", "command down, shift down"), // Cmd+Shift+Z for redo on Mac
            "^s" => KeyStroke("s", "command down"),
            "^f" => KeyStroke("f", "command down"),
            "^d" => KeyStroke("d", "command down"),
            "^t" => KeyStroke("t", "command down"),
            "^g" => KeyStroke("g", "command down"),
            "^-" => KeyStroke("-", "command down"),  // Navigate back = Ctrl+- on Mac VS Code
            "^{SPACE}" => KeyCode("49", "control down"), // Ctrl+Space for Intellisense
            "^k^d" => KeyStroke("k", "command down") + "; delay 0.1; " + KeyStroke("d", "command down"),
            "^k^c" => KeyStroke("k", "command down") + "; delay 0.1; " + KeyStroke("c", "command down"),
            "^{F5}" => KeyCode("96", "command down"), // Cmd+F5
            "%{TAB}" => KeyCode("48", "command down"), // Cmd+Tab (app switcher on Mac)
            "+{END}" => KeyCode("119", "shift down, command down"), // Shift+Cmd+Right (end of line)
            "+{F12}" => KeyCode("111", "shift down"), // Shift+F12
            "^{F12}" => KeyCode("111", "option down"), // Option+F12 (peek definition)
            "{F5}" => KeyCode("96"),    // F5
            "{F12}" => KeyCode("111"),  // F12
            "{ENTER}" => KeyCode("36"),
            "{TAB}" => KeyCode("48"),
            "{BACKSPACE}" => KeyCode("51"),
            "{ESC}" => KeyCode("53"),
            "{HOME}" => KeyCode("115", "command down"), // Cmd+Left on Mac
            "{END}" => KeyCode("119", "command down"),  // Cmd+Right on Mac
            "{LEFT}" => KeyCode("123"),
            "{RIGHT}" => KeyCode("124"),
            _ => TranslatePlainText(sendKeysStr)
        };
    }

    private static string TranslatePlainText(string text)
    {
        // Handle plain text or remaining SendKeys patterns
        // Strip braces for special chars: {+}, {^}, {%}, {~}, {(}, {)}, {{}, {}}
        if (text.StartsWith('{') && text.EndsWith('}') && text.Length == 3)
        {
            char c = text[1];
            return KeyStroke(c.ToString());
        }

        // Plain text keystroke
        string escaped = text.Replace("\\", "\\\\").Replace("\"", "\\\"");
        return $"tell application \"System Events\" to keystroke \"{escaped}\"";
    }

    private static string KeyStroke(string character, string? modifiers = null)
    {
        string escaped = character.Replace("\\", "\\\\").Replace("\"", "\\\"");
        if (modifiers != null)
            return $"tell application \"System Events\" to keystroke \"{escaped}\" using {{{modifiers}}}";
        return $"tell application \"System Events\" to keystroke \"{escaped}\"";
    }

    private static string KeyCode(string code, string? modifiers = null)
    {
        if (modifiers != null)
            return $"tell application \"System Events\" to key code {code} using {{{modifiers}}}";
        return $"tell application \"System Events\" to key code {code}";
    }

    private static void RunAppleScript(string script)
    {
        try
        {
            using var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.ArgumentList.Add("-e");
            process.StartInfo.ArgumentList.Add(script);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;
            process.Start();
            process.WaitForExit(5000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"AppleScript error: {ex.Message}");
        }
    }

    private static string? RunAppleScriptCapture(string script)
    {
        try
        {
            using var process = new Process();
            process.StartInfo.FileName = "osascript";
            process.StartInfo.ArgumentList.Add("-e");
            process.StartInfo.ArgumentList.Add(script);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.CreateNoWindow = true;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit(5000);
            return output;
        }
        catch
        {
            return null;
        }
    }
}
