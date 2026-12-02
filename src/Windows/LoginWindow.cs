using System.Threading.Tasks;
using KGUI;
using KGUI.Controls;
using SteamKit2;
using SteamKit2.Authentication;

public class LoginWindow : SteamWindow
{
	TextEntry UsernameEdit = null!;
	TextEntry PasswordEdit = null!;

	Checkbox RememberPasswordCheckbox = null!;

	Button LoginButton = null!;

	bool isLoggingIn = false;
	private AuthSession? _authSession;

	public LoginWindow(Steam client, string uuid) : base(client, uuid) {}
	
	public override void PostInitialize()
	{
		UsernameEdit = panel.GetControlByID<TextEntry>("UserNameEdit")!;
		PasswordEdit = panel.GetControlByID<TextEntry>("PasswordEdit")!;
	
		LoginButton = panel.GetControlByID<Button>("LoginButton")!;

		RememberPasswordCheckbox = panel.GetControlByID<Checkbox>("RememberPasswordCheckbox")!;

		Steam.Instance.manager.Subscribe<SteamClient.ConnectedCallback>(OnConnected);
		Steam.Instance.manager.Subscribe<SteamClient.DisconnectedCallback>(OnDisconnected);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);

		UsernameEdit.Enabled = !isLoggingIn;
		PasswordEdit.Enabled = !isLoggingIn;
		LoginButton.Enabled = !isLoggingIn && !string.IsNullOrWhiteSpace(UsernameEdit.Text) && !string.IsNullOrWhiteSpace(PasswordEdit.Text);
		RememberPasswordCheckbox.Enabled = !isLoggingIn;
	}

	void OnCancel()
	{
		windowEnvironment.RemoveWindow(this);
	}

	void OnCreateNewAccount()
	{
		System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://store.steampowered.com/join/") { UseShellExecute = true });
	}

	void OnLostPassword()
	{
		System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("https://help.steampowered.com/en/wizard/HelpWithLogin") { UseShellExecute = true });
	}

	void AttemptSteamLogin()
	{
		Console.WriteLine($"Attempting login for user '{UsernameEdit.Text}'");
		isLoggingIn = true;

		// Still connected after a rejected saved login: Connect() would drop the
		// connection (and reset isLoggingIn), so authenticate on it directly
		if (Steam.Instance.steamClient.IsConnected)
		{
			BeginAuth();
			return;
		}

		Steam.Instance.steamClient.Connect();
	}

	void OnDisconnected(SteamClient.DisconnectedCallback callback)
	{
		isLoggingIn = false;
	}

	void OnConnected(SteamClient.ConnectedCallback callback)
	{
		// Only the window whose Login button started this connect should answer it
		if (!isLoggingIn) return;

		BeginAuth();
	}

	void BeginAuth()
	{
		// Run authentication on background thread to avoid blocking UI
		_ = Task.Run(async () =>
		{
			try
			{
				Console.WriteLine("Connected to Steam, starting authentication...");

				var authenticator = new SteamGuardAuthenticator();
				_authSession = await Steam.Instance.steamClient.Authentication.BeginAuthSessionViaCredentialsAsync(new AuthSessionDetails()
				{
					Username = UsernameEdit.Text,
					Password = PasswordEdit.Text,
					Authenticator = authenticator,
					IsPersistentSession = RememberPasswordCheckbox.selected,
				});

				var pollResponse = await _authSession.PollingWaitForResultAsync(authenticator.CancelToken);

				windowEnvironment.RemoveWindow<SteamGuardWindow>("steam_guard_window");

				// Set before LogOn so OnLoggedOn always sees this user
				Steam.Instance.RememberLogin = RememberPasswordCheckbox.selected;
				Steam.Instance.CurrentUser = new User(0, pollResponse.AccountName, "", pollResponse.RefreshToken, null);

				// Logon to Steam with the access token we have received
				// Note that we are using RefreshToken for logging on here
				Steam.Instance.steamUser.LogOn(new SteamUser.LogOnDetails
				{
					Username = pollResponse.AccountName,
					AccessToken = pollResponse.RefreshToken,
					ShouldRememberPassword = RememberPasswordCheckbox.selected,
					LoginID = 0x73743039,
				});

				// This window is done; stop it from reacting to later connects
				isLoggingIn = false;
				windowEnvironment.RemoveWindow(this);
			}
			catch (System.Exception e)
			{
				Console.WriteLine(e);
				isLoggingIn = false;
			}
		});
	}
}