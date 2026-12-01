using KGUI;
using KGUI.Controls;
using SDL;

public class PopupMenuWindow : SteamWindow
{
	public override bool isPopupWindow { get { return true; } }

	ListView list = null!;

	public PopupMenuWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{
		list = panel.GetControlByID<ListView>("list")!;
		//move window to mouse position
		float mX, mY = 0;
		unsafe
		{
			SDL3.SDL_GetGlobalMouseState(&mX, &mY);
		}

		backendWindow.SetWindowPosition((int)mX, (int)mY);
	}

	public void AddItem(string text, Action<PopupButtonControl>? onClick)
	{
		PopupButtonControl button = new();
		button.Text = text;
		list.AddChild(button);

		if (onClick != null)
		{
			button.OnClick += () =>
			{
				onClick(button);
				windowEnvironment.RemoveWindow(this);
			};
		}

		AdjustSize();
	}

	public void AddSeparator()
	{
		Divider divider = new Divider();
		divider.paddingX = 5;
		divider.Height = 3;
		list.AddChild(divider);

		AdjustSize();
	}

	void AdjustSize()
	{
		int maxWidth = 0;
		foreach (var child in list.GetChildren())
		{
			int childWidth = child.MeasureTextWidth(Fonts.Default, child.Text) + PopupButtonControl.TextPaddingX * 2;
			if (childWidth > maxWidth) maxWidth = childWidth;
		}
		var insets = Chrome.PopupContent;
		backendWindow.SetWindowSize(maxWidth + insets.Left + insets.Right, list.CalculateContentHeight() + insets.Top + insets.Bottom);
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);

		if (!KeyboardFocus)
		{
			windowEnvironment.RemoveWindow(this);
		}
	}
}