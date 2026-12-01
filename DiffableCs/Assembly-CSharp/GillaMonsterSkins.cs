//Type is in global namespace

public class GillaMonsterSkins : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<string> <>9__84_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Refresh>b__84_1(string why) { }

	}

	private sealed class <>c__DisplayClass84_0
	{
		public int stamp; //Field offset: 0x10

		public <>c__DisplayClass84_0() { }

		internal void <Refresh>b__0(string json) { }

	}

	private sealed class <>c__DisplayClass85_0
	{
		public Action<string> done; //Field offset: 0x10
		public string skin; //Field offset: 0x18

		public <>c__DisplayClass85_0() { }

		internal void <Buy>b__0(Result result) { }

	}

	private sealed class <Pressable>d__273 : Func<string, Transform>, T, Func<StylePropertyName, StylePropertyId>, T, Func<StyleSelector, string>
	{
		private int <>1__state; //Field offset: 0x10
		private Hit <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ModMenu <>4__this; //Field offset: 0x28
		private Enumerator<Row> <>7__wrap1; //Field offset: 0x30

		private Hit System.Collections.Generic.IEnumerator<ModMenu.Hit>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Pressable>d__273(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<Hit> System.Collections.Generic.IEnumerable<ModMenu.Hit>.GetEnumerator() { }

		private Hit System.Collections.Generic.IEnumerator<ModMenu.Hit>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Answer
	{
		public string refused; //Field offset: 0x10
		public string bought; //Field offset: 0x18
		public int coins; //Field offset: 0x20
		public int bolts; //Field offset: 0x24
		public string[] owned; //Field offset: 0x28
		public string[] skins; //Field offset: 0x30
		public WornRow[] worn; //Field offset: 0x38
		public Shop shop; //Field offset: 0x40

		public Answer() { }

	}

	public class Odds
	{
		public string rarity; //Field offset: 0x10
		public float chance; //Field offset: 0x18

		public Odds() { }

	}

	public class Offer
	{
		public string id; //Field offset: 0x10
		public string rarity; //Field offset: 0x18
		public string usd; //Field offset: 0x20
		public string sku; //Field offset: 0x28
		public int price; //Field offset: 0x30

		public Offer() { }

	}

	public class Price
	{
		public string rarity; //Field offset: 0x10
		public string usd; //Field offset: 0x18
		public string sku; //Field offset: 0x20

		public Price() { }

	}

	public class Shop
	{
		public string monster; //Field offset: 0x10
		public string skin; //Field offset: 0x18
		public string rarity; //Field offset: 0x20
		public string usd; //Field offset: 0x28
		public string sku; //Field offset: 0x30
		public int price; //Field offset: 0x38
		public int day; //Field offset: 0x3C
		public Price[] prices; //Field offset: 0x40
		public bool bought; //Field offset: 0x48
		public long nextMs; //Field offset: 0x50
		public Odds[] odds; //Field offset: 0x58
		public Odds[] rates; //Field offset: 0x60
		public Offer[] all; //Field offset: 0x68

		public Shop() { }

	}

	private class SkinOn : MonoBehaviour
	{
		public int index; //Field offset: 0x20
		public readonly Dictionary<Renderer, Material[]> originals; //Field offset: 0x28
		public GameObject parts; //Field offset: 0x30

		public SkinOn() { }

		public bool IsPart(Renderer r) { }

		public void TakeOff() { }

	}

	public class WornRow
	{
		public string monster; //Field offset: 0x10
		public string skin; //Field offset: 0x18

		public WornRow() { }

	}

	private static readonly HashSet<string> owned; //Field offset: 0x0
	private static readonly Dictionary<string, string> worn; //Field offset: 0x8
	private static Odds[] odds; //Field offset: 0x10
	private static Odds[] rates; //Field offset: 0x18
	private static Offer[] all; //Field offset: 0x20
	private static bool <Known>k__BackingField; //Field offset: 0x28
	private static bool <ShopKnown>k__BackingField; //Field offset: 0x29
	private static string <Today>k__BackingField; //Field offset: 0x30
	private static string <TodayMonster>k__BackingField; //Field offset: 0x38
	private static string <TodayRarity>k__BackingField; //Field offset: 0x40
	private static int <TodayPrice>k__BackingField; //Field offset: 0x48
	private static string <TodaySku>k__BackingField; //Field offset: 0x50
	private static string <TodayUsd>k__BackingField; //Field offset: 0x58
	public static readonly string[] SkinSkus; //Field offset: 0x60
	private static readonly string[] Rarities; //Field offset: 0x68
	private static readonly string[] Usd; //Field offset: 0x70
	private static Price[] prices; //Field offset: 0x78
	private static bool <TodayBought>k__BackingField; //Field offset: 0x80
	private static float <NextAt>k__BackingField; //Field offset: 0x84
	private static int <Version>k__BackingField; //Field offset: 0x88
	private static string <Problem>k__BackingField; //Field offset: 0x90
	private static bool asking; //Field offset: 0x98
	private static float retryAt; //Field offset: 0x9C
	private static string awaitSkin; //Field offset: 0xA0
	private static string awaitElse; //Field offset: 0xA8
	private static Action<string> awaitDone; //Field offset: 0xB0
	private static float awaitUntil; //Field offset: 0xB8
	private static float awaitNextAsk; //Field offset: 0xBC
	private static bool asked; //Field offset: 0xC0
	private static float rolledFor; //Field offset: 0xC4
	private static readonly Dictionary<ValueTuple<Material, string>, Material> made; //Field offset: 0xC8
	private static readonly int BaseMap; //Field offset: 0xD0
	private static readonly int MainTex; //Field offset: 0xD4
	private static readonly int EmissionMap; //Field offset: 0xD8
	private static readonly int EmissionColor; //Field offset: 0xDC

	public static IReadOnlyList<Offer> All
	{
		 get { } //Length: 88
	}

	public static bool Known
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static float NextAt
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public static int OwnedCount
	{
		 get { } //Length: 112
	}

	public static string Problem
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static IReadOnlyList<Odds> Rates
	{
		 get { } //Length: 88
	}

	public static bool ShopKnown
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string Today
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool TodayBought
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string TodayMonster
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int TodayPrice
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static string TodayPriceText
	{
		 get { } //Length: 260
	}

	public static string TodayRarity
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string TodaySku
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string TodayUsd
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int Version
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static IReadOnlyList<Odds> YourOdds
	{
		 get { } //Length: 88
	}

	private static GillaMonsterSkins() { }

	public GillaMonsterSkins() { }

	public static void Apply(GameObject body, int index) { }

	private static GameObject AttachParts(GameObject body, GameObject prefab) { }

	private static void Await(string skin, float seconds, string otherwise, Action<string> done) { }

	private static void Awaiting() { }

	private static void Begin() { }

	public static void Buy(Action<string> done) { }

	public static void Equip(string monster, string skin, Action<string> done = null) { }

	public static IReadOnlyList<Offer> get_All() { }

	public static bool get_Known() { }

	public static float get_NextAt() { }

	public static int get_OwnedCount() { }

	public static string get_Problem() { }

	public static IReadOnlyList<Odds> get_Rates() { }

	public static bool get_ShopKnown() { }

	public static string get_Today() { }

	public static bool get_TodayBought() { }

	public static string get_TodayMonster() { }

	public static int get_TodayPrice() { }

	public static string get_TodayPriceText() { }

	public static string get_TodayRarity() { }

	public static string get_TodaySku() { }

	public static string get_TodayUsd() { }

	public static int get_Version() { }

	public static IReadOnlyList<Odds> get_YourOdds() { }

	public static bool IsSkinSku(string sku) { }

	public static bool Owns(string id) { }

	private static Answer Parse(string json) { }

	public static string PriceOf(string rarity) { }

	private static string RarityOfSku(string sku) { }

	public static void Refresh() { }

	private static string ServerUsd(string rarity) { }

	private static void set_Known(bool value) { }

	private static void set_NextAt(float value) { }

	private static void set_Problem(string value) { }

	private static void set_ShopKnown(bool value) { }

	private static void set_Today(string value) { }

	private static void set_TodayBought(bool value) { }

	private static void set_TodayMonster(string value) { }

	private static void set_TodayPrice(int value) { }

	private static void set_TodayRarity(string value) { }

	private static void set_TodaySku(string value) { }

	private static void set_TodayUsd(string value) { }

	private static void set_Version(int value) { }

	private static Material SkinMaterial(Material m, string id, GillaSkinLook look) { }

	public static string SkuOf(string rarity) { }

	private static void Take(Answer a) { }

	private static void Take(Answer a, int stamp) { }

	private void Update() { }

	public static string UsdOfSku(string sku) { }

	public static byte WornIndex(int monster) { }

	public static string WornOn(string monster) { }

}

