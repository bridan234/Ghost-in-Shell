using ConsoleApp1;
using Xunit;

namespace Tests;

public class DextersLabTests
{
    [Fact]
    public void GetExperiments_ReturnsNonEmpty()
    {
        ReadOnlySpan<string> experiments = DextersLab.GetExperiments();
        Assert.True(experiments.Length > 0);
    }

    [Fact]
    public void ExperimentCount_MatchesExperimentsLength()
    {
        ReadOnlySpan<string> experiments = DextersLab.GetExperiments();
        Assert.Equal(experiments.Length, DextersLab.ExperimentCount);
    }

    [Fact]
    public void Experiments_AreNonEmptyStrings()
    {
        ReadOnlySpan<string> experiments = DextersLab.GetExperiments();
        for (int i = 0; i < experiments.Length; i++)
        {
            Assert.False(string.IsNullOrWhiteSpace(experiments[i]),
                $"Experiment at index {i} is null or whitespace");
        }
    }
}
