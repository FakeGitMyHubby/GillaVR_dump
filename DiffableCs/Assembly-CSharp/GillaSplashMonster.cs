//Type is in global namespace

[NetworkBehaviourWeaved(11)]
public class GillaSplashMonster : NetworkBehaviour
{
	public const byte Prowl = null; //Field offset: 0x0
	private const float SplashBudget = null; //Field offset: 0x0
	public static readonly List<GillaSplashMonster> All; //Field offset: 0x0
	public const byte Kill = null; //Field offset: 0x0
	private const float SplashReach = null; //Field offset: 0x0
	public const byte Search = null; //Field offset: 0x0
	public const byte Rush = null; //Field offset: 0x0
	public const byte Hear = null; //Field offset: 0x0
	public MonsterBrain brain; //Field offset: 0x68
	[Header("Moving (m/s)")]
	public float prowlSpeed; //Field offset: 0x70
	[Tooltip("Its top speed coming for a splash: your fastest swing is 6.5 (the user, 2026-11-02, of its run: \"make it faster\"; it was 18).")]
	public float rushSpeed; //Field offset: 0x74
	public float accel; //Field offset: 0x78
	[Tooltip("How much faster it is each round of a game after the first, as a share of its speed (the user, 2026-11-04: \"as each round happens, make the mako faster\"): 24 m/s coming for you in round 1, 41 in round 7.")]
	public float fasterEachRound; //Field offset: 0x7C
	[Tooltip("Turning on the spot after a splash before it comes (s).")]
	public float hearSeconds; //Field offset: 0x80
	public float searchSeconds; //Field offset: 0x84
	[Tooltip("How much nearer to it someone else's splash has to be than whoever it's after, as a share of the way to them, to take it off them.")]
	public float switchShare; //Field offset: 0x88
	[Tooltip("A loud splash (someone falling in, a slap) this near (m) takes it off whoever it's after.")]
	public float switchNear; //Field offset: 0x8C
	[Tooltip("Whoever it's after out of the water this long (s): it's lost them, and anyone else's splash will do.")]
	public float lostAfter; //Field offset: 0x90
	[Tooltip("How close its mouth gets (m, across the water) to something of yours in it to have you.")]
	public float reach; //Field offset: 0x94
	[Header("How it sits in the water (m down from standing on the pool's floor; less than 0, up out of it)")]
	[Tooltip("Prowling: how high the top of its back is over its feet as it walks (m): it's sunk till that's just under the water, only its dorsal fin out of it, however deep its pool is.")]
	public float prowlBack; //Field offset: 0x98
	[Tooltip("The top of its back at the fin's foot (its `fin` bone): what's kept at the water as it prowls, where its wake comes off.")]
	public Transform prowlMark; //Field offset: 0xA0
	[Tooltip("Coming for a splash, looking for it, and having you: its feet on the pool's floor, all of it over the water.")]
	public float rushSink; //Field offset: 0xA8
	[Header("Sounds")]
	[Tooltip("As it hears a splash (one of them, pitched down).")]
	public AudioClip[] hearSounds; //Field offset: 0xB0
	[Tooltip("Its body ploughing through the water as it rushes.")]
	public AudioClip[] surgeSounds; //Field offset: 0xB8
	[DefaultForProperty("NetState", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _NetState; //Field offset: 0xC0
	[DefaultForProperty("NetSpeed", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _NetSpeed; //Field offset: 0xC4
	[DefaultForProperty("NetPace", 2, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _NetPace; //Field offset: 0xC8
	[DefaultForProperty("NetSink", 3, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _NetSink; //Field offset: 0xCC
	[DefaultForProperty("NetLook", 4, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _NetLook; //Field offset: 0xD0
	[DefaultForProperty("NetLookWeight", 7, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _NetLookWeight; //Field offset: 0xDC
	[DefaultForProperty("NetKills", 8, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _NetKills; //Field offset: 0xE0
	[DefaultForProperty("NetVictim", 9, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _NetVictim; //Field offset: 0xE4
	[DefaultForProperty("NetPool", 10, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[SerializeField]
	[WeaverGenerated]
	private byte _NetPool; //Field offset: 0xE8
	private byte state; //Field offset: 0xE9
	private int poolIndex; //Field offset: 0xEC
	private int kills; //Field offset: 0xF0
	private int seenKills; //Field offset: 0xF4
	private PlayerRef victim; //Field offset: 0xF8
	private float stateT; //Field offset: 0xFC
	private float speed; //Field offset: 0x100
	private float animSpeed; //Field offset: 0x104
	private float pace; //Field offset: 0x108
	private float sink; //Field offset: 0x10C
	private float lookWeight; //Field offset: 0x110
	private float wait; //Field offset: 0x114
	private float yawVel; //Field offset: 0x118
	private float repathAt; //Field offset: 0x11C
	private float nextWake; //Field offset: 0x120
	private float surgeAt; //Field offset: 0x124
	private Vector3 target; //Field offset: 0x128
	private Vector3 look; //Field offset: 0x134
	private PlayerRef quarry; //Field offset: 0x140
	private float quarryHeard; //Field offset: 0x144
	private float followAt; //Field offset: 0x148
	private float heardTime; //Field offset: 0x14C
	private Vector3 heardAt; //Field offset: 0x150
	private PlayerRef heardFrom; //Field offset: 0x15C
	private readonly List<Vector3> path; //Field offset: 0x160
	private GillaSplashPool pool; //Field offset: 0x168
	private Transform model; //Field offset: 0x170
	private Vector3 modelRest; //Field offset: 0x178
	private Vector3 lastPos; //Field offset: 0x184
	private float killSeconds; //Field offset: 0x190

	private bool Authority
	{
		 get { } //Length: 64
	}

	public bool Hunting
	{
		 get { } //Length: 20
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public Vector3 Mark
	{
		 get { } //Length: 136
	}

	public Vector3 Mouth
	{
		 get { } //Length: 284
	}

	[Networked]
	[NetworkedWeaved(8, 1)]
	private int NetKills
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(4, 3)]
	private Vector3 NetLook
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(7, 1)]
	private float NetLookWeight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(2, 1)]
	private float NetPace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(10, 1)]
	public byte NetPool
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(3, 1)]
	private float NetSink
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	private float NetSpeed
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private byte NetState
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(9, 1)]
	private PlayerRef NetVictim
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private GillaSplashPool Pool
	{
		 get { } //Length: 320
	}

	public int PoolIndex
	{
		 get { } //Length: 44
		 set { } //Length: 88
	}

	public float RoundPace
	{
		 get { } //Length: 232
	}

	public byte State
	{
		 get { } //Length: 8
	}

	private static GillaSplashMonster() { }

	public GillaSplashMonster() { }

	[CompilerGenerated]
	private bool <get_Pool>b__110_0(GillaSplashPool p) { }

	private void After(Vector3 at, PlayerRef from) { }

	private void Awake() { }

	private void Begin(byte s) { }

	private bool Believable(PlayerRef from, Vector3 at, ref float strength) { }

	public void Catch() { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private void Face(Vector3 at, float dt) { }

	public override void FixedUpdateNetwork() { }

	private static Vector3 Flat(Vector3 v) { }

	private Vector3 Floor(Vector3 p) { }

	private bool get_Authority() { }

	public bool get_Hunting() { }

	public bool get_Live() { }

	public Vector3 get_Mark() { }

	public Vector3 get_Mouth() { }

	private int get_NetKills() { }

	private Vector3 get_NetLook() { }

	private float get_NetLookWeight() { }

	private float get_NetPace() { }

	public byte get_NetPool() { }

	private float get_NetSink() { }

	private float get_NetSpeed() { }

	private byte get_NetState() { }

	private PlayerRef get_NetVictim() { }

	private GillaSplashPool get_Pool() { }

	public int get_PoolIndex() { }

	public float get_RoundPace() { }

	public byte get_State() { }

	private void Heard(Vector3 at, PlayerRef from, bool loud) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private bool QuarryAt(GillaSplashPool p, out Vector3 at) { }

	public override void Render() { }

	[Rpc(7, 1, Key = 3532389391)]
	private void RPC_Caught(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3532389391)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Caught@Invoker3532389391(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3783123414)]
	private void RPC_Splash(Vector3 at, float strength, NetworkBool loud, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3783123414)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Splash@Invoker3783123414(in RpcInvokeContext context) { }

	private void Screech() { }

	private static Transform Sent() { }

	private void set_NetKills(int value) { }

	private void set_NetLook(Vector3 value) { }

	private void set_NetLookWeight(float value) { }

	private void set_NetPace(float value) { }

	public void set_NetPool(byte value) { }

	private void set_NetSink(float value) { }

	private void set_NetSpeed(float value) { }

	private void set_NetState(byte value) { }

	private void set_NetVictim(PlayerRef value) { }

	public void set_PoolIndex(int value) { }

	private void Show(float dt) { }

	public override void Spawned() { }

	public void Splash(Vector3 at, float strength, bool loud) { }

	private void Splashed(Vector3 at, float strength, bool loud, PlayerRef from) { }

	private void StartKill(PlayerRef who) { }

	private void Think(float dt) { }

	private void Update() { }

}

