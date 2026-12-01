//Type is in global namespace

public class GillaServerPanel : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool, bool> <>9__101_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Preview>b__101_0(bool p) { }

	}

	private struct <>c__DisplayClass110_0
	{
		public int most; //Field offset: 0x0

	}

	public enum Tab : int
	{
		Map = null,
		Mode = null,
		Length = null,
		Monsters = null,
	}

	private sealed class View
	{
		public bool mine; //Field offset: 0x10
		public bool free; //Field offset: 0x11
		public bool announcerOff; //Field offset: 0x12
		public bool minutesSet; //Field offset: 0x13
		public bool canStart; //Field offset: 0x14
		public bool huntOn; //Field offset: 0x15
		public string holder; //Field offset: 0x18
		public int mapSet; //Field offset: 0x20
		public int modeSet; //Field offset: 0x24
		public int minutes; //Field offset: 0x28
		public int picked; //Field offset: 0x2C
		public readonly List<string> names; //Field offset: 0x30
		public readonly List<bool> picks; //Field offset: 0x38
		public string phase; //Field offset: 0x40

		public View() { }

	}

	private class Watcher : MonoBehaviour
	{
		private float next; //Field offset: 0x20

		public Watcher() { }

		private void Update() { }

	}

	public static readonly string[] TabNames; //Field offset: 0x0
	private static readonly RectInt AnnouncerRect; //Field offset: 0x8
	private static readonly RectInt ControlRect; //Field offset: 0x18
	private static readonly RectInt UpRect; //Field offset: 0x28
	private static readonly RectInt DownRect; //Field offset: 0x38
	private static readonly RectInt NormalRect; //Field offset: 0x48
	private static readonly RectInt StartRect; //Field offset: 0x58
	private static readonly RectInt SliderRect; //Field offset: 0x68
	private static readonly int BaseMap; //Field offset: 0x78
	private static readonly Color32[] Ink; //Field offset: 0x80
	public GameObject body; //Field offset: 0x20
	public Renderer screen; //Field offset: 0x28
	public Transform[] fingertips; //Field offset: 0x30
	public Transform front; //Field offset: 0x38
	public float nearIn; //Field offset: 0x40
	public float nearOut; //Field offset: 0x44
	public float othersWithin; //Field offset: 0x48
	public Material fadeMaterial; //Field offset: 0x50
	public TextAsset titleFont; //Field offset: 0x58
	public TextAsset textFont; //Field offset: 0x60
	public AudioClip tickSound; //Field offset: 0x68
	public AudioClip doneSound; //Field offset: 0x70
	public AudioClip nopeSound; //Field offset: 0x78
	private Tab tab; //Field offset: 0x80
	private int top; //Field offset: 0x84
	private int sliding; //Field offset: 0x88
	private int lastSent; //Field offset: 0x8C
	private float slidAt; //Field offset: 0x90
	private float nextSend; //Field offset: 0x94
	private float saidUntil; //Field offset: 0x98
	private float nextPlayers; //Field offset: 0x9C
	private string said; //Field offset: 0xA0
	private string hovered; //Field offset: 0xA8
	private bool near; //Field offset: 0xB0
	private bool mouseDown; //Field offset: 0xB1
	private readonly bool[] down; //Field offset: 0xB8
	private Texture2D tex; //Field offset: 0xC0
	private Color32[] px; //Field offset: 0xC8
	private MaterialPropertyBlock block; //Field offset: 0xD0
	private ScreenFont title; //Field offset: 0xD8
	private ScreenFont text; //Field offset: 0xE0
	private string shown; //Field offset: 0xE8
	private readonly List<PlayerRef> players; //Field offset: 0xF0

	public static bool YouAreVip
	{
		 get { } //Length: 144
	}

	private static GillaServerPanel() { }

	public GillaServerPanel() { }

	internal static int <DrawLength>g__X|110_0(int m, ref <>c__DisplayClass110_0 unnamed_param_1) { }

	private void Arrow(RectInt r, bool up, bool on) { }

	private void Begin() { }

	private void Button(RectInt r, string label, bool lit, bool hover, bool dim = null) { }

	private string Cut(string s, int width) { }

	private void Drag(int x, int hand) { }

	private void Draw(View v) { }

	private void Draw(View v, bool saying) { }

	private void DrawIdle() { }

	private void DrawLength(View v) { }

	private void DrawList(View v) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private static float Flat(Vector3 v) { }

	public static bool get_YouAreVip() { }

	private static Vector3 Head() { }

	private string Hit(Vector2Int at) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	public static bool IsVip(NetworkRunner runner, PlayerRef p) { }

	private void LateUpdate() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static string MapName(int map) { }

	private static int Measure(ScreenFont font, string s, int scale) { }

	private bool Mine(GillaModeRound round) { }

	private int Minutes(GillaModeRound round) { }

	private string NameOf(GillaModeRound round, PlayerRef p) { }

	private void OnAnnouncer(GillaModeRound round) { }

	private void OnControl(GillaModeRound round) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnStart(GillaModeRound round) { }

	private void PickRow(GillaModeRound round, int i) { }

	private void Play(AudioClip clip, float volume) { }

	private void Press(GillaModeRound round, string thing, int finger) { }

	public void Preview(int tabIndex, bool mine, bool announcerOff, int minutes, bool minutesSet, string[] names, bool[] picks, string holder, int mapSet = null, int modeSet = null, string hover, string saying = null, bool canStart = null, bool huntOn = null) { }

	private bool Refused(GillaModeRound round) { }

	private static GillaModeRound Round() { }

	private static RectInt RowRect(int k) { }

	private int Rows(int count) { }

	private void Say(string s) { }

	private void Scroll(int by) { }

	private void Send(GillaModeRound round, byte what, byte value, PlayerRef who = null) { }

	private void SendSlide(GillaModeRound round) { }

	private void Show() { }

	private static RectInt TabRect(int i) { }

	private static Vector2Int ToPixel(Vector3 local) { }

	private void Touch(GillaModeRound round) { }

	private void Update() { }

	private View ViewOf(GillaModeRound round) { }

}

