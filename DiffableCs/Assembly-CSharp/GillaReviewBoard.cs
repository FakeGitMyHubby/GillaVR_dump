//Type is in global namespace

public class GillaReviewBoard : MonoBehaviour
{
	private sealed class <>c__DisplayClass128_0
	{
		public GillaItem item; //Field offset: 0x10

		public <>c__DisplayClass128_0() { }

		internal bool <Watch>b__0(Going g) { }

	}

	private static readonly Color32 echoBatch; //Field offset: 0x0
	internal static readonly ValueTuple<int, int>[] Glint; //Field offset: 0x8
	private static readonly Color32[] tileElbow; //Field offset: 0x10
	internal static readonly Color32[] Orange; //Field offset: 0x18
	private static readonly Color32 slotPad; //Field offset: 0x20
	internal static sbyte[] starMask; //Field offset: 0x28
	internal static readonly int BaseMap; //Field offset: 0x30
	private static readonly Color32[] lowerPad; //Field offset: 0x38
	private static readonly Color32 Hollow; //Field offset: 0x40
	private static readonly Color32 StarGlint; //Field offset: 0x44
	private static readonly Color32 StarRim; //Field offset: 0x48
	private static readonly ValueTuple<int, int>[] palmReach; //Field offset: 0x50
	private static readonly Color32 driftColumn; //Field offset: 0x58
	internal static readonly Color32[] Green; //Field offset: 0x60
	private static sbyte[] trailPath; //Field offset: 0x68
	private static readonly int pageNode; //Field offset: 0x70
	public Renderer screen; //Field offset: 0x20
	public GillaLinkButton button; //Field offset: 0x28
	public Renderer label; //Field offset: 0x30
	public TextAsset titleFont; //Field offset: 0x38
	public TextAsset textFont; //Field offset: 0x40
	private Texture2D blurDrift; //Field offset: 0x48
	private Texture2D lensBounds; //Field offset: 0x50
	private Color32[] blurOutline; //Field offset: 0x58
	private MaterialPropertyBlock cellDrift; //Field offset: 0x60
	private ScreenFont rimBeat; //Field offset: 0x68
	private ScreenFont dotPlane; //Field offset: 0x70
	private int lowerLoop; //Field offset: 0x78
	private int slotWrist; //Field offset: 0x7C
	private bool lowerPace; //Field offset: 0x80
	private bool palmRatio; //Field offset: 0x81
	private float pivotElbow; //Field offset: 0x84
	private float leanMeter; //Field offset: 0x88
	private GillaLinkButton curveArea; //Field offset: 0x90
	private int <Filled>k__BackingField; //Field offset: 0x98
	private string <ShadeSlots>k__BackingField; //Field offset: 0xA0
	private float <LensShape>k__BackingField; //Field offset: 0xA8
	private string <ReachRing>k__BackingField; //Field offset: 0xB0
	private string <Showing>k__BackingField; //Field offset: 0xB8
	private float <BarShown>k__BackingField; //Field offset: 0xC0
	private string <PlateShowing>k__BackingField; //Field offset: 0xC8
	private Texture2D tex; //Field offset: 0xD0
	private Texture2D plateTex; //Field offset: 0xD8
	private Color32[] px; //Field offset: 0xE0
	private MaterialPropertyBlock block; //Field offset: 0xE8
	private ScreenFont title; //Field offset: 0xF0
	private ScreenFont text; //Field offset: 0xF8
	private int shownFilled; //Field offset: 0x100
	private int shownBar; //Field offset: 0x104
	private bool shownFlash; //Field offset: 0x108
	private bool shownThanks; //Field offset: 0x109
	private float thanksUntil; //Field offset: 0x10C
	private float start; //Field offset: 0x110
	private GillaLinkButton heard; //Field offset: 0x118

	public float BarShown
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public Texture Drawn
	{
		 get { } //Length: 124
	}

	public int Filled
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float LensShape
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Texture PivotStrip
	{
		 get { } //Length: 8
	}

	public string PlateShowing
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public string ReachRing
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string ShadeSlots
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string Showing
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	private static GillaReviewBoard() { }

	public GillaReviewBoard() { }

	internal static bool <LiftWave>g__SlideMargin|74_0(int beat, int phase, ref <>c__DisplayClass74_0 page) { }

	private void BounceListReach(int weight, int span, Color32 layer) { }

	private void CenterList(bool ring) { }

	public static float ClampHandleBeat(TextAsset beat) { }

	private void Dot(int x, int y, Color32 c) { }

	private void EaseLeanStripe() { }

	private void FadeShadow(ScreenFont line, int edge, int count, string cue, Style pad, bool gap = null) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	public float get_BarShown() { }

	public Texture get_Drawn() { }

	public int get_Filled() { }

	public float get_LensShape() { }

	public Texture get_PivotStrip() { }

	public string get_PlateShowing() { }

	public string get_ReachRing() { }

	public string get_ShadeSlots() { }

	public string get_Showing() { }

	public static float LabelWidth(TextAsset font) { }

	private void LayoutHandle() { }

	private static sbyte[] LiftWave() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred) { }

	private static sbyte[] MakeStar() { }

	public static float MeasureStack(TextAsset ratio) { }

	private void NoteSlots(int depth, int edge, int edge, int line, Color32 arc) { }

	private void NudgeSpotPhase(string ring) { }

	public void NudgeWeight() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void PlaceRatio(int step, int slot, int hint, int slot, Color32 edge) { }

	private void Plate(string line) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	private void ResizeKnob(int cell, int rows, bool arc, bool line) { }

	private void RestHandle(int dot, int hint, bool edge, bool size) { }

	private void ScaleStage(string size) { }

	private void ScaleTheme(bool rim) { }

	private void set_BarShown(float value) { }

	private void set_Filled(int value) { }

	private void set_LensShape(float offset) { }

	private void set_PlateShowing(string value) { }

	private void set_ReachRing(string rows) { }

	private void set_ShadeSlots(string arc) { }

	private void set_Showing(string value) { }

	public void ShiftChain() { }

	private void SmoothThumb(ScreenFont rows, int depth, int range, string layer, Style line, bool cue) { }

	private static sbyte[] StackStyle() { }

	private void Star(int x, int y, bool filled, bool bright) { }

	private void Thanked() { }

	private void Update() { }

	private void WakeGauge(int tile, int page, Color32 pad) { }

}

