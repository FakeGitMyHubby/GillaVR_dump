//Type is in global namespace

[ExecuteAlways]
public class GillaStash : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "count"})]
		public static Func<ValueTuple<string, int>, string> <>9__138_0; //Field offset: 0x8
		public static Func<Tile, string> <>9__142_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal string <Kinds>b__138_0(ValueTuple<string, int> i) { }

		internal string <MakeTiles>b__142_0(Tile t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass129_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass129_0() { }

		internal bool <Eject>b__0(Tile x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass130_0
	{
		public GillaItem item; //Field offset: 0x10

		public <>c__DisplayClass130_0() { }

		internal bool <TrayFull>b__0(Coming c) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass134_0
	{
		public bool any; //Field offset: 0x0
		public Bounds b; //Field offset: 0x4

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass33_0
	{
		public string key; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal bool <ShowWorn>b__0(ValueTuple<string, Renderer, Mesh> w) { }

	}

	private class Coming
	{
		public GillaItem item; //Field offset: 0x10
		public Vector3 from; //Field offset: 0x18
		public Vector3 to; //Field offset: 0x24
		public float t; //Field offset: 0x30
		public float seconds; //Field offset: 0x34

		public Coming() { }

	}

	private class Going
	{
		public GillaItem item; //Field offset: 0x10
		public float t; //Field offset: 0x18
		public Vector3 from; //Field offset: 0x1C
		public Vector3 size; //Field offset: 0x28
		public Vector3 spin; //Field offset: 0x34
		public Quaternion turn; //Field offset: 0x40

		public Going() { }

	}

	private class Tile
	{
		public GameObject root; //Field offset: 0x10
		public GameObject model; //Field offset: 0x18
		public string label; //Field offset: 0x20
		public float pop; //Field offset: 0x28
		public float k; //Field offset: 0x2C
		public float kV; //Field offset: 0x30
		public Vector2 lean; //Field offset: 0x34
		public Vector2 leanV; //Field offset: 0x3C

		public Tile() { }

	}

	private const float ModelSize = null; //Field offset: 0x0
	private const float ModelOut = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int GridX = null; //Field offset: 0x0
	private const int GridY = null; //Field offset: 0x0
	private const int TileW = null; //Field offset: 0x0
	private const float ModelDown = null; //Field offset: 0x0
	private const int TileH = null; //Field offset: 0x0
	private const float PopStagger = null; //Field offset: 0x0
	private const int Rows = null; //Field offset: 0x0
	private const int PerPage = null; //Field offset: 0x0
	private static readonly RectInt InfoRect; //Field offset: 0x0
	private const float GoingDown = null; //Field offset: 0x0
	private const float PopSeconds = null; //Field offset: 0x0
	private const int TileGap = null; //Field offset: 0x0
	private const float ModelTilt = null; //Field offset: 0x0
	private const int Cols = null; //Field offset: 0x0
	private const float BayAbove = null; //Field offset: 0x0
	private const float ShaftFloor = null; //Field offset: 0x0
	private const float BayBelow = null; //Field offset: 0x0
	private const float DenyEvery = null; //Field offset: 0x0
	private const float ClunkEvery = null; //Field offset: 0x0
	private const int TrayMost = null; //Field offset: 0x0
	private const float CrowdAcross = null; //Field offset: 0x0
	private const float OverOpening = null; //Field offset: 0x0
	private const float PopUp = null; //Field offset: 0x0
	private const float BayWide = null; //Field offset: 0x0
	private const float PopOut = null; //Field offset: 0x0
	private const float PushSpeed = null; //Field offset: 0x0
	private const float CrowdOut = null; //Field offset: 0x0
	private const float ClearAhead = null; //Field offset: 0x0
	private static readonly RectInt PageRect; //Field offset: 0x10
	private static readonly RectInt ButtonRect; //Field offset: 0x20
	private static readonly RectInt PrevRect; //Field offset: 0x30
	private static readonly RectInt NextRect; //Field offset: 0x40
	private static readonly int BaseMap; //Field offset: 0x50
	private static readonly int BaseColor; //Field offset: 0x54
	private static readonly Color32 Black; //Field offset: 0x58
	private static readonly Color32 Scan; //Field offset: 0x5C
	private static readonly Color32 Line; //Field offset: 0x60
	private static readonly Color32 Dim; //Field offset: 0x64
	private static readonly Color32 Dark; //Field offset: 0x68
	private static readonly Color32 Bright; //Field offset: 0x6C
	private static readonly Color32 Warn; //Field offset: 0x70
	private static readonly Color32[] Plain; //Field offset: 0x78
	private static readonly Color32[] Picked; //Field offset: 0x80
	private static readonly Color32[] DimText; //Field offset: 0x88
	private static readonly Color32[] Warning; //Field offset: 0x90
	private static readonly Color32[] DarkText; //Field offset: 0x98
	private static readonly Color32[] BoltText; //Field offset: 0xA0
	private static readonly Color32 CountTag; //Field offset: 0xA8
	private static readonly Color32 CountTagPicked; //Field offset: 0xAC
	public static readonly List<GillaStash> All; //Field offset: 0xB0
	private static readonly Dictionary<string, GameObject> prefabs; //Field offset: 0xB8
	private static float prefabsAt; //Field offset: 0xC0
	public static bool OfflineForTest; //Field offset: 0xC4
	[Header("Parts (GillaSetup.Stash builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The space in its hopper that takes what's dropped in: a box, this transform's scale its size.")]
	public Transform hopper; //Field offset: 0x28
	[Tooltip("Where what goes in is drawn down to.")]
	public Transform chute; //Field offset: 0x30
	[Tooltip("Where what's ejected comes from: the bay low on its front (it's pushed out of it, onto the floor in front).")]
	public Transform tray; //Field offset: 0x38
	[Tooltip("Its body, and which of its materials is its lamp's.")]
	public Renderer body; //Field offset: 0x40
	public int lampSlot; //Field offset: 0x48
	[Tooltip("The points that poke its screen (the first-person ape's index fingertips).")]
	public Transform[] fingertips; //Field offset: 0x50
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x58
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x60
	[Tooltip("It boots when your head comes this close (m) in front of it, and goes dark past WakeRange + 1.")]
	public float wakeRange; //Field offset: 0x68
	[Tooltip("Between one eject and the next (s).")]
	public float ejectEvery; //Field offset: 0x6C
	[Header("Sounds")]
	public AudioClip[] putInSounds; //Field offset: 0x70
	public AudioClip storedSound; //Field offset: 0x78
	public AudioClip ejectSound; //Field offset: 0x80
	public AudioClip denySound; //Field offset: 0x88
	public AudioClip clickSound; //Field offset: 0x90
	public AudioClip hoverSound; //Field offset: 0x98
	public AudioClip fillSound; //Field offset: 0xA0
	public AudioClip bootSound; //Field offset: 0xA8
	public AudioClip offSound; //Field offset: 0xB0
	private readonly List<Going> going; //Field offset: 0xB8
	private readonly List<Coming> coming; //Field offset: 0xC0
	private readonly HashSet<GillaItem> refused; //Field offset: 0xC8
	private readonly List<Tile> tiles; //Field offset: 0xD0
	private Texture2D tex; //Field offset: 0xD8
	private Color32[] px; //Field offset: 0xE0
	private MaterialPropertyBlock block; //Field offset: 0xE8
	private MaterialPropertyBlock lampBlock; //Field offset: 0xF0
	private ScreenFont title; //Field offset: 0xF8
	private ScreenFont text; //Field offset: 0x100
	private Transform tileRoot; //Field offset: 0x108
	private string selected; //Field offset: 0x110
	private int page; //Field offset: 0x118
	private int shownPage; //Field offset: 0x11C
	private int shownCount; //Field offset: 0x120
	private float awake; //Field offset: 0x124
	private float holdFill; //Field offset: 0x128
	private float nextEject; //Field offset: 0x12C
	private float pressFlash; //Field offset: 0x130
	private float bannerUntil; //Field offset: 0x134
	private float work; //Field offset: 0x138
	private float flash; //Field offset: 0x13C
	private float clunkedAt; //Field offset: 0x140
	private float deniedAt; //Field offset: 0x144
	private bool wanted; //Field offset: 0x148
	private bool mouseDown; //Field offset: 0x149
	private bool dirty; //Field offset: 0x14A
	private string banner; //Field offset: 0x150
	private string hovered; //Field offset: 0x158
	private string pressedThing; //Field offset: 0x160
	private bool bannerBad; //Field offset: 0x168
	private Vector3 overAt; //Field offset: 0x16C
	private readonly bool[] down; //Field offset: 0x178
	private readonly string[] downOn; //Field offset: 0x180
	private Color lampColour; //Field offset: 0x188

	public string Banner
	{
		 get { } //Length: 44
	}

	public Vector3 ButtonAt
	{
		 get { } //Length: 348
	}

	public int ComingOut
	{
		 get { } //Length: 72
	}

	public int GoingIn
	{
		 get { } //Length: 72
	}

	public bool IsOn
	{
		 get { } //Length: 20
	}

	public Vector3 OutOfItsFront
	{
		 get { } //Length: 4
	}

	public int Page
	{
		 get { } //Length: 8
	}

	private int Pages
	{
		 get { } //Length: 140
	}

	public string Selected
	{
		 get { } //Length: 8
	}

	private Vector2 Size
	{
		 get { } //Length: 236
	}

	public int TileCount
	{
		 get { } //Length: 72
	}

	private static GillaStash() { }

	public GillaStash() { }

	[CompilerGenerated]
	internal static void <Learn>g__Add|114_0(GameObject p) { }

	[CompilerGenerated]
	internal static void <Looks>g__Copy|144_0(Transform from, Mesh mesh, Material[] mats, ref <>c__DisplayClass144_0 unnamed_param_3) { }

	[CompilerGenerated]
	private bool <Take>b__123_0(GillaItem i) { }

	[CompilerGenerated]
	internal static void <WholeOf>g__Add|134_0(Bounds x, ref <>c__DisplayClass134_0 unnamed_param_1) { }

	private static ValueTuple<string, string, int> About(string label) { }

	private Vector3 Ahead() { }

	private void BoltIcon(int x, int y, int scale) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private static List<string> Contents(GillaItem item) { }

	private void Draw() { }

	private void DrawTile(int i) { }

	private void DrawUi() { }

	public bool Eject() { }

	private static float Elastic(float k) { }

	private void FillRect(RectInt r, Color32 c) { }

	private string Fit(string s, int width, int scale) { }

	private void Fix() { }

	public string get_Banner() { }

	public Vector3 get_ButtonAt() { }

	public int get_ComingOut() { }

	public int get_GoingIn() { }

	public bool get_IsOn() { }

	public Vector3 get_OutOfItsFront() { }

	public int get_Page() { }

	private int get_Pages() { }

	public string get_Selected() { }

	private Vector2 get_Size() { }

	public int get_TileCount() { }

	private void GoDown(float dt) { }

	private string Hit(Vector2Int at) { }

	private void Hold(float dt, int finger) { }

	private bool InHopper(GillaItem item) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	private bool InSpace(Vector3 p) { }

	private static List<string> Kinds() { }

	private void Lamps(float dt) { }

	private static void Learn() { }

	private void LetGo(Coming c, bool pop) { }

	private static GameObject Looks(GameObject prefab) { }

	private Tile MakeTile(int i, string label) { }

	private void MakeTiles() { }

	private Vector3 ModelAt(int i) { }

	public GameObject ModelOf(int i) { }

	private void OnChanged() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	public void Pick(int i) { }

	public void PickLabel(string label) { }

	private void Play(AudioClip clip, float volume) { }

	public static GameObject PrefabOf(string label) { }

	private void Press(string thing, int finger) { }

	private void Push(GillaItem item) { }

	private void PushOut(float dt) { }

	private static float Reach(Bounds b, Vector3 dir) { }

	private void Say(string s, bool bad) { }

	private void Set(int x, int y, Color32 c) { }

	private void ShowTiles(float dt) { }

	private bool Spawn(string label, out string why) { }

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt) { }

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt) { }

	private void Start() { }

	private void Take() { }

	public static bool Takes(GillaItem item) { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	public Vector3 TileAt(int i) { }

	private void TileOutline(RectInt r, float k, bool sel, bool hover) { }

	private static RectInt TileRect(int i) { }

	private Vector3 ToLocal(Vector2 p) { }

	private Vector2Int ToPixel(Vector3 local) { }

	private void Touch(float dt) { }

	private bool TrayFull() { }

	public void Turn(int by) { }

	private void Update() { }

	private void Wake(float dt) { }

	private static Bounds WholeOf(GillaItem item) { }

	private string[] Wrap(string s, int width) { }

}

