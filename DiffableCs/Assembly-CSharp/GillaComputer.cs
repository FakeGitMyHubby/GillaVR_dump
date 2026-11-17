//Type is in global namespace

[DefaultExecutionOrder(300)]
[ExecuteAlways]
public class GillaComputer : MonoBehaviour
{
	private const string SaveKey = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private static readonly string[] PageNames; //Field offset: 0x0
	private const int SettingRows = null; //Field offset: 0x0
	public const int VoiceRow = null; //Field offset: 0x0
	public const int PunchRow = null; //Field offset: 0x0
	public const int AmountRow = null; //Field offset: 0x0
	public const int TurnRow = null; //Field offset: 0x0
	public const int SettingsPage = null; //Field offset: 0x0
	public const int ColorPage = null; //Field offset: 0x0
	public const int CodePage = null; //Field offset: 0x0
	private const int MaxCode = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x8
	private static int page; //Field offset: 0xC
	private static readonly int[] rgb; //Field offset: 0x10
	private static int channel; //Field offset: 0x18
	private static int setting; //Field offset: 0x1C
	private static string typed; //Field offset: 0x20
	private static bool loaded; //Field offset: 0x28
	[CompilerGenerated]
	private static Action Changed; //Field offset: 0x30
	private static readonly Color32[] Silver; //Field offset: 0x38
	private static readonly Color32[] Heading; //Field offset: 0x40
	private static readonly Color32[] Milk; //Field offset: 0x48
	private static readonly Color32[] Orange; //Field offset: 0x50
	private static readonly Color32[] Lime; //Field offset: 0x58
	private static readonly Color32[] Grey; //Field offset: 0x60
	private static readonly Color32[] Dim; //Field offset: 0x68
	private static readonly Color32 Shadow; //Field offset: 0x70
	private static readonly Color32 Divider; //Field offset: 0x74
	private static readonly Color32 Cursor; //Field offset: 0x78
	private static readonly Color32 Bar; //Field offset: 0x7C
	private static readonly Color32[][] Channels; //Field offset: 0x80
	public static readonly Bounds Corner; //Field offset: 0x88
	private static float nextCornerLook; //Field offset: 0xA0
	private static int disguise; //Field offset: 0xA4
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The local player's apes to paint (first-person and mirror copies).")]
	public ApeColor[] targets; //Field offset: 0x28
	public PressKey[] keys; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: GillaOS's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x38
	[Tooltip("Assets/Gilla/Fonts: GillaOS's (PixelOperatorHB8), and everything else's (GillaLCD).")]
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
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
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

	public int Page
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

	[CompilerGenerated]
	private static void add_Changed(Action value) { }

	public static void Adopt(int code) { }

	private void ArrowsLine(int cx, int y, string words, Style style) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private static void CodeKey(string id, bool cornered) { }

	private static void ColourKey(string id, bool digit) { }

	public static void Disguise(int code) { }

	private void DrawCode(string room, string why) { }

	private void DrawColour(Style hint) { }

	private void DrawSettings(Style hint) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private string Fit(string line, int most) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetDisguise() { }

	private static Color32 G(byte v) { }

	private static string get_Build() { }

	public int get_Channel() { }

	public int get_Code() { }

	public static int get_CodeNow() { }

	private bool get_InCorner() { }

	private static bool get_InRoom() { }

	public int get_Page() { }

	public static int get_SavedCode() { }

	public int get_Setting() { }

	public string get_Typed() { }

	private int Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static ScreenFont Load(TextAsset baked) { }

	private void LookAtCorner() { }

	private static int NextSetting(int from) { }

	private void OnChanged() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey key) { }

	private void Paint() { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	[CompilerGenerated]
	private static void remove_Changed(Action value) { }

	private void Row(int row, string name, string value, bool live) { }

	private static void SettingsKey(string id, bool digit) { }

	private void Start() { }

	private void Update() { }

}

