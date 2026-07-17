using Countries.Data.Repositories;
using Countries.Data.Tests.Fakes;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class SelectedCountriesRepositoryTests
{
    private readonly InMemoryKeyValueStore _store = new();
    private readonly SelectedCountriesRepository _sut;

    public SelectedCountriesRepositoryTests()
    {
        _sut = new SelectedCountriesRepository(_store);
    }

    [Fact]
    public async Task GetSelectedCountriesAsync_WhenNothingSaved_ReturnsEmpty()
    {
        var result = await _sut.GetSelectedCountriesAsync(Region.SouthAmerica);

        Assert.Empty(result);
    }

    [Fact]
    public async Task SaveThenGet_RoundTripsCountriesForThatRegionOnly()
    {
        IReadOnlyList<Country> southAmerica = [new Country("BR", "Brasil", "https://flags/br.png")];
        IReadOnlyList<Country> northAmerica = [new Country("CA", "Canadá", "https://flags/ca.png")];

        await _sut.SaveSelectedCountriesAsync(Region.SouthAmerica, southAmerica);
        await _sut.SaveSelectedCountriesAsync(Region.NorthAmerica, northAmerica);

        var southResult = await _sut.GetSelectedCountriesAsync(Region.SouthAmerica);
        var northResult = await _sut.GetSelectedCountriesAsync(Region.NorthAmerica);

        Assert.Equal(southAmerica, southResult);
        Assert.Equal(northAmerica, northResult);
    }

    [Fact]
    public async Task GetSelectedCountriesAsync_WhenStoredJsonIsCorrupted_ReturnsEmpty()
    {
        _store.Set("selected_countries_SouthAmerica", "{not valid json");

        var result = await _sut.GetSelectedCountriesAsync(Region.SouthAmerica);

        Assert.Empty(result);
    }
}
