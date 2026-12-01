//Type is in global namespace

public static class GillaItemProof
{
	private sealed class <>c__DisplayClass38_0
	{
		public Account a; //Field offset: 0x10
		public float asked; //Field offset: 0x18
		public string buyer; //Field offset: 0x20

		public <>c__DisplayClass38_0() { }

		internal void <Read>b__0(string text) { }

		internal void <Read>b__1(string error) { }

	}

	private class Account
	{
		public Dictionary<int, Entry> list; //Field offset: 0x10
		public float readAt; //Field offset: 0x18
		public float askedAt; //Field offset: 0x1C
		public float wantedSince; //Field offset: 0x20
		public float nextTry; //Field offset: 0x24
		public bool reading; //Field offset: 0x28
		public int fails; //Field offset: 0x2C

		public Account() { }

	}

	public struct Asked
	{
		public Why why; //Field offset: 0x0
		public bool loose; //Field offset: 0x1
		public bool busy; //Field offset: 0x2
		public bool promised; //Field offset: 0x3
		public bool askerHere; //Field offset: 0x4
		public float far; //Field offset: 0x8
		public float size; //Field offset: 0xC
		public bool jumping; //Field offset: 0x10
		public bool askerMaster; //Field offset: 0x11
		public bool onSpot; //Field offset: 0x12
		public bool freshDrop; //Field offset: 0x13
		public bool askerInCave; //Field offset: 0x14

	}

	private sealed class Driver : MonoBehaviour
	{

		public Driver() { }

		private void Update() { }

	}

	public struct Entry
	{
		public string kind; //Field offset: 0x0
		public long given; //Field offset: 0x8

	}

	public enum Verdict : byte
	{
		Kept = null,
		Wait = null,
		Refused = null,
	}

	public static readonly string[] Kinds; //Field offset: 0x0
	private static readonly Dictionary<string, Account> accounts; //Field offset: 0x8
	private static readonly List<GillaItemNet> watched; //Field offset: 0x10
	private static float tokens; //Field offset: 0x18
	private static float tokensAt; //Field offset: 0x1C
	private static Driver driver; //Field offset: 0x20
	public static Func<bool> Checking; //Field offset: 0x28
	public static Action<string, Action<string>, Action<string>> ReadItems; //Field offset: 0x30
	private static readonly HashSet<string> spent; //Field offset: 0x38
	private static object spentIn; //Field offset: 0x40

	public static long NowSec
	{
		 get { } //Length: 112
	}

	private static GillaItemProof() { }

	private static bool CheckingNow() { }

	public static bool Copied(GillaItemNet self, object room, string buyer, int number) { }

	private static void Drive() { }

	private static void Forget() { }

	public static long get_NowSec() { }

	public static Verdict Judge(Dictionary<int, Entry> list, bool readSince, int number, string kind, bool fresh, bool spawnerIsBuyer, long nowSec, out string why) { }

	public static string KindOf(GillaItem item) { }

	public static string KindOfLabel(string label) { }

	public static Dictionary<int, Entry> ListOf(string buyer, out float readAt) { }

	public static Dictionary<int, Entry> Parse(string text) { }

	private static void Read(string buyer, Account a) { }

	private static void ReadFromPlayFab(string buyer, Action<string> done, Action<string> failed) { }

	private static void Rejudge(string buyer) { }

	public static void Spent(object room, string buyer, int number) { }

	private static string SpentKey(string buyer, int number) { }

	private static void Tick() { }

	public static void Unwatch(GillaItemNet thing) { }

	public static void Want(string buyer, float since) { }

	public static void Watch(GillaItemNet thing) { }

}

