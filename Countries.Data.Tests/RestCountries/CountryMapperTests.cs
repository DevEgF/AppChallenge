using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using Xunit;

namespace Countries.Data.Tests.RestCountries;

public class CountryMapperTests
{
    [Fact]
    public void ToDomain_MapsCommonNameCodeAndFlag()
    {
        var dto = new RestCountryObjectDto
        {
            Names = new RestCountryNamesDto { Common = "Canada" },
            Codes = new RestCountryCodesDto { Alpha2 = "CA" },
            Flag = new RestCountryFlagDto { UrlPng = "https://flags.restcountries.com/v5/w640/ca.png" }
        };

        var result = dto.ToDomain();

        Assert.Equal(new Country("CA", "Canada", "https://flags.restcountries.com/v5/w640/ca.png"), result);
    }

    [Fact]
    public void ToDomain_WithMissingFields_FallsBackToEmptyStrings()
    {
        var dto = new RestCountryObjectDto();

        var result = dto.ToDomain();

        Assert.Equal(new Country("", "", ""), result);
    }

    [Theory]
    [InlineData(Region.NorthAmerica, "North America")]
    [InlineData(Region.SouthAmerica, "South America")]
    public void ToSubregionQuery_MapsEachRegionToItsApiSubregionName(Region region, string expected)
    {
        Assert.Equal(expected, region.ToSubregionQuery());
    }
}
