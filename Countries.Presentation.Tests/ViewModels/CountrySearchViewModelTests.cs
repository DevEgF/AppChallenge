using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.UseCases;
using Countries.Presentation.Navigation;
using Countries.Presentation.ViewModels;
using NSubstitute;
using Xunit;

namespace Countries.Presentation.Tests.ViewModels;

public class CountrySearchViewModelTests
{
    private readonly IUseCase<Region, IReadOnlyList<Country>> _getSelectedCountriesUseCase = Substitute.For<IUseCase<Region, IReadOnlyList<Country>>>();
    private readonly IUseCase<SaveSelectedCountriesRequest, Unit> _saveSelectedCountriesUseCase = Substitute.For<IUseCase<SaveSelectedCountriesRequest, Unit>>();
    private readonly INavigationService _navigationService = Substitute.For<INavigationService>();
    private readonly CountrySearchViewModel _sut;

    public CountrySearchViewModelTests()
    {
        _sut = new CountrySearchViewModel(_getSelectedCountriesUseCase, _saveSelectedCountriesUseCase, _navigationService);
    }

    [Fact]
    public async Task LoadCommand_PopulatesBothRegionListsFromPersistedSelections()
    {
        IReadOnlyList<Country> south = [new Country("BR", "Brasil", "https://flags/br.png")];
        IReadOnlyList<Country> north = [new Country("CA", "Canadá", "https://flags/ca.png")];
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns(south);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns(north);

        await _sut.LoadCommand.ExecuteAsync(null);

        Assert.Equal(["Brasil"], _sut.SouthAmericaSelection.Select(c => c.Name));
        Assert.Equal(["Canadá"], _sut.NorthAmericaSelection.Select(c => c.Name));
    }

    [Fact]
    public async Task NavigateToSouthAmericaCommand_NavigatesWithRegionParameter()
    {
        await _sut.NavigateToSouthAmericaCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync(
            "countrylist",
            Arg.Is<IDictionary<string, object>>(d => (Region)d["region"] == Region.SouthAmerica));
    }

    [Fact]
    public async Task NavigateToNorthAmericaCommand_NavigatesWithRegionParameter()
    {
        await _sut.NavigateToNorthAmericaCommand.ExecuteAsync(null);

        await _navigationService.Received(1).NavigateToAsync(
            "countrylist",
            Arg.Is<IDictionary<string, object>>(d => (Region)d["region"] == Region.NorthAmerica));
    }

    [Fact]
    public async Task RemoveFromSouthAmericaCommand_RemovesFromListAndPersists()
    {
        var country = new Country("BR", "Brasil", "https://flags/br.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([country]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        await _sut.LoadCommand.ExecuteAsync(null);

        await _sut.RemoveFromSouthAmericaCommand.ExecuteAsync(country);

        Assert.Empty(_sut.SouthAmericaSelection);
        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.SouthAmerica && r.Countries.Count == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RemoveFromNorthAmericaCommand_RemovesFromListAndPersists()
    {
        var country = new Country("CA", "Canadá", "https://flags/ca.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([country]);
        await _sut.LoadCommand.ExecuteAsync(null);

        await _sut.RemoveFromNorthAmericaCommand.ExecuteAsync(country);

        Assert.Empty(_sut.NorthAmericaSelection);
        await _saveSelectedCountriesUseCase.Received(1).ExecuteAsync(
            Arg.Is<SaveSelectedCountriesRequest>(r => r.Region == Region.NorthAmerica && r.Countries.Count == 0),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task LoadCommand_WhenSouthAmericaLoadThrows_StillLoadsNorthAmerica()
    {
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>())
            .Returns<IReadOnlyList<Country>>(_ => throw new InvalidOperationException("storage unavailable"));
        var canada = new Country("CA", "Canadá", "https://flags/ca.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([canada]);

        var exception = await Record.ExceptionAsync(() => _sut.LoadCommand.ExecuteAsync(null));

        Assert.Null(exception);
        Assert.Empty(_sut.SouthAmericaSelection);
        Assert.Equal(["Canadá"], _sut.NorthAmericaSelection.Select(c => c.Name));
    }

    [Fact]
    public async Task RemoveFromSouthAmericaCommand_DoesNotAllowConcurrentExecutions()
    {
        var country = new Country("BR", "Brasil", "https://flags/br.png");
        _getSelectedCountriesUseCase.ExecuteAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns([country]);
        _getSelectedCountriesUseCase.ExecuteAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns([]);
        await _sut.LoadCommand.ExecuteAsync(null);

        var saveTcs = new TaskCompletionSource<Unit>();
        _saveSelectedCountriesUseCase.ExecuteAsync(Arg.Any<SaveSelectedCountriesRequest>(), Arg.Any<CancellationToken>())
            .Returns(saveTcs.Task);

        _sut.RemoveFromSouthAmericaCommand.Execute(country);
        var canExecuteWhileRunning = _sut.RemoveFromSouthAmericaCommand.CanExecute(country);

        saveTcs.SetResult(new Unit());

        Assert.False(canExecuteWhileRunning);
    }
}
