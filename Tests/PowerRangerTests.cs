using ConsoleApp1;
using Xunit;

namespace Tests;

public class PowerRangerTests
{
    [Fact]
    public void AssembleTheTeam_Returns6Profiles()
    {
        var profiles = PowerRanger.AssembleTheTeam();
        Assert.Equal(6, profiles.Length);
    }

    [Fact]
    public void Putty_HasLowestMorphinLevel()
    {
        var bot = PowerRanger.Putty();
        Assert.Equal(1, bot.MorphinLevel);
    }

    [Fact]
    public void WhiteRanger_HasHighestMorphinLevel()
    {
        var bot = PowerRanger.WhiteRanger();
        Assert.Equal(10, bot.MorphinLevel);
    }

    [Theory]
    [InlineData(10, 1.0)]
    [InlineData(0, 0.3)]
    [InlineData(13, 0.8)]
    [InlineData(15, 0.9)]
    [InlineData(21, 0.5)]
    public void GetMorphinEnergy_ReturnsExpected_ForRedRanger(int hour, double expected)
    {
        var profile = PowerRanger.RedRanger();
        var time = new DateTime(2024, 6, 15, hour, 0, 0);
        Assert.Equal(expected, profile.GetMorphinEnergy(time));
    }

    [Fact]
    public void GetMorphinEnergy_DisabledGrid_ReturnsOne()
    {
        var bot = PowerRanger.Putty();
        var time = new DateTime(2024, 6, 15, 3, 0, 0);
        Assert.Equal(1.0, bot.GetMorphinEnergy(time));
    }

    [Fact]
    public void GetMorphinSpeed_WithinExpectedRange()
    {
        var profile = PowerRanger.RedRanger();
        var time = new DateTime(2024, 6, 15, 10, 0, 0);

        for (int i = 0; i < 100; i++)
        {
            int delay = profile.GetMorphinSpeed(time);
            Assert.True(delay >= profile.MinMorphSpeed,
                $"Delay {delay} below min {profile.MinMorphSpeed}");
        }
    }

    [Fact]
    public void MorphByCall_ReturnsProfile_ForValidName()
    {
        var profile = PowerRanger.MorphByCall("junior");
        Assert.NotNull(profile);
        Assert.Equal("Green Ranger", profile!.RangerName);
    }

    [Fact]
    public void MorphByCall_ReturnsNull_ForInvalidName()
    {
        var profile = PowerRanger.MorphByCall("nonexistent");
        Assert.Null(profile);
    }

    [Fact]
    public void AllProfiles_HaveNonEmptyNames()
    {
        foreach (var profile in PowerRanger.AssembleTheTeam())
        {
            Assert.False(string.IsNullOrWhiteSpace(profile.RangerName));
            Assert.False(string.IsNullOrWhiteSpace(profile.MissionBrief));
            Assert.InRange(profile.MorphinLevel, 1, 10);
        }
    }
}
