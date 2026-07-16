using Countries.Data.Repositories;
using Countries.Data.Tests.Fakes;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class UserSessionRepositoryTests
{
    private readonly InMemoryKeyValueStore _store = new();
    private readonly UserSessionRepository _sut;

    public UserSessionRepositoryTests()
    {
        _sut = new UserSessionRepository(_store);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenNothingSaved_ReturnsNull()
    {
        var result = await _sut.GetCurrentUserAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task SaveThenGet_RoundTripsTheUser()
    {
        var user = new AppUser("joana");

        await _sut.SaveCurrentUserAsync(user);
        var result = await _sut.GetCurrentUserAsync();

        Assert.Equal(user, result);
    }

    [Fact]
    public async Task GetCurrentUserAsync_WhenStoredJsonIsCorrupted_ReturnsNull()
    {
        _store.Set("current_user", "{not valid json");

        var result = await _sut.GetCurrentUserAsync();

        Assert.Null(result);
    }
}
