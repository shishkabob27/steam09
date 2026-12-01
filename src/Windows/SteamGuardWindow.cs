using KGUI;
using KGUI.Controls;

public class SteamGuardWindow : SteamWindow
{
	Label promptLabel = null!;
	Button enterButton = null!;
	TextEntry codeEdit = null!;
	readonly SteamGuardAuthenticator authenticator;
	readonly string prompt;
	readonly bool isConfirmationMode;

	// May be created from a background thread (SteamKit's auth flow), so all control setup happens in PostInitialize.
	public SteamGuardWindow(Steam steam, string uuid, SteamGuardAuthenticator authenticator, string prompt, bool isConfirmationMode = false) : base(steam, uuid)
	{
		this.authenticator = authenticator;
		this.prompt = prompt;
		this.isConfirmationMode = isConfirmationMode;
	}

	public override void PostInitialize()
	{
		promptLabel = panel.GetControlByID<Label>("PromptLabel")!;
		codeEdit = panel.GetControlByID<TextEntry>("CodeEdit")!;
		enterButton = panel.GetControlByID<Button>("EnterButton")!;

		promptLabel.Text = prompt;

		enterButton.Enabled = false;
		codeEdit.Enabled = !isConfirmationMode;
		enterButton.Visible = !isConfirmationMode;
		codeEdit.Visible = !isConfirmationMode;
	}

	public override void Update(float deltaTime)
	{
		base.Update(deltaTime);

		if (!isConfirmationMode && codeEdit.Text.Length == 5)
		{
			enterButton.Enabled = true;
		}
		else if (!isConfirmationMode)
		{
			enterButton.Enabled = false;
		}
	}

	void OnEnterCode()
	{
		if (codeEdit.Text.Length != 5)
		{
			return;
		}

		// Send the code to the authenticator
		authenticator?.OnCodeEntered(codeEdit.Text);

		windowEnvironment.RemoveWindow(this);
	}

	void OnCancelPressed()
	{
		if (isConfirmationMode)
		{
			authenticator?.OnConfirmationCancelled();
		}
		else
		{
			authenticator?.OnCodeCancelled();
		}

		windowEnvironment.RemoveWindow(this);
	}

	public override void OnKeyDown(KeyCode key, KeyModifier mod)
	{
		base.OnKeyDown(key, mod);

		// Handle Escape key to cancel
		if (key == KeyCode.Escape)
		{
			OnCancelPressed();
		}
	}
}