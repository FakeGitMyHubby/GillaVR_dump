//Type is in global namespace

public static class GillaLevel
{
	private static bool loaded; //Field offset: 0x0
	private static int xp; //Field offset: 0x4
	private static Action Changed; //Field offset: 0x8
	private static Action<int, int> Gained; //Field offset: 0x10

	public static event Action Changed
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	public static event Action<int, int> Gained
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static int ForNext
	{
		 get { } //Length: 56
	}

	public static int IntoLevel
	{
		 get { } //Length: 60
	}

	public static int Level
	{
		 get { } //Length: 52
	}

	public static int Xp
	{
		 get { } //Length: 76
	}

	public static int Add(int amount, bool quiet = null) { }

	public static void add_Changed(Action value) { }

	public static void add_Gained(Action<int, int> value) { }

	public static void Adopt(int total) { }

	private static void Forget() { }

	public static int ForYou(int xp) { }

	public static int get_ForNext() { }

	public static int get_IntoLevel() { }

	public static int get_Level() { }

	public static int get_Xp() { }

	private static int LevelAt(int total) { }

	private static void Load() { }

	public static int Need(int level) { }

	public static void remove_Changed(Action value) { }

	public static void remove_Gained(Action<int, int> value) { }

	public static int TotalFor(int level) { }

}

