using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetCountriesByRegionUseCase(ICountryRepository countryRepository)
    : IUseCase<Region, IReadOnlyList<Country>>
{
    public Task<IReadOnlyList<Country>> ExecuteAsync(Region request, CancellationToken cancellationToken = default) =>
        countryRepository.GetCountriesByRegionAsync(request, cancellationToken);
}
