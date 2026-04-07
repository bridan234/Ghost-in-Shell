using ConsoleApp1;
using Xunit;

namespace Tests;

public class ToonTownTests
{
    [Fact]
    public void DefaultConfig_HasExpectedValues()
    {
        var config = new ToonTown();
        Assert.Equal(15, config.ShowtimeMinutes);
        Assert.Equal(2000, config.MinGagInterval);
        Assert.Equal(120000, config.MaxGagInterval);
    }

    [Fact]
    public void DefaultConfig_HasToonFriendlyApps()
    {
        var config = new ToonTown();
        Assert.NotNull(config.ToonFriendlyApps);
        Assert.NotEmpty(config.ToonFriendlyApps);
        Assert.Contains("code", config.ToonFriendlyApps);
        Assert.Contains("terminal", config.ToonFriendlyApps);
    }

    [Fact]
    public void DefaultConfig_Ranges_AreValid()
    {
        var config = new ToonTown();
        Assert.True(config.MinGagInterval < config.MaxGagInterval);
        Assert.True(config.MinSlapDelay < config.MaxSlapDelay);
        Assert.True(config.MinToonWalk < config.MaxToonWalk);
        Assert.True(config.MinDaydream < config.MaxDaydream);
        Assert.True(config.MinSlaps <= config.MaxSlaps);
    }

    [Fact]
    public void OpenTheToonGate_ReturnsDefaults_WhenNoFile()
    {
        var config = ToonTown.OpenTheToonGate();
        Assert.Equal(15, config.ShowtimeMinutes);
        Assert.NotEmpty(config.ToonFriendlyApps);
    }
}
