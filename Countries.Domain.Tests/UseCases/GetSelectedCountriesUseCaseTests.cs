using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class GetSelectedCountriesUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_DelegatesToRepositoryWithRequestedRegion()
    {
        var selectedCountriesRepository = Substitute.For<ISelectedCountriesRepository>();
        IReadOnlyList<Country> expected = [new Country("CA", "Canadá", "https://flags/ca.png")];
        selectedCountriesRepository.GetSelectedCountriesAsync(Region.NorthAmerica, Arg.Any<CancellationToken>()).Returns(expected);
        var sut = new GetSelectedCountriesUseCase(selectedCountriesRepository);

        var result = await sut.ExecuteAsync(Region.NorthAmerica);

        Assert.Same(expected, result);
    }
}
