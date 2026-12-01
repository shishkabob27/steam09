using System.Diagnostics;
using System.Runtime.Versioning;
using KGUI;
using KGUI.SDL;
using Microsoft.Win32;
using SteamKit2;
using SteamKit2.Internal;

public partial class Steam
{
	public static Steam Instance { get; private set; }

	int loginWindowState = 0;
	int mainwindowState = 0; //0 = not shown, 1 = loading, 2 = shown

	float now = 0;
	float lastTime = 0;

	public TaskIcon TaskIcon;

	public SteamClient steamClient;
	public SteamUser steamUser;
	public SteamApps steamApps;
	public SteamFriends steamFriends;
	public SteamContent steamContent;
	public SteamCloud steamCloud;
	public PublishedFile steamPublishedFile;
	public CallbackManager manager;

	public User CurrentUser;

	readonly MainThreadContext mainThreadContext = new();

	public void Initialize()
	{
		Instance = this;
		SynchronizationContext.SetSynchronizationContext(mainThreadContext);

		CheckIfAlreadyRunning();

		CreateDirectories();

		if (OperatingSystem.IsWindows())
		{
			SetupRegistry();
			TaskIcon = new TaskIcon();
			TaskIcon.Initialize();
		}

		// Initialize Steam
		steamClient = new SteamClient();

		manager = new CallbackManager(steamClient);
		manager.Subscribe<SteamClient.DisconnectedCallback>(OnDisconnected);
		manager.Subscribe<SteamUser.LoggedOnCallback>(OnLoggedOn);
		manager.Subscribe<SteamUser.LoggedOffCallback>(OnLoggedOff);

		manager.Subscribe<SteamUser.AccountInfoCallback>(OnAccountInfo);
		manager.Subscribe<SteamFriends.FriendsListCallback>(OnFriendsList);
		manager.Subscribe<SteamFriends.ProfileInfoCallback>(OnFriendProfileInfo);
		manager.Subscribe<SteamFriends.PersonaStateCallback>(OnFriendPersonaState);
		manager.Subscribe<SteamFriends.PersonaChangeCallback>(OnFriendPersonaChange);
		manager.Subscribe<SteamFriends.FriendMsgCallback>(OnFriendMsg);
		manager.Subscribe<SteamFriends.FriendMsgHistoryCallback>(OnFriendMsgHistory);
		manager.Subscribe<SteamApps.PICSProductInfoCallback>(OnPICSProductInfo);
		manager.Subscribe<SteamApps.LicenseListCallback>(LicenseListCallback);

		steamUser = steamClient.GetHandler<SteamUser>();
		steamApps = steamClient.GetHandler<SteamApps>();
		steamFriends = steamClient.GetHandler<SteamFriends>();
		steamContent = steamClient.GetHandler<SteamContent>();
		steamCloud = steamClient.GetHandler<SteamCloud>();
		steamPublishedFile = steamClient.GetHandler<SteamUnifiedMessages>().CreateService<PublishedFile>();

		Localization.Initialize("en");

		StylesManager.Instance.LoadStylesFile(Assets.GetAssetPath("resource/steam_styles.json"));
		WindowManager.Instance.AddWindowEnvironment(new DesktopWindowEnvironment() { UUID = "desktop" });

		//if no cached login, show login window
		if (!AttemptCachedLogin())
		{
			loginWindowState = 1;
		}
	}

	void CreateDirectories()
	{
		Directory.CreateDirectory(Utils.GetAbsolutePath("appcache"));
		Directory.CreateDirectory(Utils.GetAbsolutePath("appcache/librarycache"));

		Directory.CreateDirectory(Utils.GetAbsolutePath("config"));
		Directory.CreateDirectory(Utils.GetAbsolutePath("config/avatarcache"));

		Directory.CreateDirectory(Utils.GetAbsolutePath("steamapps"));
		Directory.CreateDirectory(Utils.GetAbsolutePath("steamapps/common"));
	}

	void CheckIfAlreadyRunning()
	{
		Process[] processes = Process.GetProcessesByName("steam09");
		if (processes.Length > 1)
		{
			//check if the process has the same file path
			if (processes[0].MainModule.FileName == Process.GetCurrentProcess().MainModule.FileName)
			{
				Console.WriteLine("Steam09 is already running");
				Thread.Sleep(1000);
				Environment.Exit(0);
			}
		}
	}

	[SupportedOSPlatform("windows")]
	void SetupRegistry()
	{
		string steam09Path = Path.GetDirectoryName(Process.GetCurrentProcess().MainModule.FileName);

		//HKLM needs admin rights; without them skip these keys instead of crashing
		try
		{
			Registry.LocalMachine.CreateSubKey("Software\\WOW6432Node\\Valve\\Steam").SetValue("InstallPath", steam09Path);
			Registry.LocalMachine.CreateSubKey("Software\\WOW6432Node\\Valve\\Steam").SetValue("SteamPID", Process.GetCurrentProcess().Id);
			Registry.LocalMachine.CreateSubKey("Software\\Valve\\Steam").SetValue("InstallPath", steam09Path);
			Registry.LocalMachine.CreateSubKey("Software\\Valve\\Steam").SetValue("SteamPID", Process.GetCurrentProcess().Id);
		}
		catch (UnauthorizedAccessException)
		{
			Console.WriteLine("Not running as admin; skipping HKEY_LOCAL_MACHINE Steam keys");
		}

		Registry.CurrentUser.CreateSubKey("Software\\Classes\\steam\\Shell\\Open\\Command").SetValue("", $"{steam09Path}\\steam09.exe %1");

		Registry.CurrentUser.CreateSubKey("Software\\Valve\\Steam").SetValue("SteamExe", $"{steam09Path}\\steam09.exe");
		Registry.CurrentUser.CreateSubKey("Software\\Valve\\Steam").SetValue("SteamPath", steam09Path);

		Registry.CurrentUser.CreateSubKey("Software\\Valve\\Steam\\ActiveProcess").SetValue("pid", Process.GetCurrentProcess().Id);
		Registry.CurrentUser.CreateSubKey("Software\\Valve\\Steam\\ActiveProcess").SetValue("SteamClientDll", $"{steam09Path}\\steamclient.dll");
		Registry.CurrentUser.CreateSubKey("Software\\Valve\\Steam\\ActiveProcess").SetValue("SteamClientDll64", $"{steam09Path}\\steamclient64.dll");
	}

	void SetupGameEnvironmentVariables(uint appID)
	{
		Environment.SetEnvironmentVariable("SteamAppId", appID.ToString());
		Environment.SetEnvironmentVariable("SteamGameId", appID.ToString());
	}

	public void Shutdown()
	{
		TaskIcon?.Cleanup();
	}

	public void ShowMainWindow()
	{
		//check if user is logged in
		if (CurrentUser == null)
		{
			return;
		}

		if (mainwindowState == 1) //if main window has already been shown, don't show it again
		{
			return;
		}
		if (WindowManager.Instance.GetWindowEnvironment("desktop")?.GetWindows()?.OfType<MainWindow>().Any() == true) //if main window has already been shown, don't show it again
		{
			WindowManager.Instance.HighlightWindow<MainWindow>();
			return;
		}

		//create it next loop
		mainwindowState = 1;
	}

	public void QuitApplication()
	{
		Shutdown();
		Environment.Exit(0);
	}

	public void Loop()
	{
		while (true)
		{
			Update();
			Draw();
			WindowManager.Instance.WaitForNextFrame();
		}
	}

	public void Update()
	{
		now = Environment.TickCount / 1000f;
		float deltaTime = now - lastTime;
		lastTime = now;

		TaskIcon?.ProcessMessages();

		manager?.RunWaitCallbacks(TimeSpan.FromSeconds(0));

		//finish awaits from callbacks, downloads and UI handlers on this thread
		mainThreadContext.RunPending();

		WatchGameProcesses(deltaTime);

		if (loginWindowState == 1)
		{
			WindowManager.Instance.GetWindowEnvironment("desktop")?.AddWindow(new LoginWindow(this, "login_window"));
			loginWindowState = 2;
		}

		if (mainwindowState == 1)
		{
			//hide logging in window
			WindowManager.Instance.GetWindowEnvironment("desktop")?.RemoveWindow<LoggingInWindow>();

			// //create main window
			WindowManager.Instance.GetWindowEnvironment("desktop")?.AddWindow(new MainWindow(this, "main_window"));
			mainwindowState = 2;
		}

		WindowManager.Instance.Update(deltaTime);

		//if no windows exists and the user is not logged in, quit
		if (WindowManager.Instance.GetWindowEnvironment("desktop")?.GetWindows()?.Count == 0 && CurrentUser == null)
		{
			QuitApplication();
		}
	}

	public void Draw()
	{
		WindowManager.Instance.Draw();
	}
}