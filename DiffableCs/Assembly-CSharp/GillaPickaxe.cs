//Type is in global namespace

[DefaultExecutionOrder(200)]
[NetworkBehaviourWeaved(5)]
public class GillaPickaxe : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass150_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass150_0() { }

		internal bool <NearWhatItsIn>b__0(NetworkApe x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass161_0
	{
		public Landed l; //Field offset: 0x10

		public <>c__DisplayClass161_0() { }

		internal bool <FacingAt>b__0(NetworkApe x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass170_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass170_0() { }

		internal bool <Scratch>b__0(NetworkApe x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass175_0
	{
		public int id; //Field offset: 0x10

		public <>c__DisplayClass175_0() { }

		internal bool <Hold>b__0(NetworkApe a) { }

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

	private class Stamp
	{
		public int code; //Field offset: 0x10

		public Stamp() { }

	}

	private const int Spike = null; //Field offset: 0x0
	private const float FollowsThrough = null; //Field offset: 0x0
	private const float Gives = null; //Field offset: 0x0
	private const float SwingLasts = null; //Field offset: 0x0
	private const float MostSpeed = null; //Field offset: 0x0
	private const float ComesBackIn = null; //Field offset: 0x0
	private const float SlidesFrom = null; //Field offset: 0x0
	private const float Slips = null; //Field offset: 0x0
	private const float PullStiff = null; //Field offset: 0x0
	private const float PullDamp = null; //Field offset: 0x0
	private const float PullHardest = null; //Field offset: 0x0
	private const float ScratchReach = null; //Field offset: 0x0
	private const float ThrownInLine = null; //Field offset: 0x0
	private const float ThrownBounce = null; //Field offset: 0x0
	private const float ScratchHold = null; //Field offset: 0x0
	private const float MostPush = null; //Field offset: 0x0
	private const float ScratchJump = null; //Field offset: 0x0
	private const float ScratchWidth = null; //Field offset: 0x0
	private static readonly int TipId; //Field offset: 0x0
	private const float PickBudget = null; //Field offset: 0x0
	private const float ScratchBudget = null; //Field offset: 0x0
	private const float PickSlack = null; //Field offset: 0x0
	private const float MonsterBulk = null; //Field offset: 0x0
	private const float ThrownLooks = null; //Field offset: 0x0
	private const float HandSlides = null; //Field offset: 0x0
	private const float Stick = null; //Field offset: 0x0
	private const float ScratchStep = null; //Field offset: 0x0
	private const float PickReach = null; //Field offset: 0x0
	private const int Chisel = null; //Field offset: 0x0
	private const byte JustHurts = null; //Field offset: 0x0
	private const byte Counts = null; //Field offset: 0x0
	private const byte Kills = null; //Field offset: 0x0
	internal const byte Soft = null; //Field offset: 0x0
	internal const byte Stone = null; //Field offset: 0x0
	internal const byte Metal = null; //Field offset: 0x0
	private static readonly int EdgeId; //Field offset: 0x4
	private static readonly int DryId; //Field offset: 0x8
	private static GillaGoreAssets gore; //Field offset: 0x10
	private static ParticleSystem sparks; //Field offset: 0x18
	private static ParticleSystem flash; //Field offset: 0x20
	private static readonly List<Collider> found; //Field offset: 0x28
	public GillaItem item; //Field offset: 0x68
	[Header("The model (GillaSetup: from its Tip, TipBase and Edge)")]
	public Vector3 spikeTip; //Field offset: 0x70
	public Vector3 spikeBase; //Field offset: 0x7C
	public Vector3 edgeTip; //Field offset: 0x88
	public Vector3 edgeBase; //Field offset: 0x94
	[Tooltip("Where it balances, near the head (its own coordinates).")]
	public Vector3 balance; //Field offset: 0xA0
	[Tooltip("The same mesh in Gilla/PickWet, drawn over it once it's been in anything.")]
	public Renderer wet; //Field offset: 0xB0
	[Header("Going in")]
	[Tooltip("How nearly an end has to be going the way it points to go in (the cosine: 1 dead straight).")]
	public float inLine; //Field offset: 0xB8
	[Tooltip("Where how hard it lands starts from (m/s); going this fast or faster it goes as far in as it can in one go; any other way, this fast or faster and it's a knock on them.")]
	public float pushSpeed; //Field offset: 0xBC
	[Tooltip("Where how hard it lands starts from (m/s); going this fast or faster it goes as far in as it can in one go; any other way, this fast or faster and it's a knock on them.")]
	public float hardSpeed; //Field offset: 0xC0
	[Tooltip("Where how hard it lands starts from (m/s); going this fast or faster it goes as far in as it can in one go; any other way, this fast or faster and it's a knock on them.")]
	public float knockSpeed; //Field offset: 0xC4
	[Tooltip("The slowest an end has to be going, point first, to go in at all (m/s): slower, it rests on them, and drawn along them scratches them.")]
	public float stabSpeed; //Field offset: 0xC8
	[Tooltip("How hard it has to hit a pane of glass to break it (m/s); an ore too.")]
	public float glassSpeed; //Field offset: 0xCC
	[Tooltip("What a hit takes off an ore's health (GillaOre.Kinds: copper 10, silver 20, gold 32, the crystal 15; Animal Company's pickaxe's 8).")]
	public int miningDamage; //Field offset: 0xD0
	[Tooltip("How close the tip has to be to them (m).")]
	public float reach; //Field offset: 0xD4
	[Tooltip("How far it goes in as it lands (m): pushed, and at its hardest. The chisel's a wide edge: chiselIn of that.")]
	public Vector2 firstIn; //Field offset: 0xD8
	public float chiselIn; //Field offset: 0xE0
	[Tooltip("How far in it has to be to do its harm (m). Short of this it's a scratch.")]
	public float countsAt; //Field offset: 0xE4
	[Tooltip("How far in a skull lets it, at a player's size (m).")]
	public float skullStops; //Field offset: 0xE8
	[Tooltip("The holes it leaves, in the body's coordinates: the spike's and the chisel's (a fist's is about 0.035).")]
	public float holeRadius; //Field offset: 0xEC
	[Tooltip("The holes it leaves, in the body's coordinates: the spike's and the chisel's (a fist's is about 0.035).")]
	public float chiselRadius; //Field offset: 0xF0
	[Header("In")]
	[Tooltip("How fast it slides in and out, however hard your hand's going (m/s).")]
	public float pushRate; //Field offset: 0xF4
	[Header("In")]
	[Tooltip("How fast it slides in and out, however hard your hand's going (m/s).")]
	public float pullRate; //Field offset: 0xF8
	[Tooltip("How far it can be levered off the way it went in (degrees): in someone alive, and in a body.")]
	public float leverMost; //Field offset: 0xFC
	[Tooltip("How far it can be levered off the way it went in (degrees): in someone alive, and in a body.")]
	public float bodyLeverMost; //Field offset: 0x100
	[Tooltip("How far your hand can get from it before it tears out (m): out of someone alive, and out of a body.")]
	public float yanksAt; //Field offset: 0x104
	[Tooltip("How far your hand can get from it before it tears out (m): out of someone alive, and out of a body.")]
	public float bodyYanksAt; //Field offset: 0x108
	[Header("A monster")]
	[Tooltip("Its harm to a monster (their health's about 400; a stick of dynamite at its worst, 120): anywhere, and in the head.")]
	public float monsterHarm; //Field offset: 0x10C
	[Header("A monster")]
	[Tooltip("Its harm to a monster (their health's about 400; a stick of dynamite at its worst, 120): anywhere, and in the head.")]
	public float monsterHeadHarm; //Field offset: 0x110
	[Header("Sounds")]
	public AudioClip[] stabSounds; //Field offset: 0x118
	[Header("Sounds")]
	public AudioClip[] skullSounds; //Field offset: 0x120
	[Header("Sounds")]
	public AudioClip[] slideSounds; //Field offset: 0x128
	[Header("Sounds")]
	public AudioClip[] pullSounds; //Field offset: 0x130
	[Header("Sounds")]
	public AudioClip[] stoneSounds; //Field offset: 0x138
	[Header("Sounds")]
	public AudioClip[] metalSounds; //Field offset: 0x140
	[Range(0, 1)]
	[Tooltip("How loud all its sounds are, its knocks too (the user, 2026-11-11: \"pickaxe sounds are way too loud like every sound that plays from the pickaxe\"): in your hand it's right by your ear.")]
	public float loudness; //Field offset: 0x148
	[DefaultForProperty("Depth", 0, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Depth; //Field offset: 0x14C
	[DefaultForProperty("PullTo", 1, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _PullTo; //Field offset: 0x150
	[DefaultForProperty("Pulling", 4, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Pulling; //Field offset: 0x15C
	private Into into; //Field offset: 0x160
	private int end; //Field offset: 0x164
	private int targetId; //Field offset: 0x168
	private int bodyId; //Field offset: 0x16C
	private GoreSection section; //Field offset: 0x170
	private Vector3 point; //Field offset: 0x174
	private Transform on; //Field offset: 0x180
	private Vector3 onLocal; //Field offset: 0x188
	private Vector3 axisOn; //Field offset: 0x194
	private Quaternion turnOn; //Field offset: 0x1A0
	private float depth; //Field offset: 0x1B0
	private float mostIn; //Field offset: 0x1B4
	private float stuckAt; //Field offset: 0x1B8
	private float slidWas; //Field offset: 0x1BC
	private float slideAt; //Field offset: 0x1C0
	private float hiddenSince; //Field offset: 0x1C4
	private bool harmed; //Field offset: 0x1C8
	private bool through; //Field offset: 0x1C9
	private readonly Holder holder; //Field offset: 0x1D0
	private NetworkApe ape; //Field offset: 0x1D8
	private Dismemberment copy; //Field offset: 0x1E0
	private GillaDummy dummy; //Field offset: 0x1E8
	private MonsterBrain monster; //Field offset: 0x1F0
	private Rigidbody pulls; //Field offset: 0x1F8
	private Vector3 pullTo; //Field offset: 0x200
	private readonly Vector3[] was; //Field offset: 0x210
	private readonly Vector3[] swung; //Field offset: 0x218
	private readonly float[] swungAt; //Field offset: 0x220
	private readonly float[] wetTo; //Field offset: 0x228
	private float againAt; //Field offset: 0x230
	private float clangAt; //Field offset: 0x234
	private float comeFor; //Field offset: 0x238
	private Vector3 comeFrom; //Field offset: 0x23C
	private Quaternion comeTurn; //Field offset: 0x248
	private int heldWas; //Field offset: 0x258
	private float wetAt; //Field offset: 0x25C
	private float wetSaid; //Field offset: 0x260
	private bool wetChanged; //Field offset: 0x264
	private Vector3 tipOnMesh; //Field offset: 0x268
	private Vector3 edgeOnMesh; //Field offset: 0x274
	private float perMesh; //Field offset: 0x280
	private MaterialPropertyBlock props; //Field offset: 0x288
	private readonly bool[] scraping; //Field offset: 0x290
	private readonly Skin[] scrapedFrom; //Field offset: 0x298

	[Networked]
	[NetworkedWeaved(0, 1)]
	private float Depth
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 HoleOn
	{
		 get { } //Length: 120
	}

	private bool Live
	{
		 get { } //Length: 228
	}

	[Networked]
	[NetworkedWeaved(4, 1)]
	private NetworkBool Pulling
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(1, 3)]
	private Vector3 PullTo
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private static Material Spray
	{
		 get { } //Length: 360
	}

	private static GillaPickaxe() { }

	public GillaPickaxe() { }

	private Vector3 Along(int e) { }

	private void Awake() { }

	private float Blade(int e) { }

	private void Bled() { }

	private void BloodAt(Vector3 at, Vector3 way, float seconds, int burst, int beats, bool first) { }

	private void Bounce(Vector3 skin) { }

	private void Buzz(float strength, float seconds) { }

	private bool ByIt(Vector3 at) { }

	private void CameFrom(float dt) { }

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard) { }

	private bool Clangs(Vector3 from, Vector3 to, float speed) { }

	private void ComesOut(bool yanked) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	private void Drips() { }

	private bool FacingAt(Landed l, Vector3 at, out Vector3 normal) { }

	private void FixedUpdate() { }

	private bool FromHolder(RpcInfo info, bool scratch = null) { }

	private float get_Depth() { }

	private Vector3 get_HoleOn() { }

	private bool get_Live() { }

	private NetworkBool get_Pulling() { }

	private Vector3 get_PullTo() { }

	private static Material get_Spray() { }

	private void GoesThrough() { }

	private void Harms() { }

	private bool Held(Vector3 hole, float dt) { }

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on) { }

	private bool Hold(Into kind, int id, NetworkId thing, GoreSection s, Vector3 p) { }

	private void In(int e, Into kind, int id, NetworkId thing, GoreSection s, Vector3 p, Vector3 way, float first, float hard) { }

	private void InIt(float dt) { }

	private void Knock(Vector3 at, float hard) { }

	private bool Lands(int e, Landed l, Vector3 at, Vector3 going, float speed) { }

	private bool LandsOn(Vector3 at, Vector3 going, out Landed l) { }

	private void LateUpdate() { }

	private bool Looks(int e, Vector3 from, Vector3 to, Vector3 going, float speed) { }

	private static void MakeSparks() { }

	private bool NearWhatItsIn(Into kind, int id, NetworkId thing) { }

	private bool OnABody(Vector3 from, Vector3 to, out Landed l) { }

	private bool OnBody(int id, Vector3 p) { }

	private bool OnSkin(Vector3 tip, float reach, out Skin s) { }

	private void Out(bool yanked, bool seen) { }

	private static ParticleSystem Particles(string name, Material material, int most) { }

	private void Pin() { }

	private void Remember() { }

	[Rpc(7, 7, Key = 2272601190)]
	public void RPC_Bled(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2272601190)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Bled@Invoker2272601190(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3899275263)]
	public void RPC_BodyStab(int id, byte s, Vector3 p, float radius, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3899275263)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_BodyStab@Invoker3899275263(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 1371460200)]
	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1371460200)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Clang@Invoker1371460200(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2229528253)]
	public void RPC_In(byte e, byte kind, int id, NetworkId thing, byte s, Vector3 p, Vector3 way, float first, float hard, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2229528253)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_In@Invoker2229528253(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3666117485)]
	public void RPC_Knock(Vector3 at, float hard, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3666117485)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Knock@Invoker3666117485(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3201255347)]
	public void RPC_Monster(NetworkId who, byte s, Vector3 p, float harm, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3201255347)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Monster@Invoker3201255347(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3659790931)]
	public void RPC_Out(NetworkBool yanked, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3659790931)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Out@Invoker3659790931(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2618516507)]
	public void RPC_Scratch(byte kind, int id, NetworkId thing, byte s, Vector3 from, Vector3 to, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2618516507)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Scratch@Invoker2618516507(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 4118636233)]
	public void RPC_Through(Vector3 tip, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4118636233)]
	[Preserve]
	[WeaverGenerated]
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

	private void Through(Vector3 tip) { }

	private float ThroughAt() { }

	private Vector3 Tip(int e) { }

	private void Wets() { }

	private void WetsTo(int e, float deep) { }

	private static Dismemberment YourBody() { }

}

