//Type is in global namespace

public static class GillaStashSave
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GetUserDataResult> <>9__33_0; //Field offset: 0x8
		public static Action<PlayFabError> <>9__33_1; //Field offset: 0x10
		public static Action<PlayFabError> <>9__34_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <Read>b__33_0(GetUserDataResult result) { }

		internal void <Read>b__33_1(PlayFabError error) { }

		internal void <Save>b__34_1(PlayFabError error) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass144_0
	{
		public GameObject root; //Field offset: 0x0
		public Transform top; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal bool <Add>b__0(ValueTuple<string, int> i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <Take>b__0(ValueTuple<string, int> i) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal bool <Read>b__2(ValueTuple<string, int> i) { }

	}

	public const int Holds = null; //Field offset: 0x0
	private const int MostKinds = null; //Field offset: 0x0
	private const float SaveRetry = null; //Field offset: 0x0
	private const float SaveAfter = null; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "count"})]
	private static List<ValueTuple<string, int>> items; //Field offset: 0x0
	private const string BaseKey = null; //Field offset: 0x0
	private const string UnsavedKey = null; //Field offset: 0x0
	private const string Key = null; //Field offset: 0x0
	private const string DataKey = null; //Field offset: 0x0
	private static int rev; //Field offset: 0x8
	private static int baseRev; //Field offset: 0xC
	private static bool reading; //Field offset: 0x10
	private static bool read; //Field offset: 0x11
	private static bool testing; //Field offset: 0x12
	private static float nextTry; //Field offset: 0x14
	private static float changedAt; //Field offset: 0x18
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x20

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 188
		[CompilerGenerated]
		 remove { } //Length: 188
	}

	public static int Count
	{
		 get { } //Length: 380
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "count"})]
	public static IReadOnlyList<ValueTuple<string, int>> Items
	{
		 get { } //Length: 76
	}

	public static bool Add(string label) { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	private static void Changed_(bool unsaved) { }

	public static int CountOf(string label) { }

	public static bool Fits(int more) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	public static int get_Count() { }

	public static IReadOnlyList<ValueTuple<string, int>> get_Items() { }

	private static void Load() { }

	private static List<ValueTuple<string, int>> Parse(string s, out int number) { }

	private static void Read() { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	private static void Save() { }

	public static bool Take(string label) { }

	public static void Tick() { }

	private static string Write(List<ValueTuple<string, int>> list, int number) { }

}

