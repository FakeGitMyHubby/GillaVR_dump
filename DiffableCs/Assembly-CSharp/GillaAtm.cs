//Type is in global namespace

[ExecuteAlways]
public class GillaAtm : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<byte> <>9__155_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Refill>b__155_0(byte id) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass44_0
	{
		public int pack; //Field offset: 0x10
		public GillaAtm <>4__this; //Field offset: 0x18

		public <>c__DisplayClass44_0() { }

		internal void <OnEnable>b__0(int with) { }

	}

	public struct Pack
	{
		public string sku; //Field offset: 0x0
		public int coins; //Field offset: 0x8
		public string usd; //Field offset: 0x10

	}

	public static readonly Pack[] Packs; //Field offset: 0x0
	public const int TrackDown = null; //Field offset: 0x0
	public const int RowTall = null; //Field offset: 0x0
	public const int RowsTop = null; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x8
	private static readonly Color32 Line; //Field offset: 0xC
	private static readonly Color32 Coin; //Field offset: 0x10
	private static readonly Color32 Black; //Field offset: 0x14
	private static readonly Color32 Bright; //Field offset: 0x18
	[Header("Parts (GillaSetup.Atm builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("Each pack's orb, top to bottom, and where its track starts and ends (in the track frame: the screen's, unscaled).")]
	public Transform[] orbs; //Field offset: 0x28
	public Transform trackFrame; //Field offset: 0x30
	public Vector3[] trackFrom; //Field offset: 0x38
	public Vector3[] trackTo; //Field offset: 0x40
	public TextAsset titleFont; //Field offset: 0x48
	public TextAsset textFont; //Field offset: 0x50
	public AudioClip tickSound; //Field offset: 0x58
	public AudioClip buySound; //Field offset: 0x60
	public AudioClip errorSound; //Field offset: 0x68
	public AudioClip coinSound; //Field offset: 0x70
	public AudioClip sparkleSound; //Field offset: 0x78
	public AudioClip grabSound; //Field offset: 0x80
	private Texture2D tex; //Field offset: 0x88
	private Color32[] px; //Field offset: 0x90
	private ScreenFont title; //Field offset: 0x98
	private ScreenFont text; //Field offset: 0xA0
	private SlideOrb[] slides; //Field offset: 0xA8
	private float[] along; //Field offset: 0xB0
	private bool[] held; //Field offset: 0xB8
	private bool[] atEnd; //Field offset: 0xC0
	private float message; //Field offset: 0xC8
	private string messageText; //Field offset: 0xD0
	private bool messageBad; //Field offset: 0xD8
	private bool dirty; //Field offset: 0xD9
	private int lastBalance; //Field offset: 0xDC
	private int paying; //Field offset: 0xE0
	private int balanceWhenPaid; //Field offset: 0xE4
	private float paidAt; //Field offset: 0xE8
	private string pricesShown; //Field offset: 0xF0

	private static GillaAtm() { }

	public GillaAtm() { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Circle(int cx, int cy, int r, Color32 c) { }

	private void CoinIcon(int x, int y) { }

	private int Column(Vector3 local, int otherwise) { }

	private void Draw() { }

	private void Drop(int i) { }

	private void Fill(RectInt r, Color32 c) { }

	private void OnCoins() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	public static int PackOf(string sku) { }

	private void Play(AudioClip clip, float volume) { }

	public void Refresh() { }

	private void Row(int i, int top) { }

	private void Say(string s, bool bad, float lasts = null) { }

	private void Set(int x, int y, Color32 c) { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private void Update() { }

}

