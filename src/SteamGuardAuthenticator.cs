using System;
using System.Threading.Tasks;
using KGUI;
using SteamKit2.Authentication;

// SteamKit calls these from its auth flow (a background thread); KGUI's AddWindow is thread-safe.
public class SteamGuardAuthenticator : IAuthenticator
{
	private TaskCompletionSource<string>? currentCodeTask;

	readonly CancellationTokenSource cancelled = new();

	public CancellationToken CancelToken => cancelled.Token;

	/// <inheritdoc />
	public Task<string> GetDeviceCodeAsync(bool previousCodeWasIncorrect)
	{
		Console.WriteLine("Received device code request...");
		if (previousCodeWasIncorrect)
		{
			Console.Error.WriteLine("The previous 2-factor auth code you have provided is incorrect.");
		}

		currentCodeTask = new TaskCompletionSource<string>();
		ShowWindow("Please enter the code from your authenticator");
		return currentCodeTask.Task;
	}

	/// <inheritdoc />
	public Task<string> GetEmailCodeAsync(string email, bool previousCodeWasIncorrect)
	{
		Console.WriteLine("Received email code request...");
		if (previousCodeWasIncorrect)
		{
			Console.Error.WriteLine("The previous 2-factor auth code you have provided is incorrect.");
		}

		currentCodeTask = new TaskCompletionSource<string>();
		ShowWindow($"Please enter the code sent to {email}");
		return currentCodeTask.Task;
	}

	/// <inheritdoc />
	public Task<bool> AcceptDeviceConfirmationAsync()
	{
		Console.WriteLine("Received device confirmation request...");
		ShowWindow("Please approve this login on your Steam Mobile App...", isConfirmationMode: true);
		return Task.FromResult(true);
	}

	public void OnCodeEntered(string code)
	{
		currentCodeTask?.SetResult(code);
		currentCodeTask = null;
	}

	public void OnCodeCancelled()
	{
		currentCodeTask?.SetException(new OperationCanceledException("Steam Guard authentication was cancelled"));
		currentCodeTask = null;
	}

	public void OnConfirmationCancelled()
	{
		cancelled.Cancel();
	}

	void ShowWindow(string prompt, bool isConfirmationMode = false)
	{
		WindowManager.Instance.GetWindowEnvironment("desktop")?.AddWindow(new SteamGuardWindow(Steam.Instance, "steam_guard_window", this, prompt, isConfirmationMode));
	}
}
