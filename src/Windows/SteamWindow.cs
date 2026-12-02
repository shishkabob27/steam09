using KGUI;
using KGUI.Controls;

public class SteamWindow : BaseWindow
{
	public Steam client;
	public SteamWindow(Steam client, string uuid) : base(uuid)
	{
		this.client = client;
	}

	// Replaces "#Key" text set in a window's XML with the localized string.
	public override void PostInitialize()
	{
		LocalizeControls(panel.RootControl);
	}

	static void LocalizeControls(UIControl control)
	{
		if (control.Text.StartsWith('#'))
			control.Text = Localization.GetString(control.Text);

		foreach (UIControl child in control.GetChildren(false))
			LocalizeControls(child);
	}
}
