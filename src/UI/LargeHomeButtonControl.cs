using System.Drawing;
using System.Xml.Serialization;
using KGUI;
using KGUI.Controls;

public class LargeHomeButtonControl : Button
{
	[XmlAttribute("homeIndex")]
	public int homeIndex = 0;

	private static readonly string BOTTOM_BUTTONS_TEXTURE = Assets.GetAssetPath("resource/graphics/bottom_buttons.png");

	public LargeHomeButtonControl()
	{
	}

	public override void Draw()
	{
		if (mouseDown) DrawTextureSheet(BOTTOM_BUTTONS_TEXTURE, 0, 0, homeIndex, 2, 100, 52);
		else if (MouseOver) DrawTextureSheet(BOTTOM_BUTTONS_TEXTURE, 0, 0, homeIndex, 1, 100, 52);
		else DrawTextureSheet(BOTTOM_BUTTONS_TEXTURE, 0, 0, homeIndex, 0, 100, 52);

		int textX = 0;
		int textY = 38;
		Color textColor = Color.FromArgb(143, 146, 141);
		switch (homeIndex)
		{
			case 0:
				DrawText(Fonts.Default, "News", textX, textY, textColor, alignment: FontAlignment.Center, width: 100);
				break;
			case 1:
				DrawText(Fonts.Default, "Friends", textX, textY, textColor, alignment: FontAlignment.Center, width: 100);
				break;
			case 2:
				DrawText(Fonts.Default, "Servers", textX, textY, textColor, alignment: FontAlignment.Center, width: 100);
				break;
			case 3:
				DrawText(Fonts.Default, "Settings", textX, textY, textColor, alignment: FontAlignment.Center, width: 100);
				break;
			case 4:
				textX++;
				DrawText(Fonts.Default, "Support", textX, textY, textColor, alignment: FontAlignment.Center, width: 100);
				break;
		}
	}
}