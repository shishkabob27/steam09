using System.Drawing;
using KGUI;
using KGUI.Controls;
using Steam09.UI;

public class GameItemControl : UIControl
{
	public Game game = null!;
	RemoteImageControl gameIconControl;
	public bool highlighted = false;

	private static readonly string FAVORITE_BUTTON_TEXTURE = Assets.GetAssetPath("resource/graphics/favorite_button.png");

	public GameItemControl()
	{
		Height = 20;

		gameIconControl = new RemoteImageControl();
		gameIconControl.SetSize(16, 16);
		gameIconControl.Reposition(29, 2);
		gameIconControl.AcceptMouseEvents = false;
		gameIconControl.ManualDraw = true;
		AddChild(gameIconControl);
	}

	public void SetGame(Game game)
	{
		this.game = game;
		gameIconControl.SetImageUrl(game.IconUrl);
	}

	public override void Draw()
	{
		base.Draw();

		if (Focused)
		{
			DrawBox(27, 0, Width - 54, Height, Color.FromArgb(47, 49, 45));
		}

		gameIconControl.Draw();

		Color textColor = Color.FromArgb(230, 236, 224);
		if (game.Status == GameStatus.NotInstalled && !game.HasPartialDownload) textColor = Color.FromArgb(121, 126, 121);

		Color downloadStatusColor = textColor;
		if (game.Status == GameStatus.Queued || game.Status == GameStatus.Downloading || game.DownloadStatus != DownloadStatus.None || game.HasPartialDownload) downloadStatusColor = Color.FromArgb(196, 181, 80);
		DrawText(Fonts.Default, game.Name, 49, 3, textColor);
		DrawText(Fonts.Default, game.GetStatusString(), (Width / 2) - 24, 3, downloadStatusColor);
		DrawText(Fonts.Default, game.Developer, (Width - 248), 3, (game.Status == GameStatus.NotInstalled && !game.HasPartialDownload) ? textColor : Color.FromArgb(255, 255, 255));

		DrawTextureSheet(FAVORITE_BUTTON_TEXTURE, (Width / 2) - 44, 2, game.IsFavorite ? 1 : 0, 0, 16, 16);
	}

	public Rect GetFavoriteIconRect()
	{
		return new Rect{ X = (Width / 2) - 44, Y = 2, W = 16, H = 16 };
	}
}