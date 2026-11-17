//Type is in global namespace

[ExecuteAlways]
public class GillaRecycler : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<GillaRecycler> <>9__90_0; //Field offset: 0x8
		public static Func<Transform, Quaternion> <>9__91_0; //Field offset: 0x10
		public static Func<GillaItem, bool> <>9__91_1; //Field offset: 0x18
		public static Func<GillaItem, string> <>9__91_2; //Field offset: 0x20
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Key", "coins"})]
		public static Func<IGrouping<string, GillaItem>, ValueTuple<string, int>> <>9__91_3; //Field offset: 0x28
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Key", "coins"})]
		public static Func<ValueTuple<string, int>, int> <>9__91_4; //Field offset: 0x30
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Key", "coins"})]
		public static Func<ValueTuple<string, int>, string> <>9__91_5; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal int <OnEnable>b__90_0(GillaRecycler a, GillaRecycler b) { }

		internal Quaternion <Start>b__91_0(Transform s) { }

		internal bool <Start>b__91_1(GillaItem i) { }

		internal string <Start>b__91_2(GillaItem i) { }

		internal ValueTuple<string, int> <Start>b__91_3(IGrouping<string, GillaItem> g) { }

		internal int <Start>b__91_4(ValueTuple<string, int> p) { }

		internal string <Start>b__91_5(ValueTuple<string, int> p) { }

	}

	private class Going
	{
		public GillaItem item; //Field offset: 0x10
		public float t; //Field offset: 0x18
		public Vector3 from; //Field offset: 0x1C
		public Vector3 size; //Field offset: 0x28
		public Vector3 spin; //Field offset: 0x34
		public Quaternion turn; //Field offset: 0x40
		public bool moves; //Field offset: 0x50

		public Going() { }

	}

	public sealed class Quest
	{
		public readonly Stat stat; //Field offset: 0x10
		public readonly int goal; //Field offset: 0x14
		public readonly int xp; //Field offset: 0x18
		public readonly string text; //Field offset: 0x20

		public Quest(Stat stat, int goal, int xp, string text) { }

	}

	private const float TickVolume = null; //Field offset: 0x0
	private const float GrindVolume = null; //Field offset: 0x0
	private const float HumVolume = null; //Field offset: 0x0
	private const float CoinVolume = null; //Field offset: 0x0
	private const float SparkleVolume = null; //Field offset: 0x0
	private const float WakeVolume = null; //Field offset: 0x0
	private const float CrunchEvery = null; //Field offset: 0x0
	private const float ChimeEvery = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const float Swallowing = null; //Field offset: 0x0
	private const float Recycling = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x0
	private const float CrunchVolume = null; //Field offset: 0x0
	private static readonly int BaseColor; //Field offset: 0x4
	private static readonly RectInt PriceRect; //Field offset: 0x8
	private static readonly RectInt WalletRect; //Field offset: 0x18
	private static readonly RectInt MainRect; //Field offset: 0x28
	private static readonly Color32 Black; //Field offset: 0x38
	private static readonly Color32 Scan; //Field offset: 0x3C
	private static readonly Color32 Green; //Field offset: 0x40
	private static readonly Color32 Dim; //Field offset: 0x44
	private static readonly Color32 Dark; //Field offset: 0x48
	private static readonly Color32 Yellow; //Field offset: 0x4C
	private static readonly Color32[] GreenText; //Field offset: 0x50
	private static readonly Color32[] DimText; //Field offset: 0x58
	private static readonly Color32[] BoltText; //Field offset: 0x60
	private static readonly List<GillaRecycler> all; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"rows", "l", "m", "d"})]
	private static readonly Dictionary<string, ValueTuple<string[], Color32, Color32, Color32>> Icons; //Field offset: 0x70
	[Header("Parts (GillaSetup.Recycler builds them)")]
	[Tooltip("The screen: a quad, its front -Z, scaled to the screen's size.")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The space in its mouth that swallows what goes in: a box, this transform's scale its size.")]
	public Transform mouth; //Field offset: 0x28
	[Tooltip("The space over its lip, sloping into its mouth: what lands on it goes in too (a box, as Mouth).")]
	public Transform lip; //Field offset: 0x30
	[Tooltip("Where what it swallows is pulled down to: between the rollers' tops.")]
	public Transform nip; //Field offset: 0x38
	[Tooltip("The way its front faces, in its own frame (its model's forward).")]
	public Vector3 front; //Field offset: 0x40
	[Tooltip("What turns in its mouth (the two rollers, the back wall's gears), each round its axis (in its own frame) at its rate, for one of a roller's turns (the rollers -1 and 1, pulling in at their tops; the gears by their teeth).")]
	public Transform[] spinners; //Field offset: 0x50
	public Vector3[] axes; //Field offset: 0x58
	public float[] rates; //Field offset: 0x60
	[Tooltip("Its body, and which of its materials is its lamps' (the beacon's and the panel's).")]
	public Renderer body; //Field offset: 0x68
	public int lampSlot; //Field offset: 0x70
	[Tooltip("The beacon's light, on while it works.")]
	public Light beacon; //Field offset: 0x78
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x80
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x88
	[Tooltip("It boots when your head comes this close (m), and goes dark past WakeRange + 2.")]
	public float wakeRange; //Field offset: 0x90
	[Tooltip("The rollers' turn idling and working (degrees a second).")]
	public float idleSpeed; //Field offset: 0x94
	[Tooltip("The rollers' turn idling and working (degrees a second).")]
	public float workSpeed; //Field offset: 0x98
	[Header("Sounds")]
	public AudioClip hum; //Field offset: 0xA0
	public AudioClip[] grind; //Field offset: 0xA8
	public AudioClip[] crunch; //Field offset: 0xB0
	public AudioClip coinSound; //Field offset: 0xB8
	public AudioClip sparkleSound; //Field offset: 0xC0
	public AudioClip tickSound; //Field offset: 0xC8
	public AudioClip bootSound; //Field offset: 0xD0
	public AudioClip offSound; //Field offset: 0xD8
	private readonly List<Going> going; //Field offset: 0xE0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "coins", "mine"})]
	private readonly Queue<ValueTuple<string, int, bool>> waiting; //Field offset: 0xE8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "coins", "icon"})]
	private readonly List<ValueTuple<string, int, string>> log; //Field offset: 0xF0
	private readonly Dictionary<string, int> kinds; //Field offset: 0xF8
	private readonly List<string> unpaid; //Field offset: 0x100
	private bool mine; //Field offset: 0x108
	private int total; //Field offset: 0x10C
	private int paidOut; //Field offset: 0x110
	private float shown; //Field offset: 0x114
	private float paidAt; //Field offset: 0x118
	private float countedF; //Field offset: 0x11C
	private float tickIn; //Field offset: 0x120
	private int counted; //Field offset: 0x124
	private float work; //Field offset: 0x128
	private float turned; //Field offset: 0x12C
	private float awake; //Field offset: 0x130
	private float flash; //Field offset: 0x134
	private float nextDraw; //Field offset: 0x138
	private bool wanted; //Field offset: 0x13C
	private bool dirty; //Field offset: 0x13D
	private Texture2D tex; //Field offset: 0x140
	private Color32[] px; //Field offset: 0x148
	private MaterialPropertyBlock block; //Field offset: 0x150
	private MaterialPropertyBlock lampBlock; //Field offset: 0x158
	private ScreenFont title; //Field offset: 0x160
	private ScreenFont text; //Field offset: 0x168
	private AudioSource humming; //Field offset: 0x170
	private AudioSource grinding; //Field offset: 0x178
	private int grindClip; //Field offset: 0x180
	private float crunchedAt; //Field offset: 0x184
	private float chimedAt; //Field offset: 0x188
	private ParticleSystem sparks; //Field offset: 0x190
	private Quaternion[] rest; //Field offset: 0x198
	private Color lampColour; //Field offset: 0x1A0
	private int lastBalance; //Field offset: 0x1B0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "coins"})]
	private ValueTuple<string, int>[] prices; //Field offset: 0x1B8

	public Vector3 Front
	{
		 get { } //Length: 244
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "coins"})]
	public ValueTuple<string, int> Last
	{
		 get { } //Length: 208
	}

	private string Most
	{
		 get { } //Length: 432
	}

	public bool Showing
	{
		 get { } //Length: 16
	}

	private string Shown
	{
		 get { } //Length: 848
	}

	private static GillaRecycler() { }

	public GillaRecycler() { }

	private void Add(ValueTuple<string, int, bool> thing) { }

	private void Begin(GillaItem item, bool moves) { }

	private void BoltIcon(int x, int y, int scale) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Chevron(int x, int y, Color32 c) { }

	private void Count(float dt) { }

	private void Draw() { }

	private void DrawIdle(int cx) { }

	private void DrawUi() { }

	private void DrawWork(int cx) { }

	private void FillRect(RectInt r, Color32 c) { }

	private string Fit(string s, int width, int scale) { }

	public Vector3 get_Front() { }

	public ValueTuple<string, int> get_Last() { }

	private string get_Most() { }

	public bool get_Showing() { }

	private string get_Shown() { }

	private void GoDown(float dt) { }

	private void Grind() { }

	private void Icon(string label, int x, int y) { }

	public static bool Inside(Transform box, Vector3 p) { }

	private void Lamps(float dt) { }

	private ParticleSystem MakeSparks() { }

	public static GillaRecycler Number(int i) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Outline(RectInt r, Color32 c) { }

	private void Pay() { }

	private void Play(AudioClip clip, float volume) { }

	private void Set(int x, int y, Color32 c) { }

	private void Spark(Vector3 at, float dt) { }

	private void Spin(float dt) { }

	private void Start() { }

	private void Swallow() { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private void Update() { }

	private void Wake(float dt) { }

	public void Watch(GillaItem item) { }

}

