//Type is in global namespace

[DefaultExecutionOrder(100)]
public class MonsterWounds : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass101_0
	{
		public MonsterWounds <>4__this; //Field offset: 0x10
		public Arm a; //Field offset: 0x18

		public <>c__DisplayClass101_0() { }

		internal void <ArmOff>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass257_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18
		public Vector3 way; //Field offset: 0x24

		public <>c__DisplayClass257_0() { }

		internal void <Smashing>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_0
	{
		public Vector3[] at; //Field offset: 0x10
		public float units; //Field offset: 0x18
		public int[][] lists; //Field offset: 0x20
		public int[] tris; //Field offset: 0x28
		public int[] points; //Field offset: 0x30

		public <>c__DisplayClass87_0() { }

		internal void <Prepare>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass87_1
	{
		public Vector3[] pa; //Field offset: 0x10
		public Vector3[] pf; //Field offset: 0x18
		public int[] pc; //Field offset: 0x20
		public Bounds pb; //Field offset: 0x28
		public Mesh mesh; //Field offset: 0x40

		public <>c__DisplayClass87_1() { }

		internal BoneShape <Prepare>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass89_0
	{
		public MonsterWounds <>4__this; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18
		public float near; //Field offset: 0x24

		public <>c__DisplayClass89_0() { }

		internal void <Blast>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass90_0
	{
		public MonsterWounds <>4__this; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18

		public <>c__DisplayClass90_0() { }

		internal void <Trapped>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <Load>d__83 : T, TOutput, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public MonsterWounds <>4__this; //Field offset: 0x20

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
		public <Load>d__83(int <>1__state) { }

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

	private class Chain
	{
		public Transform upper; //Field offset: 0x10
		public Transform lower; //Field offset: 0x18
		public Transform end; //Field offset: 0x20
		public Vector3 at; //Field offset: 0x28
		public Vector3 hip; //Field offset: 0x34
		public Quaternion turn; //Field offset: 0x40
		public float low; //Field offset: 0x50

		public Chain() { }

	}

	private class Thrown : MonoBehaviour
	{
		private Mesh mesh; //Field offset: 0x20
		private float wait; //Field offset: 0x28
		private float over; //Field offset: 0x2C
		private float t; //Field offset: 0x30
		private Vector3 size; //Field offset: 0x34

		public Thrown() { }

		public void Begin(Mesh baked, float after, float seconds) { }

		private void OnDestroy() { }

		private void Update() { }

	}

	private const int SaysWound = null; //Field offset: 0x0
	private const int SaysTrapped = null; //Field offset: 0x0
	private static Mesh warmMesh; //Field offset: 0x0
	private const int SaysArmOff = null; //Field offset: 0x0
	[Tooltip("An arm this near a blast comes off (m)...")]
	public float tearReach; //Field offset: 0x20
	[Tooltip("...one that's broken already, this near.")]
	public float tearAgainReach; //Field offset: 0x24
	[Tooltip("How fast it goes at the very worst of it, of how fast it would.")]
	public float slowest; //Field offset: 0x28
	[Tooltip("How long a torn-off arm lies about (s), and how long it takes to shrink away at the end of that.")]
	public float pieceLife; //Field offset: 0x2C
	[Tooltip("How long a torn-off arm lies about (s), and how long it takes to shrink away at the end of that.")]
	public float pieceShrink; //Field offset: 0x30
	[Tooltip("How fast it's thrown (m/s).")]
	public float throwSpeed; //Field offset: 0x34
	[Tooltip("How long the stump keeps spurting (s), its beats and how much is in the first of them (Dismemberment's).")]
	public float bleedSeconds; //Field offset: 0x38
	public int bleedPulses; //Field offset: 0x3C
	public int gushDroplets; //Field offset: 0x40
	[CompilerGenerated]
	private float <Pace>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private float <Wreck>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private float <Side>k__BackingField; //Field offset: 0x4C
	public bool Quiet; //Field offset: 0x50
	private MonsterBrain brain; //Field offset: 0x58
	private SkinnedMeshRenderer skin; //Field offset: 0x60
	private SkinnedMeshRenderer poser; //Field offset: 0x68
	private MonsterGore gore; //Field offset: 0x70
	private GillaWounds wounds; //Field offset: 0x78
	private ResourceRequest loading; //Field offset: 0x80
	private bool ready; //Field offset: 0x88
	private bool started; //Field offset: 0x89
	private float perUnit; //Field offset: 0x8C
	private float height; //Field offset: 0x90
	private float seed; //Field offset: 0x94
	private readonly Dictionary<string, Transform> named; //Field offset: 0x98
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"said", "loud"})]
	private readonly List<ValueTuple<Vector4, bool>> waiting; //Field offset: 0xA0
	private readonly List<Action> waitingCalls; //Field offset: 0xA8
	private readonly List<Limb> pickFrom; //Field offset: 0xB0
	private readonly List<float> pickWeights; //Field offset: 0xB8
	private readonly int[] armState; //Field offset: 0xC0
	private readonly bool[] hangs; //Field offset: 0xC8
	private readonly int[] legHits; //Field offset: 0xD0
	private int headHits; //Field offset: 0xD8
	private int torsoHits; //Field offset: 0xDC
	private int brokeFirst; //Field offset: 0xE0
	private int trappedSide; //Field offset: 0xE4
	private float torsoSide; //Field offset: 0xE8
	private float limp; //Field offset: 0xEC
	private float armWeight; //Field offset: 0xF0
	private Transform pelvis; //Field offset: 0xF8
	private Transform spine; //Field offset: 0x100
	private Transform chest; //Field offset: 0x108
	private Transform head; //Field offset: 0x110
	private readonly Chain[] arms; //Field offset: 0x118
	private readonly Chain[] legs; //Field offset: 0x120
	private readonly Transform[] spiderLegs; //Field offset: 0x128
	private int spiderCount; //Field offset: 0x130
	private readonly float[] hanging; //Field offset: 0x138
	private readonly Vector3[] elbow; //Field offset: 0x140
	private readonly Vector3[] elbowWas; //Field offset: 0x148
	private readonly Vector3[] wrist; //Field offset: 0x150
	private readonly Vector3[] wristWas; //Field offset: 0x158
	private readonly bool[] swinging; //Field offset: 0x160
	private readonly float[] armClear; //Field offset: 0x168
	private float clock; //Field offset: 0x170
	private float thrash; //Field offset: 0x174
	private float lurch; //Field offset: 0x178
	private Vector3 trapAt; //Field offset: 0x17C
	private bool trapHeld; //Field offset: 0x188

	public MonsterGore Gore
	{
		 get { } //Length: 8
	}

	public float Pace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Ready
	{
		 get { } //Length: 8
	}

	public float Side
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GillaWounds Wounds
	{
		 get { } //Length: 8
	}

	public float Wreck
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MonsterWounds() { }

	[CompilerGenerated]
	private void <Died>b__105_0() { }

	private Vector3 Across() { }

	private static void Aim(Transform bone, Vector3 tipNow, Vector3 tipWanted, float much) { }

	private void ArmComesOff(Arm a, bool loud) { }

	public bool ArmHangs(int side) { }

	public bool ArmIsOff(int side) { }

	private void ArmOff(Arm a, bool loud) { }

	private void Arms(float dt, float floor) { }

	private float ArmWeight(int side, bool onLegs) { }

	private void Awake() { }

	private void Begin() { }

	public void Blast(Vector3 at, float near) { }

	private Transform Bone(string name) { }

	private Chain ChainOf(string upper, string lower, string end) { }

	public void Died() { }

	private void Flail(Vector3 ahead, Vector3 across, float env) { }

	public MonsterGore get_Gore() { }

	[CompilerGenerated]
	public float get_Pace() { }

	public bool get_Ready() { }

	[CompilerGenerated]
	public float get_Side() { }

	public GillaWounds get_Wounds() { }

	[CompilerGenerated]
	public float get_Wreck() { }

	public bool Hit(Vector3 at, float reach, out GoreSection section, out Vector3 point) { }

	private static void Keep(Chain c) { }

	private void LateUpdate() { }

	private float LegWeight(int side) { }

	[IteratorStateMachine(typeof(<Load>d__83))]
	private IEnumerator Load() { }

	private void Note(GoreSection section, Vector3 point) { }

	private bool Pick(Vector3 at, bool low, out Limb limb, out Vector3 point) { }

	[IteratorStateMachine(typeof(<Prepare>d__87))]
	private IEnumerator Prepare(MonsterGore baked) { }

	public void PrepareNow(MonsterGore baked) { }

	private void Recount() { }

	private void Say(int says, GoreSection section, Vector3 point) { }

	private static float Saying(int says, GoreSection section) { }

	[CompilerGenerated]
	private void set_Pace(float value) { }

	[CompilerGenerated]
	private void set_Side(float value) { }

	[CompilerGenerated]
	private void set_Wreck(float value) { }

	public void Show(float dt) { }

	private static void Solve(Chain c, Vector3 target, float much) { }

	public void Stabbed(GoreSection section, Vector3 point) { }

	private float Stance(Chain c, float floor, float dt) { }

	private void Start() { }

	public float StepLoud() { }

	public void Take(Vector4 said, bool loud) { }

	private static Dismemberment Tearing() { }

	private GameObject Throw(Arm a) { }

	private static void Tilt(Transform bone, Vector3 over) { }

	private static float ToSegment(Vector3 at, Vector3 a, Vector3 b, out Vector3 nearest) { }

	public void Trapped(Vector3 at) { }

	public static void WarmUp(Transform under) { }

	private float Wave(float one, float other, float from) { }

}

