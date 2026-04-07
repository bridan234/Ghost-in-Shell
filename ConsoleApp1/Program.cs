using ConsoleApp1;
using ConsoleApp1.Platform;

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     GHOST-IN-SHELL - Security Testing Tool                  ║");
Console.WriteLine("║     Testing Employee Monitoring Detection Systems           ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// Load configuration
var config = ToonTown.OpenTheToonGate();

// Check platform accessibility
var testInput = PlatformFactory.CreateInput();
if (!testInput.CheckAccessibility())
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("⚠ WARNING: Accessibility permissions are not granted.");
    Console.WriteLine("  macOS: System Settings → Privacy & Security → Accessibility");
    Console.WriteLine("  Linux: Ensure xdotool is installed (sudo apt install xdotool)");
    Console.WriteLine("  Input simulation may not work correctly.");
    Console.ResetColor();
    Console.Write("Continue anyway? (y/n): ");
    if (Console.ReadKey().Key != ConsoleKey.Y)
    {
        Console.WriteLine("\nExiting.");
        return;
    }
    Console.WriteLine();
}
Console.WriteLine();

// Display available profiles
Console.WriteLine("Available Developer Profiles:");
Console.WriteLine("─────────────────────────────────────────────────────────────");

var profiles = PowerRanger.AssembleTheTeam();
for (int i = 0; i < profiles.Length; i++)
{
    var profile = profiles[i];
    Console.WriteLine($"{i + 1}. {profile.RangerName} (Morphin Level: {profile.MorphinLevel}/10)");
    Console.WriteLine($"   {profile.MissionBrief}");
    Console.WriteLine();
}

Console.WriteLine("─────────────────────────────────────────────────────────────");
Console.Write("Select profile (1-6) or press Enter for default: ");

var input = Console.ReadLine();
PowerRanger selectedProfile;

if (int.TryParse(input, out int selection) && selection >= 1 && selection <= profiles.Length)
{
    selectedProfile = profiles[selection - 1];
}
else
{
    selectedProfile = PowerRanger.WhiteRanger();
}

Console.WriteLine();
Console.WriteLine($"Selected: {selectedProfile.RangerName}");
Console.WriteLine($"Morphin Level: {selectedProfile.MorphinLevel}/10");
Console.WriteLine($"Mission Brief: {selectedProfile.MissionBrief}");
Console.WriteLine();
Console.WriteLine("Starting in 3 seconds...");
System.Threading.Thread.Sleep(3000);
Console.Clear();

// Ask for duration in minutes
Console.Write($"Enter duration in minutes (default: {config.ShowtimeMinutes}): ");
var minutesStr = Console.ReadLine();
int durationMinutes;
if (!int.TryParse(minutesStr, out durationMinutes) || durationMinutes <= 0)
{
    durationMinutes = config.ShowtimeMinutes;
    Console.WriteLine($"Using default: {durationMinutes} minutes.");
}

// Setup graceful shutdown
using var cts = new System.Threading.CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
    Console.WriteLine("\nShutdown signal received. Finishing current action...");
};

// Run the simulation with profile, config, and cancellation support
new ScoobyDoo(selectedProfile, config, cts.Token).SolveTheMystery(durationMinutes);
