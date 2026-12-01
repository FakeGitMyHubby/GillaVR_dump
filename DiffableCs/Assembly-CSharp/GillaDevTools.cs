//Type is in global namespace

public static class GillaDevTools
{
	public static bool OwnerOverride; //Field offset: 0x0
	public static bool FreeShop; //Field offset: 0x1
	public static bool GodMode; //Field offset: 0x2
	public static bool NoClip; //Field offset: 0x3
	public static float SpeedScale; //Field offset: 0x4
	public static int BoltsBonus; //Field offset: 0x8

	private static GillaDevTools() { }

	public static void AddBolts(int amount) { }

	public static void AddCoins(int amount) { }

	public static void GrantOwner(string playFabId) { }

	public static void SetLevel(int level) { }

	public static void SetSpeed(float scale) { }

	public static bool SpawnItem(string item, int count) { }

	public static void UnlockAllSkins() { }

	public static void UnlockEverything() { }

}

