using Countries.Domain.Common;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Domain.UseCases;

public sealed record SaveSelectedCountriesRequest(Region Region, IReadOnlyList<Country> Countries);

public sealed class SaveSelectedCountriesUseCase(ISelectedCountriesRepository selectedCountriesRepository)
    : IUseCase<SaveSelectedCountriesRequest, Unit>
{
    public async Task<Unit> ExecuteAsync(SaveSelectedCountriesRequest request, CancellationToken cancellationToken = default)
    {
        await selectedCountriesRepository.SaveSelectedCountriesAsync(request.Region, request.Countries, cancellationToken);
        return Unit.Value;
    }
}
