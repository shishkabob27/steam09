using System.Security.Cryptography;
using System.Text;
using KGUI;
using Newtonsoft.Json;
using SteamKit2;

public partial class Steam
{
	//false when the user logged in with "Remember password" unchecked
	public bool RememberLogin = true;

	const string ProtectedTokenPrefix = "dpapi:";

	static string ProtectToken(string token)
	{
		if (!OperatingSystem.IsWindows() || string.IsNullOrEmpty(token)) return token;
		byte[] encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(token), null, DataProtectionScope.CurrentUser);
		return ProtectedTokenPrefix + Convert.ToBase64String(encrypted);
	}

	static string UnprotectToken(string stored)
	{
		if (!OperatingSystem.IsWindows() || string.IsNullOrEmpty(stored) || !stored.StartsWith(ProtectedTokenPrefix)) return stored;
		try
		{
			byte[] encrypted = Convert.FromBase64String(stored.Substring(ProtectedTokenPrefix.Length));
			return Encoding.UTF8.GetString(ProtectedData.Unprotect(encrypted, null, DataProtectionScope.CurrentUser));
		}
		catch (CryptographicException)
		{
			return "";
		}
	}

	List<User> GetPreviousLoginUsers()
	{
		string path = Utils.GetAbsolutePath("config/loginusers.json");
		if (!File.Exists(path))
		{
			return new List<User>();
		}

		List<User> users = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(path)) ?? new List<User>();
		foreach (User user in users)
		{
			user.RefreshToken = UnprotectToken(user.RefreshToken);
		}
		return users;
	}

	static void SaveLoginUsers(List<User> users)
	{
		var stored = users.Select(u => new User(u.SteamID, u.AccountName, u.PersonaName, ProtectToken(u.RefreshToken), u.AvatarSHA));
		File.WriteAllText(Utils.GetAbsolutePath("config/loginusers.json"), JsonConvert.SerializeObject(stored, Formatting.Indented));
	}

	void RemoveLoginUser(User user)
	{
		List<User> users = GetPreviousLoginUsers();
		users.RemoveAll(u => u.AccountName == user.AccountName);
		SaveLoginUsers(users);
	}

	public void ModifyLoginUser(User user)
	{
		Directory.CreateDirectory(Utils.GetAbsolutePath($"userdata/{user.SteamID}/config"));

		//"Remember password" unchecked: keep the session in memory only, never on disk
		if (!RememberLogin)
		{
			return;
		}

		List<User> users = GetPreviousLoginUsers();
		User? existing = users.Find(u => u.SteamID == user.SteamID);
		if (existing == null)
		{
			users.Add(user);
		}
		else
		{
			existing.PersonaName = user.PersonaName;
			existing.RefreshToken = user.RefreshToken;
			existing.AvatarSHA = user.AvatarSHA;
		}

		SaveLoginUsers(users);
	}

	bool AttemptCachedLogin()
	{
		List<User> users = GetPreviousLoginUsers();
		if (users.Count == 0)
		{
			return false;
		}

		User user = users[0];
		if (string.IsNullOrEmpty(user.RefreshToken))
		{
			return false;
		}
		CurrentUser = user;

		manager.Subscribe<SteamClient.ConnectedCallback>(OnConnected);
		steamClient.Connect();

		return true;
	}

	public void OnConnected(SteamClient.ConnectedCallback callback)
	{
		//the saved login failed earlier; the login window handles this connection
		if (CurrentUser == null || string.IsNullOrEmpty(CurrentUser.RefreshToken))
		{
			return;
		}

		Console.WriteLine("Connected to Steam, logging in");
		steamUser.LogOn(new SteamUser.LogOnDetails
		{
			Username = CurrentUser.AccountName,
			AccessToken = CurrentUser.RefreshToken,
		});
	}

	void OnDisconnected(SteamClient.DisconnectedCallback callback)
	{
		Console.WriteLine("Disconnected from Steam!");
	}

	void OnLoggedOn(SteamUser.LoggedOnCallback callback)
	{
		if (callback.Result != EResult.OK)
		{
			Console.WriteLine("Failed to log on to Steam: " + callback.Result);

			//drop a token Steam rejected, so the next start does not retry it, and ask for credentials again
			bool tokenRejected = callback.Result is EResult.InvalidPassword or EResult.AccessDenied or EResult.Expired or EResult.Revoked or EResult.InvalidSignature;
			if (CurrentUser != null && tokenRejected)
			{
				RemoveLoginUser(CurrentUser);
			}
			CurrentUser = null;
			loginWindowState = 1;
			return;
		}

		Console.WriteLine("Logged on to Steam! SteamID64: " + steamUser.SteamID.ConvertToUInt64());

		CurrentUser.SteamID = steamUser.SteamID.ConvertToUInt64();
		ModifyLoginUser(CurrentUser);

		WindowManager.Instance.GetWindowEnvironment("desktop")?.AddWindow(new LoggingInWindow(this, "logging_in_window"));
	}
	
	void OnLoggedOff(SteamUser.LoggedOffCallback callback)
	{
		Console.WriteLine("Logged off from Steam!");
	}

	void OnAccountInfo(SteamUser.AccountInfoCallback callback)
	{
		CurrentUser.PersonaName = callback.PersonaName;
		ModifyLoginUser(CurrentUser);

		steamFriends.SetPersonaState(EPersonaState.Online);
	}
}