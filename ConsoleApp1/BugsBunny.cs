using System;
using System.Threading;
using ConsoleApp1.Platform;

namespace ConsoleApp1;

public sealed class BugsBunny
{
    private readonly PowerRanger _profile;
    private readonly IPlatformInput _input;

    public BugsBunny(PowerRanger profile, IPlatformInput input)
    {
        _profile = profile;
        _input = input;
    }

    public void PullFromTheHat()
    {
        try
        {
            Console.WriteLine("Simulating copy-paste operation...");

            Thread.Sleep(Random.Shared.Next(200, 800));

            _input.SendKeys("^c");
            Console.WriteLine("  Copied text to clipboard (Ctrl+C)");

            int thinkTime = Random.Shared.Next(500, 3000);
            Thread.Sleep(thinkTime);

            Thread.Sleep(Random.Shared.Next(300, 1000));

            _input.SendKeys("^v");
            Console.WriteLine("  Pasted text from clipboard (Ctrl+V)");

            Thread.Sleep(Random.Shared.Next(500, 2000));

            if (Random.Shared.NextDouble() < 0.4)
            {
                Thread.Sleep(Random.Shared.Next(300, 800));
                Console.WriteLine("  Making small edits to pasted content...");
                NibbleTheEdges();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Copy-paste error: {ex.Message}");
        }
    }

    public void StashTheCarrot()
    {
        try
        {
            Console.WriteLine("Simulating copy line operation...");

            _input.SendKeys("{HOME}");
            Thread.Sleep(Random.Shared.Next(100, 300));

            _input.SendKeys("+{END}");
            Thread.Sleep(Random.Shared.Next(200, 500));

            _input.SendKeys("^c");
            Console.WriteLine("  Copied entire line");

            Thread.Sleep(Random.Shared.Next(500, 2000));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Copy line error: {ex.Message}");
        }
    }

    public void DigATunnel()
    {
        try
        {
            Console.WriteLine("Simulating cut-paste operation...");

            Thread.Sleep(Random.Shared.Next(200, 600));

            _input.SendKeys("^x");
            Console.WriteLine("  Cut text (Ctrl+X)");

            Thread.Sleep(Random.Shared.Next(800, 2500));

            _input.SendKeys("^v");
            Console.WriteLine("  Pasted cut text (Ctrl+V)");

            Thread.Sleep(Random.Shared.Next(400, 1500));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Cut-paste error: {ex.Message}");
        }
    }

    public void MultiplyTheCarrots()
    {
        try
        {
            Console.WriteLine("Simulating duplicate line...");

            _input.SendKeys("^c");
            Thread.Sleep(Random.Shared.Next(150, 400));

            _input.SendKeys("{END}");
            Thread.Sleep(Random.Shared.Next(100, 300));
            _input.SendKeys("{ENTER}");
            Thread.Sleep(Random.Shared.Next(100, 300));

            _input.SendKeys("^v");
            Console.WriteLine("  Duplicated line");

            Thread.Sleep(Random.Shared.Next(300, 1000));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Duplicate line error: {ex.Message}");
        }
    }

    public void WrongTurnAtAlbuquerque()
    {
        try
        {
            Console.WriteLine("Simulating undo (Ctrl+Z)...");

            int undoCount = Random.Shared.Next(1, 4);
            for (int i = 0; i < undoCount; i++)
            {
                _input.SendKeys("^z");
                Console.WriteLine($"  Undo #{i + 1}");
                Thread.Sleep(Random.Shared.Next(300, 1200));
            }

            if (Random.Shared.NextDouble() < 0.3)
            {
                Thread.Sleep(Random.Shared.Next(500, 1500));
                _input.SendKeys("^y");
                Console.WriteLine("  Redo (Ctrl+Y)");
                Thread.Sleep(Random.Shared.Next(300, 1000));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Undo error: {ex.Message}");
        }
    }

    public void WhatsUpDoc()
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

            if (Random.Shared.NextDouble() < 0.5)
            {
                Thread.Sleep(Random.Shared.Next(1000, 3000));
                _input.SendKeys("{ESC}");
                Console.WriteLine("  Closed dialog (ESC)");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"IDE shortcut error: {ex.Message}");
        }
    }

    public void ReachIntoTheBag()
    {
        if (Random.Shared.NextDouble() > _profile.PowerTransferChance)
            return;

        var operation = Random.Shared.Next(7);
        switch (operation)
        {
            case 0: PullFromTheHat(); break;
            case 1: StashTheCarrot(); break;
            case 2: DigATunnel(); break;
            case 3: MultiplyTheCarrots(); break;
            case 4: WrongTurnAtAlbuquerque(); break;
            case 5: WhatsUpDoc(); break;
            case 6:
                if (Random.Shared.NextDouble() < 0.3)
                {
                    Console.WriteLine("Simulating multi-cursor edit (Ctrl+D)...");
                    _input.SendKeys("^d");
                    Thread.Sleep(Random.Shared.Next(300, 800));
                }
                break;
        }
    }

    private void NibbleTheEdges()
    {
        int editCount = Random.Shared.Next(2, 6);
        for (int i = 0; i < editCount; i++)
        {
            var edit = Random.Shared.Next(5);
            switch (edit)
            {
                case 0: _input.SendKeys("{LEFT}"); break;
                case 1: _input.SendKeys("{RIGHT}"); break;
                case 2: _input.SendKeys("{BACKSPACE}"); break;
                case 3: _input.SendKeys("{DELETE}"); break;
                case 4: _input.SendKeys("_"); break;
            }
            Thread.Sleep(Random.Shared.Next(100, 400));
        }
    }
}
