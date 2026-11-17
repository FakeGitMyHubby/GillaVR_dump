//Type is in global namespace

[ExecuteAlways]
public class GillaMenuStand : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass39_0
	{
		public GillaMenuStand <>4__this; //Field offset: 0x10
		public int with; //Field offset: 0x18

		public <>c__DisplayClass39_0() { }

		internal void <OnPress>b__0(Result result) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass50_0
	{
		public GillaBundleStand <>4__this; //Field offset: 0x10
		public int with; //Field offset: 0x18
		public Bundle b; //Field offset: 0x20

		public <>c__DisplayClass50_0() { }

		internal void <OnPress>b__0(Result result) { }

	}

	public const string ModeratorsName = null; //Field offset: 0x0
	private const float AskEvery = null; //Field offset: 0x0
	public static readonly RectInt Button; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x10
	private static readonly Color32[] Ink; //Field offset: 0x18
	[Tooltip("The add-on: GillaPurchases' SKU (none: a stand waiting for a menu, SOON).")]
	public string sku; //Field offset: 0x20
	[Tooltip("What it gives your account: ModMenuAccess' item.")]
	public string item; //Field offset: 0x28
	[Tooltip("Its name, at the top of its screen.")]
	public string menuName; //Field offset: 0x30
	public PressKey buyKey; //Field offset: 0x38
	[Tooltip("Its screen, drawn here (W x H pixels).")]
	public Renderer screen; //Field offset: 0x40
	[Tooltip("The screen's letters (ScreenFonts: Assets/Gilla/Fonts/PixelOperatorHB8.txt, GillaLCD.txt).")]
	public TextAsset titleFont; //Field offset: 0x48
	[Tooltip("The screen's letters (ScreenFonts: Assets/Gilla/Fonts/PixelOperatorHB8.txt, GillaLCD.txt).")]
	public TextAsset textFont; //Field offset: 0x50
	public AudioClip buySound; //Field offset: 0x58
	public AudioClip denySound; //Field offset: 0x60
	public AudioClip equipSound; //Field offset: 0x68
	[Tooltip("How long (s) after paying it says CHECKING, while the server asks Meta.")]
	public float checkingFor; //Field offset: 0x70
	[CompilerGenerated]
	private bool <Live>k__BackingField; //Field offset: 0x74
	private float nextAsk; //Field offset: 0x78
	private float checkingUntil; //Field offset: 0x7C
	private float downUntil; //Field offset: 0x80
	private string shown; //Field offset: 0x88
	private string drawn; //Field offset: 0x90
	private Texture2D tex; //Field offset: 0x98
	private Color32[] px; //Field offset: 0xA0
	private ScreenFont title; //Field offset: 0xA8
	private ScreenFont text; //Field offset: 0xB0
	private MaterialPropertyBlock block; //Field offset: 0xB8

	private bool ForModerators
	{
		 get { } //Length: 76
	}

	public bool Live
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string Shown
	{
		 get { } //Length: 8
	}

	private static GillaMenuStand() { }

	public GillaMenuStand() { }

	[CompilerGenerated]
	internal static Material <MakeModerators>g__MatOf|47_0(string part, ref <>c__DisplayClass47_0 unnamed_param_1) { }

	private void Draw(string label, bool live, bool down) { }

	private bool get_ForModerators() { }

	[CompilerGenerated]
	public bool get_Live() { }

	public string get_Shown() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void HookModerators() { }

	private void Line(ScreenFont font, int x, int y, string line, int scale, Color32[] colours) { }

	public static GillaMenuStand MakeModerators() { }

	private static void ModeratorsLoaded(Scene scene, LoadSceneMode mode) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(PressKey key) { }

	private static void Part(Transform parent, string name, Vector3 at, Vector3 size, Material mat, Quaternion rot) { }

	public void Press() { }

	public void Redraw() { }

	[CompilerGenerated]
	private void set_Live(bool value) { }

	private void Update() { }

}

