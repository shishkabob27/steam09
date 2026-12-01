using System.Drawing;
using KGUI;
using KGUI.Controls;

public class InstallGameWindow : SteamWindow
{
	Game game = null!;

	Button backButton = null!;
	Button nextButton = null!;
	Button cancelButton = null!;

	int screen = 0; //0 - info, 1 - shortcuts

	string gameSize = ""; //In MB
	int diskSpaceAvailable; //In MB

	public InstallGameWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		backButton = panel.GetControlByID<Button>("BackButton")!;
		nextButton = panel.GetControlByID<Button>("NextButton")!;
		cancelButton = panel.GetControlByID<Button>("CancelButton")!;

		backButton.Text = Localization.GetString("WizardPanel_Back");
		cancelButton.Text = Localization.GetString("vgui_Cancel");

		backButton.Enabled = false;

		backButton.OnClick += () =>
		{
			screen = 0;
			backButton.Enabled = false;
		};

		nextButton.OnClick += () =>
		{
			if (screen == 0)
			{
				backButton.Enabled = true;
				screen = 1;
			}
			else if (screen == 1)
			{
				_ = client.DownloadManager.DownloadGame(game.AppID);
				windowEnvironment.RemoveWindow(this);
			}
		};

		cancelButton.OnClick += () =>
		{
			windowEnvironment.RemoveWindow(this);
		};

		GetDiskSpaceAvailable();
	}

	public void SetGame(Game game)
	{
		this.game = game;
		gameSize = (game.EstimatedSize / 1024 / 1024).ToString("F0");

		backendWindow.SetTitle(Localization.GetString("Steam_InstallAppWizard_Title").Replace("%game%", game.Name));
	}

	public override void Draw()
	{
		base.Draw();

		if (game == null) return;

		nextButton.Text = screen == 0 ? Localization.GetString("WizardPanel_Next") : Localization.GetString("Steam_Install");

		if (screen == 0)
		{
			//draw info screen
			panel.DrawText(Fonts.Default, Localization.GetString("Steam_InstallGameInfo").Replace("%game%", game.Name), 30, 56, Color.FromArgb(255, 255, 255, 255));

			panel.DrawText(Fonts.Default, Localization.GetString("Steam_ScanCDKey_SpaceRequired"), 30, 120, Color.FromArgb(255, 255, 255, 255));
			panel.DrawText(Fonts.Default, Localization.GetString("Steam_ScanCDKey_SpaceAvailable"), 30, 145, Color.FromArgb(255, 255, 255, 255));

			panel.DrawText(Fonts.Default, $"{gameSize} MB", (GetInternalWidth() / 2) + 10, 120, Color.FromArgb(255, 255, 255, 255));
			panel.DrawText(Fonts.Default, $"{diskSpaceAvailable} MB", (GetInternalWidth() / 2) + 10, 145, Color.FromArgb(255, 255, 255, 255));
		}
		else if (screen == 1)
		{
			panel.DrawText(Fonts.Default, $"TODO: Shortcuts screen", 30, 56, Color.FromArgb(255, 255, 255, 255));
		}
	}

	void GetDiskSpaceAvailable()
	{
		string currentDrive = Environment.CurrentDirectory.Substring(0, 3);

		//get drive info
		DriveInfo drive = new DriveInfo(currentDrive);
		diskSpaceAvailable = (int)(drive.TotalFreeSpace / 1024 / 1024);
	}
}