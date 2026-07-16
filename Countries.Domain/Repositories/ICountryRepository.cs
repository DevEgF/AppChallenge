using Countries.Domain.Entities;

namespace Countries.Domain.Repositories;

public interface ICountryRepository
{
    Task<IReadOnlyList<Country>> GetCountriesByRegionAsync(Region region, CancellationToken cancellationToken = default);
}
