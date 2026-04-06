using System;
using System.Threading;
using ConsoleApp1.Platform;

namespace ConsoleApp1;

/// <summary>
/// Advanced behavioral patterns that make activity simulation more realistic.
/// These patterns are key differentiators between bots and humans.
/// </summary>
public sealed class BehaviorSimulator
{
    private readonly DeveloperProfile _profile;
    private readonly IPlatformInput _input;
    private DateTime _lastMajorActivity = DateTime.Now;
    private int _consecutiveTypingCycles = 0;
    private double _currentFatigueLevel = 0.0; // 0.0 = fresh, 1.0 = exhausted

    public BehaviorSimulator(DeveloperProfile profile, IPlatformInput input)
    {
        _profile = profile;
        _input = input;
    }

    /// <summary>
    /// Simulates "thinking time" - pauses where the developer is planning, reading, or problem-solving.
    /// This is CRITICAL - bots often skip this, making them easy to detect.
    /// </summary>
    public void SimulateThinkingTime()
    {
        if (Random.Shared.NextDouble() > _profile.ThinkingPauseProbability)
            return;

        int duration = Random.Shared.Next(_profile.MinThinkingPauseMs, _profile.MaxThinkingPauseMs);
        Console.WriteLine($"[Thinking pause] Simulating thought/planning for {duration / 1000} seconds...");

        // During thinking time, occasionally move mouse slightly (reading screen)
        int elapsed = 0;
        int checkInterval = 5000; // Check every 5 seconds

        while (elapsed < duration)
        {
            int sleepTime = Math.Min(checkInterval, duration - elapsed);
            Thread.Sleep(sleepTime);
            elapsed += sleepTime;

            // Occasionally small mouse movement (eyes following text on screen)
            if (Random.Shared.NextDouble() < 0.4)
            {
                // Tiny movement - simulating eye tracking
                Console.WriteLine("  [Small mouse adjustment while reading]");
            }
        }

        _lastMajorActivity = DateTime.Now;
        Console.WriteLine("[Thinking pause complete]");
    }

    /// <summary>
    /// Simulates burst typing - developers type in bursts, not steadily.
    /// Real pattern: Type fast → pause → type fast → pause
    /// </summary>
    public bool ShouldPauseInBurst(int charsTypedInBurst)
    {
        // Pause between bursts
        if (charsTypedInBurst >= _profile.MaxBurstTypingLength)
        {
            return true;
        }

        // Random chance to pause even mid-burst (thinking about next word)
        return Random.Shared.NextDouble() < 0.15; // 15% chance
    }

    /// <summary>
    /// Gets the pause duration between typing bursts.
    /// </summary>
    public int GetBurstPauseDuration()
    {
        // Micro-pause between bursts (thinking about next phrase)
        return Random.Shared.Next(300, 2000);
    }

    /// <summary>
    /// Simulates fatigue - typing gets slower over time, more errors.
    /// This is advanced: most bots don't simulate getting tired!
    /// </summary>
    public void UpdateFatigueLevel()
    {
        _consecutiveTypingCycles++;

        // Fatigue builds up over time
        if (_consecutiveTypingCycles > 10)
        {
            _currentFatigueLevel = Math.Min(1.0, _currentFatigueLevel + 0.05);
            Console.WriteLine($"[Fatigue level: {_currentFatigueLevel:P0}] - slowing down...");
        }

        // Fatigue resets after thinking break
        TimeSpan timeSinceBreak = DateTime.Now - _lastMajorActivity;
        if (timeSinceBreak.TotalMinutes > 2)
        {
            _currentFatigueLevel = Math.Max(0.0, _currentFatigueLevel - 0.1);
            _consecutiveTypingCycles = 0;
        }
    }

    /// <summary>
    /// Gets adjusted typing delay accounting for fatigue and circadian rhythm.
    /// </summary>
    public int GetRealisticTypingDelay()
    {
        int baseDelay = _profile.GetAdjustedTypingDelay(DateTime.Now);

        // Apply fatigue multiplier
        double fatigueMultiplier = 1.0 + (_currentFatigueLevel * 0.5); // Up to 50% slower when tired

        return (int)(baseDelay * fatigueMultiplier);
    }

    /// <summary>
    /// Determines if developer should take a break (simulate away from keyboard).
    /// Real developers take bathroom breaks, coffee breaks, meetings.
    /// </summary>
    public bool ShouldTakeBreak()
    {
        TimeSpan timeSinceLastBreak = DateTime.Now - _lastMajorActivity;

        // After 30-90 minutes of activity, likely to take a break
        if (timeSinceLastBreak.TotalMinutes > Random.Shared.Next(30, 90))
        {
            return Random.Shared.NextDouble() < 0.3; // 30% chance
        }

        return false;
    }

    /// <summary>
    /// Simulates a break - no activity for several minutes.
    /// </summary>
    public void SimulateBreak()
    {
        int breakDuration = Random.Shared.Next(120000, 900000); // 2-15 minutes
        Console.WriteLine($"[BREAK TIME] Simulating break for {breakDuration / 60000} minutes (coffee, bathroom, etc.)");
        Console.WriteLine("  No activity during this time...");

        Thread.Sleep(breakDuration);

        _lastMajorActivity = DateTime.Now;
        _currentFatigueLevel = Math.Max(0.0, _currentFatigueLevel - 0.3); // Refreshed
        _consecutiveTypingCycles = 0;
        Console.WriteLine("[BREAK COMPLETE] Resuming work...");
    }

    /// <summary>
    /// Simulates autocomplete usage - real developers use IDE autocomplete heavily.
    /// Pattern: Type a few characters, pause, press Tab/Enter
    /// </summary>
    [STAThread]
    public bool SimulateAutocomplete(ref int charsToSkip)
    {
        if (Random.Shared.NextDouble() > _profile.UseAutocompleteRate)
            return false;

        Console.WriteLine("  [Using autocomplete]");

        // Pause briefly (autocomplete menu appeared)
        Thread.Sleep(Random.Shared.Next(200, 800));

        // Press Tab or Enter to accept suggestion
        _input.SendKeys(Random.Shared.Next(2) == 0 ? "{TAB}" : "{ENTER}");

        // Skip typing several characters that autocomplete filled in
        charsToSkip = Random.Shared.Next(5, 20);

        Thread.Sleep(Random.Shared.Next(100, 400));
        return true;
    }

    /// <summary>
    /// Simulates looking up documentation - switch to browser, read, come back.
    /// Real developers do this constantly. Bots don't.
    /// </summary>
    public void SimulateLookupDocumentation()
    {
        if (Random.Shared.NextDouble() > 0.15) // 15% chance per cycle
            return;

        Console.WriteLine("[Lookup] Simulating documentation lookup (Alt+Tab to browser)...");

        // Alt+Tab to switch window (to browser)
        _input.SendKeys("%{TAB}"); // Alt+Tab
        Thread.Sleep(Random.Shared.Next(500, 1500));

        // Read documentation for a while
        int readTime = Random.Shared.Next(10000, 60000); // 10-60 seconds
        Console.WriteLine($"  Reading docs/Stack Overflow for {readTime / 1000} seconds...");
        Thread.Sleep(readTime);

        // Alt+Tab back to IDE
        _input.SendKeys("%{TAB}");
        Thread.Sleep(Random.Shared.Next(300, 1000));
        Console.WriteLine("  [Back to coding]");
    }

    /// <summary>
    /// Simulates error correction pattern - backspace multiple times, retype.
    /// This is different from typo correction - this is fixing logic errors.
    /// </summary>
    [STAThread]
    public void SimulateErrorCorrection()
    {
        if (Random.Shared.NextDouble() > 0.10) // 10% chance
            return;

        Console.WriteLine("  [Fixing mistake] Realized error, deleting and retyping...");

        int deleteCount = Random.Shared.Next(3, 15);
        for (int i = 0; i < deleteCount; i++)
        {
            _input.SendKeys("{BACKSPACE}");
            Thread.Sleep(Random.Shared.Next(50, 200));
        }

        // Pause to think about correct approach
        Thread.Sleep(Random.Shared.Next(1000, 3000));
    }

    /// <summary>
    /// Simulates navigation patterns - developers move around code frequently.
    /// Ctrl+G (go to line), Ctrl+T (go to file), F12 (go to definition), etc.
    /// </summary>
    [STAThread]
    public void SimulateCodeNavigation()
    {
        if (Random.Shared.NextDouble() > 0.20) // 20% chance
            return;

        var navigationActions = new[]
        {
            ("{F12}", "Go to definition"),
            ("^t", "Go to file"),
            ("^g", "Go to line"),
            ("^-", "Navigate back"),
            ("+{F12}", "Go to implementation"),
            ("^{F12}", "Peek definition")
        };

        var (keys, description) = navigationActions[Random.Shared.Next(navigationActions.Length)];
        Console.WriteLine($"  [Navigation] {description}");

        _input.SendKeys(keys);
        Thread.Sleep(Random.Shared.Next(300, 1500));

        // Sometimes type a search term (for Ctrl+T)
        if (keys == "^t")
        {
            Thread.Sleep(Random.Shared.Next(500, 1500));
            _input.SendKeys("User"); // Type a search term
            Thread.Sleep(Random.Shared.Next(500, 2000));
            _input.SendKeys("{ENTER}");
        }

        // Read the code at the new location
        Thread.Sleep(Random.Shared.Next(2000, 5000));
    }

    /// <summary>
    /// Simulates testing/debugging cycle - write code, run it, see error, fix it.
    /// This is a complex behavior pattern that's very human.
    /// </summary>
    public void SimulateDebugCycle()
    {
        if (Random.Shared.NextDouble() > 0.08) // 8% chance
            return;

        Console.WriteLine("[Debug cycle] Starting debug/test cycle...");

        // Save file
        _input.SendKeys("^s");
        Thread.Sleep(Random.Shared.Next(300, 800));
        Console.WriteLine("  Saved file (Ctrl+S)");

        // Run/Build (F5 or Ctrl+F5)
        Thread.Sleep(Random.Shared.Next(1000, 3000));
        _input.SendKeys("{F5}");
        Console.WriteLine("  Running application (F5)");

        // Wait for build/run
        Thread.Sleep(Random.Shared.Next(5000, 15000));

        // See error, stop debugging
        Console.WriteLine("  Error occurred, stopping debugger...");
        _input.SendKeys("+{F5}"); // Shift+F5 (stop debugging)
        Thread.Sleep(Random.Shared.Next(1000, 3000));

        // Read error message
        Console.WriteLine("  Reading error message...");
        Thread.Sleep(Random.Shared.Next(3000, 10000));

        // Fix the error (go back to code)
        Console.WriteLine("  Going back to fix the error...");
    }

    /// <summary>
    /// Gets current fatigue level (0.0 - 1.0).
    /// </summary>
    public double GetFatigueLevel() => _currentFatigueLevel;

    /// <summary>
    /// Resets behavioral state (for testing).
    /// </summary>
    public void Reset()
    {
        _consecutiveTypingCycles = 0;
        _currentFatigueLevel = 0.0;
        _lastMajorActivity = DateTime.Now;
    }
}
