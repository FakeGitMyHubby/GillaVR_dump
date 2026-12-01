//Type is in global namespace

public class GillaSkinCrate : MonoBehaviour
{
	private sealed class <>c__DisplayClass133_0
	{
		public GillaSkinCrate <>4__this; //Field offset: 0x10
		public string rarity; //Field offset: 0x18
		public string skin; //Field offset: 0x20

		public <>c__DisplayClass133_0() { }

		internal void <Buy>b__0(string why) { }

	}

	private sealed class <>c__DisplayClass35_0
	{
		public string pulseLamp; //Field offset: 0x10
		public Action<Result> done; //Field offset: 0x18

		public <>c__DisplayClass35_0() { }

		internal void <FillWave>b__0(Message<Purchase> rim) { }

	}

	private static readonly RectInt BuyRect; //Field offset: 0x0
	private static readonly RectInt BannerRect; //Field offset: 0x10
	private static readonly RectInt OddsRect; //Field offset: 0x20
	private static readonly RectInt NoticeRect; //Field offset: 0x30
	private static readonly string[] Notices; //Field offset: 0x40
	private static readonly Color32[] Silver; //Field offset: 0x48
	private static readonly Color32[] Soft; //Field offset: 0x50
	private static readonly Color32[] Dim; //Field offset: 0x58
	private static readonly Color32[] Gold; //Field offset: 0x60
	private static readonly Color32[] Red; //Field offset: 0x68
	private static readonly Color32[] Orange; //Field offset: 0x70
	private static readonly Color32[] Green; //Field offset: 0x78
	private static readonly Color32 Line; //Field offset: 0x80
	private static readonly Color32 DimLine; //Field offset: 0x84
	private static readonly Color32 Dark; //Field offset: 0x88
	private static readonly Color32 Black; //Field offset: 0x8C
	private static readonly int BaseMap; //Field offset: 0x90
	private static readonly int BaseColor; //Field offset: 0x94
	private static readonly int DotColour; //Field offset: 0x98
	public Renderer screen; //Field offset: 0x20
	public Transform turntable; //Field offset: 0x28
	public Transform previewSpot; //Field offset: 0x30
	public float previewHeight; //Field offset: 0x38
	public GameObject standing; //Field offset: 0x40
	public string monster; //Field offset: 0x48
	public Transform[] fingertips; //Field offset: 0x50
	public TextAsset titleFont; //Field offset: 0x58
	public TextAsset textFont; //Field offset: 0x60
	public AudioClip clickSound; //Field offset: 0x68
	public AudioClip hoverSound; //Field offset: 0x70
	public AudioClip fillSound; //Field offset: 0x78
	public AudioClip openSound; //Field offset: 0x80
	public AudioClip denySound; //Field offset: 0x88
	public AudioClip winSound; //Field offset: 0x90
	public AudioClip bigWinSound; //Field offset: 0x98
	public float wakeRange; //Field offset: 0xA0
	private Texture2D tex; //Field offset: 0xA8
	private Color32[] px; //Field offset: 0xB0
	private MaterialPropertyBlock block; //Field offset: 0xB8
	private ScreenFont title; //Field offset: 0xC0
	private ScreenFont text; //Field offset: 0xC8
	private Transform glass; //Field offset: 0xD0
	private GameObject preview; //Field offset: 0xD8
	private readonly Dictionary<string, GameObject> previews; //Field offset: 0xE0
	private int previewSkin; //Field offset: 0xE8
	private float awake; //Field offset: 0xEC
	private float holdFill; //Field offset: 0xF0
	private float pressFlash; //Field offset: 0xF4
	private float bannerUntil; //Field offset: 0xF8
	private float boughtAt; //Field offset: 0xFC
	private float nextBuy; //Field offset: 0x100
	private bool wanted; //Field offset: 0x104
	private bool mouseDown; //Field offset: 0x105
	private bool dirty; //Field offset: 0x106
	private bool busy; //Field offset: 0x107
	private bool bannerBad; //Field offset: 0x108
	private bool hovering; //Field offset: 0x109
	private string banner; //Field offset: 0x110
	private string boughtRarity; //Field offset: 0x118
	private int shownCoins; //Field offset: 0x120
	private int shownVersion; //Field offset: 0x124
	private readonly bool[] down; //Field offset: 0x128
	private Renderer glowRing; //Field offset: 0x130
	private Material glowDots; //Field offset: 0x138
	private Material glowStrip; //Field offset: 0x140
	private Material glowLamp; //Field offset: 0x148
	private Mesh glowMesh; //Field offset: 0x150
	private Color stripWas; //Field offset: 0x158
	private Color lampWas; //Field offset: 0x168
	private int glowShown; //Field offset: 0x178
	private string <OddsShown>k__BackingField; //Field offset: 0x180
	private string <NoticeShown>k__BackingField; //Field offset: 0x188
	private string <PricesShown>k__BackingField; //Field offset: 0x190

	public string Banner
	{
		 get { } //Length: 44
	}

	public bool BannerBad
	{
		 get { } //Length: 8
	}

	public bool Bought
	{
		 get { } //Length: 400
	}

	public bool Busy
	{
		 get { } //Length: 8
	}

	public Color GlowDotsColour
	{
		 get { } //Length: 200
	}

	public bool GlowDotsOn
	{
		 get { } //Length: 136
	}

	public Color GlowLampColour
	{
		 get { } //Length: 200
	}

	public int GlowRarity
	{
		 get { } //Length: 8
	}

	public Color GlowStripColour
	{
		 get { } //Length: 200
	}

	public bool IsOn
	{
		 get { } //Length: 20
	}

	public string NoticeShown
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public string OddsShown
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public GameObject Preview
	{
		 get { } //Length: 8
	}

	public string PricesShown
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	private Vector2 Size
	{
		 get { } //Length: 92
	}

	public string TodayMonster
	{
		 get { } //Length: 144
	}

	public string WhyNot
	{
		 get { } //Length: 4
	}

	private static GillaSkinCrate() { }

	public GillaSkinCrate() { }

	public bool Buy() { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Draw() { }

	private void DrawNotice(bool showing) { }

	private void DrawOdds(bool showing) { }

	private void DrawUi() { }

	private void FillRect(RectInt r, Color32 c) { }

	private static int FirstRendererLayer(GameObject go, int otherwise) { }

	private string Fit(string s, int width) { }

	public string get_Banner() { }

	public bool get_BannerBad() { }

	public bool get_Bought() { }

	public bool get_Busy() { }

	public Color get_GlowDotsColour() { }

	public bool get_GlowDotsOn() { }

	public Color get_GlowLampColour() { }

	public int get_GlowRarity() { }

	public Color get_GlowStripColour() { }

	public bool get_IsOn() { }

	public string get_NoticeShown() { }

	public string get_OddsShown() { }

	public GameObject get_Preview() { }

	public string get_PricesShown() { }

	private Vector2 get_Size() { }

	public string get_TodayMonster() { }

	public string get_WhyNot() { }

	private void Glow() { }

	public static Color GlowHue(Rarity r) { }

	private void Hold(float dt, int finger) { }

	private static bool Inside(RectInt r, Vector2Int p) { }

	private void MakeGlow() { }

	private static string MonsterLabel(string name) { }

	private string MonsterOf(string id) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	private static string Percent(float v, bool whole) { }

	private void Play(AudioClip clip, float volume) { }

	private void Press(int finger) { }

	private GameObject PreviewOf(string name) { }

	private static Rarity RarityOf(string r) { }

	private void Say(string s, bool bad) { }

	private void Set(int x, int y, Color32 c) { }

	private void set_NoticeShown(string value) { }

	private void set_OddsShown(string value) { }

	private void set_PricesShown(string value) { }

	private void ShowOnPreview() { }

	private static void SkyReflectionsOnly(GameObject go) { }

	private void Start() { }

	private static Mesh StepGlow(float r0, float r1, float h, int tiers, int seg) { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private Vector2Int ToPixel(Vector3 local) { }

	private void Touch(float dt) { }

	private void Update() { }

	private void Wake(float dt) { }

	public void Wear() { }

	private string Why() { }

}

