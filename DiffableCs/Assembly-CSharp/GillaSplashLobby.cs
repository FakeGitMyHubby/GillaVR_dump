//Type is in global namespace

[ExecuteAlways]
public class GillaSplashLobby : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Renderer, Canvas> <>9__57_0; //Field offset: 0x8
		public static Func<Renderer, Canvas> <>9__57_1; //Field offset: 0x10
		public static Func<MapEntry, Color32[]> <>9__57_2; //Field offset: 0x18
		public static Func<KeyValuePair<PlayerRef, byte>, bool> <>9__64_0; //Field offset: 0x20
		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__64_1; //Field offset: 0x28
		public static Func<int, int> <>9__64_2; //Field offset: 0x30
		public static Func<KeyValuePair<PlayerRef, byte>, string> <>9__67_1; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal bool <GoToStart>b__64_0(KeyValuePair<PlayerRef, byte> kv) { }

		internal int <GoToStart>b__64_1(KeyValuePair<PlayerRef, byte> kv) { }

		internal int <GoToStart>b__64_2(int i) { }

		internal Canvas <OnEnable>b__57_0(Renderer r) { }

		internal Canvas <OnEnable>b__57_1(Renderer r) { }

		internal Color32[] <OnEnable>b__57_2(MapEntry m) { }

		internal string <Winners>b__67_1(KeyValuePair<PlayerRef, byte> kv) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass17_1
	{
		public List<Vector2[]> shapes; //Field offset: 0x0
		public List<Spot> spots; //Field offset: 0x8

	}

	public class MapEntry
	{
		public string label; //Field offset: 0x10
		[Tooltip("Its plan (readable: drawn into its panel).")]
		public Texture2D preview; //Field offset: 0x18
		[Tooltip("Its cover art, Lethal Ape Redux's way (a shot of it, its name big across it), full colour on its panel over where the picture is (GillaSetup.MapCover); with none, the picture's drawn on the screen.")]
		public Texture2D cover; //Field offset: 0x20

		public MapEntry() { }

	}

	private const int BH = null; //Field offset: 0x0
	private const int BW = null; //Field offset: 0x0
	private const int PH = null; //Field offset: 0x0
	private const int PW = null; //Field offset: 0x0
	[CompilerGenerated]
	private static GillaSplashLobby <Current>k__BackingField; //Field offset: 0x0
	private static readonly Color32 Black; //Field offset: 0x8
	private static readonly Color32 Scan; //Field offset: 0xC
	private static readonly Color32 Lit; //Field offset: 0x10
	private static readonly Color32 Mid; //Field offset: 0x14
	private static readonly Color32 Low; //Field offset: 0x18
	private static readonly Color32 Picked; //Field offset: 0x1C
	private static readonly Color32[] HeadText; //Field offset: 0x20
	private static readonly Color32[] WhiteText; //Field offset: 0x28
	private static readonly Color32[] PickedText; //Field offset: 0x30
	private static readonly Color32[] DimText; //Field offset: 0x38
	[Header("Parts (GillaSetup.Splash builds them)")]
	public MapEntry[] maps; //Field offset: 0x20
	[Tooltip("Poke one to vote for its map (the same order as the maps).")]
	public PressKey[] panels; //Field offset: 0x28
	public Renderer[] panelScreens; //Field offset: 0x30
	[Tooltip("Each panel's cover: a quad over its screen's picture (the same order).")]
	public Renderer[] panelCovers; //Field offset: 0x38
	[Tooltip("The lobby's board over the panels.")]
	public Renderer board; //Field offset: 0x40
	[Tooltip("The boards of the docks, each by its gate, and the finish room, in the course's order: a level starts at its own and ends at the next.")]
	public Renderer[] roomBoards; //Field offset: 0x48
	[Tooltip("Where you're put in the lobby (the yard pod's PLAY puts you there too).")]
	public Transform lobby; //Field offset: 0x50
	[Tooltip("Each level's dock, where its rounds start.")]
	public Transform[] starts; //Field offset: 0x58
	[Tooltip("Each level's end, in the world: the next dock, the last level's the finish room. Your head in it, you're through.")]
	public Bounds[] finishes; //Field offset: 0x60
	[Tooltip("The gate across each dock's way out onto its level.")]
	public GillaSplashGate[] gates; //Field offset: 0x68
	[Tooltip("The game on the network (Gilla_SplashGame): the room's master client spawns it.")]
	public NetworkObject gamePrefab; //Field offset: 0x70
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x78
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x80
	public AudioClip tickSound; //Field offset: 0x88
	public AudioClip goSound; //Field offset: 0x90
	public AudioClip throughSound; //Field offset: 0x98
	public AudioClip outSound; //Field offset: 0xA0
	public AudioClip winSound; //Field offset: 0xA8
	[Tooltip("The dark rounds (GillaDarkness): its shader (here, so a build has it), and what you hear as the lights go.")]
	public Shader darkShader; //Field offset: 0xB0
	public AudioClip lightsOutSound; //Field offset: 0xB8
	private Canvas boardCanvas; //Field offset: 0xC0
	private Canvas[] roomCanvas; //Field offset: 0xC8
	private Canvas[] panelCanvas; //Field offset: 0xD0
	private Color32[][] pictures; //Field offset: 0xD8
	private ScreenFont title; //Field offset: 0xE0
	private ScreenFont text; //Field offset: 0xE8
	private int seenStarts; //Field offset: 0xF0
	private int lastTick; //Field offset: 0xF4
	private byte seenPhase; //Field offset: 0xF8
	private bool inGame; //Field offset: 0xF9
	private bool through; //Field offset: 0xFA
	private bool wantStart; //Field offset: 0xFB
	private bool wantBack; //Field offset: 0xFC
	private GillaDarkness dark; //Field offset: 0x100
	private float nextCheck; //Field offset: 0x108
	private float nextDraw; //Field offset: 0x10C
	private string drawn; //Field offset: 0x110

	public static GillaSplashLobby Current
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private static GillaSplashLobby() { }

	public GillaSplashLobby() { }

	private void Back() { }

	private void Board(Canvas b, string head, string what, Color32[] whatColours, string clock, Color32[] clockColours, string small, string foot) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private static string Clock(int seconds) { }

	private void Draw(GillaSplashGame game) { }

	private void Follow(GillaSplashGame game, NetworkBootstrap boot) { }

	[CompilerGenerated]
	public static GillaSplashLobby get_Current() { }

	private void GoToStart(GillaSplashGame game, PlayerRef me) { }

	private void MakeGame(NetworkRunner runner) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPanel(PressKey key) { }

	private void Play(AudioClip clip, float volume) { }

	[CompilerGenerated]
	private static void set_Current(GillaSplashLobby value) { }

	private void Update() { }

	public void VoteFor(int map) { }

	private string Winners(GillaSplashGame game) { }

}

