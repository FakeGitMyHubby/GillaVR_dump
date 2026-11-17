//Type is in global namespace

[ExecuteAlways]
public class CosmeticTerminal : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <WaitTrying>d__145 : T, T2, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float seconds; //Field offset: 0x20
		public int mine; //Field offset: 0x24
		private float <until>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <WaitTrying>d__145(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private class Tile
	{
		public GameObject root; //Field offset: 0x10
		public GameObject model; //Field offset: 0x18
		public byte id; //Field offset: 0x20
		public int title; //Field offset: 0x24
		public int bundle; //Field offset: 0x28
		public int outfit; //Field offset: 0x2C
		public int monster; //Field offset: 0x30
		public float pop; //Field offset: 0x34
		public Vector2 at; //Field offset: 0x38
		public Vector2 to; //Field offset: 0x40
		public float k; //Field offset: 0x48
		public float kV; //Field offset: 0x4C
		public Vector2 lean; //Field offset: 0x50
		public Vector2 leanV; //Field offset: 0x58
		public RectInt place; //Field offset: 0x60

		public Tile() { }

	}

	private const float PopStagger = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x0
	private const CosmeticSlot BundleSlot = null; //Field offset: 0x0
	private const CosmeticSlot TitleSlot = null; //Field offset: 0x0
	private const CosmeticSlot SavedSlot = null; //Field offset: 0x0
	private const CosmeticSlot MonsterSlot = null; //Field offset: 0x0
	private const int CatX = null; //Field offset: 0x0
	private const int CatY = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int CatW = null; //Field offset: 0x0
	private const int CatStep = null; //Field offset: 0x0
	private const int CatRows = null; //Field offset: 0x0
	private const int GridX = null; //Field offset: 0x0
	private const int GridY = null; //Field offset: 0x0
	private const int TileW = null; //Field offset: 0x0
	private const int TileH = null; //Field offset: 0x0
	private const int TileGap = null; //Field offset: 0x0
	private const int CatH = null; //Field offset: 0x0
	private const int Cols = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private const int Rows = null; //Field offset: 0x0
	private const float MonsterTileDrop = null; //Field offset: 0x0
	private const float MonsterTileSize = null; //Field offset: 0x0
	private const float FrontWide = null; //Field offset: 0x0
	private const float FrontFrom = null; //Field offset: 0x0
	private const float GlideRate = null; //Field offset: 0x0
	private const float PopSeconds = null; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "slot"})]
	private static readonly ValueTuple<string, CosmeticSlot>[] Categories; //Field offset: 0x8
	private static readonly string[] Filters; //Field offset: 0x10
	private static readonly RectInt ShowRect; //Field offset: 0x18
	private static readonly RectInt UpRect; //Field offset: 0x28
	private static readonly RectInt DownRect; //Field offset: 0x38
	private static readonly RectInt CartRect; //Field offset: 0x48
	private static readonly RectInt WalletRect; //Field offset: 0x58
	private static readonly RectInt ButtonRect; //Field offset: 0x68
	private static readonly Color32 Black; //Field offset: 0x78
	private static readonly Color32 Scan; //Field offset: 0x7C
	private static readonly Color32 Line; //Field offset: 0x80
	private static readonly Color32 Dim; //Field offset: 0x84
	private static readonly Color32 Dark; //Field offset: 0x88
	private static readonly Color32 Bright; //Field offset: 0x8C
	private static readonly Color32 White; //Field offset: 0x90
	private static readonly Color32 Warn; //Field offset: 0x94
	private static readonly Color32 Grey; //Field offset: 0x98
	private static readonly Color32 Coin; //Field offset: 0x9C
	private static readonly Color32[] Plain; //Field offset: 0xA0
	private static readonly Color32[] Picked; //Field offset: 0xA8
	private static readonly Color32[] DimText; //Field offset: 0xB0
	private static readonly Color32[] Warning; //Field offset: 0xB8
	private static readonly Color32[] DarkText; //Field offset: 0xC0
	[Header("Parts (GillaSetup.Shop builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("In the screen's place and turn, unscaled: the 3D tiles go under it.")]
	public Transform tileRoot; //Field offset: 0x28
	public ScrollDrum drum; //Field offset: 0x30
	public TryOnTube tube; //Field offset: 0x38
	[Tooltip("Coins thrown out of the screen when something's bought (they land and shrink away).")]
	public ParticleSystem buyCoins; //Field offset: 0x40
	[Tooltip("The points that poke it (the first-person ape's index fingertips), left then right.")]
	public Transform[] fingertips; //Field offset: 0x48
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x50
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x58
	[Tooltip("The tiles' wire boxes, and the brighter one for the one picked (unlit).")]
	public Material wire; //Field offset: 0x60
	[Tooltip("The tiles' wire boxes, and the brighter one for the one picked (unlit).")]
	public Material wirePicked; //Field offset: 0x68
	[Tooltip("It boots when your head comes this close (m) in front of it, and goes dark past WakeRange + 1.5 or behind its wall.")]
	public float wakeRange; //Field offset: 0x70
	[Header("Sounds (Assets/Audio/Shop)")]
	public AudioClip clickSound; //Field offset: 0x78
	public AudioClip hoverSound; //Field offset: 0x80
	public AudioClip bootSound; //Field offset: 0x88
	public AudioClip offSound; //Field offset: 0x90
	public AudioClip buySound; //Field offset: 0x98
	public AudioClip errorSound; //Field offset: 0xA0
	public AudioClip coinSound; //Field offset: 0xA8
	public AudioClip equipSound; //Field offset: 0xB0
	public AudioClip sparkleSound; //Field offset: 0xB8
	public AudioClip toggleSound; //Field offset: 0xC0
	public AudioClip fillSound; //Field offset: 0xC8
	private Texture2D tex; //Field offset: 0xD0
	private Color32[] px; //Field offset: 0xD8
	private MaterialPropertyBlock block; //Field offset: 0xE0
	private ScreenFont title; //Field offset: 0xE8
	private ScreenFont text; //Field offset: 0xF0
	private readonly Tile[] tiles; //Field offset: 0xF8
	private readonly List<Tile> leaving; //Field offset: 0x100
	private Color32[] underneath; //Field offset: 0x108
	private int glideDir; //Field offset: 0x110
	private float catAt; //Field offset: 0x114
	private float firstAt; //Field offset: 0x118
	private readonly List<byte> shown; //Field offset: 0x120
	private readonly List<int> shownBundles; //Field offset: 0x128
	private readonly List<int> shownTitles; //Field offset: 0x130
	private readonly List<int> shownOutfits; //Field offset: 0x138
	private readonly List<int> shownMonsters; //Field offset: 0x140
	private readonly byte[] cart; //Field offset: 0x148
	private readonly byte[] tryOn; //Field offset: 0x150
	private int category; //Field offset: 0x158
	private int filter; //Field offset: 0x15C
	private int scroll; //Field offset: 0x160
	private float barAt; //Field offset: 0x164
	private int catFirst; //Field offset: 0x168
	private byte picked; //Field offset: 0x16C
	private int pickedBundle; //Field offset: 0x170
	private int pickedTitle; //Field offset: 0x174
	private int pickedOutfit; //Field offset: 0x178
	private int pickedMonster; //Field offset: 0x17C
	private int deleteArmed; //Field offset: 0x180
	private float armedAt; //Field offset: 0x184
	private int drumAt; //Field offset: 0x188
	private float awake; //Field offset: 0x18C
	private bool wanted; //Field offset: 0x190
	private float holdFill; //Field offset: 0x194
	private float banner; //Field offset: 0x198
	private float reboot; //Field offset: 0x19C
	private float pressFlash; //Field offset: 0x1A0
	private string bannerText; //Field offset: 0x1A8
	private bool bannerBad; //Field offset: 0x1B0
	private string hovered; //Field offset: 0x1B8
	private string pressedThing; //Field offset: 0x1C0
	private readonly bool[] down; //Field offset: 0x1C8
	private readonly string[] downOn; //Field offset: 0x1D0
	private bool mouseDown; //Field offset: 0x1D8
	private bool dirty; //Field offset: 0x1D9
	private int lastBalance; //Field offset: 0x1DC
	private Vector3 overAt; //Field offset: 0x1E0
	private float[] tabPush; //Field offset: 0x1F0
	private float[] tabPushV; //Field offset: 0x1F8

	private static int MonsterNow
	{
		 get { } //Length: 104
	}

	private Vector2 Size
	{
		 get { } //Length: 92
	}

	private static CosmeticTerminal() { }

	public CosmeticTerminal() { }

	[CompilerGenerated]
	private void <DrawUi>b__176_0() { }

	[CompilerGenerated]
	private void <DrawUi>b__176_1() { }

	[CompilerGenerated]
	internal static byte <FurOf>g__V|184_0(int d) { }

	private void Act(string action) { }

	private void Arrow(RectInt r, bool up) { }

	private void Banner(string s, bool bad) { }

	private void BoltIcon(int x, int y) { }

	private void Button(RectInt r, string label, string id, int scale) { }

	private string ButtonAction(out bool ok) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private int CartTotal() { }

	private void ClearPick() { }

	private void Clipped(RectInt clip, Action draw) { }

	private void CoinIcon(int x, int y) { }

	private int CountIn(int c) { }

	private void DeleteOutfit(int k) { }

	private static RectInt DeleteRect(RectInt tile) { }

	private void Draw() { }

	private void DrawTile(Tile t, RectInt place, int i) { }

	private void DrawUi() { }

	private static float Elastic(float k) { }

	private void Fill(Tile t, byte id) { }

	private void FillMonster(Tile t) { }

	private void FillRect(RectInt r, Color32 c) { }

	private string Fit(string s, int width, int scale) { }

	private static Color32 FurOf(int code) { }

	private static int get_MonsterNow() { }

	private Vector2 get_Size() { }

	private void GlideTabs(float dt) { }

	private void GlideTiles(int dir) { }

	private void Glitch(float k) { }

	private static bool Has(Tile t) { }

	private string Hit(Vector2Int at, Vector3 p) { }

	private void Hold(float dt, int finger) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	private static bool IsBundles(int c) { }

	private static bool IsMonsters(int c) { }

	private bool IsPicked(Tile t) { }

	private static bool IsSaved(int c) { }

	private static bool IsTitles(int c) { }

	private Tile MakeTile(int i) { }

	private int MaxScroll() { }

	private void MonsterTile(Tile t, RectInt r, int i) { }

	private void OnCoins() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void OutfitTile(Tile t, RectInt r, int i) { }

	private void Outline(RectInt r, Color32 c) { }

	private void Pick(byte id) { }

	private void PickBundle(int i) { }

	private void PickMonster(int m) { }

	private void PickOutfit(int k) { }

	private void PickTitle(int t) { }

	private void Play(AudioClip clip, float volume) { }

	private void Press(string thing, int finger) { }

	private void PushTab(int c) { }

	private void Refill() { }

	private void Rolled(int at) { }

	private void SelectCategory(int c, bool fromWheel, int row = null) { }

	private void Set(int x, int y, Color32 c) { }

	private bool Shows(bool own) { }

	private void ShowTile(Tile t, RectInt place, float on, float dt) { }

	private void ShowTiles(float on, float dt) { }

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt) { }

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt) { }

	private void Start() { }

	private void SyncDrum() { }

	private void Tabs(float dt) { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private void TileOutline(RectInt r, float k, bool sel, bool hover) { }

	private static RectInt TileRect(int i) { }

	private void TitleTile(Tile t, RectInt r, int i) { }

	private Vector3 ToLocal(Vector2Int p) { }

	private Vector3 ToLocal(Vector2 p) { }

	private Vector2Int ToPixel(Vector3 local) { }

	private void Touch(float dt) { }

	private void Unequip() { }

	private void Update() { }

	private void UpdateTryOn() { }

	private ValueTuple<byte, int, int, int, int> Wanted(int i) { }

	private bool WearingHere() { }

	private List<ValueTuple<int, int>> WheelPlaces() { }

	private string[] Wrap(string s, int width) { }

}

