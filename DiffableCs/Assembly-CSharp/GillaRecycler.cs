//Type is in global namespace

public class GillaRecycler : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<GillaRecycler> <>9__113_0; //Field offset: 0x8
		public static Func<Transform, Quaternion> <>9__114_0; //Field offset: 0x10
		public static Func<GillaItem, bool> <>9__114_1; //Field offset: 0x18
		public static Func<GillaItem, string> <>9__114_2; //Field offset: 0x20
		public static Func<IGrouping<string, GillaItem>, ValueTuple<string, int>> <>9__114_3; //Field offset: 0x28
		public static Func<ValueTuple<string, int>, int> <>9__114_4; //Field offset: 0x30
		public static Func<ValueTuple<string, int>, string> <>9__114_5; //Field offset: 0x38

		private static <>c() { }

		public <>c() { }

		internal int <OnEnable>b__113_0(GillaRecycler a, GillaRecycler b) { }

		internal Quaternion <Start>b__114_0(Transform s) { }

		internal bool <Start>b__114_1(GillaItem i) { }

		internal string <Start>b__114_2(GillaItem i) { }

		internal ValueTuple<string, int> <Start>b__114_3(IGrouping<string, GillaItem> g) { }

		internal int <Start>b__114_4(ValueTuple<string, int> p) { }

		internal string <Start>b__114_5(ValueTuple<string, int> p) { }

	}

	private class Eaten
	{
		public GillaCorpse body; //Field offset: 0x10
		public int part; //Field offset: 0x18
		public Transform thing; //Field offset: 0x20
		public float t; //Field offset: 0x28
		public float takes; //Field offset: 0x2C
		public Vector3 from; //Field offset: 0x30
		public Vector3 size; //Field offset: 0x3C
		public Vector3 spin; //Field offset: 0x48
		public Quaternion turn; //Field offset: 0x54

		public Eaten() { }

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

	private class HeldWatcher : MonoBehaviour
	{

		public HeldWatcher() { }

		private void Update() { }

	}

	private class Paying
	{
		public string label; //Field offset: 0x10
		public int coins; //Field offset: 0x18
		public NetworkRunner runner; //Field offset: 0x20
		public int fromTick; //Field offset: 0x28
		public GillaItemNet net; //Field offset: 0x30
		public int eats; //Field offset: 0x38
		public GillaRecycler from; //Field offset: 0x40

		public Paying() { }

	}

	public sealed class Quest
	{
		public readonly Stat stat; //Field offset: 0x10
		public readonly int goal; //Field offset: 0x14
		public readonly int xp; //Field offset: 0x18
		public readonly string text; //Field offset: 0x20

		public Quest(Stat stat, int goal, int xp, string text) { }

	}

	private static readonly int BaseMap; //Field offset: 0x0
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
	private static GillaGoreAssets gore; //Field offset: 0x70
	private static readonly List<Paying> confirming; //Field offset: 0x78
	private static HeldWatcher heldWatcher; //Field offset: 0x80
	private static readonly Dictionary<string, ValueTuple<string[], Color32, Color32, Color32>> Icons; //Field offset: 0x88
	public Renderer screen; //Field offset: 0x20
	public Transform mouth; //Field offset: 0x28
	public Transform lip; //Field offset: 0x30
	public Transform nip; //Field offset: 0x38
	public Vector3 front; //Field offset: 0x40
	public Transform[] spinners; //Field offset: 0x50
	public Vector3[] axes; //Field offset: 0x58
	public float[] rates; //Field offset: 0x60
	public Renderer body; //Field offset: 0x68
	public int lampSlot; //Field offset: 0x70
	public Light beacon; //Field offset: 0x78
	public TextAsset titleFont; //Field offset: 0x80
	public TextAsset textFont; //Field offset: 0x88
	public float wakeRange; //Field offset: 0x90
	public float idleSpeed; //Field offset: 0x94
	public float workSpeed; //Field offset: 0x98
	public AudioClip hum; //Field offset: 0xA0
	public AudioClip[] grind; //Field offset: 0xA8
	public AudioClip[] crunch; //Field offset: 0xB0
	public AudioClip coinSound; //Field offset: 0xB8
	public AudioClip sparkleSound; //Field offset: 0xC0
	public AudioClip tickSound; //Field offset: 0xC8
	public AudioClip bootSound; //Field offset: 0xD0
	public AudioClip offSound; //Field offset: 0xD8
	private readonly List<Going> going; //Field offset: 0xE0
	private readonly List<Eaten> eating; //Field offset: 0xE8
	private readonly Dictionary<ValueTuple<int, int>, float> toldAt; //Field offset: 0xF0
	private float nextBodyLook; //Field offset: 0xF8
	private readonly Queue<ValueTuple<string, int, bool, bool>> waiting; //Field offset: 0x100
	private int heldCoins; //Field offset: 0x108
	private int heldShown; //Field offset: 0x10C
	private int lastHeld; //Field offset: 0x110
	private readonly List<ValueTuple<string, int, string>> log; //Field offset: 0x118
	private readonly Dictionary<string, int> kinds; //Field offset: 0x120
	private readonly List<string> unpaid; //Field offset: 0x128
	private bool mine; //Field offset: 0x130
	private int total; //Field offset: 0x134
	private int paidOut; //Field offset: 0x138
	private float shown; //Field offset: 0x13C
	private float paidAt; //Field offset: 0x140
	private float countedF; //Field offset: 0x144
	private float tickIn; //Field offset: 0x148
	private int counted; //Field offset: 0x14C
	private float work; //Field offset: 0x150
	private float turned; //Field offset: 0x154
	private float awake; //Field offset: 0x158
	private float flash; //Field offset: 0x15C
	private float nextDraw; //Field offset: 0x160
	private float wetAt; //Field offset: 0x164
	private bool wanted; //Field offset: 0x168
	private bool dirty; //Field offset: 0x169
	private Texture2D tex; //Field offset: 0x170
	private Color32[] px; //Field offset: 0x178
	private MaterialPropertyBlock block; //Field offset: 0x180
	private MaterialPropertyBlock lampBlock; //Field offset: 0x188
	private ScreenFont title; //Field offset: 0x190
	private ScreenFont text; //Field offset: 0x198
	private AudioSource humming; //Field offset: 0x1A0
	private AudioSource grinding; //Field offset: 0x1A8
	private int grindClip; //Field offset: 0x1B0
	private float crunchedAt; //Field offset: 0x1B4
	private float chimedAt; //Field offset: 0x1B8
	private ParticleSystem sparks; //Field offset: 0x1C0
	private Quaternion[] rest; //Field offset: 0x1C8
	private Color lampColour; //Field offset: 0x1D0
	private int lastBalance; //Field offset: 0x1E0
	private int lastOwed; //Field offset: 0x1E4
	private ValueTuple<string, int>[] prices; //Field offset: 0x1E8

	public Vector3 Front
	{
		 get { } //Length: 244
	}

	private int HeldHere
	{
		 get { } //Length: 488
	}

	public static int Holding
	{
		 get { } //Length: 408
	}

	public ValueTuple<string, int> Last
	{
		 get { } //Length: 208
	}

	private string Most
	{
		 get { } //Length: 432
	}

	public static string OwedNote
	{
		 get { } //Length: 364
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

	private void Add(ValueTuple<string, int, bool, bool> thing) { }

	private void Begin(GillaItem item, bool moves) { }

	private void BoltIcon(int x, int y, int scale) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Chevron(int x, int y, Color32 c) { }

	private void Chew(float dt) { }

	private static void ConfirmPaid() { }

	private void Count(float dt) { }

	private void Draw() { }

	private void DrawIdle(int cx) { }

	private void DrawUi() { }

	private void DrawWork(int cx) { }

	public void Eat(int corpse, int part) { }

	private void FillRect(RectInt r, Color32 c) { }

	private string Fit(string s, int width, int scale) { }

	private static void ForgetHeld() { }

	public Vector3 get_Front() { }

	private int get_HeldHere() { }

	public static int get_Holding() { }

	public ValueTuple<string, int> get_Last() { }

	private string get_Most() { }

	public static string get_OwedNote() { }

	public bool get_Showing() { }

	private string get_Shown() { }

	private void GoDown(float dt) { }

	private void Grind() { }

	private static void Hold(Paying p) { }

	private void Icon(string label, int x, int y) { }

	private static bool InRoom(int player) { }

	public static bool Inside(Transform box, Vector3 p) { }

	private static bool IsYou(int player) { }

	private void Lamps(float dt) { }

	private ParticleSystem MakeSparks() { }

	private static bool Master() { }

	private static bool Near(Transform box, Vector3 p) { }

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

	private void SwallowBodies() { }

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = null) { }

	private void Update() { }

	private void Wake(float dt) { }

	public void Watch(GillaItem item) { }

	private void Wet(Vector3 at, float volume, float pitch) { }

}

