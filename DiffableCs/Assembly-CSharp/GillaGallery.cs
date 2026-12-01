//Type is in global namespace

public static class GillaGallery
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<string> <>9__50_2; //Field offset: 0x8
		public static Comparison<List<string>> <>9__50_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <FindLeftovers>b__50_1(List<string> a, List<string> b) { }

		internal int <FindLeftovers>b__50_2(string a, string b) { }

	}

	private sealed class <>c__DisplayClass32_0
	{
		public List<List<string>> left; //Field offset: 0x10
		public string album; //Field offset: 0x18
		public string halfway; //Field offset: 0x20
		public Action <>9__1; //Field offset: 0x28

		public <>c__DisplayClass32_0() { }

		internal void <Begin>b__0(object _) { }

		internal void <Begin>b__1() { }

	}

	private sealed class <>c__DisplayClass33_0
	{
		public string file; //Field offset: 0x10
		public string album; //Field offset: 0x18
		public Job job; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		internal void <Save>b__0() { }

	}

	private struct <>c__DisplayClass50_0
	{
		public Vector3 foot; //Field offset: 0x0
		public GillaFuseBox <>4__this; //Field offset: 0x10
		public Vector3 side; //Field offset: 0x18

	}

	private struct <>c__DisplayClass50_0
	{
		public string prefix; //Field offset: 0x0
		public Dictionary<string, List<string>> byName; //Field offset: 0x8

	}

	private sealed class Job
	{
		public readonly TaskCompletionSource<bool> task; //Field offset: 0x10
		public readonly List<Action<bool, string>> told; //Field offset: 0x18
		public bool finished; //Field offset: 0x20
		public bool ok; //Field offset: 0x21
		public string where; //Field offset: 0x28

		public Job() { }

	}

	public static string RootForTest; //Field offset: 0x0
	private static readonly int[] TryAgainAfter; //Field offset: 0x8
	private static readonly Queue<Action> queue; //Field offset: 0x10
	private static bool working; //Field offset: 0x18
	private static int saved; //Field offset: 0x1C
	private static int failed; //Field offset: 0x20
	private static int rescued; //Field offset: 0x24
	private static int dropped; //Field offset: 0x28
	private static int busy; //Field offset: 0x2C
	private static int handedOff; //Field offset: 0x30
	private static string lastWhere; //Field offset: 0x38
	private static string lastTrouble; //Field offset: 0x40
	private static string root; //Field offset: 0x48
	private static Timer rescueLater; //Field offset: 0x50
	private static AndroidJavaClass java; //Field offset: 0x58
	private static readonly Dictionary<string, Job> jobs; //Field offset: 0x60

	public static int Busy
	{
		 get { } //Length: 96
	}

	public static int Dropped
	{
		 get { } //Length: 96
	}

	public static int Failed
	{
		 get { } //Length: 96
	}

	public static int HandedOff
	{
		 get { } //Length: 96
	}

	public static string LastTrouble
	{
		 get { } //Length: 88
	}

	public static string LastWhere
	{
		 get { } //Length: 88
	}

	public static int Rescued
	{
		 get { } //Length: 96
	}

	public static int Saved
	{
		 get { } //Length: 96
	}

	private static GillaGallery() { }

	internal static void <FindLeftovers>g__Look|50_0(string dir, bool livsTemporary, ref <>c__DisplayClass50_0 unnamed_param_2) { }

	private static void Begin() { }

	private static void Delete(string file) { }

	private static void Enqueue(Action work) { }

	public static List<List<string>> FindLeftovers(string temporary, string halfway, string prefix) { }

	private static string FreeName(string folder, string name) { }

	public static int get_Busy() { }

	public static int get_Dropped() { }

	public static int get_Failed() { }

	public static int get_HandedOff() { }

	public static string get_LastTrouble() { }

	public static string get_LastWhere() { }

	public static int get_Rescued() { }

	public static int get_Saved() { }

	public static bool HasIndex(string path) { }

	private static string KeyOf(string file) { }

	private static ValueTuple<string, string> KindOf(string file) { }

	private static Task<bool> LivsOwnWay(string file, string album, Action<bool, string> done) { }

	private static string Put(string file, string album, out string why) { }

	private static string PutInFolder(string file, string dir, string name, out string why) { }

	private static bool ReadAll(Stream s, byte[] into, int at, int count) { }

	private static void RemoveIfEmpty(string dir) { }

	public static ValueTuple<int, int, int> Rescue(List<List<string>> leftovers, string album, string halfway) { }

	public static Task<bool> Save(string file, string album, Action<bool, string> done) { }

	private static bool SaveNow(string file, string album, out string where) { }

	private static long SizeOf(string f) { }

	public static bool WaitForHandOff(int before, int ms) { }

	private static void Work() { }

}

