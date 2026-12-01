//Type is in global namespace

public class GillaGlass : MonoBehaviour
{
	private struct <LivsOwnWay>d__40 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public string file; //Field offset: 0x20
		public string album; //Field offset: 0x28
		public Action<bool, string> done; //Field offset: 0x30
		private TaskAwaiter <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private class Shard
	{
		public Transform t; //Field offset: 0x10
		public Mesh mesh; //Field offset: 0x18
		public MeshRenderer r; //Field offset: 0x20
		public Rigidbody body; //Field offset: 0x28
		public BoxCollider box; //Field offset: 0x30

		public Shard() { }

	}

	private static readonly int FadeId; //Field offset: 0x0
	private static readonly Dictionary<int, GillaGlass> panes; //Field offset: 0x8
	private static readonly Dictionary<ValueTuple<Material, float>, Material> shardMats; //Field offset: 0x10
	private static int notShards; //Field offset: 0x18
	public float runSpeed; //Field offset: 0x20
	public float regrow; //Field offset: 0x24
	public int shardCount; //Field offset: 0x28
	public float shardReach; //Field offset: 0x2C
	public float shardOpacity; //Field offset: 0x30
	public float slowTo; //Field offset: 0x34
	public AudioClip[] breakSounds; //Field offset: 0x38
	private BoxCollider solid; //Field offset: 0x40
	private MeshRenderer glass; //Field offset: 0x48
	private MaterialPropertyBlock block; //Field offset: 0x50
	private int id; //Field offset: 0x58
	private bool broken; //Field offset: 0x5C
	private bool tracking; //Field offset: 0x5D
	private float brokenAt; //Field offset: 0x60
	private float fade; //Field offset: 0x64
	private Track head; //Field offset: 0x68
	private Track body; //Field offset: 0x84
	private Track handL; //Field offset: 0xA0
	private Track handR; //Field offset: 0xBC
	private Shard[] shards; //Field offset: 0xD8
	private string <LastBreak>k__BackingField; //Field offset: 0xE0

	public bool IsBroken
	{
		 get { } //Length: 8
	}

	public string LastBreak
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int ShardsOut
	{
		 get { } //Length: 148
	}

	private static GillaGlass() { }

	public GillaGlass() { }

	private void Awake() { }

	private static float Biggest(Transform t) { }

	public void Break(Vector3 at, Vector3 push) { }

	private void BreakByYou(Vector3 at, Vector3 push, bool left, bool right, string how) { }

	public static void BrokenByOther(int pane, Vector3 at, Vector3 push) { }

	private static void Buzz(XRNode node) { }

	public void Click(Vector3 at, Vector3 push) { }

	private void DropShards() { }

	private void EnsureShards(int count) { }

	private void FadeIn() { }

	private static void Follow(ref Track t, Vector3 now, float dt, float k) { }

	private void Frame(out Vector3 c, out Vector3 u, out Vector3 w, out Vector3 n, out float hw, out float hh, out float ht) { }

	public bool get_IsBroken() { }

	public string get_LastBreak() { }

	public int get_ShardsOut() { }

	private static Vector3 Hand(Transform controller, Vector3 offset) { }

	private bool Inside(Vector3 p, float r) { }

	private float Into(Track t) { }

	private bool Meets(ref Track t, float r, float ahead, float now, out Vector3 at) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Piece(Shard s, Vector2[] poly, Vector3 c, Vector3 u, Vector3 w, float depth, Vector2 hit, Vector3 push, Vector3 side) { }

	private void set_LastBreak(string value) { }

	private void SetFade(Renderer r, float f) { }

	private static Material ShardMaterial(Material pane, float opacity) { }

	private void Shatter(Vector3 at, Vector3 push) { }

	private int StableId() { }

	public void Struck(Vector3 at, Vector3 push) { }

	private static float ToEdge(Vector2 p, Vector2 d, float hw, float hh) { }

	private void Update() { }

	private void WhileBroken() { }

	private bool YouAreInIt() { }

}

