using Countries.Data.Repositories;
using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using NSubstitute;
using Xunit;

namespace Countries.Data.Tests.Repositories;

public class CountryRepositoryTests
{
    [Fact]
    public async Task GetCountriesByRegionAsync_MapsAndSortsResultsByName()
    {
        var apiClient = Substitute.For<IRestCountriesApiClient>();
        apiClient.GetBySubregionAsync("South America", Arg.Any<CancellationToken>()).Returns(
        [
            new RestCountryObjectDto { Names = new() { Common = "Paraguai" }, Codes = new() { Alpha2 = "PY" }, Flag = new() { UrlPng = "https://flags/py.png" } },
            new RestCountryObjectDto { Names = new() { Common = "Argentina" }, Codes = new() { Alpha2 = "AR" }, Flag = new() { UrlPng = "https://flags/ar.png" } }
        ]);
        var sut = new CountryRepository(apiClient);

        var result = await sut.GetCountriesByRegionAsync(Region.SouthAmerica);

        Assert.Equal(["Argentina", "Paraguai"], result.Select(c => c.Name));
    }

    [Fact]
    public async Task GetCountriesByRegionAsync_SkipsEntriesWithoutAName()
    {
        var apiClient = Substitute.For<IRestCountriesApiClient>();
        apiClient.GetBySubregionAsync("North America", Arg.Any<CancellationToken>()).Returns(
        [
            new RestCountryObjectDto { Names = null }
        ]);
        var sut = new CountryRepository(apiClient);

        var result = await sut.GetCountriesByRegionAsync(Region.NorthAmerica);

        Assert.Empty(result);
    }
}
