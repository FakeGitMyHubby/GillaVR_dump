//Type is in global namespace

public class GillaSplashLobby : MonoBehaviour
{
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

	private struct <>c__DisplayClass17_1
	{
		public List<Vector2[]> shapes; //Field offset: 0x0
		public List<Spot> spots; //Field offset: 0x8

	}

	public class MapEntry
	{
		public string label; //Field offset: 0x10
		public Texture2D preview; //Field offset: 0x18
		public Texture2D cover; //Field offset: 0x20

		public MapEntry() { }

	}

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
	public MapEntry[] maps; //Field offset: 0x20
	public PressKey[] panels; //Field offset: 0x28
	public Renderer[] panelScreens; //Field offset: 0x30
	public Renderer[] panelCovers; //Field offset: 0x38
	public Renderer board; //Field offset: 0x40
	public Renderer[] roomBoards; //Field offset: 0x48
	public Transform lobby; //Field offset: 0x50
	public Transform[] starts; //Field offset: 0x58
	public Bounds[] finishes; //Field offset: 0x60
	public GillaSplashGate[] gates; //Field offset: 0x68
	public NetworkObject gamePrefab; //Field offset: 0x70
	public TextAsset titleFont; //Field offset: 0x78
	public TextAsset textFont; //Field offset: 0x80
	public AudioClip tickSound; //Field offset: 0x88
	public AudioClip goSound; //Field offset: 0x90
	public AudioClip throughSound; //Field offset: 0x98
	public AudioClip outSound; //Field offset: 0xA0
	public AudioClip winSound; //Field offset: 0xA8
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
		 get { } //Length: 88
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

	public static GillaSplashLobby get_Current() { }

	private void GoToStart(GillaSplashGame game, PlayerRef me) { }

	private void MakeGame(NetworkRunner runner) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPanel(PressKey key) { }

	private void Play(AudioClip clip, float volume) { }

	private static string RoundOf(GillaSplashGame game) { }

	private static void set_Current(GillaSplashLobby value) { }

	private void Update() { }

	public void VoteFor(int map) { }

	private string Winners(GillaSplashGame game) { }

}

