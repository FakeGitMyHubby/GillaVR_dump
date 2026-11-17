//Type is in global namespace

[DefaultExecutionOrder(150)]
[NetworkBehaviourWeaved(34)]
public class GillaBackpack : NetworkBehaviour, T, T
{
	public struct Air
	{
		public string name; //Field offset: 0x0
		public Bounds box; //Field offset: 0x8
		public Color fog; //Field offset: 0x20
		public float density; //Field offset: 0x30
		[Tooltip("Trilight ambient: what faces up, sideways and down gets.")]
		public Color sky; //Field offset: 0x34
		[Tooltip("Trilight ambient: what faces up, sideways and down gets.")]
		public Color equator; //Field offset: 0x44
		[Tooltip("Trilight ambient: what faces up, sideways and down gets.")]
		public Color ground; //Field offset: 0x54

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"label", "prefab", "bolts"})]
	private static readonly ValueTuple<string, string, int>[] Things; //Field offset: 0x0
	private const float ShownBigger = null; //Field offset: 0x0
	private const float PouredFor = null; //Field offset: 0x0
	private const float LetGoReach = null; //Field offset: 0x0
	private const float OpenAbove = null; //Field offset: 0x0
	private const float PourBelow = null; //Field offset: 0x0
	private const float PourEvery = null; //Field offset: 0x0
	private const float PutInBudget = null; //Field offset: 0x0
	public const int Most = null; //Field offset: 0x0
	private const float HandInReach = null; //Field offset: 0x0
	private static readonly List<GillaBackpack> all; //Field offset: 0x8
	private static readonly Dictionary<GillaItem, float> poured; //Field offset: 0x10
	private static readonly Dictionary<string, GameObject> prefabs; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"mesh", "materials", "scale"})]
	private static readonly Dictionary<int, ValueTuple<Mesh, Material[], float>> looks; //Field offset: 0x20
	public GillaItem item; //Field offset: 0x68
	[Tooltip("The middle of its opening, its up out of it (GillaSetup: the model's Mouth).")]
	public Transform mouth; //Field offset: 0x70
	[Tooltip("How deep its inside goes under the mouth (m), and how far round the mouth's middle a crystal goes in (m).")]
	public float depth; //Field offset: 0x78
	[Tooltip("How deep its inside goes under the mouth (m), and how far round the mouth's middle a crystal goes in (m).")]
	public float mouthRadius; //Field offset: 0x7C
	[Tooltip("How far over the mouth a crystal still goes in (m): one landing on its rim.")]
	public float overMouth; //Field offset: 0x80
	[Tooltip("The most it holds, crystals and nuggets together (no more than Most).")]
	public int holds; //Field offset: 0x84
	[Tooltip("What's seen inside it: one more shown for each thing in it, each slot taking the look of what's in it (built as a crystal's).")]
	public GameObject[] shown; //Field offset: 0x88
	[Tooltip("How much room each of those has (m): from its middle to the bag's own surface, the nearest way out but its mouth (GillaSetup measures it, building it). What's seen there is made no bigger than fits in it.")]
	public float[] slotRoom; //Field offset: 0x90
	[Tooltip("The biggest each thing can be seen in each slot (its mesh's scale): slot by slot, each of the things it takes in turn (Things); every point of it inside the bag's surface and under its mouth, turned as that slot is (GillaSetup measures it, building it). 0, or none: not measured, and slotRoom says.")]
	public float[] slotFit; //Field offset: 0x98
	[Tooltip("Where it sits on your back, in the frame what's worn there is modelled in (CosmeticWearer.BackFrame): its back panel's middle (at the ape's own size, as the cosmetics there are: it moves out with a bigger ape), and its turn (degrees) from that frame.")]
	public Vector3 onBack; //Field offset: 0xA0
	[Tooltip("Where it sits on your back, in the frame what's worn there is modelled in (CosmeticWearer.BackFrame): its back panel's middle (at the ape's own size, as the cosmetics there are: it moves out with a bigger ape), and its turn (degrees) from that frame.")]
	public Vector3 onBackTurn; //Field offset: 0xAC
	[Tooltip("Over your shoulder, where letting go of it puts it on your back and gripping takes it off (OverYourShoulder), from your eyes (m, at your size): how far your hand can be from them, how far down, and how far ahead of them.")]
	public float shoulderReach; //Field offset: 0xB8
	[Tooltip("Over your shoulder, where letting go of it puts it on your back and gripping takes it off (OverYourShoulder), from your eyes (m, at your size): how far your hand can be from them, how far down, and how far ahead of them.")]
	public float shoulderDown; //Field offset: 0xBC
	[Tooltip("Over your shoulder, where letting go of it puts it on your back and gripping takes it off (OverYourShoulder), from your eyes (m, at your size): how far your hand can be from them, how far down, and how far ahead of them.")]
	public float shoulderAhead; //Field offset: 0xC0
	[Tooltip("What a recycler pays for each crystal in it (a nugget pays its own: GillaOre.Kinds' bolts).")]
	public int crystalBolts; //Field offset: 0xC4
	public AudioClip[] wearSounds; //Field offset: 0xC8
	public AudioClip[] putInSounds; //Field offset: 0xD0
	public AudioClip[] pourSounds; //Field offset: 0xD8
	[DefaultForProperty("Wearer", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _Wearer; //Field offset: 0xE0
	[DefaultForProperty("Held", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _Held; //Field offset: 0xE4
	[DefaultForProperty("Inside", 2, 32)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte[] _Inside; //Field offset: 0xE8
	private bool worn; //Field offset: 0xF0
	private readonly List<byte> inside; //Field offset: 0xF8
	private int sellsFor; //Field offset: 0x100
	private int[] slotShows; //Field offset: 0x108
	private Vector3[] slotHome; //Field offset: 0x110
	private Mesh crystalMesh; //Field offset: 0x118
	private Material[] crystalMaterials; //Field offset: 0x120
	private Vector3 crystalScale; //Field offset: 0x128
	private float nextPour; //Field offset: 0x134
	private readonly bool[] hinted; //Field offset: 0x138
	private readonly HashSet<GillaItem> handedIn; //Field offset: 0x140

	public static IReadOnlyList<GillaBackpack> All
	{
		 get { } //Length: 88
	}

	public int Count
	{
		 get { } //Length: 112
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	private byte Held
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Capacity(32)]
	[Networked]
	[NetworkedWeavedArray(32, 1, typeof(Fusion.ElementReaderWriterUnmanaged`2<System.Byte, Fusion.MetaConstant1>))]
	[NetworkedWeaved(2, 32)]
	private NetworkArray<byte> Inside
	{
		 get { } //Length: 204
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	public bool OnABack
	{
		 get { } //Length: 148
	}

	private bool Open
	{
		 get { } //Length: 252
	}

	public static int ThingCount
	{
		 get { } //Length: 100
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private PlayerRef Wearer
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public static bool WornByYou
	{
		 get { } //Length: 472
	}

	private bool Yours
	{
		 get { } //Length: 64
	}

	private static GillaBackpack() { }

	public GillaBackpack() { }

	private void Added(int thing) { }

	private void Awake() { }

	public static Nullable<Vector3> BackPoint(float down = null, float behind = null) { }

	private static void Buzz(XRNode node, float strength, float seconds) { }

	private int ContentsBolts() { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public void FillForTest(int n) { }

	public void FillForTest(string[] labels) { }

	public override void FixedUpdateNetwork() { }

	private void FromNetwork() { }

	public static IReadOnlyList<GillaBackpack> get_All() { }

	public int get_Count() { }

	private byte get_Held() { }

	private NetworkArray<byte> get_Inside() { }

	private bool get_Live() { }

	public bool get_OnABack() { }

	private bool get_Open() { }

	public static int get_ThingCount() { }

	private PlayerRef get_Wearer() { }

	public static bool get_WornByYou() { }

	private bool get_Yours() { }

	private void Glue() { }

	private bool HandedIn(PlayerRef from, int thing) { }

	private void Hint() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Hook() { }

	private bool InMouth(Vector3 p, float reach) { }

	public static bool IsCrystal(GillaItem thing) { }

	public string LabelAt(int i) { }

	private void LateUpdate() { }

	private static bool LetGo(GillaItem thing, Vector3 hand, Vector3 velocity) { }

	private void Look(GameObject slot, int thing, int i) { }

	private static bool LookOf(int thing, out Mesh mesh, out Material[] materials, out float size) { }

	private static ValueTuple<string, string, int>[] MakeThings() { }

	private static Vector3 Middle(GillaItem thing, out float reach) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool Over(Vector3 p, float more) { }

	public bool OverYourShoulder(Vector3 hand) { }

	private void Pour() { }

	private static GameObject PrefabOf(string name) { }

	private void PutIn(GillaItem thing) { }

	private static GillaItem Reaching(int hand, Vector3 at) { }

	private void Ride() { }

	[Rpc(7, 1, Key = 3846818451)]
	public void RPC_PutIn(byte thing, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3846818451)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_PutIn@Invoker3846818451(in RpcInvokeContext context) { }

	private void set_Held(byte value) { }

	private void set_Wearer(PlayerRef value) { }

	private void Show() { }

	private static float Size() { }

	private void Solid(bool on) { }

	private static GillaItem Spawn(int thing, Vector3 at, Vector3 going) { }

	public override void Spawned() { }

	private static float Sq(float x) { }

	public void StateAuthorityChanged() { }

	private void TakenOff() { }

	public static bool Takes(GillaItem thing) { }

	private void TakeThings() { }

	public int ThingAt(int i) { }

	public static int ThingOf(GillaItem thing) { }

	public static string ThingPrefab(int thing) { }

	public void Wear() { }

	public static bool WornBy(PlayerRef player) { }

	private bool YourBack(out Vector3 at, out Quaternion turn, out float scale) { }

}

