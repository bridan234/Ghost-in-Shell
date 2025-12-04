using ConsoleApp1;

Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
Console.WriteLine("║     GHOST-IN-SHELL - Security Testing Tool                  ║");
Console.WriteLine("║     Testing Employee Monitoring Detection Systems           ║");
Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
Console.WriteLine();

// Display available profiles
Console.WriteLine("Available Developer Profiles:");
Console.WriteLine("─────────────────────────────────────────────────────────────");

var profiles = DeveloperProfile.GetAllProfiles();
for (int i = 0; i < profiles.Length; i++)
{
    var profile = profiles[i];
    Console.WriteLine($"{i + 1}. {profile.Name} (Sophistication: {profile.SophisticationLevel}/10)");
    Console.WriteLine($"   {profile.Description}");
    Console.WriteLine();
}

Console.WriteLine("─────────────────────────────────────────────────────────────");
Console.Write("Select profile (1-6) or press Enter for default: ");

var input = Console.ReadLine();
DeveloperProfile selectedProfile;

if (int.TryParse(input, out int selection) && selection >= 1 && selection <= profiles.Length)
{
    selectedProfile = profiles[selection - 1];
}
else
{
    selectedProfile = DeveloperProfile.SophisticatedBot(); // Default to hardest
}

Console.WriteLine();
Console.WriteLine($"Selected: {selectedProfile.Name}");
Console.WriteLine($"Sophistication Level: {selectedProfile.SophisticationLevel}/10");
Console.WriteLine($"Description: {selectedProfile.Description}");
Console.WriteLine();
Console.WriteLine("Starting in 3 seconds...");
System.Threading.Thread.Sleep(3000);
Console.Clear();

// Run the simulation with the selected profile
new Class1().RedLightGreenLight();
