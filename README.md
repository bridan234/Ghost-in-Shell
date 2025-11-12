# Activity Simulator

A C# console application that simulates developer activity through automated mouse movements, clicks, and code typing to maintain system activity status.

## Features

- **Mouse Movement**: Random cursor movements within configurable distances, returns to original position
- **Mouse Clicks**: Simulates 1-3 random mouse clicks with natural delays
- **Code Typing**: Types realistic developer code snippets including:
  - Azure Functions
  - Kubernetes/Docker configurations
  - Terraform IaC
  - CI/CD pipelines
  - Microservices patterns
  - Entity Framework
  - Git workflows
  - And 20+ more realistic development scenarios

## Requirements

- .NET 8.0 or higher
- Windows OS (uses Windows Forms SendKeys and user32.dll)
- Administrator privileges may be required for system-level input simulation

## Configuration

Timing constants can be adjusted in `Class1.cs`:

```csharp
private const int MinMs = 1000;          // Min interval between actions
private const int MaxMs = 15000;         // Max interval between actions
private const int MinMoveDistance = 50;  // Min mouse movement distance (pixels)
private const int MaxMoveDistance = 300; // Max mouse movement distance (pixels)
private const int MinMovePauseMs = 1000; // Min pause at moved position
private const int MaxMovePauseMs = 5000; // Max pause at moved position
```

## Usage

1. Build and run the application:
   ```bash
   dotnet run
   ```

2. Press any key to start the simulation

3. The application will:
   - Move the mouse to a random position
   - Pause for 1-5 seconds
   - Return to original position
   - Perform 1-3 mouse clicks
   - Type a random code snippet
   - Wait 1-15 seconds before repeating

4. Press 'q' at any time to quit

## Code Structure

- **RedLightGreenLight()**: Main simulation loop
- **HoneycombDalgona()**: Handles mouse movement logic
- **TugOfWar()**: Manages click events
- **GlassBridge()**: Simulates keyboard typing

## Notes

- The application uses P/Invoke to call Windows API functions
- Mouse movements are calculated using random angles and distances
- Typing includes proper handling of special characters for SendKeys
- All timing is randomized to simulate natural human behavior
- The application runs until manually stopped with 'q'

## Disclaimer

This tool is for personal use. Be aware of:
- Workplace policies regarding activity simulation
- Terms of service for any systems being kept active
- Potential security/monitoring software conflicts

## License

Personal use project
