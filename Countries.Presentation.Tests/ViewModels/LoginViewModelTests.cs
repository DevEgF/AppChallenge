using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class LoginViewModelTests
{
    private readonly IUseCase<LoginRequest, AppUser> _loginUseCase = Substitute.For<IUseCase<LoginRequest, AppUser>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly LoginViewModel _sut;

    public LoginViewModelTests()
    {
        _sut = new LoginViewModel(_loginUseCase, _navigationService);
    }

    [Fact]
    public async Task LoginCommand_OnSuccess_NavigatesToHomeAndClearsError()
    {
        _sut.Username = "joana";
        _sut.Password = "1234";
        _loginUseCase.ExecuteAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>()).Returns(new AppUser("joana"));

        await _sut.LoginCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("//home", null);
        Assert.Null(_sut.ErrorMessage);
        Assert.False(_sut.IsBusy);
    }

    [Fact]
    public async Task LoginCommand_OnValidationFailure_SetsErrorAndDoesNotNavigate()
    {
        _sut.Username = "";
        _sut.Password = "1234";
        _loginUseCase.ExecuteAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>())
            .Returns<AppUser>(_ => throw new DomainValidationException("Informe o usuário."));

        await _sut.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Informe o usuário.", _sut.ErrorMessage);
        await _navigationService.DidNotReceive().NavigateToAsync(Arg.Any<string>(), Arg.Any<IDictionary<string, object>>());
    }

    [Fact]
    public async Task LoginCommand_OnUnexpectedException_SetsGenericErrorMessage()
    {
        _sut.Username = "joana";
        _sut.Password = "1234";
        _loginUseCase.ExecuteAsync(Arg.Any<LoginRequest>(), Arg.Any<CancellationToken>())
            .Returns<AppUser>(_ => throw new InvalidOperationException("backend exploded"));

        await _sut.LoginCommand.ExecuteAsync(null);

        Assert.Equal("Não foi possível entrar. Tente novamente.", _sut.ErrorMessage);
        Assert.False(_sut.IsBusy);
    }
}
