//Type is in global namespace

public static class GillaCaveFuses
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GetUserDataResult> <>9__25_0; //Field offset: 0x8
		public static Action<PlayFabError> <>9__25_1; //Field offset: 0x10
		public static Action<PlayFabError> <>9__26_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <Read>b__25_0(GetUserDataResult result) { }

		internal void <Read>b__25_1(PlayFabError error) { }

		internal void <Save>b__26_1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass41_0
	{
		public GillaBotReport <>4__this; //Field offset: 0x10
		public Waiting w; //Field offset: 0x18

		public <>c__DisplayClass41_0() { }

		internal void <Send>b__0(string json) { }

		internal void <Send>b__1(string why) { }

	}

	public const int Count = null; //Field offset: 0x0
	private const string Key = null; //Field offset: 0x0
	private const string UnsavedKey = null; //Field offset: 0x0
	private const string DataKey = null; //Field offset: 0x0
	private const float SaveRetry = null; //Field offset: 0x0
	private static int bits; //Field offset: 0x0
	private const int All = null; //Field offset: 0x0
	private static bool reading; //Field offset: 0x4
	private static bool read; //Field offset: 0x5
	private static bool testing; //Field offset: 0x6
	private static float nextTry; //Field offset: 0x8
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x10

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static bool AllIn
	{
		 get { } //Length: 88
	}

	public static int Bits
	{
		 get { } //Length: 200
	}

	public static int Done
	{
		 get { } //Length: 132
	}

	private static GillaCaveFuses() { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	public static bool get_AllIn() { }

	public static int get_Bits() { }

	public static int get_Done() { }

	public static bool In(int socket) { }

	public static void Put(int socket) { }

	private static void Read() { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	private static void Save() { }

	private static void Set(int to, bool unsaved) { }

	public static void Tick() { }

}

