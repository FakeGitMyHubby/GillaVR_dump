//Type is in global namespace

[CreateAssetMenu(menuName = "Gilla/Cosmetic Catalog")]
public class CosmeticCatalog : ScriptableObject
{
	[CompilerGenerated]
	private struct <>c__DisplayClass13_0
	{
		public float hall; //Field offset: 0x0
		public float cave; //Field offset: 0x4
		public float generic; //Field offset: 0x8

	}

	public class Entry
	{
		public string name; //Field offset: 0x10
		[Tooltip("Its name on the shop's screens.")]
		public string label; //Field offset: 0x18
		public CosmeticSlot slot; //Field offset: 0x20
		[Tooltip("What it costs, in coins.")]
		public int price; //Field offset: 0x24
		[Tooltip("The model (every slot but Eyes).")]
		public GameObject prefab; //Field offset: 0x28
		[Tooltip("Eyes: the ape's eye texture it swaps in.")]
		public Texture2D eyeTexture; //Field offset: 0x30
		[Tooltip("Eyes: how big the eyeballs are (1 = the ape's own).")]
		public float eyeScale; //Field offset: 0x38
		[Tooltip("Eyes: how far the eyeballs are turned out from straight ahead, each to its own side, in degrees (0 = as the ape's own).")]
		public float eyeTurn; //Field offset: 0x3C
		[Tooltip("Eyes: a material of its own, in place of the ape's (the VIP's glowing yellow eyes). None: eyeTexture on the ape's own material.")]
		public Material eyeMaterial; //Field offset: 0x40
		[Tooltip("Owned by whoever owns this other cosmetic (by name) too. The VIP's eyes, split off its suit on 2026-11-07, come with the suit, so whoever had VIP has them.")]
		public string comesWith; //Field offset: 0x48
		[Tooltip("Worn with this skin (by name) and never on its own: not in the shop, the GILLA-LAB or its bundle's list (the VIP's tie, part of the suit since 2026-11-07).")]
		public string wornWith; //Field offset: 0x50
		[Tooltip("Not for sale: any more (its bundle was scrapped), or ever (it's given: the Discord's samurai hat). It keeps its number, and whoever has it keeps it.")]
		public bool retired; //Field offset: 0x58
		[Tooltip("Face: worn, the mouth doesn't move with the voice (a pacifier). The eyes carry on.")]
		public bool shutsMouth; //Field offset: 0x59
		[Tooltip("Head: worn, the ape's ears are tucked flat under it (a hat that comes down over them: the bucket hat; CosmeticWearer.TuckEars).")]
		public bool tucksEars; //Field offset: 0x5A

		public Entry() { }

	}

	private static CosmeticCatalog loaded; //Field offset: 0x0
	public Entry[] cosmetics; //Field offset: 0x18
	public Bundle[] bundles; //Field offset: 0x20

	public static int BundleCount
	{
		 get { } //Length: 156
	}

	public static int Count
	{
		 get { } //Length: 140
	}

	public CosmeticCatalog() { }

	public static Bundle BundleAt(int i) { }

	public static Bundle BundleNamed(string name) { }

	public static Bundle BundleWithSku(string sku) { }

	public static GameObject Display(Entry e) { }

	public static CosmeticCatalog Get() { }

	public static int get_BundleCount() { }

	public static int get_Count() { }

	public static byte IdOf(string name) { }

	public static List<byte> IdsOf(Bundle b) { }

	public static Entry Of(int id) { }

	public static List<Entry> WornWith(string skin) { }

}

