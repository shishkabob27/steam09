using KGUI;
using KGUI.Controls;

public class GamePropertiesWindow : SteamWindow
{
	public GamePropertiesWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public void SetGame(Game game)
	{
		backendWindow.SetTitle(Localization.GetString("Steam_GameProperties_Title").Replace("%game%", game.Name));

		panel.GetControlByID<Label>("HomepageLabel")!.Text = game.Homepage;
		panel.GetControlByID<Label>("DeveloperLabel")!.Text = game.Developer;

		(string manualName, string manualUrl) = (game.ManualUrl.Item1.Replace("[", "[["), game.ManualUrl.Item2);
		panel.GetControlByID<RichText>("ManualLink")!.Text = string.IsNullOrEmpty(manualUrl) ? $"[b]{manualName}[/b]" : $"[b][url={manualUrl}]{manualName}[/url][/b]";
	}

	void OnCloseButtonClicked()
	{
		windowEnvironment.RemoveWindow(this);
	}
}
