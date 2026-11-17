//Type is in global namespace

public class GillaSplashDirector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Footprint, Vector3> <>9__52_1; //Field offset: 0x8
		public static Func<GillaSplashPool, Hall> <>9__52_0; //Field offset: 0x10
		public static Func<GameObject, Stack<GameObject>> <>9__54_0; //Field offset: 0x18
		public static Func<GillaSplashPool, List<Footprint>> <>9__57_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal Hall <get_Halls>b__52_0(GillaSplashPool p) { }

		internal Vector3 <get_Halls>b__52_1(Footprint s) { }

		internal Stack<GameObject> <Prepare>b__54_0(GameObject _) { }

		internal List<Footprint> <Put>b__57_0(GillaSplashPool _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass55_0
	{
		public int style; //Field offset: 0x10
		public int round; //Field offset: 0x14
		public Random rng; //Field offset: 0x18

		public <>c__DisplayClass55_0() { }

		internal IEnumerable<Spot> <Preview>b__0(Hall hall) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass57_0
	{
		public Spot spot; //Field offset: 0x10

		public <>c__DisplayClass57_0() { }

		internal bool <Put>b__1(GillaSplashPool p) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_0
	{
		public Transform[] all; //Field offset: 0x10

		public <>c__DisplayClass61_0() { }

		internal Transform <Wading>b__0(string n) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass61_1
	{
		public string n; //Field offset: 0x10

		public <>c__DisplayClass61_1() { }

		internal bool <Wading>b__1(Transform t) { }

	}

	private sealed class Copy
	{
		public SkinnedMeshRenderer glow; //Field offset: 0x10
		public int wanted; //Field offset: 0x18
		public bool screenOnly; //Field offset: 0x1C

		public Copy() { }

	}

	private const float WakeSpeed = null; //Field offset: 0x0
	private const float WakeEvery = null; //Field offset: 0x0
	private const float CheckEvery = null; //Field offset: 0x0
	[CompilerGenerated]
	private static GillaSplashDirector <Instance>k__BackingField; //Field offset: 0x0
	private static readonly int SunkId; //Field offset: 0x8
	public GillaSplashPool[] pools; //Field offset: 0x20
	[Tooltip("One of each kind of platform, off (GillaSplashLayout.Kinds, in order): what's put out is copies.")]
	public GameObject[] kinds; //Field offset: 0x28
	[Tooltip("Each level's tiles for a platform's deck and sides, and the black of an outline.")]
	public Material[] decks; //Field offset: 0x30
	[Tooltip("Each level's tiles for a platform's deck and sides, and the black of an outline.")]
	public Material[] sides; //Field offset: 0x38
	public Material outline; //Field offset: 0x40
	[Tooltip("Gilla_SplashMonster: one made for each pool.")]
	public GameObject monsterPrefab; //Field offset: 0x48
	[Tooltip("The dock: where you start (the mode's PLAY puts you here) and where you're put back when it has you.")]
	public Transform spawn; //Field offset: 0x50
	[Header("You in the water")]
	[Tooltip("How fast it takes your speed away while you're in it up to your body (per second).")]
	public float drag; //Field offset: 0x58
	[Tooltip("While you're in it: how often it hears you (s), moving about; every second, keeping still.")]
	public float noiseEvery; //Field offset: 0x5C
	[Tooltip("Something big falling in, a hand dipping in, moving about in it.")]
	public AudioClip[] splashSounds; //Field offset: 0x60
	[Tooltip("Something big falling in, a hand dipping in, moving about in it.")]
	public AudioClip[] dipSounds; //Field offset: 0x68
	[Tooltip("Something big falling in, a hand dipping in, moving about in it.")]
	public AudioClip[] wadeSounds; //Field offset: 0x70
	private readonly List<GameObject> local; //Field offset: 0x78
	private float offlineFor; //Field offset: 0x80
	private float nextCheck; //Field offset: 0x84
	private readonly bool[] wasIn; //Field offset: 0x88
	private readonly Vector3[] lastAt; //Field offset: 0x90
	private readonly float[] nextWake; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"at", "next"})]
	private readonly Dictionary<Transform, ValueTuple<Vector3, float>> others; //Field offset: 0xA0
	private Vector3 lastNoise; //Field offset: 0xA8
	private float nextNoise; //Field offset: 0xB4
	private Renderer murk; //Field offset: 0xB8
	private Material murkMat; //Field offset: 0xC0
	private AudioLowPassFilter muffle; //Field offset: 0xC8
	private readonly float[] asked; //Field offset: 0xD0
	private readonly float[] sunk; //Field offset: 0xD8
	private readonly List<GameObject> standing; //Field offset: 0xE0
	private readonly List<int> standingKinds; //Field offset: 0xE8
	private readonly List<GillaSinkPlatform> sinkers; //Field offset: 0xF0
	private Transform[] hallGroups; //Field offset: 0xF8
	private Stack<GameObject>[] spare; //Field offset: 0x100
	private bool[] hasPlatforms; //Field offset: 0x108
	private int hallsOut; //Field offset: 0x110
	private int built; //Field offset: 0x114
	private readonly Dictionary<GillaSplashMonster, Transform[]> limbs; //Field offset: 0x118
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"at", "next"})]
	private readonly Dictionary<Transform, ValueTuple<Vector3, float>> wading; //Field offset: 0x120
	[CompilerGenerated]
	private int <Style>k__BackingField; //Field offset: 0x128

	public Hall[] Halls
	{
		 get { } //Length: 288
	}

	public static GillaSplashDirector Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	public IReadOnlyList<GillaSinkPlatform> Sinkers
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<GameObject> Standing
	{
		 get { } //Length: 8
	}

	public int Style
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaSplashDirector() { }

	public GillaSplashDirector() { }

	private void Awake() { }

	private void ClearLocal() { }

	private static Vector3 Flat(Vector3 v) { }

	private void FollowLayout() { }

	public Hall[] get_Halls() { }

	[CompilerGenerated]
	public static GillaSplashDirector get_Instance() { }

	public IReadOnlyList<GillaSinkPlatform> get_Sinkers() { }

	public IReadOnlyList<GameObject> get_Standing() { }

	[CompilerGenerated]
	public int get_Style() { }

	public Transform HallGroup(int hall) { }

	private void HallsOut() { }

	private void Heard(GillaSplashPool pool, Vector3 at, float strength, bool entering) { }

	private void MakeMissing(NetworkRunner runner) { }

	private static GillaSplashMonster MonsterIn(int index) { }

	private void OnDestroy() { }

	private void Prepare() { }

	public void Preview(int style, int round, int seed) { }

	private void Put(List<Spot> spots) { }

	[CompilerGenerated]
	private static void set_Instance(GillaSplashDirector value) { }

	[CompilerGenerated]
	private void set_Style(int value) { }

	public static void Show(Vector3 at, float strength, bool entering) { }

	private void Sinking() { }

	private void Spawning() { }

	private void Underwater(bool under, Transform head) { }

	private void Update() { }

	private void Wading(float dt) { }

	private static void Wake(Vector3 at, Vector3 was, float dt, ref float next) { }

	private void Wakes(float dt) { }

	private void You(float dt) { }

}

