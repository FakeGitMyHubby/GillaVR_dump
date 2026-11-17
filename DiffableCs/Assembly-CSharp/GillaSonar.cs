//Type is in global namespace

public class GillaSonar : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass52_0
	{
		public Dictionary<Vector3Int, List<int>> cells; //Field offset: 0x0
		public List<Vector3> points; //Field offset: 0x8
		public Dictionary<int, List<int>> next; //Field offset: 0x10
		public Vector3 p; //Field offset: 0x18
		public Vector3 u; //Field offset: 0x24
		public Vector3 w; //Field offset: 0x30
		public HashSet<long> used; //Field offset: 0x40
		public List<List<int>> rings; //Field offset: 0x48
		public List<List<int>> loose; //Field offset: 0x50
		public Dictionary<long, int> mids; //Field offset: 0x58
		public List<Vector3> points3; //Field offset: 0x60

	}

	private const float JustDied = null; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <On>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static float <Fade>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private static bool <Pulsing>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static int <Pings>k__BackingField; //Field offset: 0xC
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"body", "monster"})]
	public static readonly List<ValueTuple<GameObject, bool>> Extra; //Field offset: 0x10
	private static readonly int ColorId; //Field offset: 0x18
	private static readonly int FadeId; //Field offset: 0x1C
	private static GillaSonar current; //Field offset: 0x20
	[Tooltip("Gilla/Sonar: a body's glow through the walls.")]
	public Material ghost; //Field offset: 0x20
	public AudioClip ping; //Field offset: 0x28
	[Tooltip("Seconds into a hunt between pings (the first one this far in).")]
	public float every; //Field offset: 0x30
	public float lasts; //Field offset: 0x34
	public Color apeColour; //Field offset: 0x38
	public Color monsterColour; //Field offset: 0x48
	private readonly Dictionary<SkinnedMeshRenderer, Copy> ghosts; //Field offset: 0x58
	private readonly List<Copy> lit; //Field offset: 0x60
	private readonly List<SkinnedMeshRenderer> gone; //Field offset: 0x68
	private readonly List<SkinnedMeshRenderer> parts; //Field offset: 0x70
	private MaterialPropertyBlock block; //Field offset: 0x78
	private AudioClip[] pings; //Field offset: 0x80
	private int lastPulse; //Field offset: 0x88
	private float nextSweep; //Field offset: 0x8C

	public static float Fade
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 100
	}

	public static bool On
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int Pings
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static bool Pulsing
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static GillaSonar() { }

	public GillaSonar() { }

	public static void ForScreen(bool drawing) { }

	[CompilerGenerated]
	public static float get_Fade() { }

	[CompilerGenerated]
	public static bool get_On() { }

	[CompilerGenerated]
	public static int get_Pings() { }

	[CompilerGenerated]
	public static bool get_Pulsing() { }

	private Copy Ghost(SkinnedMeshRenderer src) { }

	private void Glow(GameObject body, Color c, float fade, bool screenOnly, int frame) { }

	public static bool Glows(GillaModeRound round, PlayerRef who, out bool hunter) { }

	private static bool InIt(byte part) { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private static void set_Fade(float value) { }

	[CompilerGenerated]
	private static void set_On(bool value) { }

	[CompilerGenerated]
	private static void set_Pings(int value) { }

	[CompilerGenerated]
	private static void set_Pulsing(bool value) { }

	private void Update() { }

	public static bool Yours(GillaModeRound round) { }

}

