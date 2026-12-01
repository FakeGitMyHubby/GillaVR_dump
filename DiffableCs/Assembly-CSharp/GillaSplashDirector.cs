//Type is in global namespace

public class GillaSplashDirector : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Footprint, Vector3> <>9__54_1; //Field offset: 0x8
		public static Func<GillaSplashPool, Hall> <>9__54_0; //Field offset: 0x10
		public static Func<GameObject, Stack<GameObject>> <>9__56_0; //Field offset: 0x18
		public static Func<GillaSplashPool, List<Footprint>> <>9__59_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal Hall <get_Halls>b__54_0(GillaSplashPool p) { }

		internal Vector3 <get_Halls>b__54_1(Footprint s) { }

		internal Stack<GameObject> <Prepare>b__56_0(GameObject _) { }

		internal List<Footprint> <Put>b__59_0(GillaSplashPool _) { }

	}

	private sealed class <>c__DisplayClass57_0
	{
		public int style; //Field offset: 0x10
		public int round; //Field offset: 0x14
		public Random rng; //Field offset: 0x18

		public <>c__DisplayClass57_0() { }

		internal IEnumerable<Spot> <Preview>b__0(Hall hall) { }

	}

	private sealed class <>c__DisplayClass59_0
	{
		public Spot spot; //Field offset: 0x10

		public <>c__DisplayClass59_0() { }

		internal bool <Put>b__1(GillaSplashPool p) { }

	}

	private sealed class <>c__DisplayClass63_0
	{
		public Transform[] all; //Field offset: 0x10

		public <>c__DisplayClass63_0() { }

		internal Transform <Wading>b__0(string n) { }

	}

	private sealed class <>c__DisplayClass63_1
	{
		public string n; //Field offset: 0x10

		public <>c__DisplayClass63_1() { }

		internal bool <Wading>b__1(Transform t) { }

	}

	private sealed class Copy
	{
		public SkinnedMeshRenderer glow; //Field offset: 0x10
		public int wanted; //Field offset: 0x18
		public bool screenOnly; //Field offset: 0x1C

		public Copy() { }

	}

	private static GillaSplashDirector <Instance>k__BackingField; //Field offset: 0x0
	private static readonly int SunkId; //Field offset: 0x8
	public GillaSplashPool[] pools; //Field offset: 0x20
	public GameObject[] kinds; //Field offset: 0x28
	public Material[] decks; //Field offset: 0x30
	public Material[] sides; //Field offset: 0x38
	public Material outline; //Field offset: 0x40
	public GameObject monsterPrefab; //Field offset: 0x48
	public Transform spawn; //Field offset: 0x50
	public float drag; //Field offset: 0x58
	public float noiseEvery; //Field offset: 0x5C
	public float breath; //Field offset: 0x60
	public AudioClip[] splashSounds; //Field offset: 0x68
	public AudioClip[] dipSounds; //Field offset: 0x70
	public AudioClip[] wadeSounds; //Field offset: 0x78
	private readonly List<GameObject> local; //Field offset: 0x80
	private float offlineFor; //Field offset: 0x88
	private float nextCheck; //Field offset: 0x8C
	private readonly bool[] wasIn; //Field offset: 0x90
	private readonly Vector3[] lastAt; //Field offset: 0x98
	private readonly float[] nextWake; //Field offset: 0xA0
	private readonly Dictionary<Transform, ValueTuple<Vector3, float>> others; //Field offset: 0xA8
	private Vector3 lastNoise; //Field offset: 0xB0
	private float nextNoise; //Field offset: 0xBC
	private float underFor; //Field offset: 0xC0
	private Renderer murk; //Field offset: 0xC8
	private Material murkMat; //Field offset: 0xD0
	private AudioLowPassFilter muffle; //Field offset: 0xD8
	private readonly float[] asked; //Field offset: 0xE0
	private readonly float[] sunk; //Field offset: 0xE8
	private readonly List<GameObject> standing; //Field offset: 0xF0
	private readonly List<int> standingKinds; //Field offset: 0xF8
	private readonly List<GillaSinkPlatform> sinkers; //Field offset: 0x100
	private Transform[] hallGroups; //Field offset: 0x108
	private Stack<GameObject>[] spare; //Field offset: 0x110
	private bool[] hasPlatforms; //Field offset: 0x118
	private int hallsOut; //Field offset: 0x120
	private int built; //Field offset: 0x124
	private readonly Dictionary<GillaSplashMonster, Transform[]> limbs; //Field offset: 0x128
	private readonly Dictionary<Transform, ValueTuple<Vector3, float>> wading; //Field offset: 0x130
	private int <Style>k__BackingField; //Field offset: 0x138

	public Hall[] Halls
	{
		 get { } //Length: 288
	}

	public static GillaSplashDirector Instance
	{
		 get { } //Length: 88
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
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaSplashDirector() { }

	public GillaSplashDirector() { }

	private void Awake() { }

	private void ClearLocal() { }

	private static Vector3 Flat(Vector3 v) { }

	private void FollowLayout() { }

	public Hall[] get_Halls() { }

	public static GillaSplashDirector get_Instance() { }

	public IReadOnlyList<GillaSinkPlatform> get_Sinkers() { }

	public IReadOnlyList<GameObject> get_Standing() { }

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

	private static void set_Instance(GillaSplashDirector value) { }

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

