//Type is in global namespace

public static class GillaLevel
{
	private const string SaveKey = null; //Field offset: 0x0
	private static bool loaded; //Field offset: 0x0
	private static int xp; //Field offset: 0x4
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x8
	[CompilerGenerated]
	private static Action<int, int> Gained; //Field offset: 0x10

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 188
		[CompilerGenerated]
		 remove { } //Length: 188
	}

	public static event Action<int, int> Gained
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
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

	public static int Add(int amount, bool quiet = null, bool boost = null) { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	[CompilerGenerated]
	public static void add_Gained(Action<int, int> value) { }

	public static void Adopt(int total) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static int ForYou(int xp) { }

	public static int get_ForNext() { }

	public static int get_IntoLevel() { }

	public static int get_Level() { }

	public static int get_Xp() { }

	private static int LevelAt(int total) { }

	private static void Load() { }

	public static int Need(int level) { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	[CompilerGenerated]
	public static void remove_Gained(Action<int, int> value) { }

	public static int TotalFor(int level) { }

}

