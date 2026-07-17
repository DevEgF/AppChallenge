using System.Text.Json;
using Countries.Data.Storage;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class SelectedCountriesRepository(IKeyValueStore store) : ISelectedCountriesRepository
{
    public Task<IReadOnlyList<Country>> GetSelectedCountriesAsync(Region region, CancellationToken cancellationToken = default)
    {
        var json = store.Get(KeyFor(region));
        if (string.IsNullOrEmpty(json))
            return Task.FromResult<IReadOnlyList<Country>>([]);

        try
        {
            var list = JsonSerializer.Deserialize(json, LocalStorageJsonContext.Default.ListCountry) ?? [];
            return Task.FromResult<IReadOnlyList<Country>>(list);
        }
        catch (JsonException)
        {
            return Task.FromResult<IReadOnlyList<Country>>([]);
        }
    }

    public Task SaveSelectedCountriesAsync(Region region, IReadOnlyList<Country> countries, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(countries.ToList(), LocalStorageJsonContext.Default.ListCountry);
        store.Set(KeyFor(region), json);
        return Task.CompletedTask;
    }

    private static string KeyFor(Region region) => $"selected_countries_{region}";
}
