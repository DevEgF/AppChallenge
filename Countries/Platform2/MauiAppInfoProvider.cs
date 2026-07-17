using Countries.Presentation.Services;

namespace Countries.Platform2;

public sealed class MauiAppInfoProvider : IAppInfoProvider
{
    public string VersionString => AppInfo.Current.VersionString;
}
