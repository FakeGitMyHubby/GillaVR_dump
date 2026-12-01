//Type is in global namespace

public class GillaSandbox : MonoBehaviour
{
	private sealed class <>c__DisplayClass98_0
	{
		public NetworkRunner edgeRange; //Field offset: 0x10

		public <>c__DisplayClass98_0() { }

		internal string <SweepPair>b__0(PlayerRef line) { }

	}

	private static readonly List<GameObject> offlineProps; //Field offset: 0x0
	private static GillaSandbox <Current>k__BackingField; //Field offset: 0x8
	private static readonly List<GillaDummy> mine; //Field offset: 0x10
	private static bool quitting; //Field offset: 0x18
	private static readonly Dictionary<GameObject, float> reaches; //Field offset: 0x20
	private static readonly List<GillaSandboxProp> mineProps; //Field offset: 0x28
	public Transform arrive; //Field offset: 0x20
	public Transform propSpots; //Field offset: 0x28
	public Vector3 pvpCentre; //Field offset: 0x30
	public Vector3 pvpSize; //Field offset: 0x3C
	public GillaSandboxPress press; //Field offset: 0x48
	private float nextProps; //Field offset: 0x50
	private float joinedAt; //Field offset: 0x54
	private NetworkRunner joined; //Field offset: 0x58
	private bool stocked; //Field offset: 0x60
	private readonly Dictionary<string, float> emptySince; //Field offset: 0x68
	private bool wasInPvp; //Field offset: 0x70

	public static GillaSandbox Current
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool InSandboxRoom
	{
		 get { } //Length: 296
	}

	public static int MineNow
	{
		 get { } //Length: 356
	}

	public static bool PlayersSafe
	{
		 get { } //Length: 448
	}

	private static GillaSandbox() { }

	public GillaSandbox() { }

	private void Awake() { }

	public static void Be(int number, Vector3 from) { }

	private static bool Blocked(Transform spot, GillaSpawnables spawnables) { }

	public static void ClearMine() { }

	private static void ClearOfflineProps() { }

	private static Vector3 Flat(Vector3 v) { }

	private static Vector3 FreeSpot(Transform pad, float radius) { }

	public static GillaSandbox get_Current() { }

	public static bool get_InSandboxRoom() { }

	public static int get_MineNow() { }

	public static bool get_PlayersSafe() { }

	private static void Gone(GillaDummy d) { }

	private static void GoneProp(GillaSandboxProp p) { }

	public static bool InPvp(Vector3 at, float slack = null) { }

	private static void MakeProp(NetworkRunner runner, GameObject prefab, Transform spot) { }

	public static bool MayHurt(Vector3 from, Vector3 to, float slack = null) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static bool PropOn(Vector3 spot) { }

	private void PvpNotice() { }

	private static float Reach(GameObject prefab) { }

	public static bool SafeAt(Vector3 at) { }

	private static void Say(Vector3 at, string title, string line, bool error) { }

	private static void set_Current(GillaSandbox value) { }

	public static void SpawnDummy(Transform pad, float padRadius) { }

	public static void SpawnProp(string kind, Transform drop) { }

	private void Stock(NetworkRunner runner) { }

	private void Update() { }

	public static void Use(byte what) { }

	public static void Used(byte what, NetworkApe by) { }

}

