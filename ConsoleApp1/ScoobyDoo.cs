using System;
using System.Threading;
using ConsoleApp1.Platform;

namespace ConsoleApp1;

public class ScoobyDoo
{
    private readonly IPlatformInput _input;
    private readonly PowerRanger _profile;
    private readonly ToonTown _config;
    private readonly CancellationToken _ct;
    private readonly PinkPanther _behavior;
    private readonly BugsBunny _clipboard;

    public ScoobyDoo(PowerRanger profile, ToonTown config, CancellationToken ct)
    {
        _profile = profile;
        _config = config;
        _ct = ct;
        _input = PlatformFactory.CreateInput();
        _behavior = new PinkPanther(profile, _input, ct);
        _clipboard = new BugsBunny(profile, _input);
    }

    public void SolveTheMystery(int durationMinutes)
    {
        Console.WriteLine("Auto Mouse Clicker & Developer Typing Simulator Started.");
        Console.WriteLine("Enable Stealth Mode (Hide Console)? (y/n)");
        bool stealth = Console.ReadKey().Key == ConsoleKey.Y;
        Console.WriteLine();

        if (stealth)
        {
            Console.WriteLine("Hiding window in 3 seconds...");
            ScoobySnack(3000);
            _input.HideConsoleWindow();
        }

        Console.WriteLine("Press 'q' to quit (if visible).");
        Console.WriteLine($"Run duration: {durationMinutes} minute(s).");
        Console.WriteLine($"Random interval between {_config.MinGagInterval / 1000} and {_config.MaxGagInterval / 1000} seconds.");

        ReadOnlySpan<string> codeSnippets = DextersLab.GetExperiments();
        Console.WriteLine($"Loaded {DextersLab.ExperimentCount} code snippets for typing simulation.");

        var endTime = DateTime.UtcNow.AddMinutes(durationMinutes);

        while (DateTime.UtcNow < endTime && !_ct.IsCancellationRequested)
        {
            if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
            {
                Console.WriteLine("Quitting...");
                break;
            }

            _behavior.InspectorPonder();
            if (_ct.IsCancellationRequested) break;

            if (_behavior.NeedsDiamondPolish())
            {
                _behavior.PolishTheDiamond();
                if (_ct.IsCancellationRequested) break;
            }

            FollowTheClues();

            if (Random.Shared.NextDouble() < _profile.ScanHorizonChance)
            {
                ReadTheScrolls();
            }

            if (Random.Shared.NextDouble() < _profile.LockOnTargetChance)
            {
                GrabTheEvidence();
            }

            if (Random.Shared.NextDouble() < _profile.SummonWeaponChance)
            {
                UnmaskTheVillain();
            }

            SetTheTraps();

            if (IsInTheMysteryMachine())
            {
                _behavior.SneakThroughVents();
                _clipboard.ReachIntoTheBag();

                string snippet = codeSnippets[Random.Shared.Next(codeSnippets.Length)];
                Console.WriteLine($"Simulating typing of the following snippet:\n{snippet}");
                DecodeTheMessage(snippet);

                _behavior.CoverYourTracks();
            }
            else
            {
                Console.WriteLine("Active window is not a known editor. Skipping typing to avoid suspicion.");
            }

            _behavior.UpdateDisguise();

            _behavior.ConsultTheBlueprint();

            int intervalMs = _profile.GetMorphinInterval(DateTime.Now);
            intervalMs = Math.Clamp(intervalMs, _config.MinGagInterval, _config.MaxGagInterval);
            Console.WriteLine($"Waiting for {intervalMs / 1000} seconds before next action");

            int elapsed = 0;
            int checkInterval = 1000;
            while (elapsed < intervalMs && !_ct.IsCancellationRequested)
            {
                if (Random.Shared.NextDouble() < _profile.CombatStanceChance)
                {
                    ShaggyShake();
                }

                int sleepTime = Math.Min(checkInterval, intervalMs - elapsed);
                ScoobySnack(sleepTime);
                elapsed += sleepTime;

                if (DateTime.UtcNow >= endTime)
                {
                    Console.WriteLine("Run duration elapsed. Stopping.");
                    return;
                }

                if (!stealth && Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
                {
                    Console.WriteLine("Quitting...");
                    return;
                }
            }
        }
        Console.WriteLine(_ct.IsCancellationRequested ? "Shutdown complete." : "Completed run duration. Exiting.");
    }

    private void ScoobySnack(int ms)
    {
        _ct.WaitHandle.WaitOne(ms);
    }

    private bool IsInTheMysteryMachine()
    {
        string title = _input.GetForegroundWindowTitle().ToLower();
        if (string.IsNullOrEmpty(title)) return false;

        foreach (var app in _config.ToonFriendlyApps)
        {
            if (title.Contains(app)) return true;
        }
        return false;
    }

    private void ShaggyShake()
    {
        if (_input.GetCursorPos(out int curX, out int curY))
        {
            int jitterX = Random.Shared.Next(-1, 2);
            int jitterY = Random.Shared.Next(-1, 2);
            if (jitterX != 0 || jitterY != 0)
            {
                _input.SetCursorPos(curX + jitterX, curY + jitterY);
            }
        }
    }

    private void FollowTheClues()
    {
        try
        {
            if (!_input.GetCursorPos(out int origX, out int origY))
            {
                Console.WriteLine("Failed to get cursor position");
                return;
            }

            int distance = Random.Shared.Next(_config.MinToonWalk, _config.MaxToonWalk + 1);
            double angle = Random.Shared.NextDouble() * 2 * Math.PI;
            int deltaX = (int)(distance * Math.Cos(angle));
            int deltaY = (int)(distance * Math.Sin(angle));

            int targetX = origX + deltaX;
            int targetY = origY + deltaY;

            Console.WriteLine($"Moving mouse human-like from ({origX},{origY}) to ({targetX},{targetY})");

            ChaseTheGhost(origX, origY, targetX, targetY);

            int pauseMs = Random.Shared.Next(_config.MinDaydream, _config.MaxDaydream + 1);
            Console.WriteLine($"Pausing for {pauseMs / 1000} seconds");
            ScoobySnack(pauseMs);

            int returnFuzzX = Random.Shared.Next(-5, 6);
            int returnFuzzY = Random.Shared.Next(-5, 6);
            int returnX = origX + returnFuzzX;
            int returnY = origY + returnFuzzY;

            Console.WriteLine($"Moving mouse back to area ({returnX},{returnY})");
            ChaseTheGhost(targetX, targetY, returnX, returnY);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Mouse movement error: {ex.Message}");
        }
    }

    public static (int x, int y) ScoobySnackTrail(int startX, int startY, int controlX, int controlY, int endX, int endY, double t)
    {
        double u = 1 - t;
        double tt = t * t;
        double uu = u * u;
        int x = (int)(uu * startX + 2 * u * t * controlX + tt * endX);
        int y = (int)(uu * startY + 2 * u * t * controlY + tt * endY);
        return (x, y);
    }

    private void ChaseTheGhost(int startX, int startY, int endX, int endY)
    {
        int midX = (startX + endX) / 2;
        int midY = (startY + endY) / 2;

        int offset = Random.Shared.Next(20, 800);
        if (Random.Shared.Next(2) == 0) offset *= -1;

        int skewX = Random.Shared.Next(-200, 201);
        int skewY = Random.Shared.Next(-200, 201);

        int controlX = midX + offset + skewX;
        int controlY = midY + offset + skewY;

        double distance = Math.Sqrt(Math.Pow(endX - startX, 2) + Math.Pow(endY - startY, 2));

        double speedFactor = Random.Shared.NextDouble() * 10 + 2;
        int steps = (int)(distance / speedFactor);
        if (steps < 10) steps = 10;

        for (int i = 0; i <= steps; i++)
        {
            double t = (double)i / steps;
            var (x, y) = ScoobySnackTrail(startX, startY, controlX, controlY, endX, endY, t);
            _input.SetCursorPos(x, y);

            int delay = 5 + (int)(10 * (Math.Pow(t - 0.5, 2) * 4));
            Thread.Sleep(delay);
        }
    }

    private void ReadTheScrolls()
    {
        Console.WriteLine("Simulating scrolling and reading...");
        try
        {
            int scrolls = Random.Shared.Next(2, 15);
            for (int i = 0; i < scrolls; i++)
            {
                uint scrollAmount = 120;
                if (Random.Shared.NextDouble() < 0.2) scrollAmount = 240;

                _input.MouseWheel(-(int)scrollAmount);

                int readTime = Random.Shared.Next(200, 5000);
                ScoobySnack(readTime);
            }

            if (Random.Shared.NextDouble() < 0.6)
            {
                int upScrolls = Random.Shared.Next(1, 8);
                for (int i = 0; i < upScrolls; i++)
                {
                    _input.MouseWheel(120);
                    ScoobySnack(Random.Shared.Next(300, 2000));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Scroll error: {ex.Message}");
        }
    }

    private void GrabTheEvidence()
    {
        Console.WriteLine("Simulating text selection...");
        try
        {
            if (!_input.GetCursorPos(out int startX, out int startY)) return;

            _input.MouseLeftDown();
            ScoobySnack(Random.Shared.Next(100, 500));

            int dragX = Random.Shared.Next(30, 600);
            if (Random.Shared.NextDouble() < 0.3) dragX *= -1;

            int dragY = Random.Shared.Next(-5, 5);

            int endX = startX + dragX;
            int endY = startY + dragY;
            ChaseTheGhost(startX, startY, endX, endY);

            _input.MouseLeftUp();
            ScoobySnack(Random.Shared.Next(500, 3000));

            if (Random.Shared.NextDouble() < 0.8)
            {
                _input.MouseLeftDown();
                _input.MouseLeftUp();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Selection error: {ex.Message}");
        }
    }

    private void UnmaskTheVillain()
    {
        Console.WriteLine("Simulating right-click context menu...");
        try
        {
            _input.MouseRightDown();
            _input.MouseRightUp();

            ScoobySnack(Random.Shared.Next(500, 5000));

            if (_input.GetCursorPos(out int posX, out int posY))
            {
                _input.SetCursorPos(posX - 20, posY - 20);
                ScoobySnack(Random.Shared.Next(200, 800));
                _input.MouseLeftDown();
                _input.MouseLeftUp();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Right click error: {ex.Message}");
        }
    }

    private void SetTheTraps()
    {
        int clickCount = Random.Shared.Next(_config.MinSlaps, _config.MaxSlaps + 1);
        Console.WriteLine($"Performing {clickCount} mouse click(s)");

        try
        {
            for (int i = 0; i < clickCount; i++)
            {
                _input.MouseLeftDown();
                _input.MouseLeftUp();

                if (i < clickCount - 1)
                {
                    ScoobySnack(Random.Shared.Next(_config.MinSlapDelay, _config.MaxSlapDelay));
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Mouse click error: {ex.Message}");
        }
    }

    private void DecodeTheMessage(string text)
    {
        var typoMap = new System.Collections.Generic.Dictionary<char, string>
        {
            {'a', "s"}, {'s', "a"}, {'d', "f"}, {'f', "g"}, {'j', "k"}, {'k', "l"},
            {'i', "o"}, {'o', "p"}, {'n', "m"}, {'m', "n"}, {'.', ","}, {',', "."}
        };

        int charsInBurst = 0;
        int charsToSkip = 0;

        foreach (char c in text)
        {
            if (_ct.IsCancellationRequested) break;

            if (charsToSkip > 0) { charsToSkip--; continue; }

            charsInBurst++;
            if (_behavior.SneakPeek(charsInBurst))
            {
                ScoobySnack(_behavior.GetSneakDuration());
                charsInBurst = 0;
            }

            if (charsInBurst > 3 && _behavior.PickTheLock(ref charsToSkip))
            {
                charsInBurst = 0;
                continue;
            }

            if (Random.Shared.NextDouble() < _profile.FumbleRate && typoMap.ContainsKey(char.ToLower(c)))
            {
                string wrongKey = typoMap[char.ToLower(c)];
                _input.SendKeys(wrongKey);
                Thread.Sleep(Random.Shared.Next(100, 300));
                _input.SendKeys("{BACKSPACE}");
                Thread.Sleep(Random.Shared.Next(100, 300));
            }

            if (Random.Shared.NextDouble() < _profile.RetreatRate)
            {
                _input.SendKeys("{BACKSPACE}");
                Thread.Sleep(Random.Shared.Next(150, 400));
            }

            string keyToSend = c.ToString();
            switch (c)
            {
                case '+':
                case '^':
                case '%':
                case '~':
                case '(':
                case ')':
                    keyToSend = "{" + c + "}";
                    break;
                case '{':
                    keyToSend = "{{}";
                    break;
                case '}':
                    keyToSend = "{}}";
                    break;
                case '\n':
                    keyToSend = "{ENTER}";
                    break;
            }

            _input.SendKeys(keyToSend);

            int delay = _behavior.GetStealthDelay();
            if (char.IsLetterOrDigit(c))
                delay = (int)(delay * 0.7);

            Thread.Sleep(delay);
        }
    }
}
