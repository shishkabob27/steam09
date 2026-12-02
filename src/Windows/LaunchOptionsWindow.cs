using KGUI;
using KGUI.Controls;

public class LaunchOptionsWindow : SteamWindow
{
	Game game = null!;
	List<LaunchConfig> launchConfigs = [];
	int selectedLaunchConfig = 0;

	UIControl launchConfigList = null!;

	public LaunchOptionsWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		base.PostInitialize();

		launchConfigList = panel.GetControlByID<UIControl>("LaunchConfigList")!;
	}

	public void SetGame(Game game)
	{
		this.game = game;

		backendWindow.SetTitle(Localization.GetString("Steam_GameLaunchOptions_Title").Replace("%game%", game.Name));
	}

	public void SetLaunchConfigs(List<LaunchConfig> launchConfigs)
	{
		this.launchConfigs = launchConfigs;

		// One radio button per launch config, so these are the only controls built in code
		for (int i = 0; i < launchConfigs.Count; i++)
		{
			int index = i;
			RadioButton radioButton = new RadioButton
			{
				Y = i * 30,
				Width = 300,
				Height = 24,
				Text = launchConfigs[i].Description,
				selected = i == 0,
			};
			radioButton.OnSelected += _ => selectedLaunchConfig = index;
			launchConfigList.AddChild(radioButton);
		}

		int windowHeight = 160 + Math.Max(0, launchConfigs.Count - 2) * 30;
		backendWindow.SetWindowSize(400, windowHeight);
	}

	void OnCancel()
	{
		game.LaunchAppTaskStatus = LaunchAppTaskStatus.None;
		windowEnvironment.RemoveWindow(this);
	}

	void Launch()
	{
		client.BeginLaunchGame(game, launchConfigs[selectedLaunchConfig]);
		windowEnvironment.RemoveWindow(this);
	}
}
