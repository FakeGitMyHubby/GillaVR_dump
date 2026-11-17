//Type is in global namespace

public static class NameTitles
{
	[CompilerGenerated]
	private struct <>c__DisplayClass65_0
	{
		public Transform self; //Field offset: 0x0

	}

	public const int None = null; //Field offset: 0x0
	public const int Owner = null; //Field offset: 0x0
	public const int Creator = null; //Field offset: 0x0
	public const int Beta = null; //Field offset: 0x0
	public const int Vip = null; //Field offset: 0x0
	public const int Dev = null; //Field offset: 0x0
	public const int Moderator = null; //Field offset: 0x0
	public static readonly string[] Items; //Field offset: 0x0
	private const string Key = null; //Field offset: 0x0
	public const string VipKey = null; //Field offset: 0x0
	public const string ModeratorKey = null; //Field offset: 0x0
	private static readonly bool[] given; //Field offset: 0x8
	public static bool TestAsPlayer; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "colour"})]
	public static readonly ValueTuple<string, Color32>[] All; //Field offset: 0x18
	public static readonly string[] Creators; //Field offset: 0x20
	private static int worn; //Field offset: 0x28

	public static int Count
	{
		 get { } //Length: 100
	}

	public static bool OwnsVip
	{
		 get { } //Length: 192
	}

	public static int Shown
	{
		 get { } //Length: 220
	}

	public static int Worn
	{
		 get { } //Length: 228
	}

	private static NameTitles() { }

	public static void Adopt(string[] owned) { }

	public static Color32 Colour(int id) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static int get_Count() { }

	public static bool get_OwnsVip() { }

	public static int get_Shown() { }

	public static int get_Worn() { }

	public static void GiveModerator() { }

	public static bool Given(int id) { }

	public static void GiveVip() { }

	public static string Label(int id) { }

	public static Color32 Light(int id) { }

	public static bool MayWear(int id) { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void WatchForVip() { }

	public static void Wear(int id) { }

}

