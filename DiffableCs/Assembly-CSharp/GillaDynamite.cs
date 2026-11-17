//Type is in global namespace

[NetworkBehaviourWeaved(3)]
public class GillaDynamite : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		public GillaDummy <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Vector3 velocity; //Field offset: 0x1C
		public int id; //Field offset: 0x28
		public byte seed; //Field offset: 0x2C

		public <>c__DisplayClass87_0() { }

		internal void <Blown>b__0() { }

		internal void <Blown>b__1() { }

		internal void <Blown>b__2() { }

	}

	private const float ChainFor = null; //Field offset: 0x0
	private const float ChainSlack = null; //Field offset: 0x0
	private const float BurntShare = null; //Field offset: 0x0
	private const float OffBy = null; //Field offset: 0x0
	private const int MostEach = null; //Field offset: 0x0
	private const float BudEvery = null; //Field offset: 0x0
	public static readonly List<GillaDynamite> All; //Field offset: 0x0
	private static readonly int BudAge; //Field offset: 0x8
	private static readonly int BudTurn; //Field offset: 0xC
	public static readonly Bounds NoBlast; //Field offset: 0x10
	public GillaItem item; //Field offset: 0x68
	[Tooltip("Seconds from lighting to the bang.")]
	public float fuseSeconds; //Field offset: 0x70
	[Tooltip("The wick, its pivot at its root on the stick: it sinks into the stick as it burns, root to tip.")]
	public Transform fuse; //Field offset: 0x78
	[Tooltip("The burning end: at the wick's tip when it's lit, sinking with it to the stick when it goes off.")]
	public Transform spark; //Field offset: 0x80
	[Tooltip("What's on while it burns (on Spark): the bud of fire and its thread of smoke.")]
	public ParticleSystem[] burning; //Field offset: 0x88
	[Tooltip("Small bursts of the explosion's own cubes, on Spark: the fire, while it burns.")]
	public MeshRenderer[] buds; //Field offset: 0x90
	[Tooltip("The fuse's hiss, looped while it burns (on Spark).")]
	public AudioSource hiss; //Field offset: 0x98
	[Tooltip("The fuse catching.")]
	public AudioClip lightSound; //Field offset: 0xA0
	[Tooltip("The explosion: made where it goes off, on every headset.")]
	public GillaBlast blast; //Field offset: 0xA8
	[Tooltip("Another stick going off this near sets this one off too, lit or not (m): nothing solid between them.")]
	public float chainRadius; //Field offset: 0xB0
	[DefaultForProperty("Lit", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Lit; //Field offset: 0xB4
	[DefaultForProperty("Burn", 1, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Burn; //Field offset: 0xB8
	[DefaultForProperty("Blown", 2, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Blown; //Field offset: 0xBC
	private MaterialPropertyBlock budBlock; //Field offset: 0xC0
	private float[] budWas; //Field offset: 0xC8
	private bool litHere; //Field offset: 0xD0
	private bool blownHere; //Field offset: 0xD1
	private bool wentOff; //Field offset: 0xD2
	private bool shownLit; //Field offset: 0xD3
	private bool shownBlown; //Field offset: 0xD4
	private float burnHere; //Field offset: 0xD8
	private float lightWaits; //Field offset: 0xDC
	private float buzzAt; //Field offset: 0xE0
	private float chainAt; //Field offset: 0xE4
	private readonly Holder holder; //Field offset: 0xE8
	private float litSince; //Field offset: 0xF0
	private float blastNearAt; //Field offset: 0xF4
	private readonly bool[] was; //Field offset: 0xF8
	private Vector3 fuseAt; //Field offset: 0x100
	private Vector3 tipAt; //Field offset: 0x10C
	private Vector3 rootAt; //Field offset: 0x118
	private float hissVolume; //Field offset: 0x124

	[Networked]
	[NetworkedWeaved(2, 1)]
	private NetworkBool Blown
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(1, 1)]
	private float Burn
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float Burnt
	{
		 get { } //Length: 40
	}

	public bool IsBlown
	{
		 get { } //Length: 76
	}

	public bool IsLit
	{
		 get { } //Length: 80
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private NetworkBool Lit
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	private Vector3 Where
	{
		 get { } //Length: 136
	}

	private static GillaDynamite() { }

	public GillaDynamite() { }

	private void Awake() { }

	private static bool Button(int hand) { }

	public static void ChainFrom(Vector3 at) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public override void FixedUpdateNetwork() { }

	private NetworkBool get_Blown() { }

	private float get_Burn() { }

	public float get_Burnt() { }

	public bool get_IsBlown() { }

	public bool get_IsLit() { }

	private NetworkBool get_Lit() { }

	private bool get_Live() { }

	private Vector3 get_Where() { }

	private void GoOff(Vector3 at) { }

	public static bool InHand(int hand) { }

	public static bool InSpawn(Vector3 at) { }

	private void Light() { }

	public void LightForTest() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[Rpc(1, 7, Key = 1421761683)]
	public void RPC_GoOff(Vector3 at, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1421761683)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_GoOff@Invoker1421761683(in RpcInvokeContext context) { }

	private void SayNotHere(string line) { }

	private void set_Blown(NetworkBool value) { }

	private void set_Burn(float value) { }

	private void set_Lit(NetworkBool value) { }

	private void Show() { }

	private void ShowBuds(bool on) { }

	public override void Spawned() { }

	private void Update() { }

	private bool WentOffThere(Vector3 at, PlayerRef from) { }

}

