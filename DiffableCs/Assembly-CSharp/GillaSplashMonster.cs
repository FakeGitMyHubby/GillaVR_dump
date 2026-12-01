//Type is in global namespace

public class GillaSplashMonster : NetworkBehaviour
{
	public static readonly List<GillaSplashMonster> All; //Field offset: 0x0
	public MonsterBrain brain; //Field offset: 0x68
	public float prowlSpeed; //Field offset: 0x70
	public float rushSpeed; //Field offset: 0x74
	public float accel; //Field offset: 0x78
	public float fasterEachRound; //Field offset: 0x7C
	public float hearSeconds; //Field offset: 0x80
	public float searchSeconds; //Field offset: 0x84
	public float switchShare; //Field offset: 0x88
	public float switchNear; //Field offset: 0x8C
	public float lostAfter; //Field offset: 0x90
	public float lead; //Field offset: 0x94
	public float stillIn; //Field offset: 0x98
	public float reach; //Field offset: 0x9C
	public float prowlBack; //Field offset: 0xA0
	public Transform prowlMark; //Field offset: 0xA8
	public float rushSink; //Field offset: 0xB0
	public AudioClip[] hearSounds; //Field offset: 0xB8
	public AudioClip[] surgeSounds; //Field offset: 0xC0
	private byte _NetState; //Field offset: 0xC8
	private float _NetSpeed; //Field offset: 0xCC
	private float _NetPace; //Field offset: 0xD0
	private float _NetSink; //Field offset: 0xD4
	private Vector3 _NetLook; //Field offset: 0xD8
	private float _NetLookWeight; //Field offset: 0xE4
	private int _NetKills; //Field offset: 0xE8
	private PlayerRef _NetVictim; //Field offset: 0xEC
	private byte _NetPool; //Field offset: 0xF0
	private byte state; //Field offset: 0xF1
	private int poolIndex; //Field offset: 0xF4
	private int kills; //Field offset: 0xF8
	private int seenKills; //Field offset: 0xFC
	private PlayerRef victim; //Field offset: 0x100
	private float stateT; //Field offset: 0x104
	private float speed; //Field offset: 0x108
	private float animSpeed; //Field offset: 0x10C
	private float pace; //Field offset: 0x110
	private float sink; //Field offset: 0x114
	private float lookWeight; //Field offset: 0x118
	private float wait; //Field offset: 0x11C
	private float yawVel; //Field offset: 0x120
	private float repathAt; //Field offset: 0x124
	private float nextWake; //Field offset: 0x128
	private float surgeAt; //Field offset: 0x12C
	private Vector3 target; //Field offset: 0x130
	private Vector3 look; //Field offset: 0x13C
	private PlayerRef quarry; //Field offset: 0x148
	private float quarryHeard; //Field offset: 0x14C
	private float heardTime; //Field offset: 0x150
	private Vector3 quarryWas; //Field offset: 0x154
	private Vector3 quarryVel; //Field offset: 0x160
	private bool quarryTracked; //Field offset: 0x16C
	private bool chasing; //Field offset: 0x16D
	private Vector3 heardAt; //Field offset: 0x170
	private PlayerRef heardFrom; //Field offset: 0x17C
	private readonly List<Vector3> path; //Field offset: 0x180
	private GillaSplashPool pool; //Field offset: 0x188
	private Transform model; //Field offset: 0x190
	private Vector3 modelRest; //Field offset: 0x198
	private Vector3 lastPos; //Field offset: 0x1A4
	private float killSeconds; //Field offset: 0x1B0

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

	private int NetKills
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 NetLook
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private float NetLookWeight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float NetPace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public byte NetPool
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float NetSink
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private float NetSpeed
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte NetState
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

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
		 get { } //Length: 244
	}

	public byte State
	{
		 get { } //Length: 8
	}

	private static GillaSplashMonster() { }

	public GillaSplashMonster() { }

	private bool <get_Pool>b__115_0(GillaSplashPool p) { }

	private void After(Vector3 at, PlayerRef from) { }

	private void Awake() { }

	private void Begin(byte s) { }

	private bool Believable(PlayerRef from, Vector3 at, ref float strength) { }

	public void Catch() { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private void Face(Vector3 at, float dt) { }

	public override void FixedUpdateNetwork() { }

	private static Vector3 Flat(Vector3 v) { }

	private Vector3 Floor(Vector3 p) { }

	private bool Following(GillaSplashPool p, out Vector3 at) { }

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

	private void RPC_Caught(RpcInfo info = null) { }

	protected static void RPC_Caught@Invoker3532389391(in RpcInvokeContext context) { }

	private void RPC_Splash(Vector3 at, float strength, NetworkBool loud, RpcInfo info = null) { }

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

