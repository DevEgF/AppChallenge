using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.Services;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class HomeViewModelTests
{
    private readonly IUseCase<AppUser?> _getCurrentUserUseCase = Substitute.For<IUseCase<AppUser?>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly IAppInfoProvider _appInfoProvider = Substitute.For<IAppInfoProvider>();
    private readonly HomeViewModel _sut;

    public HomeViewModelTests()
    {
        _appInfoProvider.VersionString.Returns("1.0.0");
        _sut = new HomeViewModel(_getCurrentUserUseCase, _navigationService, _appInfoProvider);
    }

    [Fact]
    public void Constructor_ExposesAppVersionImmediately()
    {
        Assert.Equal("1.0.0", _sut.AppVersion);
    }

    [Fact]
    public async Task LoadCommand_PopulatesUsernameFromCurrentUser()
    {
        _getCurrentUserUseCase.ExecuteAsync(Arg.Any<CancellationToken>()).Returns(new AppUser("joana"));

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.Equal("joana", _sut.Username);
    }

    [Fact]
    public async Task LoadCommand_WhenUseCaseThrows_DoesNotPropagateAndLeavesUsernameNull()
    {
        _getCurrentUserUseCase.ExecuteAsync(Arg.Any<CancellationToken>())
            .Returns<AppUser?>(_ => throw new InvalidOperationException("storage unavailable"));

        var exception = await Record.ExceptionAsync(() => _sut.LoadCommand.ExecuteAsync(null));

        Assert.Null(exception);
        Assert.Null(_sut.Username);
    }

    [Fact]
    public async Task NavigateToBlocksCommand_NavigatesToBlockGeneratorRoute()
    {
        await _sut.NavigateToBlocksCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("blockgenerator", null);
    }

    [Fact]
    public async Task NavigateToCountrySearchCommand_NavigatesToCountrySearchRoute()
    {
        await _sut.NavigateToCountrySearchCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync("countrysearch", null);
    }
}
