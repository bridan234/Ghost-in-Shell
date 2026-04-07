using ConsoleApp1;
using Xunit;

namespace Tests;

public class ScoobyDooTests
{
    [Fact]
    public void ScoobySnackTrail_AtStart_ReturnsStartPoint()
    {
        var (x, y) = ScoobyDoo.ScoobySnackTrail(0, 0, 50, 50, 100, 100, 0.0);
        Assert.Equal(0, x);
        Assert.Equal(0, y);
    }

    [Fact]
    public void ScoobySnackTrail_AtEnd_ReturnsEndPoint()
    {
        var (x, y) = ScoobyDoo.ScoobySnackTrail(0, 0, 50, 50, 100, 100, 1.0);
        Assert.Equal(100, x);
        Assert.Equal(100, y);
    }

    [Fact]
    public void ScoobySnackTrail_AtMiddle_ReturnsControlInfluenced()
    {
        var (x, y) = ScoobyDoo.ScoobySnackTrail(0, 0, 100, 0, 100, 100, 0.5);
        Assert.Equal(75, x);
        Assert.Equal(25, y);
    }

    [Fact]
    public void ScoobySnackTrail_StraightLine_ReturnsLinearMidpoint()
    {
        var (x, y) = ScoobyDoo.ScoobySnackTrail(0, 0, 50, 50, 100, 100, 0.5);
        Assert.Equal(50, x);
        Assert.Equal(50, y);
    }
}
