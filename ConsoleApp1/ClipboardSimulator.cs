using System;
using System.Threading;
using ConsoleApp1.Platform;

namespace ConsoleApp1;

/// <summary>
/// Simulates realistic clipboard operations (copy-paste) that real developers do constantly.
/// This is a key differentiator - bots often don't simulate clipboard usage.
/// </summary>
public sealed class ClipboardSimulator
{
    private readonly DeveloperProfile _profile;
    private readonly IPlatformInput _input;

    public ClipboardSimulator(DeveloperProfile profile, IPlatformInput input)
    {
        _profile = profile;
        _input = input;
    }

    /// <summary>
    /// Simulates copying text: Select, Ctrl+C, pause to "think", then paste somewhere else.
    /// </summary>
    [STAThread]
    public void SimulateCopyPaste()
    {
        try
        {
            Console.WriteLine("Simulating copy-paste operation...");

            // Step 1: Select text (already done by SelectText in Class1, or do it here)
            Thread.Sleep(Random.Shared.Next(200, 800)); // Brief pause before copy

            // Step 2: Simulate Ctrl+C (copy)
            _input.SendKeys("^c"); // Ctrl+C
            Console.WriteLine("  Copied text to clipboard (Ctrl+C)");

            // Step 3: Pause - human reads what they copied or decides where to paste
            int thinkTime = Random.Shared.Next(500, 3000);
            Thread.Sleep(thinkTime);

            // Step 4: Simulate cursor movement to paste location
            // (This would be done by the mouse movement code)
            Thread.Sleep(Random.Shared.Next(300, 1000));

            // Step 5: Simulate Ctrl+V (paste)
            _input.SendKeys("^v"); // Ctrl+V
            Console.WriteLine("  Pasted text from clipboard (Ctrl+V)");

            // Step 6: Brief pause to review pasted content
            Thread.Sleep(Random.Shared.Next(500, 2000));

            // Sometimes edit the pasted content
            if (Random.Shared.NextDouble() < 0.4) // 40% chance
            {
                Thread.Sleep(Random.Shared.Next(300, 800));
                Console.WriteLine("  Making small edits to pasted content...");

                // Simulate a few edits (arrow keys, typing, backspace)
                SimulateMinorEdits();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Copy-paste error: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulates copying a line: Ctrl+Home (go to line start), Shift+End (select line), Ctrl+C.
    /// This is a common pattern developers use.
    /// </summary>
    [STAThread]
    public void SimulateCopyLine()
    {
        try
        {
            Console.WriteLine("Simulating copy line operation...");

            // Go to line start
            _input.SendKeys("{HOME}");
            Thread.Sleep(Random.Shared.Next(100, 300));

            // Select to end of line
            _input.SendKeys("+{END}"); // Shift+End
            Thread.Sleep(Random.Shared.Next(200, 500));

            // Copy
            _input.SendKeys("^c");
            Console.WriteLine("  Copied entire line");

            Thread.Sleep(Random.Shared.Next(500, 2000));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Copy line error: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulates cutting text: Select, Ctrl+X, move cursor, paste.
    /// </summary>
    [STAThread]
    public void SimulateCutPaste()
    {
        try
        {
            Console.WriteLine("Simulating cut-paste operation...");

            Thread.Sleep(Random.Shared.Next(200, 600));

            // Cut with Ctrl+X
            _input.SendKeys("^x");
            Console.WriteLine("  Cut text (Ctrl+X)");

            // Move to new location (simulated pause)
            Thread.Sleep(Random.Shared.Next(800, 2500));

            // Paste
            _input.SendKeys("^v");
            Console.WriteLine("  Pasted cut text (Ctrl+V)");

            Thread.Sleep(Random.Shared.Next(400, 1500));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cut-paste error: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulates duplicate line: Copy line, move down, paste.
    /// Very common developer action.
    /// </summary>
    [STAThread]
    public void SimulateDuplicateLine()
    {
        try
        {
            Console.WriteLine("Simulating duplicate line...");

            // Copy current line
            _input.SendKeys("^c");
            Thread.Sleep(Random.Shared.Next(150, 400));

            // Move to next line
            _input.SendKeys("{END}");
            Thread.Sleep(Random.Shared.Next(100, 300));
            _input.SendKeys("{ENTER}");
            Thread.Sleep(Random.Shared.Next(100, 300));

            // Paste
            _input.SendKeys("^v");
            Console.WriteLine("  Duplicated line");

            Thread.Sleep(Random.Shared.Next(300, 1000));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Duplicate line error: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulates Ctrl+Z (undo) - developers do this ALL the time when they change their mind.
    /// </summary>
    [STAThread]
    public void SimulateUndo()
    {
        try
        {
            Console.WriteLine("Simulating undo (Ctrl+Z)...");

            int undoCount = Random.Shared.Next(1, 4); // Undo 1-3 times
            for (int i = 0; i < undoCount; i++)
            {
                _input.SendKeys("^z");
                Console.WriteLine($"  Undo #{i + 1}");
                Thread.Sleep(Random.Shared.Next(300, 1200));
            }

            // Sometimes redo (Ctrl+Y or Ctrl+Shift+Z)
            if (Random.Shared.NextDouble() < 0.3)
            {
                Thread.Sleep(Random.Shared.Next(500, 1500));
                _input.SendKeys("^y"); // Ctrl+Y (redo)
                Console.WriteLine("  Redo (Ctrl+Y)");
                Thread.Sleep(Random.Shared.Next(300, 1000));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Undo error: {ex.Message}");
        }
    }

    /// <summary>
    /// Simulates common IDE shortcuts that real developers use constantly.
    /// </summary>
    [STAThread]
    public void SimulateIDEShortcuts()
    {
        try
        {
            var shortcuts = new[]
            {
                ("^s", "Save file (Ctrl+S)"),
                ("^f", "Find (Ctrl+F)"),
                ("{F5}", "Build/Run (F5)"),
                ("^{F5}", "Run without debugging (Ctrl+F5)"),
                ("^k^d", "Format document (Ctrl+K, Ctrl+D)"),
                ("^k^c", "Comment selection (Ctrl+K, Ctrl+C)"),
                ("{F12}", "Go to definition (F12)"),
                ("^-", "Navigate backwards (Ctrl+-)"),
                ("^{SPACE}", "Intellisense (Ctrl+Space)")
            };

            var (keys, description) = shortcuts[Random.Shared.Next(shortcuts.Length)];
            Console.WriteLine($"Simulating IDE shortcut: {description}");

            _input.SendKeys(keys);
            Thread.Sleep(Random.Shared.Next(500, 2000));

            // Sometimes close the dialog/panel that opened
            if (Random.Shared.NextDouble() < 0.5)
            {
                Thread.Sleep(Random.Shared.Next(1000, 3000));
                _input.SendKeys("{ESC}"); // Close dialog
                Console.WriteLine("  Closed dialog (ESC)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"IDE shortcut error: {ex.Message}");
        }
    }

    /// <summary>
    /// Performs a random clipboard operation based on developer profile.
    /// </summary>
    [STAThread]
    public void PerformRandomClipboardOperation()
    {
        if (Random.Shared.NextDouble() > _profile.CopyPasteProbability)
            return; // Don't perform operation

        var operation = Random.Shared.Next(7);
        switch (operation)
        {
            case 0:
                SimulateCopyPaste();
                break;
            case 1:
                SimulateCopyLine();
                break;
            case 2:
                SimulateCutPaste();
                break;
            case 3:
                SimulateDuplicateLine();
                break;
            case 4:
                SimulateUndo();
                break;
            case 5:
                SimulateIDEShortcuts();
                break;
            case 6:
                // Multi-cursor edit simulation (Ctrl+D in VS Code)
                if (Random.Shared.NextDouble() < 0.3)
                {
                    Console.WriteLine("Simulating multi-cursor edit (Ctrl+D)...");
                    _input.SendKeys("^d");
                    Thread.Sleep(Random.Shared.Next(300, 800));
                }
                break;
        }
    }

    /// <summary>
    /// Simulates minor edits after pasting: arrow keys, small changes, etc.
    /// </summary>
    [STAThread]
    private void SimulateMinorEdits()
    {
        int editCount = Random.Shared.Next(2, 6);
        for (int i = 0; i < editCount; i++)
        {
            var edit = Random.Shared.Next(5);
            switch (edit)
            {
                case 0:
                    _input.SendKeys("{LEFT}");
                    break;
                case 1:
                    _input.SendKeys("{RIGHT}");
                    break;
                case 2:
                    _input.SendKeys("{BACKSPACE}");
                    break;
                case 3:
                    _input.SendKeys("{DELETE}");
                    break;
                case 4:
                    _input.SendKeys("_"); // Add a character
                    break;
            }
            Thread.Sleep(Random.Shared.Next(100, 400));
        }
    }
}
