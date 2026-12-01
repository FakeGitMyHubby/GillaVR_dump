//Type is in global namespace

public class GillaSandboxProp : NetworkBehaviour
{
	public static readonly List<GillaSandboxProp> All; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	public string kind; //Field offset: 0x70
	public bool breaks; //Field offset: 0x78
	public bool explodes; //Field offset: 0x79
	public GillaBlast blast; //Field offset: 0x80
	public int wounds; //Field offset: 0x88
	public float shove; //Field offset: 0x8C
	public AudioClip[] hitSounds; //Field offset: 0x90
	public AudioClip[] breakSounds; //Field offset: 0x98
	private NetworkBool _Extra; //Field offset: 0xA0
	private PlayerRef _Spawner; //Field offset: 0xA4
	private Renderer[] renderers; //Field offset: 0xA8
	private Vector3 middle; //Field offset: 0xB0
	private Vector3 size; //Field offset: 0xBC
	private float reach; //Field offset: 0xC8
	private Vector3 lastAt; //Field offset: 0xCC
	private Vector3 velocity; //Field offset: 0xD8
	private bool lastSet; //Field offset: 0xE4
	private bool broken; //Field offset: 0xE5
	private bool extraHere; //Field offset: 0xE6
	private float chainAt; //Field offset: 0xE8
	private float stillSince; //Field offset: 0xEC
	private float nextLeftCheck; //Field offset: 0xF0
	private readonly Dictionary<GillaDummy, float> lastHit; //Field offset: 0xF8

	public bool Broken
	{
		 get { } //Length: 144
	}

	public NetworkBool Extra
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool IsExtra
	{
		 get { } //Length: 52
	}

	public bool Live
	{
		 get { } //Length: 228
	}

	public Vector3 Middle
	{
		 get { } //Length: 44
	}

	public PlayerRef Spawner
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaSandboxProp() { }

	public GillaSandboxProp() { }

	private void Awake() { }

	private void BlewHere(Vector3 at) { }

	private void Blow(Vector3 at) { }

	private void Break(Vector3 at, Vector3 way) { }

	public static void ChainFrom(Vector3 at) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public void Crushed() { }

	public bool get_Broken() { }

	public NetworkBool get_Extra() { }

	public bool get_IsExtra() { }

	public bool get_Live() { }

	public Vector3 get_Middle() { }

	public PlayerRef get_Spawner() { }

	private void Gone() { }

	private void Hide() { }

	private void Hit(GillaDummy d, Vector3 c, Vector3 onPole, float speed) { }

	public void MarkExtraHere() { }

	private void OnCollisionEnter(Collision hit) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Remove() { }

	private void RPC_Blew(Vector3 at, RpcInfo info = null) { }

	protected static void RPC_Blew@Invoker472895011(in RpcInvokeContext context) { }

	private void RPC_Broke(Vector3 at, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_Broke@Invoker3457183847(in RpcInvokeContext context) { }

	private void RPC_Shredded(RpcInfo info = null) { }

	protected static void RPC_Shredded@Invoker2847993819(in RpcInvokeContext context) { }

	public void set_Extra(NetworkBool value) { }

	public void set_Spawner(PlayerRef value) { }

	private void Shatter(Vector3 at, Vector3 way) { }

	public void Shred() { }

	private void ShreddedHere() { }

	private bool SpawnerLeft() { }

	private void Update() { }

}

