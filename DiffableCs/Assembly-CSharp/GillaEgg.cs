//Type is in global namespace

[NetworkBehaviourWeaved(1)]
public class GillaEgg : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaDynamite, bool> <>9__67_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Spawned>b__67_0(GillaDynamite d) { }

	}

	private const float BodyRound = null; //Field offset: 0x0
	private const float NotYouFor = null; //Field offset: 0x0
	private const float MonsterRound = null; //Field offset: 0x0
	private const float BrokeSlack = null; //Field offset: 0x0
	private const float BodyDown = null; //Field offset: 0x0
	private const float BrokeBudget = null; //Field offset: 0x0
	public GillaItem item; //Field offset: 0x68
	[Tooltip("How hard it has to hit something to break (m/s: a drop of about half a metre).")]
	public float breakSpeed; //Field offset: 0x70
	[Tooltip("How fast it has to be going to break on someone (m/s).")]
	public float hitsAt; //Field offset: 0x74
	[Tooltip("What's left: its shell's bits; the yolk on a floor; a splat up a wall.")]
	public GillaEggMess shards; //Field offset: 0x78
	[Tooltip("What's left: its shell's bits; the yolk on a floor; a splat up a wall.")]
	public GillaEggMess puddle; //Field offset: 0x80
	[Tooltip("What's left: its shell's bits; the yolk on a floor; a splat up a wall.")]
	public GillaEggMess splat; //Field offset: 0x88
	public AudioClip[] crackSounds; //Field offset: 0x90
	public AudioClip[] splatSounds; //Field offset: 0x98
	[Tooltip("How big the yolk is on someone (m).")]
	public float stain; //Field offset: 0xA0
	[DefaultForProperty("Broken", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Broken; //Field offset: 0xA4
	private bool broke; //Field offset: 0xA8
	private Vector3 lastAt; //Field offset: 0xAC
	private float letGoAt; //Field offset: 0xB8
	private int wasHand; //Field offset: 0xBC
	private readonly Holder holder; //Field offset: 0xC0

	[Networked]
	[NetworkedWeaved(0, 1)]
	private NetworkBool Broken
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	public GillaEgg() { }

	private void Awake() { }

	private void Break(Vector3 at, Vector3 normal, int player, GillaDummy dummy) { }

	private void Broke(Vector3 at, Vector3 normal, int player, GillaDummy dummy) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private NetworkBool get_Broken() { }

	private bool get_Live() { }

	private void Hide() { }

	private void Lay(Vector3 at, Vector3 normal, bool onSomeone) { }

	private void LooksForSomeone(Vector3 a, Vector3 b) { }

	private static bool Near(Vector3 a, Vector3 b, Vector3 top, float down, float round, out Vector3 at) { }

	private void OnCollisionEnter(Collision hit) { }

	[Rpc(7, 7, Key = 4118133620)]
	public void RPC_Broke(Vector3 at, Vector3 normal, int player, NetworkId dummy, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4118133620)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Broke@Invoker4118133620(in RpcInvokeContext context) { }

	private void set_Broken(NetworkBool value) { }

	public void Smash() { }

	public override void Spawned() { }

	private void Update() { }

}

