using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetCurrentUserUseCaseTests
{
    private readonly IUserSessionRepository _userSessionRepository = Substitute.For<IUserSessionRepository>();

    [Fact]
    public async Task ExecuteAsync_WhenUserIsPersisted_ReturnsUser()
    {
        var user = new AppUser("joana");
        _userSessionRepository.GetCurrentUserAsync(Arg.Any<CancellationToken>()).Returns(user);
        var sut = new GetCurrentUserUseCase(_userSessionRepository);

        var result = await sut.ExecuteAsync();

        Assert.Equal(user, result);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNoUserIsPersisted_ReturnsNull()
    {
        _userSessionRepository.GetCurrentUserAsync(Arg.Any<CancellationToken>()).Returns((AppUser?)null);
        var sut = new GetCurrentUserUseCase(_userSessionRepository);

        var result = await sut.ExecuteAsync();

        Assert.Null(result);
    }
}
