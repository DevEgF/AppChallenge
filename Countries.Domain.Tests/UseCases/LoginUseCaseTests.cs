using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class LoginUseCaseTests
{
    private readonly IAuthRepository _authRepository = Substitute.For<IAuthRepository>();
    private readonly IUserSessionRepository _userSessionRepository = Substitute.For<IUserSessionRepository>();
    private readonly LoginUseCase _sut;

    public LoginUseCaseTests()
    {
        _sut = new LoginUseCase(_authRepository, _userSessionRepository);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidCredentials_ReturnsUserAndPersistsSession()
    {
        var expectedUser = new AppUser("joana");
        _authRepository.LoginAsync("joana", "1234", Arg.Any<CancellationToken>()).Returns(expectedUser);

        var result = await _sut.ExecuteAsync(new LoginRequest("joana", "1234"));

        Assert.Equal(expectedUser, result);
        await _userSessionRepository.Received(1).SaveCurrentUserAsync(expectedUser, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyUsername_ThrowsWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => _sut.ExecuteAsync(new LoginRequest("", "1234")));

        await _authRepository.DidNotReceive().LoginAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyPassword_ThrowsWithoutCallingRepository()
    {
        await Assert.ThrowsAsync<DomainValidationException>(() => _sut.ExecuteAsync(new LoginRequest("joana", "")));

        await _authRepository.DidNotReceive().LoginAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }
}
