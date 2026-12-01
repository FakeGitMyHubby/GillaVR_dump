//Type is in global namespace

public static class GillaStashSave
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GetUserDataResult> <>9__44_0; //Field offset: 0x8
		public static Action<PlayFabError> <>9__44_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Read>b__44_0(GetUserDataResult result) { }

		internal void <Read>b__44_1(PlayFabError error) { }

	}

	private struct <>c__DisplayClass162_0
	{
		public GameObject root; //Field offset: 0x0
		public Transform top; //Field offset: 0x8

	}

	private sealed class <>c__DisplayClass30_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal bool <Add>b__0(ValueTuple<string, int> i) { }

	}

	private sealed class <>c__DisplayClass31_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal bool <Take>b__0(ValueTuple<string, int> i) { }

	}

	private sealed class <>c__DisplayClass34_0
	{
		public string label; //Field offset: 0x10
		public Action<bool> done; //Field offset: 0x18

		public <>c__DisplayClass34_0() { }

		internal void <TakeConfirmed>b__0(bool ok) { }

	}

	private static List<ValueTuple<string, int>> items; //Field offset: 0x0
	private static int rev; //Field offset: 0x8
	private static int baseRev; //Field offset: 0xC
	private static bool reading; //Field offset: 0x10
	private static bool read; //Field offset: 0x11
	private static bool testing; //Field offset: 0x12
	private static bool saving; //Field offset: 0x13
	private static float nextTry; //Field offset: 0x14
	private static float changedAt; //Field offset: 0x18
	private static int readFails; //Field offset: 0x1C
	private static Action Changed; //Field offset: 0x20
	private static int tickedAt; //Field offset: 0x28
	private static float unsavedReadAt; //Field offset: 0x2C
	private static bool unsavedWas; //Field offset: 0x30

	public static event Action Changed
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static int Count
	{
		 get { } //Length: 396
	}

	public static IReadOnlyList<ValueTuple<string, int>> Items
	{
		 get { } //Length: 92
	}

	public static string NotReady
	{
		 get { } //Length: 408
	}

	private static GillaStashSave() { }

	internal static int <Read>g__Of|44_2(List<ValueTuple<string, int>> list, string label) { }

	public static bool Add(string label) { }

	public static void add_Changed(Action value) { }

	private static void Changed_(bool unsaved) { }

	public static int CountOf(string label) { }

	public static bool Fits(int more) { }

	private static void Fresh() { }

	public static int get_Count() { }

	public static IReadOnlyList<ValueTuple<string, int>> get_Items() { }

	public static string get_NotReady() { }

	private static void Load() { }

	private static List<ValueTuple<string, int>> Parse(string s, out int number) { }

	private static void Read() { }

	public static void remove_Changed(Action value) { }

	private static void Save(Action<bool> then = null) { }

	public static bool Take(string label) { }

	public static bool TakeConfirmed(string label, Action<bool> done) { }

	public static void Tick() { }

	private static bool Unsaved() { }

	private static string Write(List<ValueTuple<string, int>> list, int number) { }

}

