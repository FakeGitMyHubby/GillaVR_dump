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
		[Tooltip("Where it is, in this object's space: on the wall's surface.")]
		public Vector3 at; //Field offset: 0x0
		[Tooltip("Straight out of the wall there.")]
		public Vector3 normal; //Field offset: 0xC
		[Tooltip("Its vein.")]
		public int vein; //Field offset: 0x18

	}

	public class Rule
	{
		public Kind kind; //Field offset: 0x10
		[Tooltip("At most this many at once.")]
		public int most; //Field offset: 0x14
		[Tooltip("This many more each time (side by side along a vein where it can).")]
		public int each; //Field offset: 0x18
		[Tooltip("Seconds between times.")]
		public float every; //Field offset: 0x1C
		[Tooltip("The veins it grows on.")]
		public int[] veins; //Field offset: 0x20

		public Rule() { }

	}

	[CompilerGenerated]
	private static GillaOreVeins <Instance>k__BackingField; //Field offset: 0x0
	private const float Clear = null; //Field offset: 0x0
	public const int Most = null; //Field offset: 0x0
	public static int SizeForTest; //Field offset: 0x8
	public Node[] nodes; //Field offset: 0x20
	[Tooltip("Places side by side on a vein, in pairs (node, node).")]
	public int[] links; //Field offset: 0x28
	public Rule[] rules; //Field offset: 0x30
	[Tooltip("Each place's ore, in nodes' order.")]
	public GillaOre[] ores; //Field offset: 0x38
	[Header("Looks")]
	[Tooltip("Gilla/Ore: each kind's made from it, its colours set (GillaOre.Kinds).")]
	public Material oreMaterial; //Field offset: 0x40
	[Tooltip("The bits a hit knocks off (Tools/gilla_ores.py's Chip_1..4).")]
	public Mesh[] chipMeshes; //Field offset: 0x48
	public Material chipMaterial; //Field offset: 0x50
	public Material sparkMaterial; //Field offset: 0x58
	[Header("Sounds")]
	public AudioClip[] hitSounds; //Field offset: 0x60
	[Header("Sounds")]
	public AudioClip[] breakSounds; //Field offset: 0x68
	[Header("Sounds")]
	public AudioClip[] crystalHitSounds; //Field offset: 0x70
	[Header("Sounds")]
	public AudioClip[] crystalBreakSounds; //Field offset: 0x78
	[Header("Sounds")]
	public AudioClip[] dropSounds; //Field offset: 0x80
	[CompilerGenerated]
	private GillaOreFX <FX>k__BackingField; //Field offset: 0x88
	private readonly Dictionary<Kind, Material> materials; //Field offset: 0x90
	private List<int>[] next; //Field offset: 0x98
	private byte[] kinds; //Field offset: 0xA0
	private byte[] damage; //Field offset: 0xA8
	private float[] changed; //Field offset: 0xB0
	private float[] ticks; //Field offset: 0xB8
	private bool filled; //Field offset: 0xC0

	public GillaOreFX FX
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static GillaOreVeins Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private GillaOreField LiveField
	{
		 get { } //Length: 212
	}

	private static GillaOreVeins() { }

	public GillaOreVeins() { }

	[CompilerGenerated]
	private byte <RunHere>b__41_0(int i) { }

	[CompilerGenerated]
	private byte <RunHere>b__41_1(int i) { }

	private void Awake() { }

	public void Drop(Kind kind, int node) { }

	[CompilerGenerated]
	public GillaOreFX get_FX() { }

	[CompilerGenerated]
	public static GillaOreVeins get_Instance() { }

	private GillaOreField get_LiveField() { }

	public int Grow(Rule rule, int count, Func<int, byte> kindAt, Action<int, byte> set, bool anywhere) { }

	public void Heard(int node, Vector3 at, Vector3 normal) { }

	public void Hit(int node, int amount, Vector3 at, Vector3 normal) { }

	private static GameObject ItemPrefab(string name) { }

	public Material MaterialOf(Kind kind) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static int RollSize() { }

	private void RunHere() { }

	[CompilerGenerated]
	private void set_FX(GillaOreFX value) { }

	[CompilerGenerated]
	private static void set_Instance(GillaOreVeins value) { }

	public void SetForTest(int node, Kind kind) { }

	private void SetHere(int node, byte kind) { }

	public static bool SomeoneBy(Vector3 p) { }

	private void Update() { }

}

