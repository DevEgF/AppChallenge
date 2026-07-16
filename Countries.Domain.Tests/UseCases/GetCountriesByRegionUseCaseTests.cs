using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetCountriesByRegionUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToRepositoryWithRequestedRegion()
    {
        var countryRepository = Substitute.For<ICountryRepository>();
        IReadOnlyList<Country> expected = [new Country("BR", "Brasil", "https://flags/br.png")];
        countryRepository.GetCountriesByRegionAsync(Region.SouthAmerica, Arg.Any<CancellationToken>()).Returns(expected);
        var sut = new GetCountriesByRegionUseCase(countryRepository);

        var result = await sut.ExecuteAsync(Region.SouthAmerica);

        Assert.Same(expected, result);
    }
}
