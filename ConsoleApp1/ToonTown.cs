using System;
using System.IO;
using System.Text.Json;

namespace ConsoleApp1;

public sealed class ToonTown
{
    public int ShowtimeMinutes { get; set; } = 15;
    public int MinGagInterval { get; set; } = 2000;
    public int MaxGagInterval { get; set; } = 120000;
    public int MinSlapDelay { get; set; } = 50;
    public int MaxSlapDelay { get; set; } = 600;
    public int MinSlaps { get; set; } = 1;
    public int MaxSlaps { get; set; } = 3;
    public int MinToonWalk { get; set; } = 10;
    public int MaxToonWalk { get; set; } = 1500;
    public int MinDaydream { get; set; } = 500;
    public int MaxDaydream { get; set; } = 20000;

    public string[] ToonFriendlyApps { get; set; } =
    [
        "visual studio", "code", "notepad", "sublime", "atom", "vim",
        "powershell", "cmd", "terminal", "iterm", "warp", "alacritty",
        "kitty", "electron", "textedit", "bbedit", "nova", "xcode",
        "emacs", "nano"
    ];

    public static ToonTown OpenTheToonGate()
    {
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (File.Exists(path))
            {
                Console.WriteLine($"Loading config from: {path}");
                var json = File.ReadAllText(path);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("Simulation", out var simElement))
                {
                    var config = JsonSerializer.Deserialize<ToonTown>(simElement.GetRawText(), new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return config ?? new ToonTown();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to load config: {ex.Message}. Using defaults.");
        }
        return new ToonTown();
    }
}
