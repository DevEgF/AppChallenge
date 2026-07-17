using System.Net.Http.Json;

namespace Countries.Data.RestCountries;

public sealed class RestCountriesApiClient(HttpClient httpClient) : IRestCountriesApiClient
{
    public async Task<IReadOnlyList<RestCountryObjectDto>> GetBySubregionAsync(string subregion, CancellationToken cancellationToken = default)
    {
        var url = $"countries/v5?subregion={Uri.EscapeDataString(subregion)}&limit=50";

        using var response = await httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var envelope = await response.Content.ReadFromJsonAsync(RestCountriesJsonContext.Default.RestCountriesEnvelopeDto, cancellationToken);
        return envelope?.Data?.Objects ?? [];
    }
}
