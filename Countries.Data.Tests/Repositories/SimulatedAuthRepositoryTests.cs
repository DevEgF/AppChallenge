using Countries.Data.Repositories;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class SimulatedAuthRepositoryTests
{
    [Fact]
    public async Task LoginAsync_ReturnsUserWithTheGivenUsername()
    {
        var sut = new SimulatedAuthRepository(simulatedDelay: TimeSpan.Zero);

        var result = await sut.LoginAsync("joana", "1234");

        Assert.Equal("joana", result.Username);
    }

    [Fact]
    public async Task LoginAsync_WaitsForTheConfiguredDelay()
    {
        var sut = new SimulatedAuthRepository(simulatedDelay: TimeSpan.FromMilliseconds(50));
        var start = DateTime.UtcNow;

        await sut.LoginAsync("joana", "1234");

        Assert.True(DateTime.UtcNow - start >= TimeSpan.FromMilliseconds(50));
    }
}
