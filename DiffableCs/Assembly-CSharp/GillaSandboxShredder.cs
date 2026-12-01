//Type is in global namespace

public class GillaSandboxShredder : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaDummy> <>9__73_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <TakeYours>b__73_0(GillaDummy d) { }

	}

	private sealed class <>c__DisplayClass40_1
	{
		public GoreSection section; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x14
		public <>c__DisplayClass40_0 CS$<>8__locals1; //Field offset: 0x20

		public <>c__DisplayClass40_1() { }

		internal void <Parts>b__0() { }

	}

	private class Going
	{
		public Transform thing; //Field offset: 0x10
		public GillaCorpse body; //Field offset: 0x18
		public int part; //Field offset: 0x20
		public bool copy; //Field offset: 0x24
		public float t; //Field offset: 0x28
		public float takes; //Field offset: 0x2C
		public Vector3 from; //Field offset: 0x30
		public Vector3 size; //Field offset: 0x3C
		public Vector3 spin; //Field offset: 0x48
		public Quaternion turn; //Field offset: 0x54
		public Action done; //Field offset: 0x68

		public Going() { }

	}

	private class Rider
	{
		public GameObject go; //Field offset: 0x10
		public float along; //Field offset: 0x18
		public float startAt; //Field offset: 0x1C
		public bool flesh; //Field offset: 0x20
		public AudioClip[] clatter; //Field offset: 0x28

		public Rider() { }

	}

	private static GillaSandboxShredder <Instance>k__BackingField; //Field offset: 0x0
	public Transform rotor; //Field offset: 0x20
	public Vector3 rotorAxis; //Field offset: 0x28
	public Transform hopper; //Field offset: 0x38
	public Transform hopperCorner; //Field offset: 0x40
	public Transform teeth; //Field offset: 0x48
	public Transform beltA; //Field offset: 0x50
	public Transform beltB; //Field offset: 0x58
	public Transform beltC; //Field offset: 0x60
	public Transform spout; //Field offset: 0x68
	public Transform spoutAim; //Field offset: 0x70
	public Renderer belt; //Field offset: 0x78
	public GameObject cleat; //Field offset: 0x80
	public float beltSpeed; //Field offset: 0x88
	public float idleTurn; //Field offset: 0x8C
	public float workTurn; //Field offset: 0x90
	public float cleatStep; //Field offset: 0x94
	public AudioClip hum; //Field offset: 0x98
	public AudioClip[] grind; //Field offset: 0xA0
	public float humVolume; //Field offset: 0xA8
	public float grindVolume; //Field offset: 0xAC
	private readonly List<Going> going; //Field offset: 0xB0
	private readonly List<Rider> riders; //Field offset: 0xB8
	private readonly List<Transform> cleats; //Field offset: 0xC0
	private readonly Dictionary<ValueTuple<int, int>, float> toldAt; //Field offset: 0xC8
	private readonly HashSet<GillaDummy> shredding; //Field offset: 0xD0
	private AudioSource humSource; //Field offset: 0xD8
	private AudioSource grindSource; //Field offset: 0xE0
	private Material beltMat; //Field offset: 0xE8
	private Vector2 beltUvPerMetre; //Field offset: 0xF0
	private Quaternion cleatTurn; //Field offset: 0xF8
	private float turned; //Field offset: 0x108
	private float work; //Field offset: 0x10C
	private float nextBodyLook; //Field offset: 0x110
	private float crunchedAt; //Field offset: 0x114
	private float clatteredAt; //Field offset: 0x118
	private float beltRun; //Field offset: 0x11C
	private float youThrownAt; //Field offset: 0x120
	private GillaGoreAssets gore; //Field offset: 0x128
	private Mesh cube; //Field offset: 0x130
	private bool setUp; //Field offset: 0x138
	private Bounds foot; //Field offset: 0x13C
	private bool footKept; //Field offset: 0x154
	private Quaternion rotorRest; //Field offset: 0x158

	public static GillaSandboxShredder Instance
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	private float Length
	{
		 get { } //Length: 528
	}

	public GillaSandboxShredder() { }

	private void AddRider(Mesh mesh, Material look, Vector3 size, bool flesh, AudioClip[] clatter, float wait) { }

	private void Awake() { }

	private void Chew(float dt) { }

	public bool Covers(Vector3 world, float reach) { }

	private void Crunch(AudioClip[] clips, Vector3 at, float volume, float lo, float hi) { }

	private Mesh Cube() { }

	public void Eat(int corpse, int part) { }

	private void Flesh(int count) { }

	private Bounds Footprint() { }

	public static GillaSandboxShredder get_Instance() { }

	private float get_Length() { }

	public bool Holds(Vector3 world, float slack = null) { }

	private static bool InRoom(int player) { }

	private static bool IsYou(int player) { }

	private AudioSource Loop(string name, AudioClip clip, float volume, float near, float far) { }

	private static bool Master() { }

	private Bounds Measure() { }

	private Vector3 OnBelt(float s, out Vector3 way) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Ride(float dt) { }

	private void RunBelt(float dt) { }

	private static void set_Instance(GillaSandboxShredder value) { }

	private void Setup() { }

	private void Sounds() { }

	private void SwallowBodies() { }

	public void TakeProp(GillaSandboxProp p, Renderer[] looks, Vector3 middle, Vector3 size, AudioClip[] crunch, AudioClip[] clatter) { }

	private void TakeYours() { }

	private void Update() { }

	public static Vector2 UvPerMetre(Mesh mesh, Transform at, Vector3 a, Vector3 b) { }

	private void Wet(Vector3 at, float volume, float pitch) { }

}

