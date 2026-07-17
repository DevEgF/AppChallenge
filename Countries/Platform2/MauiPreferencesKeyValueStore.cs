using Countries.Data.Storage;

namespace Countries.Platform2;

public sealed class MauiPreferencesKeyValueStore : IKeyValueStore
{
    public string? Get(string key) => Preferences.Default.Get<string?>(key, null);

    public void Set(string key, string value) => Preferences.Default.Set(key, value);
}
