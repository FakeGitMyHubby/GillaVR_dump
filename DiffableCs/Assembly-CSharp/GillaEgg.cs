//Type is in global namespace

public class GillaEgg : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaDynamite, bool> <>9__66_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Spawned>b__66_0(GillaDynamite d) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaEgg, bool> <>9__28_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Spawned>b__28_0(GillaEgg e) { }

	}

	public static readonly List<GillaEgg> All; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	public float breakSpeed; //Field offset: 0x70
	public float hitsAt; //Field offset: 0x74
	public GillaEggMess shards; //Field offset: 0x78
	public GillaEggMess puddle; //Field offset: 0x80
	public GillaEggMess splat; //Field offset: 0x88
	public AudioClip[] crackSounds; //Field offset: 0x90
	public AudioClip[] splatSounds; //Field offset: 0x98
	public float stain; //Field offset: 0xA0
	private NetworkBool _Broken; //Field offset: 0xA4
	private bool broke; //Field offset: 0xA8
	private Vector3 lastAt; //Field offset: 0xAC
	private float letGoAt; //Field offset: 0xB8
	private int wasHand; //Field offset: 0xBC
	private readonly Holder holder; //Field offset: 0xC0

	private NetworkBool Broken
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	private static GillaEgg() { }

	public GillaEgg() { }

	private void Awake() { }

	private void Break(Vector3 at, Vector3 normal, int player, GillaDummy dummy) { }

	private void Broke(Vector3 at, Vector3 normal, int player, GillaDummy dummy) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private NetworkBool get_Broken() { }

	private bool get_Live() { }

	private void Hide() { }

	private void Lay(Vector3 at, Vector3 normal, bool onSomeone) { }

	private void LooksForSomeone(Vector3 a, Vector3 b) { }

	private static bool Near(Vector3 a, Vector3 b, Vector3 top, float down, float round, out Vector3 at) { }

	private void OnCollisionEnter(Collision hit) { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void RPC_Broke(Vector3 at, Vector3 normal, int player, NetworkId dummy, RpcInfo info = null) { }

	protected static void RPC_Broke@Invoker4118133620(in RpcInvokeContext context) { }

	private void set_Broken(NetworkBool value) { }

	public void Smash() { }

	public override void Spawned() { }

	private void Update() { }

}

