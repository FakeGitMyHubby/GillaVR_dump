//Type is in global namespace

public class GillaCorpse : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass141_0
	{
		public Dismemberment from; //Field offset: 0x0
		public HashSet<Transform> wanted; //Field offset: 0x8
		public bool inside; //Field offset: 0x10
		public GillaCorpse <>4__this; //Field offset: 0x18
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"made", "other", "bind"})]
		public List<ValueTuple<GillaWoundBend, Transform, Matrix4x4>> bends; //Field offset: 0x20

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass176_0
	{
		public float now; //Field offset: 0x10

		public <>c__DisplayClass176_0() { }

		internal bool <PileUpRip>b__0(float t) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass177_0
	{
		public GillaCorpse c; //Field offset: 0x10
		public GillaCorpse plus; //Field offset: 0x18
		public Stopwatch clock; //Field offset: 0x20
		public int seed; //Field offset: 0x28
		public Vector3 going; //Field offset: 0x2C
		public Vector3 plusX; //Field offset: 0x38
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"rb", "going", "spin"})]
		public List<ValueTuple<Rigidbody, Vector3, Vector3>> kept; //Field offset: 0x48
		public float first; //Field offset: 0x50

		public <>c__DisplayClass177_0() { }

		internal void <RipSoon>b__0() { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass185_0
	{
		public int sign; //Field offset: 0x0
		public int seed; //Field offset: 0x4
		public Along along; //Field offset: 0x8
		public GillaCorpse <>4__this; //Field offset: 0x30
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"made", "other", "bind"})]
		public List<ValueTuple<GillaWoundBend, Transform, Matrix4x4>> bends; //Field offset: 0x38

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_0
	{
		public Along along; //Field offset: 0x10
		public int id; //Field offset: 0x38
		public ApePart part; //Field offset: 0x3C

		public <>c__DisplayClass20_0() { }

		internal void <SawThrough>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass20_1
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10
		public <>c__DisplayClass20_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass20_1() { }

		internal bool <SawThrough>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <SignIn>d__83 : TKey, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaCloud <>4__this; //Field offset: 0x20
		private float <wait>5__2; //Field offset: 0x28
		private float <giveUp>5__3; //Field offset: 0x2C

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
		public <SignIn>d__83(int <>1__state) { }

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

	private struct Hold
	{
		public GillaCorpse corpse; //Field offset: 0x0
		public int part; //Field offset: 0x8
		public Vector3 pos; //Field offset: 0xC
		public Quaternion rot; //Field offset: 0x18

	}

	public static bool StayPut; //Field offset: 0x0
	private const float FlatFor = null; //Field offset: 0x0
	private const float RipWindow = null; //Field offset: 0x0
	private const float StillTurn = null; //Field offset: 0x0
	private const float StillWithin = null; //Field offset: 0x0
	private const float StillFor = null; //Field offset: 0x0
	private const float FlatRate = null; //Field offset: 0x0
	private const int PartOnly = null; //Field offset: 0x0
	private const float FlatFastest = null; //Field offset: 0x0
	private const float MiddleWithin = null; //Field offset: 0x0
	private const int CutsAtOnce = null; //Field offset: 0x0
	public const int Parts = null; //Field offset: 0x0
	private const int RipsAtOnce = null; //Field offset: 0x0
	public const float RipBias = null; //Field offset: 0x0
	public const int LinkShift = null; //Field offset: 0x0
	public const int Body = null; //Field offset: 0x0
	public static readonly List<GillaCorpse> All; //Field offset: 0x8
	public static float OutOfHunt; //Field offset: 0x10
	public static float AfterHunt; //Field offset: 0x14
	[CompilerGenerated]
	private static float <LastRipMs>k__BackingField; //Field offset: 0x18
	private static readonly ProfilerMarker MakeMark; //Field offset: 0x20
	private static readonly ProfilerMarker CopyMark; //Field offset: 0x28
	private static readonly ProfilerMarker RipMark; //Field offset: 0x30
	private static readonly ProfilerMarker HalfMark; //Field offset: 0x38
	private static readonly ProfilerMarker InsideMark; //Field offset: 0x40
	private static readonly ProfilerMarker CopyBonesMark; //Field offset: 0x48
	private static readonly ProfilerMarker BoneMark; //Field offset: 0x50
	private static readonly ProfilerMarker NewMark; //Field offset: 0x58
	private static readonly ProfilerMarker SkinsMark; //Field offset: 0x60
	private static readonly ProfilerMarker WearMark; //Field offset: 0x68
	private static readonly ProfilerMarker PartsMark; //Field offset: 0x70
	private static readonly ProfilerMarker WeighMark; //Field offset: 0x78
	private static readonly ProfilerMarker DoorsMark; //Field offset: 0x80
	private static readonly ProfilerMarker NoiseMark; //Field offset: 0x88
	private static readonly ProfilerMarker SkeletonMark; //Field offset: 0x90
	private static readonly Dictionary<ValueTuple<int, bool>, Hold> holds; //Field offset: 0x98
	private static readonly List<float> blastRips; //Field offset: 0xA0
	private int sawnParts; //Field offset: 0x20
	private readonly int[] sawnAgain; //Field offset: 0x28
	[CompilerGenerated]
	private int <Id>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <Owner>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <Ripped>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <MadeAt>k__BackingField; //Field offset: 0x3C
	private float goneAt; //Field offset: 0x40
	private readonly Transform[] parts; //Field offset: 0x48
	private readonly bool[] off; //Field offset: 0x50
	private readonly bool[] told; //Field offset: 0x58
	private readonly Vector3[] stillAt; //Field offset: 0x60
	private readonly Vector3[] stillEnd; //Field offset: 0x68
	private readonly Quaternion[] stillTurned; //Field offset: 0x70
	private readonly float[] stillSince; //Field offset: 0x78
	private readonly Transform[] wounds; //Field offset: 0x80
	private readonly GameObject[] stumps; //Field offset: 0x88
	private BoxCollider box; //Field offset: 0x90
	private Rigidbody[] weights; //Field offset: 0x98
	private Vector3 flatWay; //Field offset: 0xA0
	private float flatTill; //Field offset: 0xAC
	private readonly Dictionary<Transform, Transform> skeleton; //Field offset: 0xB0
	private readonly Dictionary<string, Transform> bones; //Field offset: 0xB8
	private readonly Dictionary<string, Matrix4x4> binds; //Field offset: 0xC0
	private readonly List<Collider>[] limbs; //Field offset: 0xC8
	private readonly Dictionary<Material, Material> copies; //Field offset: 0xD0
	private readonly Dictionary<Texture, Texture> furs; //Field offset: 0xD8
	private Material blood; //Field offset: 0xE0
	private AudioClip[] tearSounds; //Field offset: 0xE8
	private AudioClip[] dropSounds; //Field offset: 0xF0
	private Vector4[] holes; //Field offset: 0xF8
	private Vector4[] holeWays; //Field offset: 0x100
	private Vector4[] holeSides; //Field offset: 0x108
	private int holeCount; //Field offset: 0x110
	private GillaWounds hurtHere; //Field offset: 0x118
	private Vector3 holdSeam; //Field offset: 0x120
	private Vector3 outOfDoor; //Field offset: 0x12C
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"made", "on", "bind", "name", "material"})]
	private readonly List<ValueTuple<Task<object>, Transform, Matrix4x4, string, Material>> coming; //Field offset: 0x138
	private bool ripping; //Field offset: 0x140
	private bool keptBack; //Field offset: 0x141

	internal Material BloodMaterial
	{
		 get { } //Length: 8
	}

	public bool BonesComing
	{
		 get { } //Length: 80
	}

	internal Bounds BoxNow
	{
		 get { } //Length: 336
	}

	public Vector3 FrontNow
	{
		 get { } //Length: 540
	}

	public Vector3 GoingNow
	{
		 get { } //Length: 196
	}

	public Transform HeadBone
	{
		 get { } //Length: 128
	}

	public Vector3 HeadNow
	{
		 get { } //Length: 336
	}

	private GillaWounds Hurt
	{
		 get { } //Length: 220
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool InAHand
	{
		 get { } //Length: 500
	}

	public bool IsHalf
	{
		 get { } //Length: 16
	}

	public static float LastRipMs
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 100
	}

	public float MadeAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Vector3 MiddleNow
	{
		 get { } //Length: 172
	}

	public bool OnATimer
	{
		 get { } //Length: 24
	}

	public int Owner
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GillaWounds Punchable
	{
		 get { } //Length: 4
	}

	public bool Ripped
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GillaWounds Sawable
	{
		 get { } //Length: 76
	}

	public Dictionary<Transform, Transform> Skeleton
	{
		 get { } //Length: 8
	}

	internal bool SliceReady
	{
		 get { } //Length: 44
	}

	internal AudioClip[] TearSounds
	{
		 get { } //Length: 8
	}

	internal float TopNow
	{
		 get { } //Length: 240
	}

	public bool Woundable
	{
		 get { } //Length: 44
	}

	private static GillaCorpse() { }

	public GillaCorpse() { }

	[CompilerGenerated]
	private void <CopyBones>g__Copy|185_0(Transform src, Transform dst, ref <>c__DisplayClass185_0 unnamed_param_2) { }

	[CompilerGenerated]
	private void <CopySkeleton>g__Copy|141_1(Transform src, Transform dst, ref <>c__DisplayClass141_0 unnamed_param_2) { }

	[CompilerGenerated]
	private void <CopySkeleton>g__Want|141_0(Transform t, ref <>c__DisplayClass141_0 unnamed_param_1) { }

	private void AddBone(object made, Transform on, Matrix4x4 bind, string name, Material material) { }

	private void AddInside(Half cut, SkinnedMeshRenderer skin, string on, GillaGoreAssets gore) { }

	private void Apart(GillaCorpse plus, GillaCorpse minus, Vector3 plusX) { }

	public bool ArmBones(int part, out Transform up, out Transform lo, out Transform hand) { }

	public TornArm ArmOf(int part) { }

	private void ArmStump(GillaCorpse c, int part) { }

	private GameObject Baked(SkinnedMeshRenderer smr, string name) { }

	public static GillaCorpse BodyIn(int by, bool right) { }

	public Transform Bone(string name) { }

	public static CapsuleCollider Capsule(Transform bone, float length, float radius) { }

	public static void Clear(int id) { }

	public static void ClearAll() { }

	public static void ClearHunts() { }

	private Material[] Copies(Material[] mats) { }

	private void CopyBones(GillaCorpse c, int sign, int seed, Along along) { }

	private SkinnedMeshRenderer CopyLoose(SkinnedMeshRenderer smr) { }

	private void CopySkeleton(Dismemberment from, bool inside = null) { }

	private SkinnedMeshRenderer CopySkin(SkinnedMeshRenderer smr) { }

	[IteratorStateMachine(typeof(<Corners>d__198))]
	private static IEnumerable<Vector3> Corners(Bounds b) { }

	private Transform Cut(int part, SkinnedMeshRenderer skin) { }

	internal List<Mesh> CutMeshes() { }

	private void Detach(int part) { }

	private static float Distance(Collider col, Vector3 at) { }

	private static float Distance(Transform t, Vector3 at) { }

	public static void DoorCut(int id, int seed, Along along, byte door) { }

	private static void Drop(GameObject piece) { }

	public void FallsFlat(Vector3 way) { }

	public static GillaCorpse Find(int id) { }

	internal GillaCorpse FirstHalf(int seed, Along along, out List<ValueTuple<Rigidbody, Vector3, Vector3>> kept) { }

	private void FixedUpdate() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void FreshRips() { }

	internal Material get_BloodMaterial() { }

	public bool get_BonesComing() { }

	internal Bounds get_BoxNow() { }

	public Vector3 get_FrontNow() { }

	public Vector3 get_GoingNow() { }

	public Transform get_HeadBone() { }

	public Vector3 get_HeadNow() { }

	private GillaWounds get_Hurt() { }

	[CompilerGenerated]
	public int get_Id() { }

	public bool get_InAHand() { }

	public bool get_IsHalf() { }

	[CompilerGenerated]
	public static float get_LastRipMs() { }

	[CompilerGenerated]
	public float get_MadeAt() { }

	public Vector3 get_MiddleNow() { }

	public bool get_OnATimer() { }

	[CompilerGenerated]
	public int get_Owner() { }

	public GillaWounds get_Punchable() { }

	[CompilerGenerated]
	public bool get_Ripped() { }

	public GillaWounds get_Sawable() { }

	public Dictionary<Transform, Transform> get_Skeleton() { }

	internal bool get_SliceReady() { }

	internal AudioClip[] get_TearSounds() { }

	internal float get_TopNow() { }

	public bool get_Woundable() { }

	private static bool GoesWith(Transform t) { }

	public void GoIn(float seconds) { }

	private static void Gone(int i) { }

	public static int HalfId(int id, int sign) { }

	public static Transform Hand(int by, bool right) { }

	public Vector3 HandNow(bool right) { }

	public bool Has(int part) { }

	public static bool HasPart(int id, ApePart part) { }

	public static void HoldIt(PlayerRef by, bool right, int id, int part, Vector3 pos, Quaternion rot) { }

	private void Hollow(GillaCorpse plus, GillaCorpse minus) { }

	internal float HowFar(int part, Vector3 at) { }

	private static void IgnorePart(Collider with, Transform part) { }

	private void IgnoreYou(Collider col) { }

	private bool InWorn(Transform t) { }

	public bool IsOff(int part) { }

	public bool IsSawn(int i) { }

	private void Keep(int i, GameObject piece) { }

	private List<ValueTuple<Rigidbody, Vector3, Vector3>> KeepBack() { }

	private void LateUpdate() { }

	public static void LetGo(PlayerRef by, bool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin) { }

	private void LetGoOn(List<ValueTuple<Rigidbody, Vector3, Vector3>> kept) { }

	private static Rigidbody Limb(Transform bone, float mass, Vector3 velocity) { }

	private float LimbDistance(int part, Vector3 at) { }

	public void LimbStill(int part, bool still) { }

	public static GillaCorpse Limp(Dismemberment from, int id, Vector3 velocity, Vector3 way) { }

	public int LinkOn(int part, Vector3 at, out Transform on) { }

	public void Loosen() { }

	public static GillaCorpse Make(Dismemberment from, int id, byte torn, Vector3 velocity = null, bool quiet = null) { }

	private GillaCorpse MakeHalf(int sign, int seed, Vector3 velocity, Along along) { }

	private GillaCorpse MakeHalf(int sign, int seed, Vector3 velocity) { }

	private void Measure(SkinnedMeshRenderer smr, ref Bounds bounds, ref bool any) { }

	public static bool Nearest(Vector3 at, float reach, out GillaCorpse corpse, out int part) { }

	public int NearestOn(Vector3 at, float reach) { }

	private static GillaCorpse New(int id) { }

	public bool NewlyAtRest(int i, out Vector3 at, out Quaternion rot) { }

	public Vector3 OnBody(GoreSection section, Vector3 world) { }

	private void OnDestroy() { }

	private Texture Own(Texture2D fur) { }

	private void OwnMesh(SkinnedMeshRenderer r) { }

	public static int Part(ApePart p) { }

	public Transform PartTransform(int part) { }

	private static bool PileUpRip() { }

	internal void Pin(bool held) { }

	public static void Place(int id, int part, Vector3 at, Quaternion rot) { }

	public Vector3 PlusX() { }

	public static void PunchBite(int id, GoreSection section, Vector3 point) { }

	private void Ragdoll(Rigidbody torso, Vector3 velocity) { }

	public static bool RipIt(PlayerRef by, int id, int seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft, bool inHands = null) { }

	public bool RipsHere(Vector3 at, float reach) { }

	public static void RipSoon(int id, int seed) { }

	public static void SawBite(int id, GoreSection section, int slot, Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed) { }

	private static void SawPartNow(int id, ApePart part, Along along) { }

	public static void SawThrough(int id, GoreSection section, Along along) { }

	public void Scratch(Vector3 at, Vector3 to, float width) { }

	internal GillaCorpse SecondHalf(GillaCorpse plus, List<ValueTuple<Rigidbody, Vector3, Vector3>> kept, int seed, Along along, Vector3 way) { }

	[CompilerGenerated]
	private void set_Id(int value) { }

	[CompilerGenerated]
	private static void set_LastRipMs(float value) { }

	[CompilerGenerated]
	private void set_MadeAt(float value) { }

	[CompilerGenerated]
	private void set_Owner(int value) { }

	[CompilerGenerated]
	private void set_Ripped(bool value) { }

	public void Shove(Vector3 by) { }

	internal void Sliced(int part) { }

	public void Stab(GoreSection section, Vector3 point, float radius) { }

	public void Stain(Vector3 at, float radius) { }

	public bool Surface(Vector3 at, float reach, out GoreSection section, out Vector3 world, out Vector3 body, out Vector3 normal, out float inside) { }

	public static void Swing(CharacterJoint j, Rigidbody to, float twist, float swing1, float swing2) { }

	private static void Take(PlayerRef by, bool right, GillaCorpse half, Quaternion rot) { }

	private void TakeWorn(GillaCorpse c, int sign, Along along) { }

	public static void TearOff(PlayerRef by, bool right, int id, int part, Quaternion rot) { }

	public Transform Thing(int part) { }

	private static float ToLine(Vector3 at, Vector3 a, Vector3 b) { }

	public static void Torn(Dismemberment from, int id, ApePart part, GameObject piece) { }

	private Material[] Torn(Material[] mats) { }

	private void Wear(Dismemberment from, HashSet<SkinnedMeshRenderer> skinned) { }

	private void Weigh(Bounds bounds, Vector3 velocity, Vector3 spin) { }

	private Bounds WorldBox() { }

	public Vector3 WorldOn(GoreSection section, Vector3 point) { }

	public Vector3 WorldPoint(Vector3 body) { }

	public Vector3 WorldWay(Vector3 body) { }

	private Material WoundedOwn(Material from) { }

}

