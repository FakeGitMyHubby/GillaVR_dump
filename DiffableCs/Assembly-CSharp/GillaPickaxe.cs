//Type is in global namespace

public class GillaPickaxe : NetworkBehaviour
{
	private sealed class <>c__DisplayClass231_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass231_0() { }

		internal bool <NearWhatItsIn>b__0(NetworkApe x) { }

	}

	private sealed class <>c__DisplayClass253_0
	{
		public Landed l; //Field offset: 0x10

		public <>c__DisplayClass253_0() { }

		internal bool <FacingAt>b__0(NetworkApe x) { }

	}

	private sealed class <>c__DisplayClass262_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass262_0() { }

		internal bool <Scratch>b__0(NetworkApe x) { }

	}

	private sealed class <>c__DisplayClass267_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass267_0() { }

		internal bool <Hold>b__0(NetworkApe a) { }

	}

	private sealed class <>c__DisplayClass284_0
	{
		public Vector3 hole; //Field offset: 0x10
		public Dismemberment keepOff; //Field offset: 0x20

		public <>c__DisplayClass284_0() { }

		internal void <Bled>b__0() { }

	}

	private enum Into : byte
	{
		Nothing = null,
		Player = null,
		Dummy = null,
		Body = null,
		Monster = null,
	}

	private struct Landed
	{
		public Into into; //Field offset: 0x0
		public int id; //Field offset: 0x4
		public NetworkId thing; //Field offset: 0x8
		public GoreSection section; //Field offset: 0xC
		public Vector3 point; //Field offset: 0x10

	}

	private struct Skin
	{
		public Into into; //Field offset: 0x0
		public int id; //Field offset: 0x4
		public NetworkId thing; //Field offset: 0x8
		public GoreSection section; //Field offset: 0xC
		public Vector3 world; //Field offset: 0x10
		public Vector3 body; //Field offset: 0x1C
		public Vector3 normal; //Field offset: 0x28
		public float inside; //Field offset: 0x34
		public GillaWounds wounds; //Field offset: 0x38
		public GillaCorpse corpse; //Field offset: 0x40

	}

	public class Watch
	{
		private int lastMaster; //Field offset: 0x10
		private int lastMonster; //Field offset: 0x14
		private int strikes; //Field offset: 0x18

		public Watch() { }

		public bool Hunt(int master, int firstMonster, int players) { }

		public void Panel() { }

	}

	private static readonly int TipId; //Field offset: 0x0
	private static readonly int EdgeId; //Field offset: 0x4
	private static readonly int DryId; //Field offset: 0x8
	private static GillaGoreAssets gore; //Field offset: 0x10
	private static ParticleSystem sparks; //Field offset: 0x18
	private static ParticleSystem flash; //Field offset: 0x20
	private static readonly List<Collider> found; //Field offset: 0x28
	private static readonly Dictionary<NetworkApe, ValueTuple<Vector3, float, Vector3>> heads; //Field offset: 0x30
	private static readonly List<NetworkApe> headsGone; //Field offset: 0x38
	private float wantedMost; //Field offset: 0x68
	private float pried; //Field offset: 0x6C
	private float pryAt; //Field offset: 0x70
	private int pries; //Field offset: 0x74
	private Quaternion pryWas; //Field offset: 0x78
	private Vector3 leverWas; //Field offset: 0x88
	private bool pryKnown; //Field offset: 0x94
	private bool killed; //Field offset: 0x95
	private bool holdTried; //Field offset: 0x96
	private NetworkApe heldOnIt; //Field offset: 0x98
	private float heldOnSince; //Field offset: 0xA0
	private Vector3 letGoGoing; //Field offset: 0xA4
	private readonly List<ValueTuple<int, float>> lately; //Field offset: 0xB0
	private MonsterAvatar wearer; //Field offset: 0xB8
	private int onAnArm; //Field offset: 0xC0
	public GillaItem item; //Field offset: 0xC8
	public Vector3 spikeTip; //Field offset: 0xD0
	public Vector3 spikeBase; //Field offset: 0xDC
	public Vector3 edgeTip; //Field offset: 0xE8
	public Vector3 edgeBase; //Field offset: 0xF4
	public Vector3 balance; //Field offset: 0x100
	public Renderer wet; //Field offset: 0x110
	public float inLine; //Field offset: 0x118
	public float pushSpeed; //Field offset: 0x11C
	public float hardSpeed; //Field offset: 0x120
	public float knockSpeed; //Field offset: 0x124
	public float stabSpeed; //Field offset: 0x128
	public float glassSpeed; //Field offset: 0x12C
	public int miningDamage; //Field offset: 0x130
	public float reach; //Field offset: 0x134
	public Vector2 firstIn; //Field offset: 0x138
	public float chiselIn; //Field offset: 0x140
	public float countsAt; //Field offset: 0x144
	public float skullStops; //Field offset: 0x148
	public float holeRadius; //Field offset: 0x14C
	public float chiselRadius; //Field offset: 0x150
	public float outAgain; //Field offset: 0x154
	public float knockAgain; //Field offset: 0x158
	public float pushRate; //Field offset: 0x15C
	public float pullRate; //Field offset: 0x160
	public float leverMost; //Field offset: 0x164
	public float bodyLeverMost; //Field offset: 0x168
	public float yanksAt; //Field offset: 0x16C
	public float bodyYanksAt; //Field offset: 0x170
	public float monsterHarm; //Field offset: 0x174
	public float monsterHeadHarm; //Field offset: 0x178
	public bool fierce; //Field offset: 0x17C
	public float fierceKillsAt; //Field offset: 0x180
	public float fling; //Field offset: 0x184
	public float flingMost; //Field offset: 0x188
	public AudioClip[] stabSounds; //Field offset: 0x190
	public AudioClip[] skullSounds; //Field offset: 0x198
	public AudioClip[] slideSounds; //Field offset: 0x1A0
	public AudioClip[] pullSounds; //Field offset: 0x1A8
	public AudioClip[] stoneSounds; //Field offset: 0x1B0
	public AudioClip[] metalSounds; //Field offset: 0x1B8
	public float loudness; //Field offset: 0x1C0
	private float _Depth; //Field offset: 0x1C4
	private Vector3 _PullTo; //Field offset: 0x1C8
	private NetworkBool _Pulling; //Field offset: 0x1D4
	private Into into; //Field offset: 0x1D8
	private int end; //Field offset: 0x1DC
	private int targetId; //Field offset: 0x1E0
	private int bodyId; //Field offset: 0x1E4
	private GoreSection section; //Field offset: 0x1E8
	private Vector3 point; //Field offset: 0x1EC
	private Transform on; //Field offset: 0x1F8
	private Vector3 onLocal; //Field offset: 0x200
	private Vector3 axisOn; //Field offset: 0x20C
	private Quaternion turnOn; //Field offset: 0x218
	private float depth; //Field offset: 0x228
	private float mostIn; //Field offset: 0x22C
	private float stuckAt; //Field offset: 0x230
	private float slidWas; //Field offset: 0x234
	private float slideAt; //Field offset: 0x238
	private float hiddenSince; //Field offset: 0x23C
	private float hardIn; //Field offset: 0x240
	private bool harmed; //Field offset: 0x244
	private bool through; //Field offset: 0x245
	private readonly Holder holder; //Field offset: 0x248
	private NetworkApe ape; //Field offset: 0x250
	private Dismemberment copy; //Field offset: 0x258
	private GillaDummy dummy; //Field offset: 0x260
	private MonsterBrain monster; //Field offset: 0x268
	private Rigidbody pulls; //Field offset: 0x270
	private Vector3 pullTo; //Field offset: 0x278
	private readonly Vector3[] was; //Field offset: 0x288
	private readonly Vector3[] swung; //Field offset: 0x290
	private readonly float[] swungAt; //Field offset: 0x298
	private readonly float[] wetTo; //Field offset: 0x2A0
	private float againAt; //Field offset: 0x2A8
	private float clangAt; //Field offset: 0x2AC
	private float comeFor; //Field offset: 0x2B0
	private Vector3 comeFrom; //Field offset: 0x2B4
	private Quaternion comeTurn; //Field offset: 0x2C0
	private int heldWas; //Field offset: 0x2D0
	private float wetAt; //Field offset: 0x2D4
	private float wetSaid; //Field offset: 0x2D8
	private bool wetChanged; //Field offset: 0x2DC
	private Vector3 tipOnMesh; //Field offset: 0x2E0
	private Vector3 edgeOnMesh; //Field offset: 0x2EC
	private float perMesh; //Field offset: 0x2F8
	private MaterialPropertyBlock props; //Field offset: 0x300
	private Vector3 handWas; //Field offset: 0x308
	private Vector3 handGoing; //Field offset: 0x314
	private readonly bool[] scraping; //Field offset: 0x320
	private readonly Skin[] scrapedFrom; //Field offset: 0x328
	private float depthGoneSince; //Field offset: 0x330

	private float Depth
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaGoreAssets Gore
	{
		 get { } //Length: 316
	}

	public static PlayerRef HeldOnYours
	{
		 get { } //Length: 412
	}

	public bool HoldsSomeone
	{
		 get { } //Length: 96
	}

	private Vector3 HoleOn
	{
		 get { } //Length: 120
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	private bool OnAnArm
	{
		 get { } //Length: 116
	}

	public int PriesSoFar
	{
		 get { } //Length: 8
	}

	private NetworkBool Pulling
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 PullTo
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private static Material Spray
	{
		 get { } //Length: 404
	}

	public bool StuckIn
	{
		 get { } //Length: 16
	}

	private static GillaPickaxe() { }

	public GillaPickaxe() { }

	private Vector3 Along(int e) { }

	private void Awake() { }

	private Vector3 Base(int e) { }

	private float Blade(int e) { }

	private void Bled() { }

	private void BloodAt(Vector3 at, Vector3 way, float seconds, int burst, int beats, bool first) { }

	private void Blowout(Vector3 at, Vector3 way) { }

	private void Blows(Vector3 at, Vector3 way) { }

	private void BodyChunk() { }

	private void Bounce(Vector3 skin) { }

	private bool BurstsThem() { }

	private void Buzz(float strength, float seconds) { }

	private bool ByIt(Vector3 at) { }

	private void CameFrom(float dt) { }

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard) { }

	private bool Clangs(Vector3 from, Vector3 to, float speed) { }

	private bool Clear(Vector3 at) { }

	private bool ComesOnto(int e, Vector3 tip, Vector3 going) { }

	private void ComesOut(bool yanked) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	public override void CopyStateToBackingFields() { }

	private void Drips() { }

	private bool FacingAt(Landed l, Vector3 at, out Vector3 normal) { }

	private bool Fiercely(float wanted, Vector3 went, Vector3 wants, Quaternion handTurn, float most) { }

	private void FixedUpdate() { }

	private void Flung(int id, Vector3 velocity) { }

	private bool FromHolder(RpcInfo info, bool scratch = null) { }

	private float get_Depth() { }

	private static GillaGoreAssets get_Gore() { }

	public static PlayerRef get_HeldOnYours() { }

	public bool get_HoldsSomeone() { }

	private Vector3 get_HoleOn() { }

	private bool get_Live() { }

	private bool get_OnAnArm() { }

	public int get_PriesSoFar() { }

	private NetworkBool get_Pulling() { }

	private Vector3 get_PullTo() { }

	private static Material get_Spray() { }

	public bool get_StuckIn() { }

	private void GoesThrough() { }

	private void GoneIn(Vector3 hole, float hard) { }

	private Transform Grip() { }

	private void Harms() { }

	private void HarmsFierce() { }

	private static Vector3 HeadGoing(NetworkApe a) { }

	private bool Held(Vector3 hole, float dt) { }

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private bool Hold(Into kind, int id, NetworkId thing, GoreSection s, Vector3 p) { }

	private bool HoldsThem(float since) { }

	private void In(int e, Into kind, int id, NetworkId thing, GoreSection s, Vector3 p, Vector3 way, float first, float hard) { }

	private void InIt(float dt) { }

	private void Knock(Vector3 at, float hard) { }

	private bool Lands(int e, Landed l, Vector3 at, Vector3 going, float speed, float already) { }

	private bool LandsOn(Vector3 at, Vector3 going, out Landed l) { }

	private void LateUpdate() { }

	private void LetGoOfThem(Vector3 velocity, bool died = null) { }

	private bool Looks(int e, Vector3 from, Vector3 to, Vector3 going, float speed) { }

	private static void MakeSparks() { }

	private static bool MayHarm(NetworkApe a) { }

	private bool NearWhatItsIn(Into kind, int id, NetworkId thing) { }

	private bool OnABody(Vector3 from, Vector3 to, out Landed l) { }

	private bool OnBody(int id, Vector3 p) { }

	private void OnDisable() { }

	private bool OnSkin(Vector3 tip, float reach, out Skin s) { }

	private static bool OnTheSkin(GillaWounds w, Vector3 at, Vector3 going, float within, out GoreSection s, out Vector3 p) { }

	private void Out(bool yanked, bool seen) { }

	private static ParticleSystem Particles(string name, Material material, int most) { }

	private void Pin() { }

	private void PinsHand() { }

	private void Popped() { }

	private void Pried() { }

	private void Pries(Vector3 went, Vector3 wants, Quaternion handTurn, float most) { }

	private void Pry() { }

	private void Remember() { }

	public void RPC_Bled(RpcInfo info = null) { }

	protected static void RPC_Bled@Invoker2272601190(in RpcInvokeContext context) { }

	public void RPC_Blowout(Vector3 at, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_Blowout@Invoker2260174567(in RpcInvokeContext context) { }

	public void RPC_BodyStab(int id, byte s, Vector3 p, float radius, RpcInfo info = null) { }

	protected static void RPC_BodyStab@Invoker3899275263(in RpcInvokeContext context) { }

	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = null) { }

	protected static void RPC_Clang@Invoker1371460200(in RpcInvokeContext context) { }

	public void RPC_Flung(int id, Vector3 velocity, RpcInfo info = null) { }

	protected static void RPC_Flung@Invoker2646100073(in RpcInvokeContext context) { }

	public void RPC_In(byte e, byte kind, int id, NetworkId thing, byte s, Vector3 p, Vector3 way, float first, float hard, RpcInfo info = null) { }

	protected static void RPC_In@Invoker2229528253(in RpcInvokeContext context) { }

	public void RPC_Knock(Vector3 at, float hard, RpcInfo info = null) { }

	protected static void RPC_Knock@Invoker3666117485(in RpcInvokeContext context) { }

	public void RPC_Monster(NetworkId who, byte s, Vector3 p, float harm, RpcInfo info = null) { }

	protected static void RPC_Monster@Invoker3201255347(in RpcInvokeContext context) { }

	public void RPC_Out(NetworkBool yanked, RpcInfo info = null) { }

	protected static void RPC_Out@Invoker3659790931(in RpcInvokeContext context) { }

	public void RPC_Pried(RpcInfo info = null) { }

	protected static void RPC_Pried@Invoker3313695809(in RpcInvokeContext context) { }

	public void RPC_Scratch(byte kind, int id, NetworkId thing, byte s, Vector3 from, Vector3 to, RpcInfo info = null) { }

	protected static void RPC_Scratch@Invoker2618516507(in RpcInvokeContext context) { }

	public void RPC_Through(Vector3 tip, RpcInfo info = null) { }

	protected static void RPC_Through@Invoker4118636233(in RpcInvokeContext context) { }

	private void Scrapes(int e, Vector3 tip) { }

	private void Scratch(byte kind, int id, NetworkId thing, byte s, Vector3 from, Vector3 to) { }

	private static GoreSection SectionOf(Transform t) { }

	private void set_Depth(float value) { }

	private void set_Pulling(NetworkBool value) { }

	private void set_PullTo(Vector3 value) { }

	private void Slides(float dt) { }

	internal static void Sparks(Vector3 at, Vector3 normal, int many, float hard) { }

	public override void Spawned() { }

	private bool StillThere() { }

	internal static byte StuffOf(Collider c) { }

	private void Swings(float dt) { }

	private void TearsOut() { }

	private bool ThirdQuickHit() { }

	private void Through(Vector3 tip) { }

	private float ThroughAt() { }

	private Vector3 Tip(int e) { }

	private static float TwistAbout(Quaternion q, Vector3 axis) { }

	private MonsterAvatar Wearer() { }

	private void Wets() { }

	private void WetsTo(int e, float deep) { }

	private static Dismemberment YourBody() { }

}

