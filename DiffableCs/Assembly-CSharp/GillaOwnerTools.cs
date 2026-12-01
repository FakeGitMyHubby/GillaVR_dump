//Type is in global namespace

public static class GillaOwnerTools
{
	public static bool ForceOwner; //Field offset: 0x0
	public static bool ForceModerator; //Field offset: 0x1
	public static bool MenuUnlocked; //Field offset: 0x2

	public static bool IsAdmin
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	public static bool IsModerator
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	public static bool IsOwner
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	public static void BanPlayer(string playFabId, string reason) { }

	public static bool get_IsAdmin() { }

	public static bool get_IsModerator() { }

	public static bool get_IsOwner() { }

	public static void KickAll() { }

	public static void OpenMenu() { }

	public static void set_IsAdmin(bool value) { }

	public static void set_IsModerator(bool value) { }

	public static void set_IsOwner(bool value) { }

}

