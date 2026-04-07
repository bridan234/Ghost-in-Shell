using System;
using System.Threading;
using ConsoleApp1.Platform;

namespace ConsoleApp1;

public sealed class PinkPanther
{
    private readonly PowerRanger _profile;
    private readonly IPlatformInput _input;
    private readonly CancellationToken _ct;
    private DateTime _lastHeist = DateTime.Now;
    private int _consecutiveCapers = 0;
    private double _disguiseWear = 0.0;
    private readonly object _caperLock = new();

    public PinkPanther(PowerRanger profile, IPlatformInput input, CancellationToken ct)
    {
        _profile = profile;
        _input = input;
        _ct = ct;
    }

    private void LieInWait(int ms)
    {
        _ct.WaitHandle.WaitOne(ms);
    }

    public void InspectorPonder()
    {
        if (Random.Shared.NextDouble() > _profile.RegroupChance)
            return;

        int duration = Random.Shared.Next(_profile.MinRegroupTime, _profile.MaxRegroupTime);
        Console.WriteLine($"[Thinking pause] Simulating thought/planning for {duration / 1000} seconds...");

        int elapsed = 0;
        int checkInterval = 5000;

        while (elapsed < duration && !_ct.IsCancellationRequested)
        {
            int sleepTime = Math.Min(checkInterval, duration - elapsed);
            LieInWait(sleepTime);
            elapsed += sleepTime;

            if (Random.Shared.NextDouble() < 0.4)
            {
                Console.WriteLine("  [Small mouse adjustment while reading]");
            }
        }

        _lastHeist = DateTime.Now;
        Console.WriteLine("[Thinking pause complete]");
    }

    public bool SneakPeek(int charsTypedInBurst)
    {
        if (charsTypedInBurst >= _profile.MaxPowerBurst)
        {
            return true;
        }
        return Random.Shared.NextDouble() < 0.15;
    }

    public int GetSneakDuration()
    {
        return Random.Shared.Next(300, 2000);
    }

    public void UpdateDisguise()
    {
        lock (_caperLock)
        {
            _consecutiveCapers++;

            if (_consecutiveCapers > 10)
            {
                _disguiseWear = Math.Min(1.0, _disguiseWear + 0.05);
                Console.WriteLine($"[Fatigue level: {_disguiseWear:P0}] - slowing down...");
            }

            TimeSpan timeSinceBreak = DateTime.Now - _lastHeist;
            if (timeSinceBreak.TotalMinutes > 2)
            {
                _disguiseWear = Math.Max(0.0, _disguiseWear - 0.1);
                _consecutiveCapers = 0;
            }
        }
    }

    public int GetStealthDelay()
    {
        int baseDelay = _profile.GetMorphinSpeed(DateTime.Now);

        double fatigueMultiplier;
        lock (_caperLock)
        {
            fatigueMultiplier = 1.0 + (_disguiseWear * 0.5);
        }

        return (int)(baseDelay * fatigueMultiplier);
    }

    public bool NeedsDiamondPolish()
    {
        TimeSpan timeSinceLastBreak = DateTime.Now - _lastHeist;

        if (timeSinceLastBreak.TotalMinutes > Random.Shared.Next(30, 90))
        {
            return Random.Shared.NextDouble() < 0.3;
        }

        return false;
    }

    public void PolishTheDiamond()
    {
        int breakDuration = Random.Shared.Next(120000, 900000);
        Console.WriteLine($"[BREAK TIME] Simulating break for {breakDuration / 60000} minutes (coffee, bathroom, etc.)");
        Console.WriteLine("  No activity during this time...");

        int elapsed = 0;
        int checkInterval = 5000;
        while (elapsed < breakDuration && !_ct.IsCancellationRequested)
        {
            int sleepTime = Math.Min(checkInterval, breakDuration - elapsed);
            LieInWait(sleepTime);
            elapsed += sleepTime;
        }

        lock (_caperLock)
        {
            _lastHeist = DateTime.Now;
            _disguiseWear = Math.Max(0.0, _disguiseWear - 0.3);
            _consecutiveCapers = 0;
        }
        Console.WriteLine("[BREAK COMPLETE] Resuming work...");
    }

    public bool PickTheLock(ref int charsToSkip)
    {
        if (Random.Shared.NextDouble() > _profile.ZordSyncRate)
            return false;

        Console.WriteLine("  [Using autocomplete]");

        Thread.Sleep(Random.Shared.Next(200, 800));

        _input.SendKeys(Random.Shared.Next(2) == 0 ? "{TAB}" : "{ENTER}");

        charsToSkip = Random.Shared.Next(5, 20);

        Thread.Sleep(Random.Shared.Next(100, 400));
        return true;
    }

    public void ConsultTheBlueprint()
    {
        if (Random.Shared.NextDouble() > 0.15)
            return;

        Console.WriteLine("[Lookup] Simulating documentation lookup (Alt+Tab to browser)...");

        _input.SendKeys("%{TAB}");
        Thread.Sleep(Random.Shared.Next(500, 1500));

        int readTime = Random.Shared.Next(10000, 60000);
        Console.WriteLine($"  Reading docs/Stack Overflow for {readTime / 1000} seconds...");
        LieInWait(readTime);

        _input.SendKeys("%{TAB}");
        Thread.Sleep(Random.Shared.Next(300, 1000));
        Console.WriteLine("  [Back to coding]");
    }

    public void CoverYourTracks()
    {
        if (Random.Shared.NextDouble() > 0.10)
            return;

        Console.WriteLine("  [Fixing mistake] Realized error, deleting and retyping...");

        int deleteCount = Random.Shared.Next(3, 15);
        for (int i = 0; i < deleteCount; i++)
        {
            _input.SendKeys("{BACKSPACE}");
            Thread.Sleep(Random.Shared.Next(50, 200));
        }

        Thread.Sleep(Random.Shared.Next(1000, 3000));
    }

    public void SneakThroughVents()
    {
        if (Random.Shared.NextDouble() > 0.20)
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

        if (keys == "^t")
        {
            Thread.Sleep(Random.Shared.Next(500, 1500));
            _input.SendKeys("User");
            Thread.Sleep(Random.Shared.Next(500, 2000));
            _input.SendKeys("{ENTER}");
        }

        Thread.Sleep(Random.Shared.Next(2000, 5000));
    }

    public void InvestigateTheScene()
    {
        if (Random.Shared.NextDouble() > 0.08)
            return;

        Console.WriteLine("[Debug cycle] Starting debug/test cycle...");

        _input.SendKeys("^s");
        Thread.Sleep(Random.Shared.Next(300, 800));
        Console.WriteLine("  Saved file (Ctrl+S)");

        Thread.Sleep(Random.Shared.Next(1000, 3000));
        _input.SendKeys("{F5}");
        Console.WriteLine("  Running application (F5)");

        LieInWait(Random.Shared.Next(5000, 15000));

        Console.WriteLine("  Error occurred, stopping debugger...");
        _input.SendKeys("+{F5}");
        Thread.Sleep(Random.Shared.Next(1000, 3000));

        Console.WriteLine("  Reading error message...");
        LieInWait(Random.Shared.Next(3000, 10000));

        Console.WriteLine("  Going back to fix the error...");
    }

    public double GetDisguiseWear()
    {
        lock (_caperLock)
        {
            return _disguiseWear;
        }
    }

    public void NewCaper()
    {
        lock (_caperLock)
        {
            _consecutiveCapers = 0;
            _disguiseWear = 0.0;
            _lastHeist = DateTime.Now;
        }
    }
}
