//Type is in global namespace

[DefaultExecutionOrder(80)]
public class MonsterAvatar : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Pressable>d__249 : TContext, T, B, T, TValue
	{
		private int <>1__state; //Field offset: 0x10
		private Hit <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public ModMenu <>4__this; //Field offset: 0x28
		private Enumerator<Row> <>7__wrap1; //Field offset: 0x30

		private Hit System.Collections.Generic.IEnumerator<ModMenu.Hit>.Current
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
		public <Pressable>d__249(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<Hit> System.Collections.Generic.IEnumerable<ModMenu.Hit>.GetEnumerator() { }

		[DebuggerHidden]
		private Hit System.Collections.Generic.IEnumerator<ModMenu.Hit>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal sealed class Swing
	{
		public float round; //Field offset: 0x10
		public bool known; //Field offset: 0x14

		public Swing() { }

	}

	private const float TwistShare = null; //Field offset: 0x0
	private const int Floor = null; //Field offset: 0x0
	private const float GripOut = null; //Field offset: 0x0
	private const float RiseTime = null; //Field offset: 0x0
	private const float RiseFastest = null; //Field offset: 0x0
	private const float FloorStep = null; //Field offset: 0x0
	private const float FloorTime = null; //Field offset: 0x0
	private const float FloorShiftMost = null; //Field offset: 0x0
	private const float TeleportFar = null; //Field offset: 0x0
	private static readonly int SpeedId; //Field offset: 0x0
	private const float FloorLooksFar = null; //Field offset: 0x0
	private const float NeckShare = null; //Field offset: 0x0
	private const float NeckEase = null; //Field offset: 0x0
	private const float ElbowFollowsHand = null; //Field offset: 0x0
	private const float PoleEase = null; //Field offset: 0x0
	private const float MostBend = null; //Field offset: 0x0
	private const float LegsMostStretch = null; //Field offset: 0x0
	private const float StraightFrom = null; //Field offset: 0x0
	private const float StumpOverRoot = null; //Field offset: 0x0
	private const float StraightTo = null; //Field offset: 0x0
	private static readonly int PaceId; //Field offset: 0x4
	public static Action Stomped; //Field offset: 0x8
	public Transform head; //Field offset: 0x20
	public Transform leftHand; //Field offset: 0x28
	public Transform rightHand; //Field offset: 0x30
	[Tooltip("What the hands turn by (the tracked controllers); the hands themselves when not set.")]
	public Transform leftAim; //Field offset: 0x38
	[Tooltip("What the hands turn by (the tracked controllers); the hands themselves when not set.")]
	public Transform rightAim; //Field offset: 0x40
	[Tooltip("Another player's: their finger posers (NetworkApe, posed from the network), copied onto this body's.")]
	public HandPoser fingerSourceL; //Field offset: 0x48
	[Tooltip("Another player's: their finger posers (NetworkApe, posed from the network), copied onto this body's.")]
	public HandPoser fingerSourceR; //Field offset: 0x50
	public Entry entry; //Field offset: 0x58
	public bool firstPerson; //Field offset: 0x60
	[Tooltip("How many times its own size it is (MonsterPlayer.ApeSize: the owner's SIZE page, on every headset).")]
	public float sizeBy; //Field offset: 0x64
	[CompilerGenerated]
	private float <EyeHeightNow>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private string <HeadStands>k__BackingField; //Field offset: 0x70
	private Animator anim; //Field offset: 0x78
	private MonsterAnimEvents events; //Field offset: 0x80
	private readonly bool[] onFloor; //Field offset: 0x88
	private readonly Vector3[] handWas; //Field offset: 0x90
	private readonly float[] handSpeed; //Field offset: 0x98
	private readonly float[] offFloor; //Field offset: 0xA0
	private readonly float[] stompIn; //Field offset: 0xA8
	private bool handsKnown; //Field offset: 0xB0
	private Transform model; //Field offset: 0xB8
	private Transform root; //Field offset: 0xC0
	private Transform skull; //Field offset: 0xC8
	private Transform neck; //Field offset: 0xD0
	private Transform upL; //Field offset: 0xD8
	private Transform loL; //Field offset: 0xE0
	private Transform endL; //Field offset: 0xE8
	private Transform upR; //Field offset: 0xF0
	private Transform loR; //Field offset: 0xF8
	private Transform endR; //Field offset: 0x100
	private Transform i1L; //Field offset: 0x108
	private Transform p1L; //Field offset: 0x110
	private Transform i1R; //Field offset: 0x118
	private Transform p1R; //Field offset: 0x120
	private Transform eyeL; //Field offset: 0x128
	private Transform eyeR; //Field offset: 0x130
	private Transform gripL; //Field offset: 0x138
	private Transform gripR; //Field offset: 0x140
	private float risen; //Field offset: 0x148
	private float risenSpeed; //Field offset: 0x14C
	private float floorWas; //Field offset: 0x150
	private float floorShift; //Field offset: 0x154
	private float floorShiftSpeed; //Field offset: 0x158
	private bool floorKnown; //Field offset: 0x15C
	private bool floorWasHit; //Field offset: 0x15D
	private HandPoser posL; //Field offset: 0x160
	private HandPoser posR; //Field offset: 0x168
	private Vector3 lastHead; //Field offset: 0x170
	private Vector3 alignLocal; //Field offset: 0x17C
	private Vector3 restUpL; //Field offset: 0x188
	private Vector3 restLoL; //Field offset: 0x194
	private Vector3 restUpR; //Field offset: 0x1A0
	private Vector3 restLoR; //Field offset: 0x1AC
	private int axisUpL; //Field offset: 0x1B8
	private int axisLoL; //Field offset: 0x1BC
	private int axisUpR; //Field offset: 0x1C0
	private int axisLoR; //Field offset: 0x1C4
	private bool hinge; //Field offset: 0x1C8
	private bool polesKnown; //Field offset: 0x1C9
	private Vector3 alongUpL; //Field offset: 0x1CC
	private Vector3 hingeUpL; //Field offset: 0x1D8
	private Vector3 alongLoL; //Field offset: 0x1E4
	private Vector3 alongUpR; //Field offset: 0x1F0
	private Vector3 hingeUpR; //Field offset: 0x1FC
	private Vector3 alongLoR; //Field offset: 0x208
	private Vector3 poleL; //Field offset: 0x214
	private Vector3 poleR; //Field offset: 0x220
	private float straightL; //Field offset: 0x22C
	private float straightR; //Field offset: 0x230
	private Quaternion restRelL; //Field offset: 0x234
	private Quaternion restRelR; //Field offset: 0x244
	private Quaternion handAtRestL; //Field offset: 0x254
	private Quaternion handAtRestR; //Field offset: 0x264
	private readonly Swing swingL; //Field offset: 0x278
	private readonly Swing swingR; //Field offset: 0x280
	private Transform twistL; //Field offset: 0x288
	private Transform twistR; //Field offset: 0x290
	private Quaternion twistRestL; //Field offset: 0x298
	private Quaternion twistRestR; //Field offset: 0x2A8
	private Quaternion handRestL; //Field offset: 0x2B8
	private Quaternion handRestR; //Field offset: 0x2C8
	private Vector3 twistAxisL; //Field offset: 0x2D8
	private Vector3 twistAxisR; //Field offset: 0x2E4
	private float twistAngleL; //Field offset: 0x2F0
	private float twistAngleR; //Field offset: 0x2F4
	private bool twistsKnown; //Field offset: 0x2F8
	private float speed; //Field offset: 0x2FC
	private float yaw; //Field offset: 0x300
	private float pace; //Field offset: 0x304
	private float running; //Field offset: 0x308
	private bool placed; //Field offset: 0x30C
	private bool aligned; //Field offset: 0x30D
	private Transform chest; //Field offset: 0x310
	private Quaternion[] neckBase; //Field offset: 0x318
	private Quaternion[] skullBase; //Field offset: 0x320
	private Quaternion neckShare; //Field offset: 0x328
	private Quaternion skullOnFace; //Field offset: 0x338
	private bool looking; //Field offset: 0x348
	private bool baseLater; //Field offset: 0x349
	private bool faceKnown; //Field offset: 0x34A
	private bool mirrored; //Field offset: 0x34B
	private bool turnedForMirror; //Field offset: 0x34C
	private Quaternion neckUnturned; //Field offset: 0x350
	private Quaternion skullUnturned; //Field offset: 0x360
	private Quaternion neckTurned; //Field offset: 0x370
	private Quaternion skullTurned; //Field offset: 0x380
	private int lookFrames; //Field offset: 0x390

	public float EyeHeightNow
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string HeadStands
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static MonsterAvatar() { }

	public MonsterAvatar() { }

	[CompilerGenerated]
	internal static void <Bases>g__Add|142_0(ref Vector4 sum, Quaternion q) { }

	[CompilerGenerated]
	internal static Quaternion <Bases>g__Mean|142_1(Vector4 sum) { }

	[CompilerGenerated]
	private Finger <Poser>g__Chain|125_0(string f, ref <>c__DisplayClass125_0 unnamed_param_1) { }

	private static int Along(Transform bone, Transform child) { }

	private void Bases() { }

	private Transform Bone(string n) { }

	public void CloseFingers(bool right, float k) { }

	private static void Copy(HandPoser from, HandPoser to) { }

	public static MonsterAvatar Create(Entry entry, Transform parent, Transform head, Transform l, Transform r, bool firstPerson) { }

	private static Vector3 ElbowPole(Vector3 side, Vector3 back, Quaternion aim) { }

	private void Face() { }

	public Vector3 FistFromHand(bool right) { }

	private float FloorEased(float floorY, bool hit, bool teleported, float dt) { }

	[CompilerGenerated]
	public float get_EyeHeightNow() { }

	[CompilerGenerated]
	public string get_HeadStands() { }

	public Transform Grip(bool right) { }

	private Transform GripOf(Transform hand, Transform index1, Transform pinkie1, Vector3 palm) { }

	public bool Hand(bool right, out Vector3 wrist, out Vector3 palm, out Vector3 knuckles) { }

	internal static void HingeReach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 alongUp, Vector3 hingeUp, Vector3 alongLo, Quaternion restRel, Vector3 pole, float w, Quaternion handTo = null, Quaternion handRest = null, bool handTurns = null, Swing swing = null) { }

	private void HingeRest() { }

	internal static bool HingeRestOf(Transform model, Transform body, Transform up, Transform lo, Transform end, out Vector3 alongUp, out Vector3 hingeUp, out Vector3 alongLo, out Quaternion restRel, out float straight, out Quaternion handRest) { }

	private void LateUpdate() { }

	private void Look(float dt) { }

	private void Mirrored(float dt) { }

	private HandPoser Poser(string side, XRNode node, Vector3 palm, bool remote) { }

	private float Propped(float wanted, float above, float floorY, float dt) { }

	internal static void Reach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 side, Vector3 back, float w) { }

	private static Vector3 ScaleAlong(Vector3 scale, int axis, float s) { }

	[CompilerGenerated]
	private void set_EyeHeightNow(float value) { }

	[CompilerGenerated]
	private void set_HeadStands(string value) { }

	private void Steps(float walk, float run, float dt) { }

	private void Stomps(float dt) { }

	private static void Stretch(Transform up, Transform lo, Transform end, Vector3 target, Vector3 restUp, Vector3 restLo, int axisUp, int axisLo, float w, float straight = null, float most = null) { }

	private static Quaternion Turned(Transform hand, Transform index1, Transform pinkie1, Vector3 palmLocal, Quaternion aim, float palmSide) { }

	private static bool Turns(Transform index1, Transform pinkie1, Vector3 palmLocal) { }

	private static void Twist(Transform twist, Transform lo, Transform end, Quaternion twistRest, Quaternion handRest, Vector3 axis, ref float angle, bool known, float w) { }

	private static bool TwistRest(Transform model, Transform lo, Transform twist, Transform end, out Quaternion twistRest, out Quaternion handRest, out Vector3 axis) { }

	private static Vector3 WristFor(Vector3 at, Transform hand, Transform index1, Transform pinkie1, Quaternion turned) { }

}

