//Type is in global namespace

public class GillaOreVeins : MonoBehaviour
{
	public struct Look
	{
		public string name; //Field offset: 0x0
		public Color mineral; //Field offset: 0x8
		public Color rock; //Field offset: 0x18
		public float glowBase; //Field offset: 0x28
		public float glow; //Field offset: 0x2C
		public int health; //Field offset: 0x30
		public bool crystal; //Field offset: 0x34
		public int[] bolts; //Field offset: 0x38
		public float[] mass; //Field offset: 0x40

	}

	public struct Node
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 normal; //Field offset: 0xC
		public int vein; //Field offset: 0x18
		public int worth; //Field offset: 0x1C
		public float size; //Field offset: 0x20

	}

	public class Rule
	{
		public Kind kind; //Field offset: 0x10
		public int most; //Field offset: 0x14
		public int each; //Field offset: 0x18
		public float every; //Field offset: 0x1C
		public int[] veins; //Field offset: 0x20
		public bool giants; //Field offset: 0x28

		public Rule() { }

	}

	private static GillaOreVeins <Instance>k__BackingField; //Field offset: 0x0
	public static int SizeForTest; //Field offset: 0x8
	public Node[] nodes; //Field offset: 0x20
	public int[] links; //Field offset: 0x28
	public Rule[] rules; //Field offset: 0x30
	public GillaOre[] ores; //Field offset: 0x38
	public Material oreMaterial; //Field offset: 0x40
	public Mesh[] chipMeshes; //Field offset: 0x48
	public Material chipMaterial; //Field offset: 0x50
	public Material sparkMaterial; //Field offset: 0x58
	public AudioClip[] hitSounds; //Field offset: 0x60
	public AudioClip[] breakSounds; //Field offset: 0x68
	public AudioClip[] crystalHitSounds; //Field offset: 0x70
	public AudioClip[] crystalBreakSounds; //Field offset: 0x78
	public AudioClip[] dropSounds; //Field offset: 0x80
	private GillaOreFX <FX>k__BackingField; //Field offset: 0x88
	private readonly Dictionary<Kind, Material> materials; //Field offset: 0x90
	private List<int>[] next; //Field offset: 0x98
	private byte[] kinds; //Field offset: 0xA0
	private int[] damage; //Field offset: 0xA8
	private float[] changed; //Field offset: 0xB0
	private float[] ticks; //Field offset: 0xB8
	private bool filled; //Field offset: 0xC0

	public GillaOreFX FX
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static GillaOreVeins Instance
	{
		 get { } //Length: 88
		private set { } //Length: 104
	}

	private GillaOreField LiveField
	{
		 get { } //Length: 212
	}

	private static GillaOreVeins() { }

	public GillaOreVeins() { }

	private byte <RunHere>b__45_0(int i) { }

	private byte <RunHere>b__45_1(int i) { }

	private void Awake() { }

	public void Blast(Vector3 at, float reach) { }

	public void Drop(Kind kind, int node) { }

	public Vector3 DropFrom(int node) { }

	private void DropOne(Kind kind, int node, bool spread) { }

	private Vector3 DropPoint(int node) { }

	public GillaOreFX get_FX() { }

	public static GillaOreVeins get_Instance() { }

	private GillaOreField get_LiveField() { }

	public int Grow(Rule rule, int count, Func<int, byte> kindAt, Action<int, byte> set, bool anywhere) { }

	public int HealthAt(int node, Kind kind) { }

	public void Heard(int node, Vector3 at, Vector3 normal) { }

	public void Hit(int node, int amount, Vector3 at, Vector3 normal) { }

	private static GameObject ItemPrefab(string name) { }

	private static void Launch(GameObject drop, Vector3 pop, bool wait) { }

	public Material MaterialOf(Kind kind) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private Vector3 Out(int node) { }

	private static Vector3 Pop(Vector3 n) { }

	public static bool PopNear(Vector3 at, out Vector3 pop) { }

	private static int RollSize() { }

	private void RunHere() { }

	private void set_FX(GillaOreFX value) { }

	private static void set_Instance(GillaOreVeins value) { }

	public void SetForTest(int node, Kind kind) { }

	private void SetHere(int node, byte kind) { }

	public float SizeAt(int node) { }

	public static bool SomeoneBy(Vector3 p, float within) { }

	public static bool SomeoneBy(Vector3 p) { }

	private void Update() { }

	public int Worth(int node) { }

}

