using System.Drawing;
using KGUI;
using KGUI.Controls;

public class PopupButtonControl : UIControl
{
	public const int TextPaddingX = 6;
	public PopupButtonControl()
	{
		this.Height = 24;
	}

	public override void Draw()
	{
		base.Draw();

		if (MouseOver) DrawBox(0, 0, Width, Height, Color.FromArgb(147, 134, 59));
		DrawText(Fonts.Default, Text, TextPaddingX, 7, Color.FromArgb(255, 255, 255));
	}
}