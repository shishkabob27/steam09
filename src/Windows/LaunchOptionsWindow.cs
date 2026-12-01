using KGUI;
using KGUI.Controls;

public class LaunchOptionsWindow : SteamWindow
{
	Game game = null!;
	List<LaunchConfig> launchConfigs = [];
	int selectedLaunchConfig = -1;

	Button launchButton = null!;
	Button cancelButton = null!;

	List<RadioButton> radioButtons = new List<RadioButton>();

	public LaunchOptionsWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		launchButton = panel.GetControlByID<Button>("launchbutton")!;
		cancelButton = panel.GetControlByID<Button>("cancelbutton")!;

		launchButton.Text = Localization.GetString("Steam_Launch");
		cancelButton.Text = Localization.GetString("vgui_Cancel");

		launchButton.OnClick += Launch;
		cancelButton.OnClick += () =>
		{
			game.LaunchAppTaskStatus = LaunchAppTaskStatus.None;
			windowEnvironment.RemoveWindow(this);
		};
	}

	public void SetGame(Game game)
	{
		this.game = game;

		backendWindow.SetTitle(Localization.GetString("Steam_GameLaunchOptions_Title").Replace("%game%", game.Name));
	}

	public void SetLaunchConfigs(List<LaunchConfig> launchConfigs)
	{
		this.launchConfigs = launchConfigs;

		foreach (LaunchConfig launchConfig in launchConfigs)
		{
			RadioButton radioButton = new RadioButton();
			radioButton.X = 20;
			radioButton.Y = 32 + radioButtons.Count * 30;
			radioButton.Width = 300;
			radioButton.Height = 24;
			radioButton.Text = launchConfig.Description;
			radioButtons.Add(radioButton);
			panel.RootControl.AddChild(radioButton);
			radioButton.OnSelected += (selected) =>
			{
				selectedLaunchConfig = radioButtons.IndexOf(radioButton);
			};
		}

		int windowHeight = 160 + Math.Max(0, launchConfigs.Count - 2) * 30;
		backendWindow.SetWindowSize(400, windowHeight);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);

		if (radioButtons.Count == 0)
			return;

		if (selectedLaunchConfig == -1)
		{
			radioButtons[0].selected = true;
			selectedLaunchConfig = 0;
		}
	}

	public override void Draw()
	{
		base.Draw();

		int y = 40;
		foreach (RadioButton radioButton in radioButtons)
		{
			radioButton.Draw();
			y += 30;
		}
	}

	public void Launch()
	{
		client.BeginLaunchGame(game, launchConfigs[selectedLaunchConfig]);
		windowEnvironment.RemoveWindow(this);
	}
}