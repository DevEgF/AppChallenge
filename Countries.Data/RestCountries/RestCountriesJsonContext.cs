using System.Text.Json.Serialization;

namespace Countries.Data.RestCountries;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(RestCountriesEnvelopeDto))]
internal sealed partial class RestCountriesJsonContext : JsonSerializerContext;
