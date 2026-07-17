using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class CountryListViewModelTests
{
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getCountriesByRegionUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getSelectedCountriesUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<SaveSelectedCountriesRequest, Unit> _saveSelectedCountriesUseCase = Substitute.For<IUseCase<SaveSelectedCountriesRequest, Unit>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly CountryListViewModel _sut;

    public CountryListViewModelTests()
    {
        _sut = new CountryListViewModel(_getCountriesByRegionUseCase, _getSelectedCountriesUseCase, _saveSelectedCountriesUseCase, _navigationService);
    }

    [Fact]
    public async Task LoadCommand_TogglesIsLoadingAndPreChecksAlreadySelectedCountries()
    {
        var brasil = new Country("BR", "Brasil", "https://flags/br.png");
        var argentina = new Country("AR", "Argentina", "https://flags/ar.png");
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([argentina, brasil]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([brasil]);
        _sut.Region = Region.SouthAmerica;

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.False(_sut.IsLoading);
        Assert.Equal(2, _sut.Countries.Count);
        Assert.True(_sut.Countries.Single(c => c.Name == "Brasil").IsSelected);
        Assert.False(_sut.Countries.Single(c => c.Name == "Argentina").IsSelected);
    }

    [Fact]
    public async Task LoadCommand_WhenFetchThrows_StopsLoadingAndLeavesListEmpty()
    {
        _sut.Region = Region.SouthAmerica;
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>())
            .Returns<IReadOnlyList<Country>>(_ => throw new HttpRequestException("network unreachable"));

        var exception = await Record.ExceptionAsync(() => _sut.LoadCommand.ExecuteAsync(null));

        Assert.Null(exception);
        Assert.False(_sut.IsLoading);
        Assert.Empty(_sut.Countries);
    }

    [Fact]
    public async Task FinalizeCommand_SavesOnlySelectedCountriesAndNavigatesBack()
    {
        var brasil = new Country("BR", "Brasil", "https://flags/br.png");
        var argentina = new Country("AR", "Argentina", "https://flags/ar.png");
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([argentina, brasil]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        _sut.Region = Region.SouthAmerica;
        await _sut.LoadCommand.ExecuteAsync(null);
        _sut.Countries.Single(c => c.Name == "Brasil").IsSelected = true;

        await _sut.FinalizeCommand.ExecuteAsync(null);

        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.SouthAmerica && r.Countries.Single().Name == "Brasil"),
            Arg.Any<CancellationToken>());
        await _navigationService.Received(1).GoBackAsync();
    }

    [Fact]
    public async Task FinalizeCommand_BeforeAnySuccessfulLoad_DoesNotSaveOrNavigate()
    {
        _sut.Region = Region.SouthAmerica;

        await _sut.FinalizeCommand.ExecuteAsync(null);

        await _saveSelectedCountriesUseCase.DidNotReceive().ExecuteAsync(Arg.Any<SaveSelectedCountriesRequest>(), Arg.Any<CancellationToken>());
        await _navigationService.DidNotReceive().GoBackAsync();
    }

    [Fact]
    public async Task LoadCommand_WhenDeserializationBug_PropagatesInsteadOfSwallowing()
    {
        _sut.Region = Region.SouthAmerica;
        _getCountriesByRegionUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>())
            .Returns<IReadOnlyList<Country>>(_ => throw new System.Text.Json.JsonException("schema mismatch"));

        await Assert.ThrowsAsync<System.Text.Json.JsonException>(() => _sut.LoadCommand.ExecuteAsync(null));
    }
}
