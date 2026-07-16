using System.Text.Json;
using Countries.Data.Storage;
using Countries.Domain.Entities;
using Countries.Domain.Repositories;

namespace Countries.Data.Repositories;

public sealed class UserSessionRepository(IKeyValueStore store) : IUserSessionRepository
{
    private const string UserKey = "current_user";

    public Task SaveCurrentUserAsync(AppUser user, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(user, LocalStorageJsonContext.Default.AppUser);
        store.Set(UserKey, json);
        return Task.CompletedTask;
    }

    public Task<AppUser?> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var json = store.Get(UserKey);
        if (string.IsNullOrEmpty(json))
        {
            return Task.FromResult<AppUser?>(null);
        }

        try
        {
            var user = JsonSerializer.Deserialize(json, LocalStorageJsonContext.Default.AppUser);
            return Task.FromResult(user);
        }
        catch (JsonException)
        {
            return Task.FromResult<AppUser?>(null);
        }
    }
}
