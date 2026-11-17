//Type is in global namespace

[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(BoxCollider), typeof(MeshRenderer))]
public class GillaGlass : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass50_0
	{
		public Vector3 foot; //Field offset: 0x0
		public GillaFuseBox <>4__this; //Field offset: 0x10
		public Vector3 side; //Field offset: 0x18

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

	private const float ClearGap = null; //Field offset: 0x0
	private const float Smooth = null; //Field offset: 0x0
	private const float ClearFor = null; //Field offset: 0x0
	private const float Lift = null; //Field offset: 0x0
	private const float ShardLife = null; //Field offset: 0x0
	private const float ShardFade = null; //Field offset: 0x0
	private const float BreakFade = null; //Field offset: 0x0
	private const float FadeSeconds = null; //Field offset: 0x0
	private static readonly int FadeId; //Field offset: 0x0
	private const int ShardLayer = null; //Field offset: 0x0
	private const float Teleport = null; //Field offset: 0x0
	private static readonly Dictionary<int, GillaGlass> panes; //Field offset: 0x8
	private static readonly Dictionary<ValueTuple<Material, float>, Material> shardMats; //Field offset: 0x10
	private static int notShards; //Field offset: 0x18
	[Tooltip("How fast (m/s) you yourself, your body and not just a hand, have to be going into the glass to break it: a run, not a tap (whichever of you meets it first, head, body or a hand).")]
	public float runSpeed; //Field offset: 0x20
	[Tooltip("Seconds until a broken pane is back.")]
	public float regrow; //Field offset: 0x24
	[Tooltip("How many shards burst from where it was hit (two for each spoke of the crack, so an even number).")]
	public int shardCount; //Field offset: 0x28
	[Range(0.1, 1)]
	[Tooltip("How far out from the hit the shards reach, as a share of the way to the pane's edge.")]
	public float shardReach; //Field offset: 0x2C
	[Range(0, 2)]
	[Tooltip("How see-through the shards are next to the pane: 0.35 is about a third as solid as the glass they came from.")]
	public float shardOpacity; //Field offset: 0x30
	[Range(0.3, 1)]
	[Tooltip("How much of your speed you keep, crashing through it.")]
	public float slowTo; //Field offset: 0x34
	[Tooltip("Played where it breaks (one of them, at a random pitch).")]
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
	[CompilerGenerated]
	private string <LastBreak>k__BackingField; //Field offset: 0xE0

	public bool IsBroken
	{
		 get { } //Length: 8
	}

	public string LastBreak
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	[CompilerGenerated]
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

	[CompilerGenerated]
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

