using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface ISelectedCountriesRepository
{
    Task<IReadOnlyList<Country>> GetSelectedCountriesAsync(Region region, CancellationToken cancellationToken = default);

    Task SaveSelectedCountriesAsync(Region region, IReadOnlyList<Country> countries, CancellationToken cancellationToken = default);
}
