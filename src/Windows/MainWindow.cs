using System.Drawing;
using KGUI;
using KGUI.Controls;
using Newtonsoft.Json;
using Steam09.UI;

public class MainWindow : SteamWindow
{
	private static readonly string RESIZE_TEXTURE = Assets.GetAssetPath("resource/graphics/resizer.png");

	bool inBrowserWindow = false;
	bool browserInitialized = false;
	//BrowserControl browserControl;
	//Texture browserControlTexture;
	// BrowserButtonControl BackButton;
	// BrowserButtonControl ForwardButton;
	// BrowserButtonControl ReloadButton;
	// BrowserButtonControl StopButton;
	// BrowserButtonControl HomeButton;

	SolidBackground topBar = null!;

	Button GameActionButton = null!; // Install, Launch
	Button PropertiesButton = null!; // game properties

	uint selectedGameID = uint.MaxValue;
	uint selectedToolID = uint.MaxValue;

	ListView gameList = null!;
	ListView toolsList = null!;

	string currentlistView = "game";

	public bool initializedGameList = true; // reload on startup
	public bool initializedToolList = true;

	Queue<Game> gameUpdates = new Queue<Game>();

	public MainWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		backendWindow.SetTitle(Localization.GetString("Steam_Root_Title").Replace("%account%", client.CurrentUser.AccountName));

	// 	unsafe
	// 	{
	// 		Surface* browserControlSurface = SDL_Sharp.Image.IMG.Load("resources/graphics/browser_controls.png");
	// 		browserControlTexture = SDL.CreateTextureFromSurface(renderer, browserControlSurface);
	// 		SDL.FreeSurface(browserControlSurface);
	// 	}

		//browser controls

		topBar = panel.GetControlByID<SolidBackground>("topBar")!;
		// browserControl = panel.GetControlByID<BrowserControl>("browserControl");

	// 	{
	// 		BackButton = new BrowserButtonControl(panel, renderer, "backbutton", 13, 82, 16, 16, 0);
	// 		ForwardButton = new BrowserButtonControl(panel, renderer, "forwardbutton", 43, 82, 16, 16, 1);
	// 		ReloadButton = new BrowserButtonControl(panel, renderer, "reloadbutton", 73, 82, 16, 16, 2);
	// 		StopButton = new BrowserButtonControl(panel, renderer, "stopbutton", 103, 82, 16, 16, 3);
	// 		HomeButton = new BrowserButtonControl(panel, renderer, "homebutton", 133, 82, 16, 16, 4);

	// 		BackButton.OnClick = () =>
	// 		{
	// 			browser?.Back();
	// 		};
	// 		ForwardButton.OnClick = () =>
	// 		{
	// 			browser?.Forward();
	// 		};
	// 		ReloadButton.OnClick = () =>
	// 		{
	// 			browser?.Reload();
	// 		};
	// 		StopButton.OnClick = () =>
	// 		{
	// 			browser?.Stop();
	// 		};
	// 		HomeButton.OnClick = () =>
	// 		{
	// 			browser?.LoadURL("https://store.steampowered.com/");
	// 		};
	// 	}
	
		gameList = panel.GetControlByID<ListView>("LibraryList")!;
		toolsList = panel.GetControlByID<ListView>("ToolsList")!;
		toolsList.Visible = false;
		toolsList.Enabled = false;

		GameActionButton = panel.GetControlByID<Button>("GameActionButton")!;
		PropertiesButton = panel.GetControlByID<Button>("PropertiesButton")!;

	 	CreateControls();
	 	LoadFavorites();

		OnMyGamesTabSelected();
	}

	void OnTabSelected(string tabId)
	{
		switch (tabId)
		{
			case "store": OnStoreTabSelected(); break;
			case "games": OnMyGamesTabSelected(); break;
			case "tools": OnToolsTabSelected(); break;
		}
	}

	void OnStoreTabSelected()
	{
		inBrowserWindow = true;
		// browserControl.Visible = true;
		// browserControl.Enabled = true;

		// if (!browserInitialized)
		// {
		// 	browserControl.LoadURL("https://store.steampowered.com/");
		// }

		//enable browser controls
		// BackButton.Visible = true;
		// ForwardButton.Visible = true;
		// ReloadButton.Visible = true;
		// StopButton.Visible = true;
		// HomeButton.Visible = true;

		// ReloadButton.Enabled = true;
		// StopButton.Enabled = true;
		// HomeButton.Enabled = true;

		topBar.Height = 43;

		gameList.Enabled = false;
		gameList.Visible = false;

		toolsList.Enabled = false;
		toolsList.Visible = false;
	}

	void OnMyGamesTabSelected()
	{
		inBrowserWindow = false;
		// browserControl.Visible = false;
		// browserControl.Enabled = false;

		//disable browser controls
		// BackButton.Visible = false;
		// ForwardButton.Visible = false;
		// ReloadButton.Visible = false;
		// StopButton.Visible = false;
		// HomeButton.Visible = false;

		// BackButton.Enabled = false;
		// ForwardButton.Enabled = false;
		// ReloadButton.Enabled = false;
		// StopButton.Enabled = false;
		// HomeButton.Enabled = false;
		topBar.Height = 22;

		gameList.Enabled = true;
		gameList.Visible = true;

		toolsList.Enabled = false;
		toolsList.Visible = false;

		currentlistView = "game";

		//find and select the previously selected game
		GameItemControl? gameItemControl = gameList.GetChildren()
			.OfType<GameItemControl>()
			.FirstOrDefault(x => x.game != null && x.game.AppID == selectedGameID);
		if (gameItemControl != null)
		{
			panel.SetFocus(gameItemControl);
		}
	}

	void OnToolsTabSelected()
	{
		inBrowserWindow = false;
		// browserControl.Visible = false;
		// browserControl.Enabled = false;

		topBar.Height = 22;

		gameList.Enabled = false;
		gameList.Visible = false;

		toolsList.Enabled = true;
		toolsList.Visible = true;

		GameItemControl? gameItemControl = toolsList.GetChildren()
		.OfType<GameItemControl>()
		.FirstOrDefault(x => x.game != null && x.game.AppID == selectedToolID);
		if (gameItemControl != null)
		{
			panel.SetFocus(gameItemControl);
		}

		currentlistView = "tool";
	}

	void OnFriendsButtonClicked()
	{
		if (windowEnvironment.IsWindowOpen<FriendsWindow>($"friends"))
		{
			windowEnvironment.HighlightWindow<FriendsWindow>($"friends");
			return;
		}

		FriendsWindow friendsWindow = new FriendsWindow(client, "friends");
		windowEnvironment.AddWindow(friendsWindow);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);

		if (initializedGameList)
		{
			LoadGameList(gameList, "game");
			initializedGameList = false;
		}

		if (initializedToolList)
		{
			LoadGameList(toolsList, "tool");
			initializedToolList = false;
		}

		while (gameUpdates.Count > 0)
		{
			Game game = gameUpdates.Dequeue();
			UpdateGameItem(game);
		}

		{
			Game? CurrentlySelectedGame = null;
			if (currentlistView == "game")
				CurrentlySelectedGame = client.Games.Find(x => x.AppID == selectedGameID);
			else if (currentlistView == "tool")
				CurrentlySelectedGame = client.Games.Find(x => x.AppID == selectedToolID);

			if (CurrentlySelectedGame == null)
			{
				GameActionButton.Enabled = false;
				PropertiesButton.Enabled = false;
			}
			else
			{
				GameActionButton.Enabled = true;
				PropertiesButton.Enabled = true;
				
				if (CurrentlySelectedGame.Status == GameStatus.Installed)
				{
					GameActionButton.Text = Localization.GetString("Steam_Launch");
				}
				else if (CurrentlySelectedGame.Status == GameStatus.NotInstalled)
				{
					if (CurrentlySelectedGame.HasPartialDownload)
					{
						GameActionButton.Text = "Resume";
					}
					else
					{
						GameActionButton.Text = Localization.GetString("Steam_Install");
					}
				}
				else if (CurrentlySelectedGame.Status == GameStatus.Queued || CurrentlySelectedGame.Status == GameStatus.Downloading || CurrentlySelectedGame.DownloadStatus != DownloadStatus.None)
				{
					GameActionButton.Text = "Pause";
				}
			}
		}


		if (inBrowserWindow)
		{
			// BackButton.Enabled = browser.CanGoBack();
			// ForwardButton.Enabled = browser.CanGoForward();
		}
	}

	public override void Draw()
	{
		base.Draw();

		if (!inBrowserWindow)
			GameListDraw();
		
		panel.RootControl.DrawTexture(RESIZE_TEXTURE, backendWindow.GetWindowWidth() - 23, backendWindow.GetWindowHeight() - GetInternalY() - 23);
	}

	public void GameListDraw()
	{
		panel.DrawText(Fonts.SmallBold, Localization.GetString("Steam_GamesColumn"), GetInternalX() + 53, GetInternalY() + 52, Color.FromArgb(216, 222, 211));
		panel.DrawText(Fonts.SmallBold, Localization.GetString("Steam_StatusColumn"), GetInternalX() + (GetInternalWidth() / 2) - 24, GetInternalY() + 52, Color.FromArgb(216, 222, 211));
		panel.DrawText(Fonts.SmallBold, Localization.GetString("Steam_DeveloperColumn"), GetInternalX() + GetInternalWidth() - 250, GetInternalY() + 52, Color.FromArgb(216, 222, 211));
	}

	GameCategoryToggleControl CreateGameCategory(string categoryName, int index, ListView list)
	{
		GameCategoryToggleControl gameCategoryToggleControl = new GameCategoryToggleControl();
		gameCategoryToggleControl.ID = $"category_{index}_{list.ID}";
		gameCategoryToggleControl.categoryIndex = index;
		gameCategoryToggleControl.gameList = gameList;
		gameCategoryToggleControl.Text = categoryName;

		list.AddChild(gameCategoryToggleControl);
		return gameCategoryToggleControl;
	}

	void LoadGameList(ListView list, string filter)
	{
		list.Clear(false);

		Func<Game, bool> gameFilter = (game) => game.Type.Equals(filter, StringComparison.OrdinalIgnoreCase);

		//create favorites category
		GameCategoryToggleControl favoritesCategory = CreateGameCategory(Localization.GetString("Steam_GamesSection_Favorites"), 0, list);
		foreach (var game in client.Games.Where(g => g.IsFavorite && gameFilter(g)).OrderBy(g => g.SortName))
		{
			CreateGameItemControl(game, favoritesCategory);
		}

		// create categories first
		GameCategoryToggleControl installedCategory = CreateGameCategory(Localization.GetString("Steam_GamesSection_Installed"), 1, list);
		foreach (var game in client.Games.Where(g => (g.Status == GameStatus.Installed || g.Status == GameStatus.UpdatePending) && !g.IsFavorite && gameFilter(g)).OrderBy(g => g.SortName))
		{
			CreateGameItemControl(game, installedCategory);
		}

		// create not installed category
		GameCategoryToggleControl notInstalledCategory = CreateGameCategory(Localization.GetString("Steam_GamesSection_NotInstalled"), 2, list);
		foreach (var game in client.Games.Where(g => (g.Status == GameStatus.NotInstalled || g.Status == GameStatus.Queued || g.Status == GameStatus.Downloading) && !g.IsFavorite && gameFilter(g)).OrderBy(g => g.SortName))
		{
			CreateGameItemControl(game, notInstalledCategory);
		}


		//if a catagory has no games, hide it
		foreach (var child in list.GetChildren())
		{
			if (child is GameCategoryToggleControl gameCategoryToggleControl)
			{
				gameCategoryToggleControl.Visible = gameCategoryToggleControl.GetChildren().Count > 0;
			}
		}
	}

	void CreateControls()
	{
		GameActionButton.OnClick = () => OnGameAction();
		GameActionButton.Text = Localization.GetString("Steam_Launch");

		PropertiesButton.OnClick = () => OnGameProperties();
		PropertiesButton.Text = Localization.GetString("Steam_Properties");
	}

	void CreateGameItemControl(Game game, GameCategoryToggleControl parentCategory)
	{
		GameItemControl gameItemControl = new GameItemControl();
		gameItemControl.SetGame(game);
		parentCategory.AddChild(gameItemControl);
		gameItemControl.OnClick = () =>
		{
			if (inBrowserWindow) return;

			//check if mouse is over the favorite icon
			Rect favoriteIconRect = gameItemControl.GetFavoriteIconRect();
			if (favoriteIconRect.X <= gameItemControl.GetRelativeMouseX() && favoriteIconRect.X + favoriteIconRect.W >= gameItemControl.GetRelativeMouseX() && favoriteIconRect.Y <= gameItemControl.GetRelativeMouseY() && favoriteIconRect.Y + favoriteIconRect.H >= gameItemControl.GetRelativeMouseY())
			{
				game.IsFavorite = !game.IsFavorite;
				SaveFavorites();
				UpdateGameItem(game);
				return;
			}

		 	if (currentlistView == "game")
				selectedGameID = game.AppID;
			else if (currentlistView == "tool")
				selectedToolID = game.AppID;
		};
		gameItemControl.OnDoubleClick = () => OnGameAction(game.AppID);
		gameItemControl.OnRightClick = () =>
		{
			if (inBrowserWindow) return;

			//check if mouse cursor is withen bounds of the list
			//if (panel.MouseY < gameList.y || panel.MouseY > gameList.y + gameList.Height) return;

			gameItemControl.OnClick?.Invoke();
			panel.SetFocus(gameItemControl);

			PopupMenuWindow popupMenuWindow = new PopupMenuWindow(Steam.Instance, $"GameAction_{game.AppID}");
			windowEnvironment.AddWindow(popupMenuWindow);
			popupMenuWindow.AddItem(game.Status == GameStatus.Installed ? Localization.GetString("SteamUI_GamesDialog_RightClick_LaunchGames") : Localization.GetString("SteamUI_GamesDialog_RightClick_InstallGame"), (c) =>
			{
				OnGameAction(game.AppID);
			});
			popupMenuWindow.AddSeparator();
			popupMenuWindow.AddItem(game.IsFavorite ? Localization.GetString("Steam_GamesDialog_RightClick_RemoveFromFavorites") : Localization.GetString("Steam_GamesDialog_RightClick_AddToFavorites"), (c) =>
			{
				game.IsFavorite = !game.IsFavorite;
				SaveFavorites();
				UpdateGameItem(game);
			});
			popupMenuWindow.AddItem(Localization.GetString("Steam_RightClick_DeleteLocalContent"), null);
			popupMenuWindow.AddSeparator();
			popupMenuWindow.AddItem(Localization.GetString("Steam_Properties"), (c) => OnGameProperties(game.AppID));
		};
	}

	public void QueueGameUpdate(Game game)
	{
		if (!gameUpdates.Contains(game))
		{
			gameUpdates.Enqueue(game);
		}
	}

	void UpdateGameItem(Game game)
	{
		GameItemControl? gameItemControl = null;
		void walk(List<UIControl> children)
		{
			foreach (var child in children)
			{
				if (child is GameItemControl gameItem && gameItem.game.AppID == game.AppID)
				{
					gameItemControl = gameItem;
					return;
				}
				walk(child.GetChildren());
			}
		}

		ListView currentList = gameList;
		if (game.Type.Equals("tool", StringComparison.OrdinalIgnoreCase)) currentList = toolsList;

		walk(currentList.GetChildren());

		bool newItem = gameItemControl == null;
		
		int previousCategoryIndex = -1;
		if (!newItem)
			previousCategoryIndex = gameItemControl!.parent is GameCategoryToggleControl category ? category.categoryIndex : -1;

		int currentCategoryIndex = -1;
		if (game.IsFavorite)
			currentCategoryIndex = 0;
		else if (game.Status == GameStatus.Installed || game.Status == GameStatus.UpdatePending)
			currentCategoryIndex = 1;
		else if (game.Status == GameStatus.NotInstalled || game.Status == GameStatus.Queued || game.Status == GameStatus.Downloading)
			currentCategoryIndex = 2;

		GameCategoryToggleControl? newCategory = null;
		if (currentCategoryIndex != -1)
		{
			newCategory = currentList.GetChildren().OfType<GameCategoryToggleControl>().FirstOrDefault(c => c.categoryIndex == currentCategoryIndex);
		}
		
		if (newCategory == null)
		{
			throw new Exception($"Game {game.Name} does not fit in any category!");
		}

		if (!newItem && previousCategoryIndex != currentCategoryIndex)
		{
			//remove from old category
			if (gameItemControl!.parent is GameCategoryToggleControl oldCategory)
			{
				oldCategory.RemoveChild(gameItemControl);
				newCategory.AddChild(gameItemControl);
				newCategory.OrderChildren(c => (c is GameItemControl gameItem) ? string.Compare(gameItem.game.SortName, game.SortName) : 0);
				oldCategory.Visible = oldCategory.GetChildren().Count > 0;
				newCategory.Visible = true;
			}
		}
		else if (gameItemControl == null)
		{
			CreateGameItemControl(game, newCategory);
		}
		else
		{
			Console.WriteLine($"Updating game item for {game.AppID} was called but nothing changed.");
		}
	}
	
	// //called when the game is double clicked in the game list or the game action button is clicked while a game is selected
	async void OnGameAction(uint gameID = uint.MaxValue)
	{
		if (inBrowserWindow) return;

		if (gameID == uint.MaxValue)
		{
			if (currentlistView == "game")
				gameID = selectedGameID;
			else if (currentlistView == "tool")
				gameID = selectedToolID;
		}

		Game? game = client.Games.Find(x => x.AppID == gameID);
		if (game == null) return;

		if (game.Status == GameStatus.NotInstalled)
		{
			if (game.HasPartialDownload)
			{
				client.DownloadManager.DownloadGame(game.AppID);
			}
			else
			{
				if (windowEnvironment.IsWindowOpen<InstallGameWindow>($"install_wizard_{game.AppID}"))
				{
					windowEnvironment.HighlightWindow<InstallGameWindow>($"install_wizard_{game.AppID}");
					return;
				}

				InstallGameWindow installGameWindow = new InstallGameWindow(client, $"install_wizard_{game.AppID}");
				windowEnvironment.AddWindow(installGameWindow);
				installGameWindow.SetGame(game);
			}
		}
		else if (game.Status == GameStatus.Queued || game.Status == GameStatus.Downloading || game.DownloadStatus != DownloadStatus.None)
		{
			client.DownloadManager.PauseDownload(game.AppID);
		}
		else if (game.Status == GameStatus.Installed)
		{
			client.StartGame(game);
		}
	}

	void OnGameProperties(uint gameID = uint.MaxValue)
	{
		if (inBrowserWindow) return;

		if (gameID == uint.MaxValue)
		{
			if (currentlistView == "game")
				gameID = selectedGameID;
			else if (currentlistView == "tool")
				gameID = selectedToolID;
		}

		Game? game = client.Games.Find(x => x.AppID == gameID);
		if (game == null) return;

		if (windowEnvironment.IsWindowOpen<GamePropertiesWindow>($"properties_{game.AppID}"))
		{
			windowEnvironment.HighlightWindow<GamePropertiesWindow>($"properties_{game.AppID}");
			return;
		}

		GamePropertiesWindow gamePropertiesWindow = new(client, $"properties_{game.AppID}");
		windowEnvironment.AddWindow(gamePropertiesWindow);
		gamePropertiesWindow.SetGame(game);
	}

	void SaveFavorites()
	{
		List<uint> favoriteAppIds = new List<uint>();
		foreach (var game in client.Games)
		{
			if (game.IsFavorite)
			{
				favoriteAppIds.Add(game.AppID);
			}
		}

		File.WriteAllText(Utils.GetAbsolutePath($"userdata/{client.CurrentUser.SteamID}/config/favorites.json"), JsonConvert.SerializeObject(favoriteAppIds));
	}

	void LoadFavorites()
	{
		if (File.Exists(Utils.GetAbsolutePath($"userdata/{client.CurrentUser.SteamID}/config/favorites.json")))
		{
			string favoritesJson = File.ReadAllText(Utils.GetAbsolutePath($"userdata/{client.CurrentUser.SteamID}/config/favorites.json"));
			List<uint> favoriteAppIds = JsonConvert.DeserializeObject<List<uint>>(favoritesJson);
			foreach (var appId in favoriteAppIds)
			{
				Game game = client.Games.Find(x => x.AppID == appId);
				if (game != null)
				{
					game.IsFavorite = true;
				}
			}
		}
	}
}