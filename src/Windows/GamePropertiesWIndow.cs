using System.Drawing;
using KGUI;
using KGUI.Controls;

public class GamePropertiesWindow : SteamWindow
{
	Game _game = null!;

	Button closeButton = null!;

	int tabIndex = 0;

	public GamePropertiesWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{

		closeButton = panel.GetControlByID<Button>("CloseButton")!;
		closeButton.Text = Localization.GetString("Steam_GameProperties_Close");


		// tabList = new TabList(panel, renderer, "tablist", 8, 54, 516, 320);
		// panel.AddControl(tabList);

		// tabList.GetChildren().Add(new TabItem(panel, renderer, "tabitem_general", 0, 0, 98, 22, Localization.GetString("Steam_GameProperties_GeneralTab"), tabList));
		// tabList.GetChildren().Add(new TabItem(panel, renderer, "tabitem_updates", 0, 0, 98, 22, Localization.GetString("Steam_GameProperties_UpdatesTab"), tabList));
		// tabList.GetChildren().Add(new TabItem(panel, renderer, "tabitem_localfiles", 0, 0, 98, 22, Localization.GetString("Steam_GameProperties_LocalFilesTab"), tabList));
		// tabList.GetChildren().Add(new TabItem(panel, renderer, "tabitem_language", 0, 0, 98, 22, Localization.GetString("Steam_GameProperties_LanguageTab"), tabList));

		// tabList.SetTabSelected("tabitem_general", true);

		// tabList.OnTabSelected = OnTabSelected;

		// foreach (var tabItem in tabList.GetChildren())
		// {
		// 	panel.AddControl(tabItem);
		// }
	}

	public void SetGame(Game game)
	{
		this._game = game;
		backendWindow.SetTitle(Localization.GetString("Steam_GameProperties_Title").Replace("%game%", game.Name));
	}

	public void OnTabSelected(string tabName)
	{
		//tabIndex = tabList.GetChildren().IndexOf(tabList.GetChildren().Find(x => x.ControlName == tabName));
	}

	public override void Draw()
	{
		base.Draw();

		if (tabIndex == 0) // General
		{
			panel.DrawText(Fonts.Default, Localization.GetString("Steam_Game_Homepage"), 32, 79, Color.FromArgb(218, 222, 214));
			panel.DrawText(Fonts.Default, _game.Homepage, 156, 79, Color.FromArgb(255, 255, 255, 255));

			panel.DrawText(Fonts.Default, Localization.GetString("Steam_Game_Developer"), 32, 109, Color.FromArgb(218, 222, 214));
			panel.DrawText(Fonts.Default, _game.Developer, 156, 109, Color.FromArgb(255, 255, 255, 255));

			panel.DrawText(Fonts.Default, Localization.GetString("Steam_Game_Manual"), 32, 137, Color.FromArgb(218, 222, 214));
			panel.DrawText(Fonts.Default, _game.ManualUrl.Item1, 156, 137, Color.FromArgb(255, 255, 255, 255));
		}
	}

	void OnCloseButtonClicked()
	{
		windowEnvironment.RemoveWindow(this);
	}
}