//Type is in global namespace

public static class Cosmetics
{
	public const int Slots = null; //Field offset: 0x0
	private static readonly byte[] worn; //Field offset: 0x0
	private static bool loaded; //Field offset: 0x8
	public static byte[] Disguise; //Field offset: 0x10

	public static byte Face
	{
		 get { } //Length: 80
	}

	public static byte Head
	{
		 get { } //Length: 80
	}

	public static string WornNames
	{
		 get { } //Length: 472
	}

	private static Cosmetics() { }

	public static void Adopt(string[] names) { }

	public static byte get_Face() { }

	public static byte get_Head() { }

	public static string get_WornNames() { }

	public static byte In(CosmeticSlot slot) { }

	public static bool IsWearing(byte id) { }

	private static string Key(CosmeticSlot slot) { }

	private static void Load() { }

	private static void Set(CosmeticSlot slot, byte id) { }

	public static void TakeOff(CosmeticSlot slot) { }

	public static void Wear(string name) { }

	public static void Wear(byte id) { }

}

