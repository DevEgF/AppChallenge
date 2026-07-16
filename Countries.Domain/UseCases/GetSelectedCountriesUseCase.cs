using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed class GetSelectedCountriesUseCase(ISelectedCountriesRepository selectedCountriesRepository)
    : IUseCase<Region, IReadOnlyList<Country>>
{
    public Task<IReadOnlyList<Country>> ExecuteAsync(Region request, CancellationToken cancellationToken = default) =>
        selectedCountriesRepository.GetSelectedCountriesAsync(request, cancellationToken);
}
