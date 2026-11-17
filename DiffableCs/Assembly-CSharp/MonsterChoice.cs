//Type is in global namespace

public static class MonsterChoice
{
	public const string Key = null; //Field offset: 0x0
	public const string Default = null; //Field offset: 0x0
	private static readonly Dictionary<string, string> Needs; //Field offset: 0x0
	public const string Usd = null; //Field offset: 0x0
	public const int Coins = null; //Field offset: 0x0
	private static readonly Dictionary<string, string> Skus; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"monster", "level"})]
	private static readonly ValueTuple<string, int>[] AtLevel; //Field offset: 0x10
	private static readonly HashSet<string> Soon; //Field offset: 0x18
	private static readonly Dictionary<string, string[]> Abilities; //Field offset: 0x20
	private static readonly HashSet<string> given; //Field offset: 0x28
	public static string TestPick; //Field offset: 0x30
	public static bool TestAsPlayer; //Field offset: 0x38

	public static IEnumerable<string> AllSkus
	{
		 get { } //Length: 120
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"monster", "level"})]
	public static IReadOnlyList<ValueTuple<string, int>> LevelRewards
	{
		 get { } //Length: 88
	}

	public static string Picked
	{
		 get { } //Length: 192
	}

	private static MonsterChoice() { }

	public static string[] AbilitiesOf(string name) { }

	public static void Adopt(string[] owned) { }

	public static List<int> Choices() { }

	public static bool ComingSoon(string name) { }

	public static void EditorGiven(string name) { }

	public static string ForSku(string sku) { }

	public static IEnumerable<string> get_AllSkus() { }

	public static IReadOnlyList<ValueTuple<string, int>> get_LevelRewards() { }

	public static string get_Picked() { }

	public static bool Given(string name) { }

	public static bool IsChoosable(string name) { }

	private static bool IsShown(string name) { }

	public static string ItemFor(string name) { }

	public static int LevelFor(string name) { }

	public static bool Locked(int number) { }

	public static string LockLabel(int number) { }

	public static bool MayPlay(string name) { }

	public static string NameOr(string fallback) { }

	public static int NumberOf(string name) { }

	public static int NumberOr(string fallback) { }

	public static void Pick(string name) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics() { }

	public static string SkuFor(string name) { }

}

