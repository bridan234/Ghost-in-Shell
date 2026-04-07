using System;
using System.Diagnostics;

namespace ConsoleApp1.Platform;

/// <summary>
/// Linux implementation using xdotool for mouse/keyboard simulation.
/// </summary>
public sealed class LinuxPlatformInput : IPlatformInput
{
    public bool GetCursorPos(out int x, out int y)
    {
        try
        {
            var output = RunCommand("xdotool", "getmouselocation --shell");
            if (output != null)
            {
                x = 0; y = 0;
                foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
                {
                    if (line.StartsWith("X=")) x = int.Parse(line[2..]);
                    else if (line.StartsWith("Y=")) y = int.Parse(line[2..]);
                }
                return true;
            }
        }
        catch { }
        x = 0; y = 0;
        return false;
    }

    public void SetCursorPos(int x, int y)
    {
        RunCommand("xdotool", $"mousemove {x} {y}");
    }

    public void MouseLeftDown()
    {
        RunCommand("xdotool", "mousedown 1");
    }

    public void MouseLeftUp()
    {
        RunCommand("xdotool", "mouseup 1");
    }

    public void MouseRightDown()
    {
        RunCommand("xdotool", "mousedown 3");
    }

    public void MouseRightUp()
    {
        RunCommand("xdotool", "mouseup 3");
    }

    public void MouseWheel(int amount)
    {
        // xdotool click 4 = scroll up, click 5 = scroll down
        int clicks = Math.Abs(amount / 120);
        if (clicks == 0) clicks = 1;
        int button = amount > 0 ? 4 : 5;
        for (int i = 0; i < clicks; i++)
            RunCommand("xdotool", $"click {button}");
    }

    public void SendKeys(string keys)
    {
        // Translate SendKeys-style strings to xdotool key commands
        string xdoKey = TranslateToXdotool(keys);
        if (!string.IsNullOrEmpty(xdoKey))
            RunCommand("xdotool", xdoKey);
    }

    public string GetForegroundWindowTitle()
    {
        try
        {
            var windowId = RunCommand("xdotool", "getactivewindow")?.Trim();
            if (!string.IsNullOrEmpty(windowId))
            {
                return RunCommand("xdotool", $"getwindowname {windowId}")?.Trim() ?? string.Empty;
            }
        }
        catch { }
        return string.Empty;
    }

    public void HideConsoleWindow()
    {
        try
        {
            var windowId = RunCommand("xdotool", "getactivewindow")?.Trim();
            if (!string.IsNullOrEmpty(windowId))
                RunCommand("xdotool", $"windowminimize {windowId}");
        }
        catch { }
    }

    public void ShowConsoleWindow()
    {
        // Best effort - activate most recent terminal
        try
        {
            RunCommand("xdotool", "search --name Terminal windowactivate");
        }
        catch { }
    }

    public bool CheckAccessibility()
    {
        return RunCommand("which", "xdotool") != null;
    }

    private static string TranslateToXdotool(string sendKeysStr)
    {
        if (string.IsNullOrEmpty(sendKeysStr))
            return string.Empty;

        return sendKeysStr switch
        {
            "^c" => "key ctrl+c",
            "^v" => "key ctrl+v",
            "^x" => "key ctrl+x",
            "^z" => "key ctrl+z",
            "^y" => "key ctrl+y",
            "^s" => "key ctrl+s",
            "^f" => "key ctrl+f",
            "^d" => "key ctrl+d",
            "^t" => "key ctrl+t",
            "^g" => "key ctrl+g",
            "^-" => "key ctrl+minus",
            "^{SPACE}" => "key ctrl+space",
            "^k^d" => "key ctrl+k ctrl+d",
            "^k^c" => "key ctrl+k ctrl+c",
            "^{F5}" => "key ctrl+F5",
            "%{TAB}" => "key alt+Tab",
            "+{END}" => "key shift+End",
            "+{F12}" => "key shift+F12",
            "^{F12}" => "key ctrl+F12",
            "{F5}" => "key F5",
            "{F12}" => "key F12",
            "{ENTER}" => "key Return",
            "{TAB}" => "key Tab",
            "{BACKSPACE}" => "key BackSpace",
            "{ESC}" => "key Escape",
            "{HOME}" => "key Home",
            "{END}" => "key End",
            "{LEFT}" => "key Left",
            "{RIGHT}" => "key Right",
            _ => TranslatePlainText(sendKeysStr)
        };
    }

    private static string TranslatePlainText(string text)
    {
        if (text.StartsWith('{') && text.EndsWith('}') && text.Length == 3)
        {
            return $"type -- \"{text[1]}\"";
        }
        string escaped = text.Replace("\\", "\\\\").Replace("\"", "\\\"");
        return $"type -- \"{escaped}\"";
    }

    private static string? RunCommand(string command, string args)
    {
        try
        {
            using var process = new Process();
            process.StartInfo.FileName = command;
            process.StartInfo.Arguments = args;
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
