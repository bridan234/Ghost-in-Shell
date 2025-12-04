using System;

namespace ConsoleApp1;

/// <summary>
/// Represents different developer behavior profiles for testing detection algorithms.
/// Each profile has unique characteristics that your monitoring system should recognize.
/// </summary>
public sealed class DeveloperProfile
{
    public string Name { get; init; } = "Default";
    public string Description { get; init; } = string.Empty;

    // Typing characteristics
    public int MinTypingDelayMs { get; init; } = 100;
    public int MaxTypingDelayMs { get; init; } = 300;
    public double TypoRate { get; init; } = 0.03; // 3%
    public double BackspaceRate { get; init; } = 0.05; // 5% - delete without typo

    // Activity patterns
    public int MinActivityIntervalMs { get; init; } = 5000;
    public int MaxActivityIntervalMs { get; init; } = 120000;
    public double ThinkingPauseProbability { get; init; } = 0.15; // 15% chance of long pause
    public int MinThinkingPauseMs { get; init; } = 10000; // 10 seconds
    public int MaxThinkingPauseMs { get; init; } = 180000; // 3 minutes

    // Mouse behavior
    public int MinMouseMoveDistance { get; init; } = 50;
    public int MaxMouseMoveDistance { get; init; } = 800;
    public double MicroJitterProbability { get; init; } = 0.3;

    // Interaction patterns
    public double CopyPasteProbability { get; init; } = 0.25; // 25% chance per cycle
    public double ScrollProbability { get; init; } = 0.4;
    public double RightClickProbability { get; init; } = 0.1;
    public double SelectTextProbability { get; init; } = 0.2;

    // Work patterns
    public double CodeToDebugRatio { get; init; } = 0.7; // 70% coding, 30% debugging
    public double UseAutocompleteRate { get; init; } = 0.4; // 40% use of autocomplete
    public int MinBurstTypingLength { get; init; } = 5; // Type 5-20 chars fast, then pause
    public int MaxBurstTypingLength { get; init; } = 20;

    // Circadian rhythm (energy levels by hour of day)
    public bool UseCircadianRhythm { get; init; } = true;

    // Detection difficulty score (1-10, 10 = hardest to detect as bot)
    public int SophisticationLevel { get; init; } = 5;

    // Predefined profiles for testing

    /// <summary>
    /// Obvious bot - should be easily detected. Use this to test if your product catches obvious cases.
    /// </summary>
    public static DeveloperProfile ObviousBot() => new()
    {
        Name = "Obvious Bot",
        Description = "Mechanical patterns, no typos, perfect timing - should be flagged immediately",
        MinTypingDelayMs = 50,
        MaxTypingDelayMs = 100,
        TypoRate = 0.0, // No typos - red flag!
        BackspaceRate = 0.0,
        MinActivityIntervalMs = 1000,
        MaxActivityIntervalMs = 3000,
        ThinkingPauseProbability = 0.0, // Never pauses to think - red flag!
        CopyPasteProbability = 0.0, // Never copy-pastes - unrealistic!
        ScrollProbability = 0.1, // Minimal reading
        UseCircadianRhythm = false,
        SophisticationLevel = 1
    };

    /// <summary>
    /// Junior developer - lots of mistakes, slower typing, frequent searches.
    /// </summary>
    public static DeveloperProfile JuniorDeveloper() => new()
    {
        Name = "Junior Developer",
        Description = "Learning, makes mistakes, slower, copies from Stack Overflow frequently",
        MinTypingDelayMs = 150,
        MaxTypingDelayMs = 500,
        TypoRate = 0.08, // 8% - still learning to type
        BackspaceRate = 0.12, // Lots of corrections
        MinActivityIntervalMs = 3000,
        MaxActivityIntervalMs = 180000, // Long pauses to read docs
        ThinkingPauseProbability = 0.35, // Pauses often to think
        MinThinkingPauseMs = 15000,
        MaxThinkingPauseMs = 300000, // 5 min - reading documentation
        CopyPasteProbability = 0.6, // Copies from Stack Overflow A LOT
        ScrollProbability = 0.7, // Reads a lot
        UseAutocompleteRate = 0.3, // Still learning IDE shortcuts
        UseCircadianRhythm = true,
        SophisticationLevel = 7 // Realistic, harder to detect
    };

    /// <summary>
    /// Senior developer - fast, efficient, minimal mistakes, uses shortcuts.
    /// </summary>
    public static DeveloperProfile SeniorDeveloper() => new()
    {
        Name = "Senior Developer",
        Description = "Experienced, fast typing, efficient, uses keyboard shortcuts heavily",
        MinTypingDelayMs = 80,
        MaxTypingDelayMs = 200,
        TypoRate = 0.04, // 4% - fast but accurate
        BackspaceRate = 0.06,
        MinActivityIntervalMs = 2000,
        MaxActivityIntervalMs = 90000,
        ThinkingPauseProbability = 0.20, // Pauses to plan architecture
        MinThinkingPauseMs = 5000,
        MaxThinkingPauseMs = 120000,
        CopyPasteProbability = 0.35, // Reuses own code patterns
        ScrollProbability = 0.5,
        UseAutocompleteRate = 0.7, // Heavy IDE usage
        MinBurstTypingLength = 10,
        MaxBurstTypingLength = 40, // Can type longer bursts
        UseCircadianRhythm = true,
        SophisticationLevel = 8
    };

    /// <summary>
    /// Stressed developer - irregular patterns, multitasking, context switching.
    /// </summary>
    public static DeveloperProfile StressedDeveloper() => new()
    {
        Name = "Stressed Developer",
        Description = "Under pressure, multitasking, irregular patterns, frequent interruptions",
        MinTypingDelayMs = 100,
        MaxTypingDelayMs = 600, // Highly variable
        TypoRate = 0.10, // 10% - stressed, making mistakes
        BackspaceRate = 0.15,
        MinActivityIntervalMs = 500,
        MaxActivityIntervalMs = 60000, // Short bursts
        ThinkingPauseProbability = 0.40, // Frequent pauses (checking Slack, email)
        MinThinkingPauseMs = 2000,
        MaxThinkingPauseMs = 45000, // Shorter but frequent pauses
        CopyPasteProbability = 0.50, // Lots of copy-paste to move fast
        ScrollProbability = 0.3, // Skimming, not reading carefully
        RightClickProbability = 0.15,
        UseCircadianRhythm = true,
        SophisticationLevel = 9 // Very realistic, chaotic patterns
    };

    /// <summary>
    /// Night owl developer - works late, slower start, picks up speed.
    /// </summary>
    public static DeveloperProfile NightOwlDeveloper() => new()
    {
        Name = "Night Owl Developer",
        Description = "Works late hours, more active at night, slower during day",
        MinTypingDelayMs = 100,
        MaxTypingDelayMs = 300,
        TypoRate = 0.05,
        BackspaceRate = 0.07,
        MinActivityIntervalMs = 4000,
        MaxActivityIntervalMs = 150000,
        ThinkingPauseProbability = 0.25,
        CopyPasteProbability = 0.30,
        ScrollProbability = 0.45,
        UseCircadianRhythm = true, // Important - different energy curve
        SophisticationLevel = 8
    };

    /// <summary>
    /// Sophisticated bot - advanced evasion techniques, very hard to detect.
    /// This is what malicious actors might create. Your product must catch this!
    /// </summary>
    public static DeveloperProfile SophisticatedBot() => new()
    {
        Name = "Sophisticated Bot",
        Description = "Advanced evasion: variable patterns, simulated fatigue, realistic errors",
        MinTypingDelayMs = 90,
        MaxTypingDelayMs = 400, // Variable
        TypoRate = 0.05, // Realistic typo rate
        BackspaceRate = 0.08,
        MinActivityIntervalMs = 3000,
        MaxActivityIntervalMs = 120000,
        ThinkingPauseProbability = 0.18,
        MinThinkingPauseMs = 8000,
        MaxThinkingPauseMs = 150000,
        CopyPasteProbability = 0.30,
        ScrollProbability = 0.45,
        SelectTextProbability = 0.25,
        UseAutocompleteRate = 0.5,
        UseCircadianRhythm = true, // Simulates fatigue!
        SophisticationLevel = 10 // Hardest to detect
    };

    /// <summary>
    /// Gets the energy multiplier based on current hour (simulates circadian rhythm).
    /// Returns 1.0 if circadian rhythm is disabled.
    /// </summary>
    public double GetEnergyMultiplier(DateTime currentTime)
    {
        if (!UseCircadianRhythm)
            return 1.0;

        int hour = currentTime.Hour;

        // Energy curve for typical developer
        // Low energy: 0-7 AM, peak: 10 AM - 4 PM, decline: 5-11 PM
        double energy = hour switch
        {
            >= 0 and < 6 => 0.3,   // Very low energy (if working late)
            >= 6 and < 9 => 0.6,   // Morning warmup
            >= 9 and < 12 => 1.0,  // Peak morning
            >= 12 and < 14 => 0.8, // Post-lunch dip
            >= 14 and < 17 => 0.9, // Afternoon peak
            >= 17 and < 20 => 0.7, // Winding down
            >= 20 and < 24 => 0.5, // Evening low
            _ => 0.5
        };

        // Night owl adjustment
        if (Name == "Night Owl Developer")
        {
            energy = hour switch
            {
                >= 0 and < 4 => 0.9,   // Peak at night!
                >= 4 and < 9 => 0.3,   // Very low morning
                >= 9 and < 14 => 0.5,  // Struggling
                >= 14 and < 18 => 0.7, // Getting better
                >= 18 and < 24 => 1.0, // Peak evening
                _ => 0.5
            };
        }

        return energy;
    }

    /// <summary>
    /// Adjusts typing delay based on current energy level.
    /// </summary>
    public int GetAdjustedTypingDelay(DateTime currentTime)
    {
        double energy = GetEnergyMultiplier(currentTime);
        int baseDelay = Random.Shared.Next(MinTypingDelayMs, MaxTypingDelayMs);

        // Lower energy = slower typing
        return (int)(baseDelay / energy);
    }

    /// <summary>
    /// Adjusts activity interval based on current energy level.
    /// </summary>
    public int GetAdjustedActivityInterval(DateTime currentTime)
    {
        double energy = GetEnergyMultiplier(currentTime);
        int baseInterval = Random.Shared.Next(MinActivityIntervalMs, MaxActivityIntervalMs);

        // Lower energy = longer pauses
        return (int)(baseInterval / energy);
    }

    /// <summary>
    /// Returns all available testing profiles.
    /// </summary>
    public static DeveloperProfile[] GetAllProfiles() => new[]
    {
        ObviousBot(),
        JuniorDeveloper(),
        SeniorDeveloper(),
        StressedDeveloper(),
        NightOwlDeveloper(),
        SophisticatedBot()
    };

    /// <summary>
    /// Gets a profile by name.
    /// </summary>
    public static DeveloperProfile? GetByName(string name)
    {
        return name.ToLower() switch
        {
            "obvious" or "bot" => ObviousBot(),
            "junior" => JuniorDeveloper(),
            "senior" => SeniorDeveloper(),
            "stressed" => StressedDeveloper(),
            "nightowl" or "night" => NightOwlDeveloper(),
            "sophisticated" or "advanced" => SophisticatedBot(),
            _ => null
        };
    }
}
