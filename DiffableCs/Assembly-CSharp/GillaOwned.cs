//Type is in global namespace

public static class GillaOwned
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<KeyValuePair<string, Seen>> <>9__35_0; //Field offset: 0x8
		public static Comparison<KeyValuePair<string, Seen>> <>9__35_1; //Field offset: 0x10
		public static Action<string, string, string> <>9__37_0; //Field offset: 0x18
		public static Action<string> <>9__37_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal void <CheckingNow>b__37_0(string value, string muted, string banned) { }

		internal void <CheckingNow>b__37_1(string error) { }

		internal bool <Trim>b__35_0(KeyValuePair<string, Seen> e) { }

		internal int <Trim>b__35_1(KeyValuePair<string, Seen> a, KeyValuePair<string, Seen> b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public Seen s; //Field offset: 0x10
		public string account; //Field offset: 0x18
		public Action<string, string, string> got; //Field offset: 0x20

		public <>c__DisplayClass34_0() { }

		internal void <Ask>b__0(string value, string muted, string banned) { }

		internal void <Ask>b__1(string error) { }

		internal void <Ask>b__2(string value) { }

	}

	private class Kept
	{
		public Outfit[] outfits; //Field offset: 0x10

		public Kept() { }

	}

	private class Seen
	{
		public HashSet<string> names; //Field offset: 0x10
		public bool unpublished; //Field offset: 0x18
		public long mutedUntil; //Field offset: 0x20
		public long bannedUntil; //Field offset: 0x28
		public string photon; //Field offset: 0x30
		public float at; //Field offset: 0x38
		public float asked; //Field offset: 0x3C
		public bool pending; //Field offset: 0x40

		public Seen() { }

	}

	public const string Key = null; //Field offset: 0x0
	private const int MostSeen = null; //Field offset: 0x0
	private const float AsksBurst = null; //Field offset: 0x0
	public const string Republish = null; //Field offset: 0x0
	public const string PhotonKey = null; //Field offset: 0x0
	private const float AsksEvery = null; //Field offset: 0x0
	public static float Again; //Field offset: 0x0
	public const string Tag = null; //Field offset: 0x0
	public static float Stale; //Field offset: 0x4
	public static float MuteStale; //Field offset: 0x8
	private static readonly Dictionary<string, Seen> seen; //Field offset: 0x10
	private static readonly Dictionary<string, string> photonRead; //Field offset: 0x18
	private static float askTokens; //Field offset: 0x20
	private static float askTokensAt; //Field offset: 0x24
	private static Nullable<bool> live; //Field offset: 0x28
	private static bool askingLive; //Field offset: 0x2A
	[CompilerGenerated]
	private static int <Version>k__BackingField; //Field offset: 0x2C
	public static Action<string, Action<string, string, string>, Action<string>> ReadAccount; //Field offset: 0x30
	public static Action<string, Action<string>, Action<string>> Read; //Field offset: 0x38
	public static Func<Nullable<bool>> Checking; //Field offset: 0x40

	public static int Version
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	private static GillaOwned() { }

	public static bool Allows(string account, byte id) { }

	private static void Ask(string account, Seen s) { }

	private static Nullable<bool> CheckingNow() { }

	private static Seen Entry(string account) { }

	public static int Filter(byte[] said, string account, bool trusted, byte[] shown) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static int get_Version() { }

	public static bool HasItem(string account, string item) { }

	public static HashSet<string> Known(string account) { }

	public static HashSet<string> Parse(string value) { }

	public static string PhotonOf(string account) { }

	private static void ReadFromPlayFab(string account, Action<string, string, string> done, Action<string> failed) { }

	public static bool Republished(string account) { }

	public static bool ServerMuted(string account) { }

	public static bool ServerMutedIfKnown(string account) { }

	[CompilerGenerated]
	private static void set_Version(int value) { }

	private static void Trim() { }

}

