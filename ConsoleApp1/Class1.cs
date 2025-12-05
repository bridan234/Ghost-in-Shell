using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ConsoleApp1;

public partial class Class1
{
    // Import user32.dll to send mouse events
    [LibraryImport("user32.dll")]
    private static partial void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool GetCursorPos(out POINT lpPoint);

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool SetCursorPos(int x, int y);

    [LibraryImport("kernel32.dll")]
    private static partial IntPtr GetConsoleWindow();

    [LibraryImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetForegroundWindow();

    [LibraryImport("user32.dll", EntryPoint = "GetWindowTextW", StringMarshalling = StringMarshalling.Utf16)]
    private static partial int GetWindowText(IntPtr hWnd, Span<char> lpString, int nMaxCount);

    private const int SW_HIDE = 0;
    private const int SW_SHOW = 5;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    // Mouse event constants
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;
    private const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
    private const uint MOUSEEVENTF_RIGHTUP = 0x0010;
    private const uint MOUSEEVENTF_WHEEL = 0x0800;

    // Delay settings in milliseconds
    private const int MinMs = 2000;   // 2 seconds (very low)
    private const int MaxMs = 120000; // 120 seconds (very high)
    private const int MinClickDelayMs = 50;
    private const int MaxClickDelayMs = 600;
    private const int MinTypingDelayMs = 100;
    private const int MaxTypingDelayMs = 3000;
    private const int MinClickCount = 1;
    private const int MaxClickCount = 3;
    private const int MinMoveDistance = 10;   // Very short move
    private const int MaxMoveDistance = 1500; // Across screens
    private const int MinMovePauseMs = 500;
    private const int MaxMovePauseMs = 20000;

    [STAThread]
    public void RedLightGreenLight(int durationMinutes)
    {
        Console.WriteLine("Auto Mouse Clicker & Developer Typing Simulator Started.");
        Console.WriteLine("Enable Stealth Mode (Hide Console)? (y/n)");
        bool stealth = Console.ReadKey().Key == ConsoleKey.Y;
        Console.WriteLine();

        if (stealth)
        {
            Console.WriteLine("Hiding window in 3 seconds...");
            Thread.Sleep(3000);
            var handle = GetConsoleWindow();
            ShowWindow(handle, SW_HIDE);
        }

        Console.WriteLine("Press 'q' to quit (if visible).");
        Console.WriteLine($"Run duration: {durationMinutes} minute(s).");
        Console.WriteLine($"Random interval between {MinMs / 1000} and {MaxMs / 1000} seconds.");

        // Load code snippets from repository (supports JSON file or defaults)
        ReadOnlySpan<string> codeSnippets = CodeSnippetRepository.GetSnippets();
        Console.WriteLine($"Loaded {CodeSnippetRepository.Count} code snippets for typing simulation.");

            // Track end time
            var endTime = DateTime.UtcNow.AddMinutes(durationMinutes);

            // Main simulation loop (stops when duration elapses)
            while (DateTime.UtcNow < endTime)
            {
                // Check if the user pressed 'q' to quit
                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Q)
                {
                    Console.WriteLine("Quitting...");
                    break;
                }

                // Simulate random mouse movement
                HoneycombDalgona();

                // Randomly decide to scroll and read
                if (Random.Shared.NextDouble() < 0.4) // 40% chance
                {
                    ScrollAndRead();
                }

                // Randomly decide to select text
                if (Random.Shared.NextDouble() < 0.2) // 20% chance
                {
                    SelectText();
                }

                // Randomly decide to right click
                if (Random.Shared.NextDouble() < 0.1) // 10% chance
                {
                    RightClickContextMenu();
                }

                // Simulate a random group of mouse clicks
                TugOfWar();

                // Choose and simulate typing a random code snippet
                // ONLY if the active window looks like a code editor
                if (IsSafeToType())
                {
                    string snippet = codeSnippets[Random.Shared.Next(codeSnippets.Length)];
                    Console.WriteLine($"Simulating typing of the following snippet:\n{snippet}");
                    GlassBridge(snippet);
                }
                else
                {
                    Console.WriteLine("Active window is not a known editor. Skipping typing to avoid suspicion.");
                }

                // Wait a random interval before the next cycle with periodic quit checks
                int intervalMs = Random.Shared.Next(MinMs, MaxMs + 1);
                Console.WriteLine($"Waiting for {intervalMs / 1000} seconds before next action");

                int elapsed = 0;
                int checkInterval = 1000; // Check every second
                while (elapsed < intervalMs)
                {
                    // Add Micro-Jitter every few seconds to avoid "dead mouse" detection
                    if (Random.Shared.NextDouble() < 0.3) // 30% chance every second
                    {
                        PerformMicroJitter();
                    }

                    int sleepTime = Math.Min(checkInterval, intervalMs - elapsed);
                    Thread.Sleep(sleepTime);
                    elapsed += sleepTime;

                    // Stop if duration elapsed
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
            Console.WriteLine("Completed run duration. Exiting.");
        }

        private bool IsSafeToType()
        {
            IntPtr handle = GetForegroundWindow();
            if (handle == IntPtr.Zero) return false;

            Span<char> buffer = stackalloc char[256];
            int length = GetWindowText(handle, buffer, 256);

            if (length > 0)
            {
                string title = buffer.Slice(0, length).ToString().ToLower();
                // List of safe applications to type code into
                string[] safeApps = { "visual studio", "code", "notepad", "sublime", "atom", "vim", "powershell", "cmd", "terminal" };

                foreach (var app in safeApps)
                {
                    if (title.Contains(app)) return true;
                }
            }
            return false;
        }

        private void PerformMicroJitter()
        {
            if (GetCursorPos(out POINT currentPos))
            {
                // Move 1 pixel in a random direction and back, or just stay slightly offset
                int jitterX = Random.Shared.Next(-1, 2);
                int jitterY = Random.Shared.Next(-1, 2);
                if (jitterX != 0 || jitterY != 0)
                {
                    SetCursorPos(currentPos.X + jitterX, currentPos.Y + jitterY);
                }
            }
        }

        /// <summary>
        /// Moves the mouse cursor to a random position using a human-like Bezier curve.
        /// </summary>
        private void HoneycombDalgona()
        {
            try
            {
                // Get current cursor position
                if (!GetCursorPos(out POINT originalPos))
                {
                    Console.WriteLine("Failed to get cursor position");
                    return;
                }

                // Calculate random distance and direction
                int distance = Random.Shared.Next(MinMoveDistance, MaxMoveDistance + 1);
                double angle = Random.Shared.NextDouble() * 2 * Math.PI; // Random angle in radians
                int deltaX = (int)(distance * Math.Cos(angle));
                int deltaY = (int)(distance * Math.Sin(angle));

                int targetX = originalPos.X + deltaX;
                int targetY = originalPos.Y + deltaY;

                Console.WriteLine($"Moving mouse human-like from ({originalPos.X},{originalPos.Y}) to ({targetX},{targetY})");

                // Move to new position using Bezier curve
                MoveMouseSmoothly(originalPos, new POINT { X = targetX, Y = targetY });

                // Pause for random duration
                int pauseMs = Random.Shared.Next(MinMovePauseMs, MaxMovePauseMs + 1);
                Console.WriteLine($"Pausing for {pauseMs / 1000} seconds");
                Thread.Sleep(pauseMs);

                // Move back to NEAR original position (never exact pixel)
                int returnFuzzX = Random.Shared.Next(-5, 6);
                int returnFuzzY = Random.Shared.Next(-5, 6);
                POINT returnPos = new POINT { X = originalPos.X + returnFuzzX, Y = originalPos.Y + returnFuzzY };

                Console.WriteLine($"Moving mouse back to area ({returnPos.X},{returnPos.Y})");
                MoveMouseSmoothly(new POINT { X = targetX, Y = targetY }, returnPos);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mouse movement error: {ex.Message}");
            }
        }

        /// <summary>
        /// Simulates human-like mouse movement using a quadratic Bezier curve.
        /// </summary>
        private void MoveMouseSmoothly(POINT start, POINT end)
        {
            // Generate a random control point to create an arc
            // The control point is somewhere between start and end, but offset perpendicularly
            int midX = (start.X + end.X) / 2;
            int midY = (start.Y + end.Y) / 2;

            // Add randomness to the control point - "very high sometimes"
            // Random offset between 20 and 800 pixels for dramatic arcs
            int offset = Random.Shared.Next(20, 800);
            if (Random.Shared.Next(2) == 0) offset *= -1;

            // Sometimes add a secondary offset to X or Y to make it less perfect
            int skewX = Random.Shared.Next(-200, 201);
            int skewY = Random.Shared.Next(-200, 201);

            POINT control = new POINT { X = midX + offset + skewX, Y = midY + offset + skewY };

            // Number of steps depends on distance to keep speed somewhat consistent
            double distance = Math.Sqrt(Math.Pow(end.X - start.X, 2) + Math.Pow(end.Y - start.Y, 2));

            // Variable speed: sometimes fast, sometimes slow
            double speedFactor = Random.Shared.NextDouble() * 10 + 2; // 2 to 12
            int steps = (int)(distance / speedFactor);
            if (steps < 10) steps = 10;

            for (int i = 0; i <= steps; i++)
            {
                double t = (double)i / steps;

                // Quadratic Bezier formula: B(t) = (1-t)^2 * P0 + 2(1-t)t * P1 + t^2 * P2
                double u = 1 - t;
                double tt = t * t;
                double uu = u * u;

                int x = (int)(uu * start.X + 2 * u * t * control.X + tt * end.X);
                int y = (int)(uu * start.Y + 2 * u * t * control.Y + tt * end.Y);

                SetCursorPos(x, y);

                // Variable sleep to simulate acceleration/deceleration (faster in middle, slower at ends)
                // Simple bell curve approximation for delay
                int delay = 5 + (int)(10 * (Math.Pow(t - 0.5, 2) * 4));
                Thread.Sleep(delay);
            }
        }

        private void ScrollAndRead()
        {
            Console.WriteLine("Simulating scrolling and reading...");
            try
            {
                // Scroll down a few times
                int scrolls = Random.Shared.Next(2, 15); // More variable count
                for (int i = 0; i < scrolls; i++)
                {
                    // Variable scroll amount (standard is 120, but we can vary it)
                    // Some drivers support partial scrolls, but standard mouse_event uses multiples of 120 usually.
                    // However, we can simulate "fast" scrolling by doing multiple events or "slow" by doing 1.
                    // Let's stick to 120 but vary the sleep significantly.

                    uint scrollAmount = 120;
                    // Occasional "fast scroll" (double notch)
                    if (Random.Shared.NextDouble() < 0.2) scrollAmount = 240;

                    // Negative value scrolls down
                    mouse_event(MOUSEEVENTF_WHEEL, 0, 0, unchecked((uint)-(int)scrollAmount), 0);

                    // Random read time: sometimes quick scan (200ms), sometimes deep read (5s)
                    int readTime = Random.Shared.Next(200, 5000);
                    Thread.Sleep(readTime);
                }

                // Maybe scroll back up a bit
                if (Random.Shared.NextDouble() < 0.6)
                {
                    int upScrolls = Random.Shared.Next(1, 8);
                    for (int i = 0; i < upScrolls; i++)
                    {
                        mouse_event(MOUSEEVENTF_WHEEL, 0, 0, 120, 0);
                        Thread.Sleep(Random.Shared.Next(300, 2000));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Scroll error: {ex.Message}");
            }
        }

        private void SelectText()
        {
            Console.WriteLine("Simulating text selection...");
            try
            {
                if (!GetCursorPos(out POINT startPos)) return;

                // Mouse down
                mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                Thread.Sleep(Random.Shared.Next(100, 500));

                // Drag mouse to select
                // Variable length: sometimes just a word (30px), sometimes a whole line (600px)
                int dragX = Random.Shared.Next(30, 600);
                // Sometimes select backwards
                if (Random.Shared.NextDouble() < 0.3) dragX *= -1;

                int dragY = Random.Shared.Next(-5, 5); // Mostly horizontal selection

                POINT endPos = new POINT { X = startPos.X + dragX, Y = startPos.Y + dragY };
                MoveMouseSmoothly(startPos, endPos);

                // Mouse up
                mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                Thread.Sleep(Random.Shared.Next(500, 3000)); // Pause after selecting

                // Click to deselect (sometimes)
                if (Random.Shared.NextDouble() < 0.8)
                {
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                    mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Selection error: {ex.Message}");
            }
        }

        private void RightClickContextMenu()
        {
            Console.WriteLine("Simulating right-click context menu...");
            try
            {
                mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
                mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);

                // Pause to "look" at the menu - sometimes brief, sometimes long
                Thread.Sleep(Random.Shared.Next(500, 5000));

                // Dismiss by clicking slightly away or hitting ESC
                // Let's click slightly away
                if (GetCursorPos(out POINT pos))
                {
                    SetCursorPos(pos.X - 20, pos.Y - 20);
                    Thread.Sleep(Random.Shared.Next(200, 800));
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                    mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Right click error: {ex.Message}");
            }
        }

        /// <summary>
        /// Simulates a random number of mouse clicks (between 1 and 3) with short delays between clicks.
        /// </summary>
        private void TugOfWar()
        {
            int clickCount = Random.Shared.Next(MinClickCount, MaxClickCount + 1);
            Console.WriteLine($"Performing {clickCount} mouse click(s)");

            try
            {
                for (int i = 0; i < clickCount; i++)
                {
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                    mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);

                    // If there are additional clicks, wait a short random interval between them.
                    if (i < clickCount - 1)
                    {
                        Thread.Sleep(Random.Shared.Next(MinClickDelayMs, MaxClickDelayMs));
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Mouse click error: {ex.Message}");
            }
        }

        /// <summary>
        /// Simulates typing by sending keystrokes for each character in the provided text with random delays.
        /// Includes simulated typos and corrections.
        /// </summary>
        /// <param name="text">The text to simulate typing.</param>
        [STAThread]
        private void GlassBridge(string text)
        {
            // Common typo map (nearby keys on QWERTY)
            var typoMap = new System.Collections.Generic.Dictionary<char, string>
            {
                {'a', "s"}, {'s', "a"}, {'d', "f"}, {'f', "g"}, {'j', "k"}, {'k', "l"},
                {'i', "o"}, {'o', "p"}, {'n', "m"}, {'m', "n"}, {'.', ","}, {',', "."}
            };

            foreach (char c in text)
            {
                // 3% chance to make a typo
                if (Random.Shared.NextDouble() < 0.03 && typoMap.ContainsKey(char.ToLower(c)))
                {
                    string wrongKey = typoMap[char.ToLower(c)];
                    SendKeys.SendWait(wrongKey);
                    Thread.Sleep(Random.Shared.Next(100, 300)); // Realize mistake
                    SendKeys.SendWait("{BACKSPACE}");
                    Thread.Sleep(Random.Shared.Next(100, 300)); // Prepare to correct
                }

                // Escape characters that have special meaning in SendKeys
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

                // Send the key and wait for it to process
                SendKeys.SendWait(keyToSend);

                // Random delay between keystrokes to mimic human typing
                // Humans are faster at typing common sequences, slower at symbols
                int baseDelay = Random.Shared.Next(MinTypingDelayMs, MaxTypingDelayMs);
                if (char.IsLetterOrDigit(c))
                    baseDelay = (int)(baseDelay * 0.7); // Faster for letters

                Thread.Sleep(baseDelay);
            }
        }
    }

