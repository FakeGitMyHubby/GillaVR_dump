//Type is in global namespace

public class GillaLeaderboard : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Friend> <>9__92_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <Gather>b__92_1(Friend a, Friend b) { }

	}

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
		public int smashed; //Field offset: 0x30
		public int build; //Field offset: 0x34
		public bool you; //Field offset: 0x38
		public bool dim; //Field offset: 0x39
		public bool muted; //Field offset: 0x3A
		public Friend friend; //Field offset: 0x40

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
		public int smashed; //Field offset: 0x1C
		public int build; //Field offset: 0x20
		public Color32 colour; //Field offset: 0x24
		public bool you; //Field offset: 0x28

	}

	public static readonly string[] Reasons; //Field offset: 0x0
	public static readonly string[] Keys; //Field offset: 0x8
	public static readonly string[] Titles; //Field offset: 0x10
	public static readonly string[] LeftWords; //Field offset: 0x18
	public static readonly string[] RightWords; //Field offset: 0x20
	public static List<Row> Preview; //Field offset: 0x28
	private static string <LastReport>k__BackingField; //Field offset: 0x30
	public static bool ShotKeys; //Field offset: 0x38
	private static readonly int BaseMap; //Field offset: 0x3C
	private static readonly HashSet<string> reported; //Field offset: 0x40
	public Renderer screen; //Field offset: 0x20
	public PressKey[] leftKeys; //Field offset: 0x28
	public PressKey[] rightKeys; //Field offset: 0x30
	public PressKey[] muteKeys; //Field offset: 0x38
	public PressKey[] reportKeys; //Field offset: 0x40
	public PressKey[] reasonKeys; //Field offset: 0x48
	public GameObject reasonPanel; //Field offset: 0x50
	public PressKey[] pageKeys; //Field offset: 0x58
	public PressKey offlineKey; //Field offset: 0x60
	public GameObject pagePanel; //Field offset: 0x68
	public TextAsset titleFont; //Field offset: 0x70
	public TextAsset textFont; //Field offset: 0x78
	public AudioClip sentSound; //Field offset: 0x80
	public AudioClip nopeSound; //Field offset: 0x88
	public AudioClip doneSound; //Field offset: 0x90
	public AudioClip pageSound; //Field offset: 0x98
	public ScrollDrum drum; //Field offset: 0xA0
	public float watchFrom; //Field offset: 0xA8
	public Page page; //Field offset: 0xAC
	public bool sandbox; //Field offset: 0xB0
	private readonly List<Row> rows; //Field offset: 0xB8
	private readonly List<Entry> entries; //Field offset: 0xC0
	private Texture2D tex; //Field offset: 0xC8
	private Color32[] px; //Field offset: 0xD0
	private MaterialPropertyBlock block; //Field offset: 0xD8
	private ScreenFont title; //Field offset: 0xE0
	private ScreenFont text; //Field offset: 0xE8
	private string shown; //Field offset: 0xF0
	private float nextRefresh; //Field offset: 0xF8
	private float pickUntil; //Field offset: 0xFC
	private float saidAt; //Field offset: 0x100
	private Row picking; //Field offset: 0x108
	private int chosen; //Field offset: 0x138
	private float sendAt; //Field offset: 0x13C
	private string said; //Field offset: 0x140
	private int top; //Field offset: 0x148
	private readonly float[] heldSince; //Field offset: 0x150
	private readonly bool[] spent; //Field offset: 0x158

	public static string LastReport
	{
		 get { } //Length: 88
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

	private int <Gather>b__92_0(Row p, Row q) { }

	private void Act(int row, bool right, PressKey key) { }

	private static string Ago(long ms) { }

	private string Cut(string s, int width) { }

	private string Empty() { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private string Fits(int width, string[] tries) { }

	private static void Forget() { }

	private void Gather() { }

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

	private void PlainReport(Row who, string comment) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	public static bool Reported(string id) { }

	private void Say(string words) { }

	private void SendReport(PressKey key) { }

	private bool SendWithVoice(Row who, int i, string comment) { }

	private static void set_LastReport(string value) { }

	private void ShowKeys() { }

	private void Sound(AudioClip clip, PressKey key, float volume) { }

	private bool Target(PressKey[] keys, PressKey key, out Row row) { }

	private void Update() { }

	public static bool VoiceReason(int i) { }

}

