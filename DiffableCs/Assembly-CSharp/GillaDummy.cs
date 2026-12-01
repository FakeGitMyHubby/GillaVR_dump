//Type is in global namespace

public class GillaDummy : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GillaDummy, bool> <>9__103_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Allow>b__103_0(GillaDummy d) { }

	}

	private sealed class <>c__DisplayClass144_0
	{
		public ApePart part; //Field offset: 0x10
		public Along along; //Field offset: 0x14
		public GillaDummy <>4__this; //Field offset: 0x40

		public <>c__DisplayClass144_0() { }

		internal void <SawnThrough>b__1() { }

	}

	private sealed class <>c__DisplayClass144_1
	{
		public Dismemberment copy; //Field offset: 0x10
		public <>c__DisplayClass144_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass144_1() { }

		internal bool <SawnThrough>b__0() { }

	}

	private class Lying
	{
		public Vector3 at; //Field offset: 0x10
		public Vector3 poolAt; //Field offset: 0x1C
		public float since; //Field offset: 0x28
		public float poolFrom; //Field offset: 0x2C
		public float room; //Field offset: 0x30
		public int pool; //Field offset: 0x34
		public int pools; //Field offset: 0x38
		public bool spreading; //Field offset: 0x3C

		public Lying() { }

	}

	private enum Mode : int
	{
		Standing = null,
		Held = null,
		Eaten = null,
		Gone = null,
	}

	private struct Paw
	{
		public bool set; //Field offset: 0x0
		public bool stepping; //Field offset: 0x1
		public Vector3 at; //Field offset: 0x4
		public Vector3 from; //Field offset: 0x10
		public Quaternion rot; //Field offset: 0x1C
		public Quaternion fromRot; //Field offset: 0x2C
		public float t; //Field offset: 0x3C
		public float length; //Field offset: 0x40
		public float lift; //Field offset: 0x44

	}

	private struct Touch
	{
		public Vector3 at; //Field offset: 0x0
		public Vector3 vel; //Field offset: 0xC
		public bool mine; //Field offset: 0x18

	}

	public static readonly List<GillaDummy> All; //Field offset: 0x0
	private static int offline; //Field offset: 0x8
	private static readonly Color[] Furs; //Field offset: 0x10
	private static readonly List<Touch> touches; //Field offset: 0x18
	private static readonly Dictionary<Transform, Vector3> handWas; //Field offset: 0x20
	private static int touchesFrame; //Field offset: 0x28
	private static readonly Quaternion BodyLine; //Field offset: 0x2C
	public Transform head; //Field offset: 0x68
	public Transform leftHand; //Field offset: 0x70
	public Transform rightHand; //Field offset: 0x78
	public Dismemberment tearing; //Field offset: 0x80
	public ApeColor colour; //Field offset: 0x88
	public float eyeHeight; //Field offset: 0x90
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
	private Quaternion standFacing; //Field offset: 0xCC
	private float phase; //Field offset: 0xDC
	private bool paintPending; //Field offset: 0xE0
	private Vector3 lurch; //Field offset: 0xE4
	private Vector3 lurchVel; //Field offset: 0xF0
	private Vector3 vel; //Field offset: 0xFC
	private float yawVel; //Field offset: 0x108
	private Vector3 predict; //Field offset: 0x10C
	private Vector3 shown; //Field offset: 0x118
	private Vector3 shownVel; //Field offset: 0x124
	private Vector3 headAt; //Field offset: 0x130
	private Vector3 headSmooth; //Field offset: 0x13C
	private bool shownSet; //Field offset: 0x148
	private float stanceH; //Field offset: 0x14C
	private float reach; //Field offset: 0x150
	private Vector3 shoulderL; //Field offset: 0x154
	private Vector3 shoulderR; //Field offset: 0x160
	private float palmUp; //Field offset: 0x16C
	private Quaternion palmDownL; //Field offset: 0x170
	private Quaternion palmDownR; //Field offset: 0x180
	private Paw pawL; //Field offset: 0x190
	private Paw pawR; //Field offset: 0x1D8
	private bool allowed; //Field offset: 0x220
	private bool refused; //Field offset: 0x221
	private float ownerAskedAt; //Field offset: 0x224
	private PlayerRef lastBy; //Field offset: 0x228
	private float lastByAt; //Field offset: 0x22C
	private bool blown; //Field offset: 0x230
	private bool floored; //Field offset: 0x231
	private bool landed; //Field offset: 0x232
	private Vector3 floorEyes; //Field offset: 0x234
	private Vector3 floorEyesVel; //Field offset: 0x240
	private ApeAvatarDriver driver; //Field offset: 0x250
	private Vector3 pickFront; //Field offset: 0x258
	private bool pickFrontSet; //Field offset: 0x264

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

	private void <CrushedHere>b__141_0() { }

	private static void AddTouch(Transform hand, bool mine, float dt) { }

	private void Allow(PlayerRef by, int most) { }

	private void Awake() { }

	public void Bitten() { }

	public static void BittenBy(MonsterBrain brain, bool arm) { }

	private void BittenOff() { }

	public void Blasted(Vector3 velocity, byte torn, bool apart = null) { }

	private void Blown(Vector3 velocity, byte torn, bool apart, byte seed) { }

	private void Brace(Vector3 shoulder, float side, Quaternion rot, float floor, out Vector3 at, out Quaternion handRot) { }

	private void By(RpcInfo info) { }

	private void Contact(Touch touch, ref Vector3 p, ref Vector3 v, ref float spin, bool weighs) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	public void Crush(GoreSection section, Vector3 point, Vector3 way) { }

	private void CrushedHere(GoreSection section, Vector3 point, Vector3 way) { }

	public void CutByDoor(Vector3 normal, float off, byte door) { }

	private void Die(Vector3 velocity, bool quiet = null) { }

	private void DoorCutHere(byte seed, Vector3 normal, float off, byte door) { }

	public void Eaten(MonsterBrain brain) { }

	private void EatenBy(MonsterBrain brain) { }

	private static Quaternion Flat(Quaternion q) { }

	private void Floored(Vector3 eyes, Vector3 face, float up, MonsterPickKill pick) { }

	private static Vector3 FloorUnder(Vector3 from) { }

	public float FromBody(Vector3 at, out Vector3 onPole) { }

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

	private static void Grip(Vector3 on, Vector3 way, Vector3 shoulder, bool left, out Vector3 at, out Quaternion rot) { }

	private static bool Ground(Vector3 p, out float floor) { }

	private void Hang(Vector3 eyes, Quaternion facing) { }

	public bool HeldBy(PlayerRef who, bool right) { }

	private bool Hold() { }

	private bool InJaws() { }

	public static GillaDummy InJawsOf(MonsterBrain brain) { }

	public bool IsTorn(ApePart part) { }

	private void Judge() { }

	private void LateUpdate() { }

	private void MeasureStance() { }

	public static GillaDummy Nearest(Vector3 at, float reach, out float away) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPartTorn(ApePart part, GameObject piece) { }

	private void OnPick(Vector3 eyes, Vector3 face, MonsterPickKill pick, out Vector3 at, out Quaternion rot, out Vector3 l, out Quaternion lRot, out Vector3 r, out Quaternion rRot) { }

	private void Paint(Color c) { }

	public bool PartNear(Vector3 hand, float reach, out ApePart part, out float away) { }

	private void Predict(float dt) { }

	public void Punch(GoreSection section, Vector3 point) { }

	private void Punched(GoreSection section, Vector3 point, bool counts) { }

	public void Release(Vector3 at, Vector3 velocity) { }

	private void Released(Vector3 at, Vector3 velocity) { }

	public override void Render() { }

	public void Rip(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft) { }

	private void Ripped(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft) { }

	public void RPC_Bitten(RpcInfo info = null) { }

	protected static void RPC_Bitten@Invoker58286012(in RpcInvokeContext context) { }

	public void RPC_Blasted(Vector3 velocity, byte torn, NetworkBool apart, byte seed, RpcInfo info = null) { }

	protected static void RPC_Blasted@Invoker2153976918(in RpcInvokeContext context) { }

	public void RPC_Crushed(byte section, Vector3 point, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_Crushed@Invoker2961425849(in RpcInvokeContext context) { }

	public void RPC_DoorCut(byte seed, Vector3 normal, float off, byte door, RpcInfo info = null) { }

	protected static void RPC_DoorCut@Invoker726025702(in RpcInvokeContext context) { }

	public void RPC_Eaten(NetworkId monster, RpcInfo info = null) { }

	protected static void RPC_Eaten@Invoker524838844(in RpcInvokeContext context) { }

	public void RPC_Grab(PlayerRef by, NetworkBool right, Vector3 eyesFromHand, RpcInfo info = null) { }

	protected static void RPC_Grab@Invoker847740543(in RpcInvokeContext context) { }

	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = null) { }

	protected static void RPC_Punch@Invoker3835533800(in RpcInvokeContext context) { }

	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = null) { }

	protected static void RPC_Release@Invoker4260040627(in RpcInvokeContext context) { }

	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	protected static void RPC_Rip@Invoker3089612098(in RpcInvokeContext context) { }

	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = null) { }

	protected static void RPC_SawBite@Invoker4161124152(in RpcInvokeContext context) { }

	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = null) { }

	protected static void RPC_SawThrough@Invoker3153123177(in RpcInvokeContext context) { }

	public void RPC_Shove(Vector3 velocity, RpcInfo info = null) { }

	protected static void RPC_Shove@Invoker1731803014(in RpcInvokeContext context) { }

	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = null) { }

	protected static void RPC_Stab@Invoker1715877582(in RpcInvokeContext context) { }

	public void RPC_Tear(byte part, RpcInfo info = null) { }

	protected static void RPC_Tear@Invoker485164785(in RpcInvokeContext context) { }

	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = null) { }

	protected static void RPC_Wound@Invoker2797674477(in RpcInvokeContext context) { }

	public void SawBite(GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half) { }

	private void SawBitten(GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed) { }

	private void SawnThrough(GoreSection section, Along along) { }

	public void SawThrough(GoreSection section, Along along) { }

	private void set_Rgb(int value) { }

	public void Shove(Vector3 velocity) { }

	private void Shoved(Vector3 velocity) { }

	private void Simulate(float dt) { }

	public override void Spawned() { }

	public void Stab(GoreSection section, Vector3 point, float radius, byte does) { }

	private void Stabbed(GoreSection section, Vector3 point, float radius, byte does) { }

	private void Stance() { }

	private void Start() { }

	private void StepPaw(ref Paw paw, float side, Vector3 at, Quaternion facing, Vector3 shoulder, bool air, bool otherStepping, float dt) { }

	public void Tear(ApePart part) { }

	private void Torn(ApePart part) { }

	private static List<Touch> Touches() { }

	public void Wound(GoreSection section, Vector3 point) { }

}

