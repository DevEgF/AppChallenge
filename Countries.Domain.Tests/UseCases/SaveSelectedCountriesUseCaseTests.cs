using Countries.Domain.Entities;
using Countries.Domain.Repositories;
using Countries.Domain.UseCases;
using NSubstitute;
using Xunit;

namespace Countries.Domain.Tests.UseCases;

public class SaveSelectedCountriesUseCaseTests
{
    [Fact]
    public async Task ExecuteAsync_PersistsCountriesForTheRequestedRegion()
    {
        var selectedCountriesRepository = Substitute.For<ISelectedCountriesRepository>();
        IReadOnlyList<Country> countries = [new Country("AR", "Argentina", "https://flags/ar.png")];
        var sut = new SaveSelectedCountriesUseCase(selectedCountriesRepository);

        await sut.ExecuteAsync(new SaveSelectedCountriesRequest(Region.SouthAmerica, countries));

        await selectedCountriesRepository.Received(1)
            .SaveSelectedCountriesAsync(Region.SouthAmerica, countries, Arg.Any<CancellationToken>());
    }
}
