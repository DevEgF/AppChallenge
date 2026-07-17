using Countries.Data.RestCountries;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class CountryRepository(IRestCountriesApiClient apiClient) : ICountryRepository
{
    public async Task<IReadOnlyList<Country>> GetCountriesByRegionAsync(Region region, CancellationToken cancellationToken = default)
    {
        var subregion = region.ToSubregionQuery();
        var objects = await apiClient.GetBySubregionAsync(subregion, cancellationToken);

        return objects
            .Where(o => !string.IsNullOrWhiteSpace(o.Names?.Common))
            .Select(o => o.ToDomain())
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
