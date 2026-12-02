using System.Drawing;
using KGUI;
using KGUI.Controls;
using SteamKit2;
using Steam09.UI;
using SteamKit2.GC.Dota.Internal;

public class FriendItemControl : UIControl
{
	public RemoteImageControl AvatarImage;
	private static readonly string AVATAR_BORDER_TEXTURE = Assets.GetAssetPath("resource/graphics/avatar_border.png");

	private const string DEFAULT_AVATAR_SHA = "fef49e7fa7e1997310d705b2a6158ff8dc1cdfeb";

	public Friend Friend;

	public bool Self = false;
	public bool DrawBackground = true;

	public int XOffset = 20;

	public int YOffset = 0;

	public FriendItemControl()
	{
	}

	public void SetSelf(User user)
	{
		Self = true;
		Friend = new Friend
		{
			SteamID = user.SteamID,
			PersonaName = user.PersonaName,
			PersonaState = EPersonaState.Online,
		};

		YOffset = 8;

		UpdateAvatarImage(user.AvatarSHA);
	}

	public void SetFriend(Friend friend)
	{
		Friend = friend;

		UpdateAvatarImage(friend.AvatarSHA);
	}

	void UpdateAvatarImage(byte[] avatarSHA)
	{
		string avatarSHAString = DEFAULT_AVATAR_SHA;
		if (avatarSHA == null || avatarSHA.Length == 0)
			avatarSHAString = DEFAULT_AVATAR_SHA;
		else
			avatarSHAString = Convert.ToHexStringLower(avatarSHA);

		if (avatarSHAString.All(c => c == '0')) avatarSHAString = DEFAULT_AVATAR_SHA;

		if (AvatarImage == null)
		{
			AvatarImage = new RemoteImageControl();
			AddChild(AvatarImage);
			AvatarImage.SetSize(32, 32);
			AvatarImage.Reposition(XOffset + 8, YOffset + 8);
		}

		AvatarImage.SetImageUrl("https://avatars.fastly.steamstatic.com/" + avatarSHAString + "_medium.jpg");
	}

	public override void Draw()
	{
		base.Draw();

		// background
		if (!Self || DrawBackground) DrawBox(XOffset, YOffset, Width - XOffset, Height, Color.FromArgb(58, 58, 60));

		// //border
		if (Friend.PersonaState == EPersonaState.Offline) DrawTextureSheet(AVATAR_BORDER_TEXTURE, XOffset + 4, YOffset + 4, 0, 0, 40, 40);
		else if (Friend.GamePlayed != 0) DrawTextureSheet(AVATAR_BORDER_TEXTURE, XOffset + 4, YOffset + 4, 2, 0, 40, 40);
		else DrawTextureSheet(AVATAR_BORDER_TEXTURE, XOffset + 4, YOffset + 4, 1, 0, 40, 40);

		//name
		DrawText(Fonts.SmallBold, Friend.PersonaName, XOffset + 50, YOffset + 6, GetStatusColor());

		//game played
		DrawText(Fonts.Small, GetStatusText(), XOffset + 50, YOffset + 18, GetStatusColor());
		if (Friend.GamePlayed != 0) DrawText(Fonts.Small, Friend.GamePlayedName, XOffset + 50, YOffset + 30, GetStatusColor());
	}

	Color GetStatusColor()
	{
		if (Friend.PersonaState == EPersonaState.Offline) return Color.FromArgb(121, 126, 121); // offline
		else if (Friend.GamePlayed != 0) return Color.FromArgb(176, 249, 80); // in-game green
		else return Color.FromArgb(142, 202, 254); // online blue
	}

	string GetStatusText()
	{
		if (Friend.PersonaState == EPersonaState.Offline) return "Last Online: " + Friend.LastOnline.AsTimeAgo();
		else if (Friend.GamePlayed != 0) return "In-Game";
		else return "Online";
	}
}