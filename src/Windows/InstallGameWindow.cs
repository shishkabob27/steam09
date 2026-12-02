using KGUI;
using KGUI.Controls;

public class InstallGameWindow : SteamWindow
{
	Game game = null!;

	Button backButton = null!;
	Button nextButton = null!;

	UIControl infoScreen = null!;
	UIControl shortcutsScreen = null!;

	int screen = 0; //0 - info, 1 - shortcuts

	public InstallGameWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		base.PostInitialize();

		backButton = panel.GetControlByID<Button>("BackButton")!;
		nextButton = panel.GetControlByID<Button>("NextButton")!;
		infoScreen = panel.GetControlByID<UIControl>("InfoScreen")!;
		shortcutsScreen = panel.GetControlByID<UIControl>("ShortcutsScreen")!;

		panel.GetControlByID<Label>("SpaceAvailableLabel")!.Text = $"{GetDiskSpaceAvailable()} MB";

		ShowScreen(0);
	}

	public void SetGame(Game game)
	{
		this.game = game;

		backendWindow.SetTitle(Localization.GetString("Steam_InstallAppWizard_Title").Replace("%game%", game.Name));
		panel.GetControlByID<Label>("InstallInfoLabel")!.Text = Localization.GetString("Steam_InstallGameInfo").Replace("%game%", game.Name);
		panel.GetControlByID<Label>("SpaceRequiredLabel")!.Text = $"{game.EstimatedSize / 1024 / 1024:F0} MB";
	}

	void ShowScreen(int newScreen)
	{
		screen = newScreen;
		infoScreen.Visible = screen == 0;
		shortcutsScreen.Visible = screen == 1;
		backButton.Enabled = screen > 0;
		nextButton.Text = Localization.GetString(screen == 0 ? "WizardPanel_Next" : "Steam_Install");
	}

	void OnBack()
	{
		ShowScreen(0);
	}

	void OnNext()
	{
		if (screen == 0)
		{
			ShowScreen(1);
		}
		else
		{
			_ = client.DownloadManager.DownloadGame(game.AppID);
			windowEnvironment.RemoveWindow(this);
		}
	}

	void OnCancel()
	{
		windowEnvironment.RemoveWindow(this);
	}

	static int GetDiskSpaceAvailable() //In MB
	{
		DriveInfo drive = new DriveInfo(Path.GetPathRoot(Utils.GetAbsolutePath("steamapps"))!);
		return (int)(drive.TotalFreeSpace / 1024 / 1024);
	}
}
