//Type is in global namespace

[DefaultExecutionOrder(86)]
[NetworkBehaviourWeaved(1)]
public class GillaDummy : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_0
	{
		public ApePart part; //Field offset: 0x10
		public Along along; //Field offset: 0x14
		public GillaDummy <>4__this; //Field offset: 0x40

		public <>c__DisplayClass77_0() { }

		internal void <SawnThrough>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass77_1
	{
		public Dismemberment copy; //Field offset: 0x10
		public <>c__DisplayClass77_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass77_1() { }

		internal bool <SawnThrough>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <Unignore>d__223 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public float after; //Field offset: 0x20
		public Collider box; //Field offset: 0x28
		public Collider[] frame; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Unignore>d__223(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private enum Mode : int
	{
		Standing = null,
		Held = null,
		Eaten = null,
		Gone = null,
	}

	private const int Solid = null; //Field offset: 0x0
	private const float GoneAfter = null; //Field offset: 0x0
	private const float ThrownDies = null; //Field offset: 0x0
	private const float EyesOverHand = null; //Field offset: 0x0
	private const int FirstBody = null; //Field offset: 0x0
	public static readonly List<GillaDummy> All; //Field offset: 0x0
	private static int offline; //Field offset: 0x8
	private static readonly Color[] Furs; //Field offset: 0x10
	[Tooltip("Where its eyes are and its hands: what its ape is laid on (ApeAvatarDriver).")]
	public Transform head; //Field offset: 0x68
	[Tooltip("Where its eyes are and its hands: what its ape is laid on (ApeAvatarDriver).")]
	public Transform leftHand; //Field offset: 0x70
	[Tooltip("Where its eyes are and its hands: what its ape is laid on (ApeAvatarDriver).")]
	public Transform rightHand; //Field offset: 0x78
	public Dismemberment tearing; //Field offset: 0x80
	public ApeColor colour; //Field offset: 0x88
	[Tooltip("Its eyes over the floor, stood (m).")]
	public float eyeHeight; //Field offset: 0x90
	[DefaultForProperty("Rgb", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _Rgb; //Field offset: 0x94
	private Mode mode; //Field offset: 0x98
	private PlayerRef holder; //Field offset: 0x9C
	private Vector3 heldEyes; //Field offset: 0xA0
	private bool holderRight; //Field offset: 0xAC
	private MonsterBrain eater; //Field offset: 0xB0
	private float eatenAt; //Field offset: 0xB8
	private float biteAt; //Field offset: 0xBC
	private float goneAt; //Field offset: 0xC0
	private int hits; //Field offset: 0xC4
	private int offlineBody; //Field offset: 0xC8
	private Vector3 standAt; //Field offset: 0xCC
	private Quaternion standFacing; //Field offset: 0xD8
	private float phase; //Field offset: 0xE8
	private bool paintPending; //Field offset: 0xEC
	private bool blown; //Field offset: 0xED

	public bool Alive
	{
		 get { } //Length: 36
	}

	public int BodyId
	{
		 get { } //Length: 236
	}

	public int Hits
	{
		 get { } //Length: 8
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	public Vector3 Middle
	{
		 get { } //Length: 348
	}

	public bool Mine
	{
		 get { } //Length: 64
	}

	[Networked]
	[NetworkedWeaved(0, 1)]
	private int Rgb
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Standing
	{
		 get { } //Length: 16
	}

	private static GillaDummy() { }

	public GillaDummy() { }

	private void Awake() { }

	public static void BittenBy(MonsterBrain brain, bool arm) { }

	public void Blasted(Vector3 velocity, byte torn, bool apart = null) { }

	private void Blown(Vector3 velocity, byte torn, bool apart, byte seed) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public void CutByDoor(Vector3 normal, float off, byte door) { }

	private void Die(Vector3 velocity, bool quiet = null) { }

	private void DoorCutHere(byte seed, Vector3 normal, float off, byte door) { }

	public void Eaten(MonsterBrain brain) { }

	private void EatenBy(MonsterBrain brain) { }

	private static Vector3 FloorUnder(Vector3 from) { }

	public bool get_Alive() { }

	public int get_BodyId() { }

	public int get_Hits() { }

	private bool get_Live() { }

	public Vector3 get_Middle() { }

	public bool get_Mine() { }

	private int get_Rgb() { }

	public bool get_Standing() { }

	public void Grab(PlayerRef by, bool right, Vector3 eyesFromHand) { }

	private void Grabbed(PlayerRef by, bool right, Vector3 eyesFromHand) { }

	private void Hang(Vector3 eyes, Quaternion facing) { }

	public bool HeldBy(PlayerRef who, bool right) { }

	private bool Hold() { }

	private bool InJaws() { }

	public bool IsTorn(ApePart part) { }

	private void LateUpdate() { }

	public static GillaDummy Nearest(Vector3 at, float reach, out float away) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Paint(Color c) { }

	public bool PartNear(Vector3 hand, float reach, out ApePart part, out float away) { }

	public void Punch(GoreSection section, Vector3 point) { }

	private void Punched(GoreSection section, Vector3 point, bool counts) { }

	public void Release(Vector3 at, Vector3 velocity) { }

	private void Released(Vector3 at, Vector3 velocity) { }

	public void Rip(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft) { }

	private void Ripped(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft) { }

	[Rpc(7, 7, Key = 2153976918)]
	public void RPC_Blasted(Vector3 velocity, byte torn, NetworkBool apart, byte seed, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2153976918)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Blasted@Invoker2153976918(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 726025702)]
	public void RPC_DoorCut(byte seed, Vector3 normal, float off, byte door, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(726025702)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_DoorCut@Invoker726025702(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 524838844)]
	public void RPC_Eaten(NetworkId monster, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(524838844)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Eaten@Invoker524838844(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 847740543)]
	public void RPC_Grab(PlayerRef by, NetworkBool right, Vector3 eyesFromHand, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(847740543)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Grab@Invoker847740543(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3835533800)]
	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3835533800)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Punch@Invoker3835533800(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 4260040627)]
	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4260040627)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Release@Invoker4260040627(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3089612098)]
	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3089612098)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Rip@Invoker3089612098(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 4161124152)]
	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4161124152)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawBite@Invoker4161124152(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3153123177)]
	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3153123177)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawThrough@Invoker3153123177(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 1715877582)]
	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1715877582)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Stab@Invoker1715877582(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 485164785)]
	public void RPC_Tear(byte part, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(485164785)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Tear@Invoker485164785(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2797674477)]
	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2797674477)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Wound@Invoker2797674477(in RpcInvokeContext context) { }

	public void SawBite(GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half) { }

	private void SawBitten(GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed) { }

	private void SawnThrough(GoreSection section, Along along) { }

	public void SawThrough(GoreSection section, Along along) { }

	private void set_Rgb(int value) { }

	public override void Spawned() { }

	public void Stab(GoreSection section, Vector3 point, float radius, byte does) { }

	private void Stabbed(GoreSection section, Vector3 point, float radius, byte does) { }

	private void Stand() { }

	private void Start() { }

	public void Tear(ApePart part) { }

	private void Torn(ApePart part) { }

	public void Wound(GoreSection section, Vector3 point) { }

}

