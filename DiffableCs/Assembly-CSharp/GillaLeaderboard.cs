//Type is in global namespace

[ExecuteAlways]
public class GillaLeaderboard : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass21_0
	{
		public Vector3 foot; //Field offset: 0x0
		public GillaKeycardReader <>4__this; //Field offset: 0x10
		public Vector3 side; //Field offset: 0x18

	}

	private struct Entry
	{
		public string id; //Field offset: 0x0
		public string name; //Field offset: 0x8
		public string info; //Field offset: 0x10
		public string left; //Field offset: 0x18
		public string right; //Field offset: 0x20
		public Color32 colour; //Field offset: 0x28
		public int level; //Field offset: 0x2C
		public bool you; //Field offset: 0x30
		public bool dim; //Field offset: 0x31
		public bool muted; //Field offset: 0x32
		public Friend friend; //Field offset: 0x38

	}

	public enum Page : int
	{
		Lobby = null,
		Friends = null,
		Pending = null,
		Blocked = null,
		News = null,
	}

	public struct Row
	{
		public string name; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public string uid; //Field offset: 0x10
		public int level; //Field offset: 0x18
		public Color32 colour; //Field offset: 0x1C
		public bool you; //Field offset: 0x20

	}

	public const int Rows = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const int RowTop = null; //Field offset: 0x0
	public const int RowStep = null; //Field offset: 0x0
	public static readonly string[] Reasons; //Field offset: 0x0
	public const float Hold = null; //Field offset: 0x0
	private const int LevelRight = null; //Field offset: 0x0
	public const float ChangeFor = null; //Field offset: 0x0
	public static readonly string[] Keys; //Field offset: 0x8
	public static readonly string[] Titles; //Field offset: 0x10
	public static readonly string[] LeftWords; //Field offset: 0x18
	public static readonly string[] RightWords; //Field offset: 0x20
	public static List<Row> Preview; //Field offset: 0x28
	[CompilerGenerated]
	private static string <LastReport>k__BackingField; //Field offset: 0x30
	public static bool ShotKeys; //Field offset: 0x38
	private static readonly int BaseMap; //Field offset: 0x3C
	private static readonly HashSet<string> reported; //Field offset: 0x40
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The friends keys, the two beside each row nearest the screen, top to bottom. Each has a label for every word it can say (children \"Label ADD\" and so on): the row's is shown.")]
	public PressKey[] leftKeys; //Field offset: 0x28
	[Tooltip("The friends keys, the two beside each row nearest the screen, top to bottom. Each has a label for every word it can say (children \"Label ADD\" and so on): the row's is shown.")]
	public PressKey[] rightKeys; //Field offset: 0x30
	[Tooltip("MUTE and REPORT, one of each level with each row on the LOBBY page, beyond the friends keys, top to bottom.")]
	public PressKey[] muteKeys; //Field offset: 0x38
	[Tooltip("MUTE and REPORT, one of each level with each row on the LOBBY page, beyond the friends keys, top to bottom.")]
	public PressKey[] reportKeys; //Field offset: 0x40
	[Tooltip("Under the screen: HATE, CHEAT, TOXIC, CANCEL.")]
	public PressKey[] reasonKeys; //Field offset: 0x48
	[Tooltip("The reasons' keys and what they sit on: only out once REPORT's been pressed on someone (the user, 2026-11-04: \"make sure the report options only pop up if someone has reported a player\").")]
	public GameObject reasonPanel; //Field offset: 0x50
	[Tooltip("Under the screen: LOBBY, FRIENDS, PENDING, BLOCKED, NOTIFS.")]
	public PressKey[] pageKeys; //Field offset: 0x58
	[Tooltip("Under the screen beside them: puts you offline to your friends, and back.")]
	public PressKey offlineKey; //Field offset: 0x60
	[Tooltip("The page keys and OFFLINE and what they sit on: put away while the report's reasons are out, where they are.")]
	public GameObject pagePanel; //Field offset: 0x68
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x70
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x78
	public AudioClip sentSound; //Field offset: 0x80
	public AudioClip nopeSound; //Field offset: 0x88
	[Tooltip("A friends key done (ADD and so on), and a page turned.")]
	public AudioClip doneSound; //Field offset: 0x90
	[Tooltip("A friends key done (ADD and so on), and a page turned.")]
	public AudioClip pageSound; //Field offset: 0x98
	[Tooltip("The wheel beside the screen that scrolls it, a row a step (ScrollDrum). None: the first Rows rows only.")]
	public ScrollDrum drum; //Field offset: 0xA0
	[Tooltip("How near it (m) you have to be for it to count as in front of you: your friends lists are asked for often then (GillaFriends.Watched).")]
	public float watchFrom; //Field offset: 0xA8
	public Page page; //Field offset: 0xAC
	private readonly List<Row> rows; //Field offset: 0xB0
	private readonly List<Entry> entries; //Field offset: 0xB8
	private Texture2D tex; //Field offset: 0xC0
	private Color32[] px; //Field offset: 0xC8
	private MaterialPropertyBlock block; //Field offset: 0xD0
	private ScreenFont title; //Field offset: 0xD8
	private ScreenFont text; //Field offset: 0xE0
	private string shown; //Field offset: 0xE8
	private float nextRefresh; //Field offset: 0xF0
	private float pickUntil; //Field offset: 0xF4
	private float saidAt; //Field offset: 0xF8
	private Row picking; //Field offset: 0x100
	private int chosen; //Field offset: 0x128
	private float sendAt; //Field offset: 0x12C
	private string said; //Field offset: 0x130
	private int top; //Field offset: 0x138
	private readonly float[] heldSince; //Field offset: 0x140
	private readonly bool[] spent; //Field offset: 0x148

	public static string LastReport
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public IReadOnlyList<Row> Shown
	{
		 get { } //Length: 8
	}

	public int Top
	{
		 get { } //Length: 8
	}

	private static GillaLeaderboard() { }

	public GillaLeaderboard() { }

	private void Act(int row, bool right, PressKey key) { }

	private static string Ago(long ms) { }

	private string Cut(string s, int width) { }

	private string Empty() { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private string Fits(int width, string[] tries) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	private void Gather() { }

	[CompilerGenerated]
	public static string get_LastReport() { }

	public IReadOnlyList<Row> get_Shown() { }

	public int get_Top() { }

	private float Held(int row) { }

	private bool Holds() { }

	private static void KeyShows(PressKey key, string does) { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static int Measure(ScreenFont font, string s, int scale) { }

	private static bool MutedRow(string id, string uid) { }

	private static string NameOf(string id, string kept) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnMute(PressKey key) { }

	private void OnOffline(PressKey key) { }

	private void OnPage(PressKey key) { }

	private void OnReason(PressKey key) { }

	private void OnReport(PressKey key) { }

	private static void Out(PressKey key, bool on) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	public static bool Reported(string id) { }

	private void Say(string words) { }

	private void SendReport(PressKey key) { }

	[CompilerGenerated]
	private static void set_LastReport(string value) { }

	private void ShowKeys() { }

	private void Sound(AudioClip clip, PressKey key, float volume) { }

	private bool Target(PressKey[] keys, PressKey key, out Row row) { }

	private void Update() { }

}

