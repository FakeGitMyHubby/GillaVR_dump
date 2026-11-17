//Type is in global namespace

[ExecuteAlways]
public class ShopStand : MonoBehaviour
{
	private static readonly int BaseMap; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private static readonly Color32 Black; //Field offset: 0x4
	private static readonly Color32 Line; //Field offset: 0x8
	private static readonly Color32 Dim; //Field offset: 0xC
	private static readonly Color32 Bright; //Field offset: 0x10
	private static readonly Color32 Coin; //Field offset: 0x14
	private static readonly Color32 White; //Field offset: 0x18
	private static readonly Color32[] Plain; //Field offset: 0x20
	private static readonly Color32[] Picked; //Field offset: 0x28
	private static readonly Color32[] Warning; //Field offset: 0x30
	private static readonly DateTime StockFrom; //Field offset: 0x38
	[Tooltip("Which stand this is (each its own stock).")]
	public int index; //Field offset: 0x20
	[Tooltip("The big main stand: it shows the pricier pick, bigger.")]
	public bool featured; //Field offset: 0x24
	[Tooltip("What it sells, by its catalog name: the season's pack (the LIMITED stands). Empty: the fortnight's stock.")]
	public string sells; //Field offset: 0x28
	[Tooltip("Or a whole bundle, by its name (the OG pack's, the VIP's, a tube's): its price, every piece of it worn when it's bought. One for real money shows what comes with it and COMING SOON, and has no orb, till that's set up.")]
	public string bundle; //Field offset: 0x30
	[Header("Parts (GillaSetup.Shop builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x38
	[Tooltip("The orb you drag, and where its track starts and ends (in the screen's frame, unscaled: TrackFrame).")]
	public Transform orb; //Field offset: 0x40
	[Tooltip("The orb you drag, and where its track starts and ends (in the screen's frame, unscaled: TrackFrame).")]
	public Transform trackFrame; //Field offset: 0x48
	public Vector3 trackFrom; //Field offset: 0x50
	public Vector3 trackTo; //Field offset: 0x5C
	[Tooltip("Where the hologram stands, and how big it is (m).")]
	public Transform display; //Field offset: 0x68
	public float displaySize; //Field offset: 0x70
	[Tooltip("How far it floats up and down (m).")]
	public float bob; //Field offset: 0x74
	public Material hologram; //Field offset: 0x78
	public TextAsset titleFont; //Field offset: 0x80
	public TextAsset textFont; //Field offset: 0x88
	public AudioClip tickSound; //Field offset: 0x90
	public AudioClip buySound; //Field offset: 0x98
	public AudioClip errorSound; //Field offset: 0xA0
	public AudioClip coinSound; //Field offset: 0xA8
	public AudioClip sparkleSound; //Field offset: 0xB0
	public AudioClip grabSound; //Field offset: 0xB8
	[Tooltip("A glow ring that spreads out when it's bought.")]
	public Renderer burst; //Field offset: 0xC0
	private byte id; //Field offset: 0xC8
	private GameObject item; //Field offset: 0xD0
	private Texture2D tex; //Field offset: 0xD8
	private Color32[] px; //Field offset: 0xE0
	private ScreenFont title; //Field offset: 0xE8
	private ScreenFont text; //Field offset: 0xF0
	private MaterialPropertyBlock block; //Field offset: 0xF8
	private int hand; //Field offset: 0x100
	private float along; //Field offset: 0x104
	private float message; //Field offset: 0x108
	private float burstT; //Field offset: 0x10C
	private bool atEnd; //Field offset: 0x110
	private string messageText; //Field offset: 0x118
	private bool messageBad; //Field offset: 0x120
	private bool dirty; //Field offset: 0x121
	private SlideOrb slide; //Field offset: 0x128
	private int lastBalance; //Field offset: 0x130
	private Vector3 displayRest; //Field offset: 0x134

	private Bundle Bundle
	{
		 get { } //Length: 52
	}

	private static int Fortnight
	{
		 get { } //Length: 232
	}

	public static DateTime NextStock
	{
		 get { } //Length: 156
	}

	private static ShopStand() { }

	public ShopStand() { }

	private void Burst(float dt) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Circle(int cx, int cy, int r, Color32 c) { }

	private void CoinIcon(int x, int y) { }

	private void Draw() { }

	private void Drop(int with) { }

	private void FillRect(RectInt r, Color32 c) { }

	private void Finish() { }

	private Bundle get_Bundle() { }

	private static int get_Fortnight() { }

	public static DateTime get_NextStock() { }

	private void OnCoins() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	private void Play(AudioClip clip, float volume) { }

	private void Say(string s, bool bad) { }

	private void Set(int x, int y, Color32 c) { }

	private void ShowItem() { }

	public static byte Stock(int index, bool featured) { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private int Track(Vector3 local) { }

	private void Update() { }

	private static void WearAll(Bundle b) { }

}

