namespace Countries.Data.RestCountries;

public interface IRestCountriesApiClient
{
    Task<IReadOnlyList<RestCountryObjectDto>> GetBySubregionAsync(string subregion, CancellationToken cancellationToken = default);
}
