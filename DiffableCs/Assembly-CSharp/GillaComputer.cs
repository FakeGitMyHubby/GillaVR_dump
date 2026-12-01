//Type is in global namespace

public class GillaComputer : MonoBehaviour
{
	private sealed class <>c__DisplayClass40_0
	{
		public Dictionary<string, FileStream> slotBuffer; //Field offset: 0x10

		public <>c__DisplayClass40_0() { }

		internal int <HideLabelCurve>b__1(string dot, long pace, byte[] frame, int frame) { }

	}

	public struct PartyLine
	{
		public int kind; //Field offset: 0x0
		public string id; //Field offset: 0x8
		public string name; //Field offset: 0x10
		public string value; //Field offset: 0x18
		public bool dim; //Field offset: 0x20

	}

	private static readonly string[] AudioNames; //Field offset: 0x0
	private static readonly string[] PageNames; //Field offset: 0x8
	public static readonly Lobby[] PartyModes; //Field offset: 0x10
	private static readonly int BaseMap; //Field offset: 0x18
	private static int page; //Field offset: 0x1C
	private static readonly int[] rgb; //Field offset: 0x20
	private static int channel; //Field offset: 0x28
	private static int setting; //Field offset: 0x2C
	private static int partyRow; //Field offset: 0x30
	private static int partyTop; //Field offset: 0x34
	private static int modeRow; //Field offset: 0x38
	private static bool groupView; //Field offset: 0x3C
	private static float leaveArmedAt; //Field offset: 0x40
	private static int audioRow; //Field offset: 0x44
	private static string typed; //Field offset: 0x48
	private static bool loaded; //Field offset: 0x50
	private static Action Changed; //Field offset: 0x58
	private static readonly Color32[] Silver; //Field offset: 0x60
	private static readonly Color32[] Heading; //Field offset: 0x68
	private static readonly Color32[] Milk; //Field offset: 0x70
	private static readonly Color32[] Orange; //Field offset: 0x78
	private static readonly Color32[] Lime; //Field offset: 0x80
	private static readonly Color32[] Grey; //Field offset: 0x88
	private static readonly Color32[] Dim; //Field offset: 0x90
	private static readonly Color32 Shadow; //Field offset: 0x98
	private static readonly Color32 Divider; //Field offset: 0x9C
	private static readonly Color32 Cursor; //Field offset: 0xA0
	private static readonly Color32 Bar; //Field offset: 0xA4
	private static readonly Color32[][] Channels; //Field offset: 0xA8
	public static readonly Bounds Corner; //Field offset: 0xB0
	private static float nextCornerLook; //Field offset: 0xC8
	private static int disguise; //Field offset: 0xCC
	public Renderer screen; //Field offset: 0x20
	public ApeColor[] targets; //Field offset: 0x28
	public PressKey[] keys; //Field offset: 0x30
	public TextAsset titleFont; //Field offset: 0x38
	public TextAsset textFont; //Field offset: 0x40
	private string shown; //Field offset: 0x48
	private Texture2D tex; //Field offset: 0x50
	private Color32[] px; //Field offset: 0x58
	private MaterialPropertyBlock block; //Field offset: 0x60
	private float nextRefresh; //Field offset: 0x68
	private ScreenFont title; //Field offset: 0x70
	private ScreenFont text; //Field offset: 0x78

	private static event Action Changed
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	private static string Build
	{
		 get { } //Length: 260
	}

	public int Channel
	{
		 get { } //Length: 88
	}

	public int Code
	{
		 get { } //Length: 152
	}

	public static int CodeNow
	{
		 get { } //Length: 152
	}

	private bool InCorner
	{
		 get { } //Length: 224
	}

	private static bool InRoom
	{
		 get { } //Length: 300
	}

	private bool Near
	{
		 get { } //Length: 304
	}

	public int Page
	{
		 get { } //Length: 88
	}

	public int PartyModeAt
	{
		 get { } //Length: 88
	}

	public int PartyRowAt
	{
		 get { } //Length: 88
	}

	public bool PartyShowsGroup
	{
		 get { } //Length: 88
	}

	public static int SavedCode
	{
		 get { } //Length: 72
	}

	public int Setting
	{
		 get { } //Length: 88
	}

	public string Typed
	{
		 get { } //Length: 88
	}

	private static GillaComputer() { }

	public GillaComputer() { }

	private static void add_Changed(Action value) { }

	public static void Adopt(int code) { }

	private void ArrowsLine(int cx, int y, string words, Style style) { }

	private static void AudioKey(string id, bool digit) { }

	private static int AudioPercent(int row, out int most) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private static void CodeKey(string id, bool cornered) { }

	private static void ColourKey(string id, bool digit) { }

	public static void Disguise(int code) { }

	private void DrawAudio(Style hint) { }

	private void DrawCode(string room, string why) { }

	private void DrawColour(Style hint) { }

	private void DrawFriends(Style hint) { }

	private void DrawGroup(Style hint) { }

	private void DrawParty(Style hint) { }

	private void DrawSettings(Style hint) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private string Fit(string line, int most) { }

	private static void Forget() { }

	private static void ForgetDisguise() { }

	private static void FriendsKey(string id) { }

	private static Color32 G(byte v) { }

	private static string get_Build() { }

	public int get_Channel() { }

	public int get_Code() { }

	public static int get_CodeNow() { }

	private bool get_InCorner() { }

	private static bool get_InRoom() { }

	private bool get_Near() { }

	public int get_Page() { }

	public int get_PartyModeAt() { }

	public int get_PartyRowAt() { }

	public bool get_PartyShowsGroup() { }

	public static int get_SavedCode() { }

	public int get_Setting() { }

	public string get_Typed() { }

	private void GroupKey(string id, bool digit) { }

	private int Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static ScreenFont Load(TextAsset baked) { }

	private void LookAtCorner() { }

	private static int NextSetting(int from) { }

	private void OnChanged() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey key) { }

	private static void OpenParty() { }

	private void Paint() { }

	private void PartyKey(string id, bool digit) { }

	public static List<PartyLine> PartyLines() { }

	private static string PartyStatus() { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	private static void remove_Changed(Action value) { }

	private void Row(int row, string name, string value, bool live) { }

	private static void SettingsKey(string id, bool digit) { }

	private void Start() { }

	private void Update() { }

}

