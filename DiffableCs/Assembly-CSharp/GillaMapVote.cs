//Type is in global namespace

[ExecuteAlways]
public class GillaMapVote : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Canvas> <>9__65_0; //Field offset: 0x8
		public static Func<MapEntry, Color32[]> <>9__65_1; //Field offset: 0x10
		public static Func<MapEntry, bool> <>9__67_0; //Field offset: 0x18
		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__105_1; //Field offset: 0x20
		public static Func<int, int> <>9__105_2; //Field offset: 0x28
		public static Func<KeyValuePair<PlayerRef, byte>, bool> <>9__106_0; //Field offset: 0x30
		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__106_1; //Field offset: 0x38
		public static Func<int, int> <>9__106_2; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <ApeNumber>b__106_0(KeyValuePair<PlayerRef, byte> kv) { }

		internal int <ApeNumber>b__106_1(KeyValuePair<PlayerRef, byte> kv) { }

		internal int <ApeNumber>b__106_2(int i) { }

		internal bool <LeftMode>b__67_0(MapEntry m) { }

		internal int <MonsterIndex>b__105_1(KeyValuePair<PlayerRef, byte> kv) { }

		internal int <MonsterIndex>b__105_2(int i) { }

		internal Canvas <OnEnable>b__65_0(Renderer r) { }

		internal Color32[] <OnEnable>b__65_1(MapEntry m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass105_0
	{
		public GillaModeRound round; //Field offset: 0x10

		public <>c__DisplayClass105_0() { }

		internal bool <MonsterIndex>b__0(KeyValuePair<PlayerRef, byte> kv) { }

	}

	[CompilerGenerated]
	private sealed class <Start>d__58 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaLoading <>4__this; //Field offset: 0x20
		private int <i>5__2; //Field offset: 0x28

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
		public <Start>d__58(int <>1__state) { }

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

	internal class Canvas
	{
		private readonly int w; //Field offset: 0x10
		private readonly int h; //Field offset: 0x14
		private readonly Texture2D tex; //Field offset: 0x18
		private readonly Color32[] px; //Field offset: 0x20
		private readonly Renderer screen; //Field offset: 0x28
		private readonly MaterialPropertyBlock block; //Field offset: 0x30

		public Canvas(Renderer r, int width, int height) { }

		public Texture2D Bake() { }

		public void Clear(Color32 a, Color32 b) { }

		public void Fill(RectInt r, Color32 c) { }

		public void Outline(RectInt r, Color32 c) { }

		public void Picture(Color32[] src, int sw, int sh, int x, int y, int scale, float bright) { }

		public void Set(int x, int y, Color32 c) { }

		public void Show() { }

		public void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	}

	public class MapEntry
	{
		public string label; //Field offset: 0x10
		[Tooltip("A picture of it (readable: drawn into its panel).")]
		public Texture2D preview; //Field offset: 0x18
		[Tooltip("Its cover art, Lethal Ape Redux's way (a shot of it, its name big across it), full colour on its panel over where the picture is (GillaSetup.MapCover); with none, the picture's drawn on the screen.")]
		public Texture2D cover; //Field offset: 0x20
		[Tooltip("Where the apes start, one each in turn.")]
		public Transform[] apeSpawns; //Field offset: 0x28
		[Tooltip("Where the monster starts.")]
		public Transform monsterSpawn; //Field offset: 0x30

		public MapEntry() { }

	}

	public const string TheirTurnLineTwo = null; //Field offset: 0x0
	private const int PH = null; //Field offset: 0x0
	private const int PW = null; //Field offset: 0x0
	private const string TheirTurn = null; //Field offset: 0x0
	public const string TheirTurnLine = null; //Field offset: 0x0
	public const string TogetherIn = null; //Field offset: 0x0
	[CompilerGenerated]
	private static GillaMapVote <Instance>k__BackingField; //Field offset: 0x0
	private const int Solid = null; //Field offset: 0x0
	private const int BW = null; //Field offset: 0x0
	public const float DoorStep = null; //Field offset: 0x0
	public const float MonsterApart = null; //Field offset: 0x0
	private const int MostLamps = null; //Field offset: 0x0
	private const int BH = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x8
	private static readonly Color32 Black; //Field offset: 0xC
	private static readonly Color32 Scan; //Field offset: 0x10
	private static readonly Color32 Lit; //Field offset: 0x14
	private static readonly Color32 Mid; //Field offset: 0x18
	private static readonly Color32 Low; //Field offset: 0x1C
	private static readonly Color32 Picked; //Field offset: 0x20
	private static readonly Color32 Grey; //Field offset: 0x24
	private static readonly Color32[] HeadText; //Field offset: 0x28
	private static readonly Color32[] WhiteText; //Field offset: 0x30
	private static readonly Color32[] PickedText; //Field offset: 0x38
	private static readonly Color32[] DimText; //Field offset: 0x40
	[CompilerGenerated]
	private static int <RoundsPlayed>k__BackingField; //Field offset: 0x48
	private static readonly Vector3[] Around; //Field offset: 0x50
	private static readonly string[] GillaFigure; //Field offset: 0x58
	private static readonly Color32 MonsterRed; //Field offset: 0x60
	private static readonly Color32 MonsterFace; //Field offset: 0x64
	private static readonly Color32 GillaWhite; //Field offset: 0x68
	private static readonly Color32 GillaFace; //Field offset: 0x6C
	private static readonly Color32 Infected; //Field offset: 0x70
	private static readonly Color32 InfectedFace; //Field offset: 0x74
	private static MaterialPropertyBlock coverBlock; //Field offset: 0x78
	private static readonly int BaseColor; //Field offset: 0x80
	[Header("Parts (GillaSetup.MapVote builds them)")]
	public MapEntry[] maps; //Field offset: 0x20
	[Tooltip("Poke one to vote for its map (the same order as the maps).")]
	public PressKey[] panels; //Field offset: 0x28
	public Renderer[] panelScreens; //Field offset: 0x30
	[Tooltip("Each panel's cover: a quad over its screen's picture (the same order).")]
	public Renderer[] panelCovers; //Field offset: 0x38
	[Tooltip("The board over them.")]
	public Renderer board; //Field offset: 0x40
	[Tooltip("Where you're put back in the lobby.")]
	public Transform lobby; //Field offset: 0x48
	[Tooltip("The round on the network (Gilla_ModeRound): the room's master client spawns it.")]
	public NetworkObject roundPrefab; //Field offset: 0x50
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x58
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x60
	[Tooltip("The monster the hunter plays (MonsterCatalog's name) if they haven't picked another on GILLA-LAB's MONSTERS tab (MonsterChoice).")]
	public string monsterName; //Field offset: 0x68
	public AudioClip tickSound; //Field offset: 0x70
	public AudioClip startSound; //Field offset: 0x78
	public AudioClip apesWinSound; //Field offset: 0x80
	[CompilerGenerated]
	private string <ShownLine>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private string <ShownWords>k__BackingField; //Field offset: 0x90
	private Canvas boardCanvas; //Field offset: 0x98
	private Canvas[] panelCanvas; //Field offset: 0xA0
	private Color32[][] pictures; //Field offset: 0xA8
	private ScreenFont title; //Field offset: 0xB0
	private ScreenFont text; //Field offset: 0xB8
	private int seenRound; //Field offset: 0xC0
	private int lastTick; //Field offset: 0xC4
	private int paidRound; //Field offset: 0xC8
	private GillaModeRound seenIn; //Field offset: 0xD0
	private byte seenPhase; //Field offset: 0xD8
	private bool inHunt; //Field offset: 0xD9
	private bool becameMonster; //Field offset: 0xDA
	private bool outOfIt; //Field offset: 0xDB
	private bool infected; //Field offset: 0xDC
	private float nextCheck; //Field offset: 0xE0
	private float nextDraw; //Field offset: 0xE4
	private string drawn; //Field offset: 0xE8

	public static bool HuntingApes
	{
		 get { } //Length: 484
	}

	public static bool InHunt
	{
		 get { } //Length: 880
	}

	public static GillaMapVote Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	public static bool OutOfHunt
	{
		 get { } //Length: 376
	}

	public static int RoundsPlayed
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public string ShownLine
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string ShownWords
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaMapVote() { }

	public GillaMapVote() { }

	[CompilerGenerated]
	internal static Color32 <DrawModePanel>g__Shade|118_0(Color32 c32, ref <>c__DisplayClass118_0 unnamed_param_1) { }

	private void Announce(GillaModeRound round) { }

	private static int ApeNumber(GillaModeRound round, PlayerRef me) { }

	private void Awake() { }

	public static Vector3 Beside(Vector3 spawn, int number) { }

	private static Color32 C(byte r, byte g, byte b) { }

	public static string ChanceText(float share) { }

	private static Vector3 Clearest(Vector3 at) { }

	private static string Clock(int seconds) { }

	private void ComeBack() { }

	private void Draw(GillaModeRound round) { }

	private void DrawModePanel(Canvas c, int i, GillaModeRound round, byte myMode) { }

	private static void Figure(Canvas c, string[] rows, int x, int y, int scale, Color32 colour, Color32 face) { }

	private static Vector3 Flat(Vector3 v) { }

	private void Follow(GillaModeRound round) { }

	public static bool get_HuntingApes() { }

	public static bool get_InHunt() { }

	[CompilerGenerated]
	public static GillaMapVote get_Instance() { }

	public static bool get_OutOfHunt() { }

	[CompilerGenerated]
	public static int get_RoundsPlayed() { }

	[CompilerGenerated]
	public string get_ShownLine() { }

	[CompilerGenerated]
	public string get_ShownWords() { }

	private void GoIn(GillaModeRound round, bool hunter, int number) { }

	private static bool Hunts(GillaModeRound round) { }

	private void Infect(GillaModeRound round) { }

	private void LeftMode() { }

	private void MakeRound(NetworkRunner runner) { }

	public static string ModeLabel(int mode) { }

	public static int ModeOf(int panel, int count) { }

	private static int MonsterIndex(GillaModeRound round, PlayerRef me) { }

	private int MonsterNumber() { }

	public Pose MonsterStart(MapEntry map, int number, int apes) { }

	private void OnDestroy() { }

	private void OnDied() { }

	private void OnDisable() { }

	private void OnDying() { }

	private void OnEnable() { }

	private void OnPanel(PressKey key) { }

	public void PickMode(int mode) { }

	private void PlayedOne(GillaModeRound round, PlayerRef me) { }

	[CompilerGenerated]
	private static void set_Instance(GillaMapVote value) { }

	[CompilerGenerated]
	private static void set_RoundsPlayed(int value) { }

	[CompilerGenerated]
	private void set_ShownLine(string value) { }

	[CompilerGenerated]
	private void set_ShownWords(string value) { }

	internal static bool ShowCover(Renderer quad, Texture2D cover, float bright) { }

	private static bool Standing(Vector3 floor, Vector3 from, bool offWalls, out Vector3 at) { }

	private void Update() { }

	public void VoteFor(int map) { }

}

