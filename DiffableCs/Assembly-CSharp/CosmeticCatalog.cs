//Type is in global namespace

public class CosmeticCatalog : ScriptableObject
{
	private struct <>c__DisplayClass13_0
	{
		public float hall; //Field offset: 0x0
		public float cave; //Field offset: 0x4
		public float generic; //Field offset: 0x8

	}

	public class Entry
	{
		public string name; //Field offset: 0x10
		public string label; //Field offset: 0x18
		public CosmeticSlot slot; //Field offset: 0x20
		public int price; //Field offset: 0x24
		public GameObject prefab; //Field offset: 0x28
		public Texture2D eyeTexture; //Field offset: 0x30
		public float eyeScale; //Field offset: 0x38
		public float eyeTurn; //Field offset: 0x3C
		public Material eyeMaterial; //Field offset: 0x40
		public string comesWith; //Field offset: 0x48
		public string wornWith; //Field offset: 0x50
		public bool retired; //Field offset: 0x58
		public bool shutsMouth; //Field offset: 0x59
		public bool tucksEars; //Field offset: 0x5A

		public Entry() { }

	}

	private static CosmeticCatalog loaded; //Field offset: 0x0
	private static Dictionary<string, byte> idsByName; //Field offset: 0x8
	private static CosmeticCatalog idsFor; //Field offset: 0x10
	private static int idsMadeFrom; //Field offset: 0x18
	private static readonly Bundle[] retiredBundles; //Field offset: 0x20
	public static readonly string[] SoldAloneToo; //Field offset: 0x28
	public Entry[] cosmetics; //Field offset: 0x18
	public Bundle[] bundles; //Field offset: 0x20

	public static int BundleCount
	{
		 get { } //Length: 224
	}

	public static int Count
	{
		 get { } //Length: 192
	}

	public static int RetiredBundleCount
	{
		 get { } //Length: 100
	}

	private static CosmeticCatalog() { }

	public CosmeticCatalog() { }

	public static Bundle BundleAt(int i) { }

	public static Bundle BundleNamed(string name) { }

	public static Bundle BundleWithSku(string sku) { }

	public static GameObject Display(Entry e) { }

	private static void ForgetIds() { }

	public static CosmeticCatalog Get() { }

	public static int get_BundleCount() { }

	public static int get_Count() { }

	public static int get_RetiredBundleCount() { }

	public static byte IdOf(string name) { }

	public static List<byte> IdsOf(Bundle b) { }

	private static void MakeIds(CosmeticCatalog c) { }

	public static Entry Of(int id) { }

	public static Bundle RetiredBundleAt(int i) { }

	public static List<Entry> WornWith(string skin) { }

}

