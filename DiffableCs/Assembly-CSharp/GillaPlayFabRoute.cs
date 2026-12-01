//Type is in global namespace

public static class GillaPlayFabRoute
{
	private sealed class <>c__DisplayClass42_0
	{
		public Nullable<bool> direct; //Field offset: 0x10
		public Nullable<bool> worker; //Field offset: 0x12
		public Nullable<bool> pages; //Field offset: 0x14
		public string why; //Field offset: 0x18

		public <>c__DisplayClass42_0() { }

		internal void <TryWays>b__1(bool ok) { }

		internal void <TryWays>b__2(bool ok) { }

		internal void <TryWays>b__3(bool ok) { }

		internal void <TryWays>g__Done|0() { }

	}

	public class Place
	{
		public string name; //Field offset: 0x10
		public Bounds area; //Field offset: 0x18
		public GameObject[] roots; //Field offset: 0x30
		public int with; //Field offset: 0x38

		public Place() { }

	}

	private static int misses; //Field offset: 0x0
	private static float turnedAt; //Field offset: 0x4
	private static float nextLook; //Field offset: 0x8
	private static bool hooked; //Field offset: 0xC
	private static bool trying; //Field offset: 0xD
	private static readonly HashSet<PlayFabRequestCommon> quiet; //Field offset: 0x10
	public static string TestDirect; //Field offset: 0x18
	public static string TestVia; //Field offset: 0x20
	private static string <Via>k__BackingField; //Field offset: 0x28
	private static int <Turns>k__BackingField; //Field offset: 0x30
	private static int <Tries>k__BackingField; //Field offset: 0x34
	private static string <LastWhy>k__BackingField; //Field offset: 0x38

	public static string LastWhy
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int Tries
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static bool Trying
	{
		 get { } //Length: 88
	}

	public static int Turns
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static string Via
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static GillaPlayFabRoute() { }

	private static void Answered(ApiProcessingEventArgs a) { }

	private static void Apply(string via) { }

	private static void Ask(string url, Action<bool> said) { }

	public static void Begin() { }

	private static string DirectUrl() { }

	private static void Failed(PlayFabRequestCommon request, PlayFabError e) { }

	private static void Forget() { }

	public static string get_LastWhy() { }

	public static int get_Tries() { }

	public static bool get_Trying() { }

	public static int get_Turns() { }

	public static string get_Via() { }

	public static void LookAgainNow() { }

	public static bool NoAnswer(PlayFabError e) { }

	public static string Pick(bool direct, bool worker, bool pages, string now, string signedInVia) { }

	public static void PutBack() { }

	private static void set_LastWhy(string value) { }

	private static void set_Tries(int value) { }

	private static void set_Turns(int value) { }

	private static void set_Via(string value) { }

	public static void Tick(float now) { }

	private static void TryWays(string why) { }

	private static void Turn(string via, string why, bool counted) { }

	private static string ViaUrl(string via) { }

}

