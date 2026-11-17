//Type is in global namespace

[DefaultExecutionOrder(110)]
public class GillaPull : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<bool> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__39_0() { }

		internal bool <Forget>b__7_0() { }

	}

	private class Limb
	{
		public Transform drawn; //Field offset: 0x10
		public GillaCorpse body; //Field offset: 0x18
		public int part; //Field offset: 0x20
		public Transform shoulder; //Field offset: 0x28
		public Transform up; //Field offset: 0x30
		public Transform lo; //Field offset: 0x38
		public Transform end; //Field offset: 0x40
		public Transform head; //Field offset: 0x48
		public Vector3 shoulderAt; //Field offset: 0x50
		public Vector3 loAt; //Field offset: 0x5C
		public Vector3 endAt; //Field offset: 0x68
		public Vector3 upRest; //Field offset: 0x74
		public Vector3 loRest; //Field offset: 0x80
		public Vector3 endRest; //Field offset: 0x8C
		public Vector3 headAt; //Field offset: 0x98
		public Vector3 upHad; //Field offset: 0xA4
		public Vector3 loHad; //Field offset: 0xB0
		public Vector3 offset; //Field offset: 0xBC
		public Quaternion upTurn; //Field offset: 0xC8
		public Quaternion loTurn; //Field offset: 0xD8
		public Quaternion endTurn; //Field offset: 0xE8
		public Quaternion headTurn; //Field offset: 0xF8
		public float keepOffset; //Field offset: 0x108
		public float lengthUp; //Field offset: 0x10C
		public float lengthLo; //Field offset: 0x110
		public float reach; //Field offset: 0x114
		public bool off; //Field offset: 0x118
		public Transform away; //Field offset: 0x120
		public Transform eyes; //Field offset: 0x128
		public Vector3 awayAt; //Field offset: 0x130
		public Transform spine; //Field offset: 0x140
		public Vector3 spineAt; //Field offset: 0x148
		public int across; //Field offset: 0x154
		public float width; //Field offset: 0x158
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"bone", "scale"})]
		public readonly List<ValueTuple<Transform, Vector3>> onSpine; //Field offset: 0x160

		public Limb() { }

	}

	private const float LeastStretch = null; //Field offset: 0x0
	private const float ShoulderShare = null; //Field offset: 0x0
	private const float DrawShare = null; //Field offset: 0x0
	private const float MiddleWide = null; //Field offset: 0x0
	private const float Takes = null; //Field offset: 0x0
	private const float EasesBack = null; //Field offset: 0x0
	private const float Follows = null; //Field offset: 0x0
	private const float ArmFromHead = null; //Field offset: 0x0
	private const float Spring = null; //Field offset: 0x0
	private const float Damping = null; //Field offset: 0x0
	private static readonly List<Pull> pulls; //Field offset: 0x0
	private static Pull mine; //Field offset: 0x8
	private readonly Dictionary<int, int> grips; //Field offset: 0x20

	public static float MineStrain
	{
		 get { } //Length: 216
	}

	private static GillaPull() { }

	public GillaPull() { }

	private static float Across(Transform bone) { }

	private static void Add(Pull p, Limb l) { }

	private static Vector3 AlongY(Vector3 scale, float by) { }

	private static void Arm(Limb l, Transform grip) { }

	private static void Back(Limb l) { }

	private static void Closed(NetworkApe by, bool right) { }

	public static void Done(Dismemberment ape) { }

	private static void Finish(Pull p) { }

	public static float get_MineStrain() { }

	private void LateUpdate() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Make() { }

	private static void Mine(Dismemberment ape, GillaCorpse body, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears) { }

	public static void Mine(Dismemberment ape, GillaCorpse body, ApePart part, Transform grip, Transform a, Transform b, float tears) { }

	public static void MineMiddle(Dismemberment ape, Transform grip, Transform a, Transform b, float tears) { }

	private static Limb OfApe(Dismemberment ape, ApePart part, Transform grip, bool drawnAlong) { }

	private static Limb OfBody(GillaCorpse body, ApePart part, Transform grip) { }

	private static Limb OfMiddle(Dismemberment ape, bool drawnAlong) { }

	private static bool Owns(Pull p, Dismemberment ape) { }

	private static void Pose(Pull p, Limb l) { }

	private static void PoseArm(Pull p, Limb l) { }

	private static void PoseAway(Pull p, Limb l) { }

	private static void PoseHead(Pull p, Limb l) { }

	private static void PoseMiddle(Pull p, Limb l) { }

	private static Pull Pulling(Dismemberment ape, GillaCorpse body, bool yours, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears) { }

	private static void Snap(Pull p) { }

	private static void StartOn(NetworkApe by, bool right, NetworkApe who, GillaDummy dummy, GillaCorpse body, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears) { }

	private static bool Step(Pull p, float dt) { }

	private static bool Still(Pull p) { }

	public static bool Tearing(Dismemberment ape, ApePart part) { }

	public static bool Tearing(GillaCorpse body, ApePart part) { }

	public static void Tick(float dt) { }

	private static void Unstretch(Limb l) { }

	private void Update() { }

	private void Watch() { }

	public static void WetSnap(Vector3 at) { }

}

