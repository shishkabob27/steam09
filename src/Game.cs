using DepotDownloader;
using Newtonsoft.Json.Linq;
using SteamKit2;

public class Game
{
	public string Name { get; set; }

	public string SortName
	{
		get
		{
			string name = Name ?? string.Empty;
			if (name.StartsWith("The ", StringComparison.OrdinalIgnoreCase))
				return name[4..].TrimStart();
			return name;
		}
	}

	public uint AppID { get; set; }
	public string Type { get; set; }
	public GameStatus Status { get; set; } = GameStatus.NotInstalled;
	public DownloadStatus DownloadStatus { get; set; } = DownloadStatus.None;
	public LaunchAppTaskStatus LaunchAppTaskStatus { get; set; } = LaunchAppTaskStatus.None;
	public float InstallProgress { get; set; } = 0; // set by ContentDownloader
	public bool HasPartialDownload { get; set; } = false;

	public string Developer { get; set; } = "Unknown";
	public string InstallFolderName { get; set; } = string.Empty;
	public ulong EstimatedSize { get; set; } = 0; // in bytes, calculated from app info depots

	public List<LaunchConfig> LaunchConfigs { get; set; } = new List<LaunchConfig>();

	public string Homepage { get; set; } = string.Empty;
	public Tuple<string, string> ManualUrl { get; set; } = new Tuple<string, string>(string.Empty, string.Empty); // display name, url

	public string IconUrl { get; set; } = string.Empty;

	public bool IsFavorite { get; set; } = false;

	public Game()
	{
	}

	public void ParseAppInfo(KeyValue appInfo)
	{
		KeyValue common = appInfo["common"];
		KeyValue extended = appInfo["extended"];

		Name = Value(common["name"]) ?? $"App {AppID}";
		Developer = Value(extended["developer"]) ?? "Unknown";
		Type = Value(common["type"]) ?? "Unknown";
		InstallFolderName = Value(appInfo["config"]["installdir"]) ?? AppID.ToString();

		EstimatedSize = GetEstimatedSize(appInfo);

		LaunchConfigs = GetLaunchConfigs(appInfo);

		Homepage = Value(extended["homepage"]) ?? string.Empty;

		string? manualUrl = Value(extended["gamemanualurl"]);
		ManualUrl = manualUrl == null
			? new Tuple<string, string>(Localization.GetString("Steam_Game_NoManual"), null)
			: new Tuple<string, string>(Localization.GetString("Steam_Game_DefaultManual").Replace("%game%", Name), manualUrl);

		string? iconHash = Value(common["icon"]);
		if (iconHash != null)
		{
			IconUrl = $"https://cdn.cloudflare.steamstatic.com/steamcommunity/public/images/apps/{AppID}/{iconHash}.jpg";
		}
	}

	static string? Value(KeyValue kv) => string.IsNullOrEmpty(kv.Value) || kv.Value == "null" ? null : kv.Value;

	public string GetStatusString()
	{
		if (LaunchAppTaskStatus == LaunchAppTaskStatus.Completed)
			return "Running";
		else if (LaunchAppTaskStatus != LaunchAppTaskStatus.None)
			return "Launching";

		switch (Status)
		{
			case GameStatus.NotInstalled:
				return HasPartialDownload ? "Paused" : Localization.GetString("Steam_NotInstalled");
			case GameStatus.Queued:
				return "Queued";
			case GameStatus.Downloading:
				return "Downloading: " + InstallProgress.ToString("F0") + "%";
			case GameStatus.Installed:
				return Localization.GetString("Steam_GameReady");
			case GameStatus.UpdatePending:
				return "Update pending";
		}

		return "Unknown";
	}


	/// <summary>
	/// Returns the estimated size of the game in bytes
	/// </summary>
	/// <returns>Estimated size in bytes</returns>
	ulong GetEstimatedSize(KeyValue appInfo)
	{
		ulong TotalDownloadSize = 0; // in bytes

		// missing keys are KeyValue.Invalid: no children, and AsInteger() returns 0
		foreach (KeyValue depot in appInfo["depots"].Children)
		{
			try
			{				
				//if sharedinstall is 1, then ignore it, shardinstall 2 still count but we should check if that depot is already installed
				//eg. goldsrc games
				if (depot["sharedinstall"].AsInteger() == 1)
				{
					continue;
				}

				//TODO: check what dlc user has
				if (depot["dlcappid"].AsInteger() != 0)
				{
					continue;
				}

				string oslist = depot["config"]["oslist"].AsString() ?? "";
				if (!string.IsNullOrEmpty(oslist) && !oslist.ToLower().Contains(Util.GetSteamOS())) // if there is no oslist, then we assume it is for all OSs
				{
					continue;
				}

				string language = depot["config"]["language"].AsString() ?? "";
				if (!string.IsNullOrEmpty(language) && language.ToLower() != "english") // if there is no language, then we assume it is for all languages
				{
					continue;
				}

				//get the size of the depot
				ulong size = depot["manifests"]["public"]["size"].AsUnsignedLong();
				TotalDownloadSize += size;
			}
			catch (Exception e)
			{
				Console.WriteLine($"Error calculating size for depot {depot.Name}: " + e.Message + "\n" + e.StackTrace);
			}
		}

		return TotalDownloadSize;
	}

	//returns <executablePath, arguments, description>
	public List<LaunchConfig> GetLaunchConfigs(KeyValue appInfo)
	{
		List<LaunchConfig> launchConfigs = [];

		KeyValue launches = appInfo["config"]["launch"];
		if (launches == KeyValue.Invalid)
		{
			return launchConfigs;
		}

		foreach (KeyValue launch in launches.Children)
		{
			try
			{
				//if this launch config is the only one, then add it
				if (launches.Children.Count == 1)
				{
					launchConfigs.Add(new LaunchConfig(launch["executable"].AsString() ?? "", launch["arguments"].AsString() ?? "", launch["workingdir"].AsString() ?? "", string.Empty));
					return launchConfigs;
				}

				//check if os matches
				string oslist = launch["config"]["oslist"].AsString() ?? "";
				string osarch = launch["config"]["osarch"].AsString() ?? "";
				string betakey = launch["config"]["betakey"].AsString() ?? "";

				if (!string.IsNullOrEmpty(oslist) && !oslist.Contains(Util.GetSteamOS())) continue;

				//check if osarch matches
				if (!string.IsNullOrEmpty(osarch) && osarch.ToLower() != Util.GetSteamArch()) continue;

				//TODO: allow betas
				//check if the betakey exists, if yes, ignore it
				if (!string.IsNullOrEmpty(betakey)) continue;

				//check if the executable exists
				if (string.IsNullOrEmpty(launch["executable"].AsString())) continue;

				launchConfigs.Add(new LaunchConfig(launch["executable"].AsString() ?? "", launch["arguments"].AsString() ?? "", launch["workingdir"].AsString() ?? "", launch["description"].AsString() ?? Localization.GetString("Steam_LaunchOption_Game").Replace("%game%", Name)));
			}
			catch (Exception e)
			{
				Console.WriteLine("Error getting launch config: " + e.Message);
			}
		}

		return launchConfigs;
	}

	public bool HasPartialDownloadFiles()
	{
		return AppManifest.HasPartialInstall(AppID, InstallFolderName);
	}

	public void RefreshPartialDownloadState()
	{
		HasPartialDownload = !IsInstalled() && HasPartialDownloadFiles();
	}

	//This should only be called on init
	public bool IsInstalled()
	{
		return AppManifest.IsAppInstalled(AppID, InstallFolderName);
	}
}

public class LaunchConfig
{
	public string Executable { get; set; }
	public string Arguments { get; set; }
	public string WorkingDirectory { get; set; }
	public string Description { get; set; }

	public LaunchConfig(string executable, string arguments, string workingDirectory, string description)
	{
		Executable = executable;
		Arguments = arguments;
		WorkingDirectory = workingDirectory;
		Description = description;
	}
}