//Type is in global namespace

[ExecuteAlways]
public class GillaReviewBoard : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass103_0
	{
		public GillaItem item; //Field offset: 0x10

		public <>c__DisplayClass103_0() { }

		internal bool <Watch>b__0(Going g) { }

	}

	private const float LabelPx = null; //Field offset: 0x0
	private static readonly Color32[] Orange; //Field offset: 0x0
	private const int LabelScale = null; //Field offset: 0x0
	private const int BarH = null; //Field offset: 0x0
	private const int BarW = null; //Field offset: 0x0
	private const int BarY = null; //Field offset: 0x0
	private const int BarX = null; //Field offset: 0x0
	private const float ThanksFor = null; //Field offset: 0x0
	private const float Flash = null; //Field offset: 0x0
	private const float Step = null; //Field offset: 0x0
	private const float Empty = null; //Field offset: 0x0
	private const float Every = null; //Field offset: 0x0
	private const int StarTop = null; //Field offset: 0x0
	private const int StarH = null; //Field offset: 0x0
	private const int StarW = null; //Field offset: 0x0
	public const string PlateAsk = null; //Field offset: 0x0
	public const string Thanks = null; //Field offset: 0x0
	public const string Ask = null; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	private const int StarGap = null; //Field offset: 0x0
	private static readonly Color32[] Green; //Field offset: 0x8
	private static readonly Color32 StarRim; //Field offset: 0x10
	private static readonly Color32 StarGlint; //Field offset: 0x14
	private static readonly Color32 Hollow; //Field offset: 0x18
	private static readonly int BaseMap; //Field offset: 0x1C
	private static sbyte[] starMask; //Field offset: 0x20
	private static readonly ValueTuple<int, int>[] Glint; //Field offset: 0x28
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The star button on the plate under the screen: held, it opens the store.")]
	public GillaLinkButton button; //Field offset: 0x28
	[Tooltip("What's written on the plate, the button after it: a sheet as wide as its words.")]
	public Renderer label; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x38
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x40
	private Texture2D tex; //Field offset: 0x48
	private Texture2D plateTex; //Field offset: 0x50
	private Color32[] px; //Field offset: 0x58
	private MaterialPropertyBlock block; //Field offset: 0x60
	private ScreenFont title; //Field offset: 0x68
	private ScreenFont text; //Field offset: 0x70
	private string shown; //Field offset: 0x78
	private float thanksUntil; //Field offset: 0x80
	private float start; //Field offset: 0x84
	private GillaLinkButton heard; //Field offset: 0x88
	[CompilerGenerated]
	private int <Filled>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private string <Showing>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private float <BarShown>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private string <PlateShowing>k__BackingField; //Field offset: 0xA8

	public float BarShown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Texture Drawn
	{
		 get { } //Length: 8
	}

	public int Filled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string PlateShowing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string Showing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaReviewBoard() { }

	public GillaReviewBoard() { }

	[CompilerGenerated]
	internal static bool <MakeStar>g__In|71_0(int a, int b, ref <>c__DisplayClass71_0 unnamed_param_2) { }

	private void Dot(int x, int y, Color32 c) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	[CompilerGenerated]
	public float get_BarShown() { }

	public Texture get_Drawn() { }

	[CompilerGenerated]
	public int get_Filled() { }

	[CompilerGenerated]
	public string get_PlateShowing() { }

	[CompilerGenerated]
	public string get_Showing() { }

	public static float LabelWidth(TextAsset font) { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static sbyte[] MakeStar() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Plate(string line) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	[CompilerGenerated]
	private void set_BarShown(float value) { }

	[CompilerGenerated]
	private void set_Filled(int value) { }

	[CompilerGenerated]
	private void set_PlateShowing(string value) { }

	[CompilerGenerated]
	private void set_Showing(string value) { }

	private void Star(int x, int y, bool filled, bool bright) { }

	private void Thanked() { }

	private void Update() { }

}

