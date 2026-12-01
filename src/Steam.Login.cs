using KGUI;
using Newtonsoft.Json;
using SteamKit2;

public partial class Steam
{
	//false when the user logged in with "Remember password" unchecked
	public bool RememberLogin = true;

	List<User> GetPreviousLoginUsers()
	{
		List<User> users = new List<User>();

		//check if config/loginusers.vdf exists
		if (File.Exists(Utils.GetAbsolutePath("config/loginusers.json")))
		{
			users = JsonConvert.DeserializeObject<List<User>>(File.ReadAllText(Utils.GetAbsolutePath("config/loginusers.json"))) ?? new List<User>();
		}
		else
		{
			File.WriteAllText(Utils.GetAbsolutePath("config/loginusers.json"), "[]");
		}

		return users;
	}

	void AddLoginUser(User user)
	{
		List<User> users = GetPreviousLoginUsers();

		//check if user already exists
		if (users.Find(u => u.SteamID == user.SteamID) != null)
		{
			Console.WriteLine("User already exists");
			return;
		}

		users.Add(user);
		File.WriteAllText(Utils.GetAbsolutePath("config/loginusers.json"), JsonConvert.SerializeObject(users, Formatting.Indented));
	}

	void RemoveLoginUser(User user)
	{
		List<User> users = GetPreviousLoginUsers();
		users.RemoveAll(u => u.AccountName == user.AccountName);
		File.WriteAllText(Utils.GetAbsolutePath("config/loginusers.json"), JsonConvert.SerializeObject(users, Formatting.Indented));
	}

	public void ModifyLoginUser(User user)
	{
		Directory.CreateDirectory(Utils.GetAbsolutePath($"userdata/{user.SteamID}/config"));

		//"Remember password" unchecked: keep the session in memory only, never on disk
		if (!RememberLogin)
		{
			return;
		}

		//read file
		string usersJson = File.ReadAllText(Utils.GetAbsolutePath("config/loginusers.json"));
		dynamic users = JsonConvert.DeserializeObject(usersJson);

		//find user
		bool found = false;
		foreach (dynamic u in users)
		{
			if (u.SteamID == user.SteamID)
			{
				u.PersonaName = user.PersonaName;
				u.RefreshToken = user.RefreshToken;
				u.AvatarSHA = user.AvatarSHA;
				found = true;
				break;
			}
		}

		if (!found)
		{
			AddLoginUser(user);
			return;
		}

		//write file
		File.WriteAllText(Utils.GetAbsolutePath("config/loginusers.json"), JsonConvert.SerializeObject(users, Formatting.Indented));
	}

	bool AttemptCachedLogin()
	{
		List<User> users = GetPreviousLoginUsers();
		if (users.Count == 0)
		{
			return false;
		}

		User user = users[0];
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