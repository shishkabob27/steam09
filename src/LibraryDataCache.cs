using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using SteamKit2;

public class LibraryDataCache
{
    public ReadOnlyCollection<SteamApps.LicenseListCallback.License> AppLicenses { get; set; }
	public ConcurrentDictionary<uint, ulong> PackageTokens { get; } = new();
	public ConcurrentDictionary<uint, ulong> AppTokens { get; } = new();
	public ConcurrentDictionary<uint, SteamApps.PICSProductInfoCallback.PICSProductInfo> AppInfo { get; } = new();
	public ConcurrentDictionary<uint, SteamApps.PICSProductInfoCallback.PICSProductInfo> PackageInfo { get; } = new();

	public KeyValue? GetAppInfo(uint appId)
	{
		return AppInfo.TryGetValue(appId, out var appInfo) ? appInfo?.KeyValues : null;
	}

	public KeyValue? GetPackageInfo(uint packageId)
	{
		return PackageInfo.TryGetValue(packageId, out var packageInfo) ? packageInfo?.KeyValues : null;
	}
}
