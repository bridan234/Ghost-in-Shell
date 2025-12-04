# Ghost-in-Shell

Activity simulator with multiple behavior profiles for Windows.

## Features

- **6 Behavior Profiles**: From basic to advanced patterns
- **Bezier Curve Mouse Movement**: Natural motion with acceleration/deceleration
- **Clipboard Operations**: Copy, paste, undo, IDE shortcuts
- **Fatigue Simulation**: Typing slows over time, resets after breaks
- **Circadian Rhythm**: Activity varies by time of day
- **Burst Typing**: Type in natural bursts with pauses
- **Context-Aware**: Only types when code editor is active
- **Stealth Mode**: Hidden console window

## Requirements

- .NET 10.0 SDK or higher
- Windows OS

## Usage

```bash
dotnet build
dotnet run --project ConsoleApp1
```

Select a profile when prompted (1-6):
1. Obvious Bot - Basic patterns
2. Junior Developer - Slow, lots of mistakes
3. Senior Developer - Fast, efficient
4. Stressed Developer - Chaotic, multitasking
5. Night Owl - Active at night
6. Sophisticated Bot - Advanced evasion

**Stealth Mode**: Press `y` at start to hide window

**Stop**: Press `q` (if visible) or kill process via Task Manager

## Customization

Edit `snippets.json` to change typed code samples

Edit `DeveloperProfile.cs` to adjust behavior patterns

## Profiles

- **Obvious Bot**: Perfect timing, no typos (Sophistication: 1/10)
- **Junior Dev**: 8% typos, slow typing, heavy copy-paste (7/10)
- **Senior Dev**: Fast typing, IDE shortcuts, efficient (8/10)
- **Stressed Dev**: Irregular patterns, context switching (9/10)
- **Night Owl**: Different circadian rhythm (8/10)
- **Sophisticated Bot**: All evasion techniques (10/10)
