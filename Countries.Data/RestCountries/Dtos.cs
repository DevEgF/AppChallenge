using System.Text.Json.Serialization;

namespace Countries.Data.RestCountries;

public sealed class RestCountriesEnvelopeDto
{
    [JsonPropertyName("data")]
    public RestCountriesDataDto? Data { get; set; }
}

public sealed class RestCountriesDataDto
{
    [JsonPropertyName("objects")]
    public List<RestCountryObjectDto> Objects { get; set; } = [];
}

public sealed class RestCountryObjectDto
{
    [JsonPropertyName("names")]
    public RestCountryNamesDto? Names { get; set; }

    [JsonPropertyName("codes")]
    public RestCountryCodesDto? Codes { get; set; }

    [JsonPropertyName("flag")]
    public RestCountryFlagDto? Flag { get; set; }
}

public sealed class RestCountryNamesDto
{
    [JsonPropertyName("common")]
    public string? Common { get; set; }
}

public sealed class RestCountryCodesDto
{
    [JsonPropertyName("alpha_2")]
    public string? Alpha2 { get; set; }
}

public sealed class RestCountryFlagDto
{
    [JsonPropertyName("url_png")]
    public string? UrlPng { get; set; }
}
