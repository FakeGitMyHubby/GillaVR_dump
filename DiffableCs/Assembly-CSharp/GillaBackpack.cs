//Type is in global namespace

public class GillaBackpack : NetworkBehaviour, T, Func<Color, T>
{
	public struct Air
	{
		public string name; //Field offset: 0x0
		public Bounds box; //Field offset: 0x8
		public Color fog; //Field offset: 0x20
		public float density; //Field offset: 0x30
		public Color sky; //Field offset: 0x34
		public Color equator; //Field offset: 0x44
		public Color ground; //Field offset: 0x54

	}

	private class Outgoing
	{
		public int kind; //Field offset: 0x10
		public int fromTick; //Field offset: 0x14
		public float wait; //Field offset: 0x18

		public Outgoing() { }

	}

	private class Pending
	{
		public GillaItem thing; //Field offset: 0x10
		public GillaItemNet net; //Field offset: 0x18
		public NetworkId id; //Field offset: 0x20
		public int kind; //Field offset: 0x24
		public PlayerRef from; //Field offset: 0x28
		public float since; //Field offset: 0x2C
		public int goneTick; //Field offset: 0x30

		public Pending() { }

	}

	private static readonly ValueTuple<string, string, int>[] Things; //Field offset: 0x0
	private static readonly List<GillaBackpack> all; //Field offset: 0x8
	private static readonly Dictionary<GillaItem, float> poured; //Field offset: 0x10
	private static readonly Dictionary<string, GameObject> prefabs; //Field offset: 0x18
	private static readonly Dictionary<int, ValueTuple<Mesh, Material[], float>> looks; //Field offset: 0x20
	private static readonly int[] paysFor; //Field offset: 0x28
	public GillaItem item; //Field offset: 0x68
	public Transform mouth; //Field offset: 0x70
	public float depth; //Field offset: 0x78
	public float mouthRadius; //Field offset: 0x7C
	public float overMouth; //Field offset: 0x80
	public int holds; //Field offset: 0x84
	public GameObject[] shown; //Field offset: 0x88
	public float[] slotRoom; //Field offset: 0x90
	public float[] slotFit; //Field offset: 0x98
	public Vector3 onBack; //Field offset: 0xA0
	public Vector3 onBackTurn; //Field offset: 0xAC
	public float shoulderReach; //Field offset: 0xB8
	public float shoulderDown; //Field offset: 0xBC
	public float shoulderAhead; //Field offset: 0xC0
	public int crystalBolts; //Field offset: 0xC4
	public AudioClip[] wearSounds; //Field offset: 0xC8
	public AudioClip[] putInSounds; //Field offset: 0xD0
	public AudioClip[] pourSounds; //Field offset: 0xD8
	private PlayerRef _Wearer; //Field offset: 0xE0
	private int[] _Inside; //Field offset: 0xE8
	private bool worn; //Field offset: 0xF0
	private readonly int[] inside; //Field offset: 0xF8
	private int count; //Field offset: 0x100
	private int stamp; //Field offset: 0x104
	private int shownStamp; //Field offset: 0x108
	private int pourNext; //Field offset: 0x10C
	private readonly List<GillaItem> spilled; //Field offset: 0x110
	private float pourTold; //Field offset: 0x118
	private int sellsFor; //Field offset: 0x11C
	private int[] slotShows; //Field offset: 0x120
	private Vector3[] slotHome; //Field offset: 0x128
	private Mesh crystalMesh; //Field offset: 0x130
	private Material[] crystalMaterials; //Field offset: 0x138
	private Vector3 crystalScale; //Field offset: 0x140
	private float nextPour; //Field offset: 0x14C
	private readonly bool[] hinted; //Field offset: 0x150
	private readonly List<Pending> pending; //Field offset: 0x158
	private readonly HashSet<GillaItem> handedIn; //Field offset: 0x160
	private readonly List<Outgoing> outgoing; //Field offset: 0x168

	public static IReadOnlyList<GillaBackpack> All
	{
		 get { } //Length: 88
	}

	public bool AnotherOnYourBack
	{
		 get { } //Length: 544
	}

	public int Count
	{
		 get { } //Length: 8
	}

	private int Filling
	{
		 get { } //Length: 80
	}

	private NetworkArray<int> Inside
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

	private bool Pouring
	{
		 get { } //Length: 248
	}

	public bool Settling
	{
		 get { } //Length: 120
	}

	public static int ThingCount
	{
		 get { } //Length: 100
	}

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

	private void ConfirmPending() { }

	private int ContentsBolts() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public int CountOf(int k) { }

	private void FallOut(int kind) { }

	public void FillForTest(string[] labels) { }

	public void FillForTest(int n) { }

	public override void FixedUpdateNetwork() { }

	private void FromNetwork() { }

	public static IReadOnlyList<GillaBackpack> get_All() { }

	public bool get_AnotherOnYourBack() { }

	public int get_Count() { }

	private int get_Filling() { }

	private NetworkArray<int> get_Inside() { }

	private bool get_Live() { }

	public bool get_OnABack() { }

	private bool get_Open() { }

	private bool get_Pouring() { }

	public bool get_Settling() { }

	public static int get_ThingCount() { }

	private PlayerRef get_Wearer() { }

	public static bool get_WornByYou() { }

	private bool get_Yours() { }

	private void Glue() { }

	private bool HandedIn(PlayerRef from, int thing, out GillaItem found) { }

	private void HandOver() { }

	private void Hint() { }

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

	private static int[] NotKnown() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private float OutWait() { }

	private bool Over(Vector3 p, float more) { }

	public bool OverYourShoulder(Vector3 hand) { }

	private int PaysFor(int k) { }

	private void Pour() { }

	private static GameObject PrefabOf(string name) { }

	private void PutIn(GillaItem thing) { }

	private static GillaItem Reaching(int hand, Vector3 at) { }

	private void Ride() { }

	public void RPC_PutIn(byte thing, RpcInfo info = null) { }

	protected static void RPC_PutIn@Invoker3846818451(in RpcInvokeContext context) { }

	private void SendOut() { }

	private void set_Wearer(PlayerRef value) { }

	private void Show() { }

	private static float Size() { }

	private int SlotsFor(int n) { }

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

	private void Wait(GillaItem thing, int kind, PlayerRef from) { }

	public void Wear() { }

	public static bool WornBy(PlayerRef player) { }

	private bool YourBack(out Vector3 at, out Quaternion turn, out float scale) { }

}

