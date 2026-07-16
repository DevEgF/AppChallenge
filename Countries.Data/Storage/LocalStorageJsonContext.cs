using System.Text.Json.Serialization;
using Countries.Domain.Entities;

namespace Countries.Data.Storage;

[JsonSourceGenerationOptions(PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(AppUser))]
[JsonSerializable(typeof(List<Country>))]
internal sealed partial class LocalStorageJsonContext : JsonSerializerContext;
