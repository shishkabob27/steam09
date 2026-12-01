using KGUI.Controls;
using System.Drawing;

public class FriendsWindow : SteamWindow
{
	FriendItemControl SelfFriendItemControl = null!;
	public List<FriendItemControl> FriendItemControls = new List<FriendItemControl>();

	ListView FriendListControl = null!;

	public FriendsWindow(Steam steam, string uuid) : base(steam, uuid) {}

	public override void PostInitialize()
	{		
		backendWindow.SetTitle($"Friends - {client.CurrentUser.AccountName}");
		
		FriendListControl = panel.GetControlByID<ListView>("friendListControl")!;


		//self
		FriendItemControl selfFriendItemControl = new FriendItemControl();
		selfFriendItemControl.SetSize(200, 48);
		selfFriendItemControl.SetSelf(client.CurrentUser);
		selfFriendItemControl.Self = true;
		selfFriendItemControl.DrawBackground = false;
		SelfFriendItemControl = selfFriendItemControl;
		FriendListControl.AddChild(selfFriendItemControl);
		FriendItemControls.Add(selfFriendItemControl);

		LoadFriendList();

		panel.SetFocus(FriendListControl);
	}

	public void LoadFriendList()
	{
		foreach (var friend in client.Friends)
		{
			FriendItemControl friendItemControl = new FriendItemControl();
			friendItemControl.SetSize(200, 48);
			friendItemControl.SetFriend(friend);

			FriendListControl.AddChild(friendItemControl);
			FriendItemControls.Add(friendItemControl);

		// 	friendItemControl.OnDoubleClick = () =>
		// 	{
		// 		steam.PendingWindows.Add(new ChatWindow(steam, $"{friend.PersonaName} - Chat", 440, 310, true, 440, 310, friend));
		// 	};
		}
	}

	public void UpdateFriend(Friend friend)
	{
		FriendItemControl? friendItemControl = FriendItemControls.Find(f => f.Friend.SteamID == friend.SteamID);
		if (friendItemControl != null)
		{
			friendItemControl.SetFriend(friend);
		}
	}
}