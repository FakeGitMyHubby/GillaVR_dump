//Type is in global namespace

[ExecuteAlways]
public class GillaBoltShop : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass79_0
	{
		public Vector3 mouth; //Field offset: 0x10

		public <>c__DisplayClass79_0() { }

		internal void <Sprung>b__0() { }

	}

	public class Item
	{
		public string name; //Field offset: 0x10
		public string label; //Field offset: 0x18
		public string line1; //Field offset: 0x20
		public string line2; //Field offset: 0x28
		public int price; //Field offset: 0x30
		public float tileSize; //Field offset: 0x34

		public Item() { }

	}

	private class Tile
	{
		public GameObject root; //Field offset: 0x10
		public GameObject model; //Field offset: 0x18
		public float pop; //Field offset: 0x20
		public float k; //Field offset: 0x24
		public float kV; //Field offset: 0x28
		public Vector2 lean; //Field offset: 0x2C
		public Vector2 leanV; //Field offset: 0x34

		public Tile() { }

	}

	public static readonly Item[] Catalog; //Field offset: 0x0
	private const int GridX = null; //Field offset: 0x0
	private const int Rows = null; //Field offset: 0x0
	private const int GridY = null; //Field offset: 0x0
	private const int TileW = null; //Field offset: 0x0
	private const int TileH = null; //Field offset: 0x0
	private const int TileGap = null; //Field offset: 0x0
	private const int Cols = null; //Field offset: 0x0
	private const float PopSeconds = null; //Field offset: 0x0
	private const float PopStagger = null; //Field offset: 0x0
	private const float GlideRate = null; //Field offset: 0x0
	private const float ModelSize = null; //Field offset: 0x0
	private const float ModelOut = null; //Field offset: 0x0
	private const float ModelDown = null; //Field offset: 0x0
	private const float ModelTilt = null; //Field offset: 0x0
	public const float SellsBack = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private static readonly RectInt InfoRect; //Field offset: 0x8
	private static readonly RectInt WalletRect; //Field offset: 0x18
	private static readonly RectInt ButtonRect; //Field offset: 0x28
	private static readonly int BaseMap; //Field offset: 0x38
	private static readonly Color32 Black; //Field offset: 0x3C
	private static readonly Color32 Scan; //Field offset: 0x40
	private static readonly Color32 Line; //Field offset: 0x44
	private static readonly Color32 Dim; //Field offset: 0x48
	private static readonly Color32 Dark; //Field offset: 0x4C
	private static readonly Color32 Bright; //Field offset: 0x50
	private static readonly Color32 Warn; //Field offset: 0x54
	private static readonly Color32 Grey; //Field offset: 0x58
	private static readonly Color32[] Plain; //Field offset: 0x60
	private static readonly Color32[] Picked; //Field offset: 0x68
	private static readonly Color32[] DimText; //Field offset: 0x70
	private static readonly Color32[] Warning; //Field offset: 0x78
	private static readonly Color32[] DarkText; //Field offset: 0x80
	private static readonly Color32[] BoltText; //Field offset: 0x88
	private static readonly Color32 BoltTag; //Field offset: 0x90
	private static readonly Color32 BoltTagPicked; //Field offset: 0x94
	[Header("Parts (GillaSetup.Recycler builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("Where what's bought drops in: the recycler's tray.")]
	public Transform tray; //Field offset: 0x28
	[Tooltip("The points that poke it (the first-person ape's index fingertips); if none, the old BUY key's.")]
	public Transform[] fingertips; //Field offset: 0x30
	public TextAsset titleFont; //Field offset: 0x38
	public TextAsset textFont; //Field offset: 0x40
	public AudioClip buySound; //Field offset: 0x48
	public AudioClip denySound; //Field offset: 0x50
	[Tooltip("A tile poked, a finger coming over one, the button starting to fill.")]
	public AudioClip clickSound; //Field offset: 0x58
	[Tooltip("A tile poked, a finger coming over one, the button starting to fill.")]
	public AudioClip hoverSound; //Field offset: 0x60
	[Tooltip("A tile poked, a finger coming over one, the button starting to fill.")]
	public AudioClip fillSound; //Field offset: 0x68
	[Tooltip("It boots when your head comes this close (m) in front of it, and goes dark past WakeRange + 1.")]
	public float wakeRange; //Field offset: 0x70
	[Tooltip("Between one buy and the next (s): a held finger doesn't empty your bolts.")]
	public float buyEvery; //Field offset: 0x74
	[Header("Its first keys (hidden as it starts: the tiles and the button took over)")]
	public PressKey buyKey; //Field offset: 0x78
	public Renderer buyCap; //Field offset: 0x80
	public PressKey nextKey; //Field offset: 0x88
	public Renderer nextCap; //Field offset: 0x90
	public AudioClip nextSound; //Field offset: 0x98
	private Texture2D tex; //Field offset: 0xA0
	private Color32[] px; //Field offset: 0xA8
	private MaterialPropertyBlock block; //Field offset: 0xB0
	private ScreenFont title; //Field offset: 0xB8
	private ScreenFont text; //Field offset: 0xC0
	private Transform tileRoot; //Field offset: 0xC8
	private readonly List<Tile> tiles; //Field offset: 0xD0
	private int selected; //Field offset: 0xD8
	private float awake; //Field offset: 0xDC
	private float holdFill; //Field offset: 0xE0
	private float nextBuy; //Field offset: 0xE4
	private float pressFlash; //Field offset: 0xE8
	private float bannerUntil; //Field offset: 0xEC
	private bool wanted; //Field offset: 0xF0
	private bool mouseDown; //Field offset: 0xF1
	private bool dirty; //Field offset: 0xF2
	private string banner; //Field offset: 0xF8
	private string hovered; //Field offset: 0x100
	private string pressedThing; //Field offset: 0x108
	private bool bannerBad; //Field offset: 0x110
	private Vector3 overAt; //Field offset: 0x114
	private readonly bool[] down; //Field offset: 0x120
	private readonly string[] downOn; //Field offset: 0x128
	private int shownBolts; //Field offset: 0x130

	public string Banner
	{
		 get { } //Length: 44
	}

	public Vector3 ButtonAt
	{
		 get { } //Length: 348
	}

	public bool IsOn
	{
		 get { } //Length: 20
	}

	public int Selected
	{
		 get { } //Length: 8
	}

	private Vector2 Size
	{
		 get { } //Length: 92
	}

	private static GillaBoltShop() { }

	public GillaBoltShop() { }

	private void BoltIcon(int x, int y, int scale, bool onTag = null) { }

	public bool Buy() { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Draw() { }

	private void DrawTile(int i) { }

	private void DrawUi() { }

	private static float Elastic(float k) { }

	private void FillRect(RectInt r, Color32 c) { }

	private string Fit(string s, int width, int scale) { }

	public string get_Banner() { }

	public Vector3 get_ButtonAt() { }

	public bool get_IsOn() { }

	public int get_Selected() { }

	private Vector2 get_Size() { }

	private string Hit(Vector2Int at) { }

	private void Hold(float dt, int finger) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	private static GameObject Looks(GameObject prefab) { }

	private Tile MakeTile(int i) { }

	private Vector3 ModelAt(int i) { }

	public GameObject ModelOf(int i) { }

	private void OnCoins() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	private static int PaysBack(Item item) { }

	public void Pick(int i) { }

	private void Play(AudioClip clip, float volume) { }

	public static GameObject PrefabOf(string name) { }

	private void Press(string thing, int finger) { }

	private void Say(string s, bool bad) { }

	private static Vector3 Scale(Transform t, Transform top) { }

	public static int SellBack(string name) { }

	public static bool Sells(string label) { }

	private void Set(int x, int y, Color32 c) { }

	private void ShowTiles(float dt) { }

	private bool Spawn(Item item, out string why) { }

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt) { }

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt) { }

	private void Start() { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	public Vector3 TileAt(int i) { }

	private void TileOutline(RectInt r, float k, bool sel, bool hover) { }

	private static RectInt TileRect(int i) { }

	private Vector3 ToLocal(Vector2 p) { }

	private Vector2Int ToPixel(Vector3 local) { }

	private void Touch(float dt) { }

	private void Update() { }

	private void Wake(float dt) { }

	private string[] Wrap(string s, int width) { }

}

