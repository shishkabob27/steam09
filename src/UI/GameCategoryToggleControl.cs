using System.Drawing;
using KGUI;
using KGUI.Controls;
using Steam09.UI;

public class GameCategoryToggleControl : TreeViewItem
{
	public ListView gameList = null!;

	public int categoryIndex;

	private static readonly string CATEGORY_ICON_TEXTURE = Assets.GetAssetPath("resource/graphics/category_icon.png");

	protected override int GetInitialHeight() => 30;

	public GameCategoryToggleControl()
	{
		SetIsCategory(true);
		this.Height = 30;
	}

	public override void Draw()
	{
		if (MouseOver)
		{
			if (_expanded) DrawTextureSheet(CATEGORY_ICON_TEXTURE, 12, 15, 1, 0, 14, 9);
			else DrawTextureSheet(CATEGORY_ICON_TEXTURE, 12, 15, 1, 1, 14, 9);
		}
		else
		{
			if (_expanded) DrawTextureSheet(CATEGORY_ICON_TEXTURE, 12, 15, 0, 0, 14, 9);
			else DrawTextureSheet(CATEGORY_ICON_TEXTURE, 12, 15, 0, 1, 14, 9);
		}

		DrawText(Fonts.SmallBold, Text, 28, GetInitialHeight() - 15, Color.FromArgb(196, 181, 80));

		DrawBox(29, GetInitialHeight() - 2, Width - 58, 1, Color.FromArgb(121, 126, 121));
	}

	public List<GameItemControl> GetGamesBelongingToCategory()
	{
		List<GameItemControl> gamesBelongingToCategory = new List<GameItemControl>();

		foreach (var gameControl in gameList.GetChildren().Where(x => x is GameItemControl))
		{
			if (gameControl is GameItemControl gameItemControl)
			{
				if (gameItemControl.game.IsFavorite && categoryIndex == 0)
				{
					gamesBelongingToCategory.Add(gameItemControl);
				}
				else if ((gameItemControl.game.Status == GameStatus.Installed || gameItemControl.game.Status == GameStatus.UpdatePending) && !gameItemControl.game.IsFavorite && categoryIndex == 1)
				{
					gamesBelongingToCategory.Add(gameItemControl);
				}
				else if ((gameItemControl.game.Status == GameStatus.NotInstalled || gameItemControl.game.Status == GameStatus.Queued || gameItemControl.game.Status == GameStatus.Downloading) && !gameItemControl.game.IsFavorite && categoryIndex == 2)
				{
					gamesBelongingToCategory.Add(gameItemControl);
				}
			}
		}

		return gamesBelongingToCategory;
	}

	public override void TestClickExpandButton()
	{
		_expanded = !_expanded;
	}
}