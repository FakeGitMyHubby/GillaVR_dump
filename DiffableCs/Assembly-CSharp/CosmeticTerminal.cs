//Type is in global namespace

public class CosmeticTerminal : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<byte> <>9__169_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Refill>b__169_0(byte id) { }

	}

	private sealed class <SeekBatch>d__168 : Func<List<FilterFunction>, List<FilterFunction>, bool>, T, Func<Task<TNewResult>, object, TNewResult>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float palmPad; //Field offset: 0x20
		public int mine; //Field offset: 0x24
		private float <stripSlots>5__2; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <SeekBatch>d__168(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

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
		public int skin; //Field offset: 0x34
		public float pop; //Field offset: 0x38
		public Vector2 at; //Field offset: 0x3C
		public Vector2 to; //Field offset: 0x44
		public float k; //Field offset: 0x4C
		public float kV; //Field offset: 0x50
		public Vector2 lean; //Field offset: 0x54
		public Vector2 leanV; //Field offset: 0x5C
		public RectInt place; //Field offset: 0x64

		public Tile() { }

	}

	private static readonly int BaseMap; //Field offset: 0x0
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
	public Renderer screen; //Field offset: 0x20
	public Transform tileRoot; //Field offset: 0x28
	public ScrollDrum drum; //Field offset: 0x30
	public TryOnTube tube; //Field offset: 0x38
	public ParticleSystem buyCoins; //Field offset: 0x40
	public Transform[] fingertips; //Field offset: 0x48
	public TextAsset titleFont; //Field offset: 0x50
	public TextAsset textFont; //Field offset: 0x58
	public Material wire; //Field offset: 0x60
	public Material wirePicked; //Field offset: 0x68
	public float wakeRange; //Field offset: 0x70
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
	private readonly List<int> shownSkins; //Field offset: 0x148
	private readonly byte[] cart; //Field offset: 0x150
	private readonly byte[] tryOn; //Field offset: 0x158
	private int category; //Field offset: 0x160
	private int filter; //Field offset: 0x164
	private int scroll; //Field offset: 0x168
	private float barAt; //Field offset: 0x16C
	private int catFirst; //Field offset: 0x170
	private byte picked; //Field offset: 0x174
	private int pickedBundle; //Field offset: 0x178
	private int pickedTitle; //Field offset: 0x17C
	private int pickedOutfit; //Field offset: 0x180
	private int pickedMonster; //Field offset: 0x184
	private int pickedSkin; //Field offset: 0x188
	private bool equipping; //Field offset: 0x18C
	private int skinsSeen; //Field offset: 0x190
	private int deleteArmed; //Field offset: 0x194
	private float armedAt; //Field offset: 0x198
	private int drumAt; //Field offset: 0x19C
	private float awake; //Field offset: 0x1A0
	private bool wanted; //Field offset: 0x1A4
	private float holdFill; //Field offset: 0x1A8
	private float banner; //Field offset: 0x1AC
	private float reboot; //Field offset: 0x1B0
	private float pressFlash; //Field offset: 0x1B4
	private string bannerText; //Field offset: 0x1B8
	private bool bannerBad; //Field offset: 0x1C0
	private string hovered; //Field offset: 0x1C8
	private string pressedThing; //Field offset: 0x1D0
	private readonly bool[] down; //Field offset: 0x1D8
	private readonly string[] downOn; //Field offset: 0x1E0
	private bool mouseDown; //Field offset: 0x1E8
	private bool dirty; //Field offset: 0x1E9
	private int lastBalance; //Field offset: 0x1EC
	private Vector3 overAt; //Field offset: 0x1F0
	private float[] tabPush; //Field offset: 0x200
	private float[] tabPushV; //Field offset: 0x208

	private static int LabBundleCount
	{
		 get { } //Length: 100
	}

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

	private void <DrawUi>b__191_0() { }

	private void <DrawUi>b__191_1() { }

	internal static byte <FurOf>g__V|200_0(int d) { }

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

	private GameObject FillMonster(Tile t, int number) { }

	private void FillRect(RectInt r, Color32 c) { }

	private void FillSkin(Tile t) { }

	private string Fit(string s, int width, int scale) { }

	private static Color32 FurOf(int code) { }

	private static int get_LabBundleCount() { }

	private static int get_MonsterNow() { }

	private Vector2 get_Size() { }

	private void GlideTabs(float dt) { }

	private void GlideTiles(int dir) { }

	private void Glitch(float k) { }

	private static bool Has(Tile t) { }

	private string Hit(Vector2Int at, Vector3 p) { }

	private void Hold(float dt, int finger) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	private static bool InTab(CosmeticSlot tab, CosmeticSlot item) { }

	private static bool IsBundles(int c) { }

	private static bool IsMonsters(int c) { }

	private static bool IsMonsterSkins(int c) { }

	private bool IsPicked(Tile t) { }

	private static bool IsSaved(int c) { }

	private static bool IsTitles(int c) { }

	private static bool KeptBundle(int i) { }

	private static Bundle LabBundle(int i) { }

	private Tile MakeTile(int i) { }

	private int MaxScroll() { }

	private void MonsterTile(Tile t, RectInt r, int i) { }

	private void OnCoins() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void OutfitTile(Tile t, RectInt r, int i) { }

	private void Outline(RectInt r, Color32 c) { }

	private static List<int> OwnedSkins() { }

	private void Pick(byte id) { }

	private void PickBundle(int i) { }

	private void PickMonster(int m) { }

	private void PickOutfit(int k) { }

	private void PickSkin(int k) { }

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

	private void SkinsChanged() { }

	private void SkinTile(Tile t, RectInt r, int i) { }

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

	private ValueTuple<byte, int, int, int, int, int> Wanted(int i) { }

	private bool WearingHere() { }

	private List<ValueTuple<int, int>> WheelPlaces() { }

	private string[] Wrap(string s, int width) { }

}

