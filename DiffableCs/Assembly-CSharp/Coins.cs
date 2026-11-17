//Type is in global namespace

public static class Coins
{
	public class Bundle
	{
		public string name; //Field offset: 0x10
		[Tooltip("Its name on the shop's screens.")]
		public string label; //Field offset: 0x18
		[Tooltip("Its cosmetics, by name.")]
		public string[] items; //Field offset: 0x20
		[Tooltip("What the lot cost in coins, before every bundle was for real money (2026-11-06): kept, but nothing charges it.")]
		public int price; //Field offset: 0x28
		[Tooltip("Coins that come with it (the VIP bundle's 1,000), once.")]
		public int coins; //Field offset: 0x2C
		[Tooltip("Bought with real money (Meta's in-app purchases), not coins.")]
		public bool realMoney; //Field offset: 0x30
		[Tooltip("Its add-on on Meta's Developer Dashboard (real money), exactly: the server's too.")]
		public string sku; //Field offset: 0x38
		[Tooltip("What its price says in the editor, which has no Meta. In the game it's Meta's word, in the player's own money.")]
		public string usd; //Field offset: 0x40
		[Tooltip("A name tag that comes with it: NameTitles' item for it (VIP's).")]
		public string tag; //Field offset: 0x48
		[Tooltip("For good, once its add-on's yours: every XP half as much again, halves rounded up (VIP's: the user, 2026-11-06, \"1.5x permanent xp boost\"). The server goes by the add-on's SKU in your account: GillaLevel.ForYou shows the same.")]
		public bool xpBoost; //Field offset: 0x50
		[Tooltip("For good, once its add-on's yours: this many daily coins in place of the usual 100 (VIP's 150). 0: the usual.")]
		public int dailyCoins; //Field offset: 0x54

		public Bundle() { }

	}

	private const string BalanceKey = null; //Field offset: 0x0
	private const string OwnedKey = null; //Field offset: 0x0
	private const string BoltsKey = null; //Field offset: 0x0
	public const int Starting = null; //Field offset: 0x0
	public static bool Infinite; //Field offset: 0x0
	private static bool loaded; //Field offset: 0x1
	private static int balance; //Field offset: 0x4
	private static int bolts; //Field offset: 0x8
	private static readonly HashSet<string> owned; //Field offset: 0x10
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x18

	public static event Action Changed
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static int Balance
	{
		 get { } //Length: 128
	}

	public static int Bolts
	{
		 get { } //Length: 92
	}

	public static string BoltsText
	{
		 get { } //Length: 124
	}

	public static string Text
	{
		 get { } //Length: 180
	}

	private static Coins() { }

	public static void Add(int amount) { }

	[CompilerGenerated]
	public static void add_Changed(Action value) { }

	public static void AddBolts(int amount) { }

	public static void AddBoltsHere(int amount) { }

	public static void Adopt(int coins, string[] names, int boltCount = null) { }

	public static bool Buy(IEnumerable<byte> ids, int price = null) { }

	public static bool Buy(Bundle b) { }

	public static void EditorGiven(Bundle b) { }

	public static int get_Balance() { }

	public static int get_Bolts() { }

	public static string get_BoltsText() { }

	public static string get_Text() { }

	private static void Load() { }

	private static bool OwnerHas(Entry e) { }

	public static bool Owns(byte id) { }

	public static bool OwnsAll(Bundle b) { }

	public static bool OwnsName(string name) { }

	public static int PriceOf(Bundle b) { }

	[CompilerGenerated]
	public static void remove_Changed(Action value) { }

	private static void Save() { }

	public static void SpendBolts(int amount, string item) { }

}

