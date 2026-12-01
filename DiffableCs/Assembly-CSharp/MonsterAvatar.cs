//Type is in global namespace

public class MonsterAvatar : MonoBehaviour
{
	public class Skin
	{
		public string id; //Field offset: 0x10
		public string monster; //Field offset: 0x18
		public string label; //Field offset: 0x20
		public Rarity rarity; //Field offset: 0x28
		private GillaSkinLook look; //Field offset: 0x30
		private bool looked; //Field offset: 0x38

		public Skin() { }

		public GillaSkinLook Look() { }

	}

	internal sealed class Swing
	{
		public float round; //Field offset: 0x10
		public bool known; //Field offset: 0x14

		public Swing() { }

	}

	private static readonly int SpeedId; //Field offset: 0x0
	private static readonly int PaceId; //Field offset: 0x4
	public static Action Stomped; //Field offset: 0x8
	public Transform head; //Field offset: 0x20
	public Transform leftHand; //Field offset: 0x28
	public Transform rightHand; //Field offset: 0x30
	public Transform leftAim; //Field offset: 0x38
	public Transform rightAim; //Field offset: 0x40
	public HandPoser fingerSourceL; //Field offset: 0x48
	public HandPoser fingerSourceR; //Field offset: 0x50
	public Entry entry; //Field offset: 0x58
	public bool firstPerson; //Field offset: 0x60
	public float sizeBy; //Field offset: 0x64
	public Transform standsOn; //Field offset: 0x68
	private float <EyeHeightNow>k__BackingField; //Field offset: 0x70
	private float <CrouchMost>k__BackingField; //Field offset: 0x74
	private float <Crouched>k__BackingField; //Field offset: 0x78
	private float <Raised>k__BackingField; //Field offset: 0x7C
	private float <Hunched>k__BackingField; //Field offset: 0x80
	public float movingAt; //Field offset: 0x84
	private string <HeadStands>k__BackingField; //Field offset: 0x88
	private Animator anim; //Field offset: 0x90
	private MonsterAnimEvents events; //Field offset: 0x98
	private readonly bool[] onFloor; //Field offset: 0xA0
	private readonly Vector3[] handWas; //Field offset: 0xA8
	private readonly float[] handSpeed; //Field offset: 0xB0
	private readonly float[] offFloor; //Field offset: 0xB8
	private readonly float[] stompIn; //Field offset: 0xC0
	private bool handsKnown; //Field offset: 0xC8
	private Transform model; //Field offset: 0xD0
	private Transform root; //Field offset: 0xD8
	private Transform skull; //Field offset: 0xE0
	private Transform neck; //Field offset: 0xE8
	private Transform upL; //Field offset: 0xF0
	private Transform loL; //Field offset: 0xF8
	private Transform endL; //Field offset: 0x100
	private Transform upR; //Field offset: 0x108
	private Transform loR; //Field offset: 0x110
	private Transform endR; //Field offset: 0x118
	private Transform i1L; //Field offset: 0x120
	private Transform p1L; //Field offset: 0x128
	private Transform i1R; //Field offset: 0x130
	private Transform p1R; //Field offset: 0x138
	private Transform i2L; //Field offset: 0x140
	private Transform i3L; //Field offset: 0x148
	private Transform i2R; //Field offset: 0x150
	private Transform i3R; //Field offset: 0x158
	private Transform eyeL; //Field offset: 0x160
	private Transform eyeR; //Field offset: 0x168
	private Transform gripL; //Field offset: 0x170
	private Transform gripR; //Field offset: 0x178
	private Transform thighL; //Field offset: 0x180
	private Transform shinL; //Field offset: 0x188
	private Transform footL; //Field offset: 0x190
	private Transform thighR; //Field offset: 0x198
	private Transform shinR; //Field offset: 0x1A0
	private Transform footR; //Field offset: 0x1A8
	private Transform spine; //Field offset: 0x1B0
	private bool crouchKnown; //Field offset: 0x1B8
	private Quaternion spineWas; //Field offset: 0x1BC
	private Quaternion spineBent; //Field offset: 0x1CC
	private bool spineSet; //Field offset: 0x1DC
	private float plantAt; //Field offset: 0x1E0
	private float standing; //Field offset: 0x1E4
	private float standsAt; //Field offset: 0x1E8
	private float risen; //Field offset: 0x1EC
	private float risenSpeed; //Field offset: 0x1F0
	private float flying; //Field offset: 0x1F4
	private float headRise; //Field offset: 0x1F8
	private float onHead; //Field offset: 0x1FC
	private float eyesWere; //Field offset: 0x200
	private float downFor; //Field offset: 0x204
	private float riseWant; //Field offset: 0x208
	private float floorWas; //Field offset: 0x20C
	private float floorShift; //Field offset: 0x210
	private float floorShiftSpeed; //Field offset: 0x214
	private bool floorKnown; //Field offset: 0x218
	private bool floorWasHit; //Field offset: 0x219
	private HandPoser posL; //Field offset: 0x220
	private HandPoser posR; //Field offset: 0x228
	private Vector3 lastHead; //Field offset: 0x230
	private Vector3 alignLocal; //Field offset: 0x23C
	private Vector3 restUpL; //Field offset: 0x248
	private Vector3 restLoL; //Field offset: 0x254
	private Vector3 restUpR; //Field offset: 0x260
	private Vector3 restLoR; //Field offset: 0x26C
	private int axisUpL; //Field offset: 0x278
	private int axisLoL; //Field offset: 0x27C
	private int axisUpR; //Field offset: 0x280
	private int axisLoR; //Field offset: 0x284
	private bool hinge; //Field offset: 0x288
	private bool polesKnown; //Field offset: 0x289
	private Vector3 alongUpL; //Field offset: 0x28C
	private Vector3 hingeUpL; //Field offset: 0x298
	private Vector3 alongLoL; //Field offset: 0x2A4
	private Vector3 alongUpR; //Field offset: 0x2B0
	private Vector3 hingeUpR; //Field offset: 0x2BC
	private Vector3 alongLoR; //Field offset: 0x2C8
	private Vector3 poleL; //Field offset: 0x2D4
	private Vector3 poleR; //Field offset: 0x2E0
	private float straightL; //Field offset: 0x2EC
	private float straightR; //Field offset: 0x2F0
	private Quaternion restRelL; //Field offset: 0x2F4
	private Quaternion restRelR; //Field offset: 0x304
	private Quaternion handAtRestL; //Field offset: 0x314
	private Quaternion handAtRestR; //Field offset: 0x324
	private readonly Swing swingL; //Field offset: 0x338
	private readonly Swing swingR; //Field offset: 0x340
	private Transform twistL; //Field offset: 0x348
	private Transform twistR; //Field offset: 0x350
	private Vector3 handBaseL; //Field offset: 0x358
	private Vector3 handBaseR; //Field offset: 0x364
	private Quaternion twistRestL; //Field offset: 0x370
	private Quaternion twistRestR; //Field offset: 0x380
	private Quaternion handRestL; //Field offset: 0x390
	private Quaternion handRestR; //Field offset: 0x3A0
	private Vector3 twistAxisL; //Field offset: 0x3B0
	private Vector3 twistAxisR; //Field offset: 0x3BC
	private float twistAngleL; //Field offset: 0x3C8
	private float twistAngleR; //Field offset: 0x3CC
	private float twistShareL; //Field offset: 0x3D0
	private float twistShareR; //Field offset: 0x3D4
	private bool twistsKnown; //Field offset: 0x3D8
	private float speed; //Field offset: 0x3DC
	private float yaw; //Field offset: 0x3E0
	private float pace; //Field offset: 0x3E4
	private float running; //Field offset: 0x3E8
	private bool placed; //Field offset: 0x3EC
	private bool aligned; //Field offset: 0x3ED
	private Transform chest; //Field offset: 0x3F0
	private Quaternion[] neckBase; //Field offset: 0x3F8
	private Quaternion[] skullBase; //Field offset: 0x400
	private Quaternion neckShare; //Field offset: 0x408
	private Quaternion skullOnFace; //Field offset: 0x418
	private bool looking; //Field offset: 0x428
	private bool baseLater; //Field offset: 0x429
	private bool faceKnown; //Field offset: 0x42A
	private bool mirrored; //Field offset: 0x42B
	private bool turnedForMirror; //Field offset: 0x42C
	private Quaternion neckUnturned; //Field offset: 0x430
	private Quaternion skullUnturned; //Field offset: 0x440
	private Quaternion neckTurned; //Field offset: 0x450
	private Quaternion skullTurned; //Field offset: 0x460
	private int lookFrames; //Field offset: 0x470
	private readonly Swing pinSwing; //Field offset: 0x478
	private float sitsNow; //Field offset: 0x480
	private float stopPush; //Field offset: 0x484

	public float Crouched
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float CrouchMost
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float EyeHeightNow
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float EyeSpread
	{
		 get { } //Length: 328
	}

	public float HandScaleNow
	{
		 get { } //Length: 24
	}

	public string HeadStands
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float Hunched
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float Raised
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Transform RightHandBone
	{
		 get { } //Length: 8
	}

	public bool StandsInIdle
	{
		 get { } //Length: 20
	}

	private static MonsterAvatar() { }

	public MonsterAvatar() { }

	internal static void <Bases>g__Add|219_0(ref Vector4 sum, Quaternion q) { }

	internal static Quaternion <Bases>g__Mean|219_1(Vector4 sum) { }

	private Finger <Poser>g__Chain|188_0(string f, ref <>c__DisplayClass188_0 unnamed_param_1) { }

	private void Airborne(Vector3 h, float eyesY, float lowest, float floorY, bool caughtUp, bool teleported, float dt) { }

	private static int Along(Transform bone, Transform child) { }

	private void Bases() { }

	private Transform Bone(string n) { }

	public void CloseFingers(bool right, float k) { }

	private static void Copy(HandPoser from, HandPoser to) { }

	public static MonsterAvatar Create(Entry entry, Transform parent, Transform head, Transform l, Transform r, bool firstPerson) { }

	private static float Eased01(float x) { }

	private static Vector3 ElbowPole(Vector3 side, Vector3 back, Quaternion aim, float follows = null) { }

	private Vector3 EyesNow() { }

	private void Face() { }

	public bool Fingertip(bool right, out Vector3 tip) { }

	public Vector3 FistFromHand(bool right) { }

	private float FloorEased(float floorY, bool hit, bool teleported, float dt) { }

	private float FloorStop(float wanted, float lowest, bool teleported, float dt) { }

	private static float Fold(Transform thigh, Transform shin, Transform foot, float floor) { }

	public float get_Crouched() { }

	public float get_CrouchMost() { }

	public float get_EyeHeightNow() { }

	public float get_EyeSpread() { }

	public float get_HandScaleNow() { }

	public string get_HeadStands() { }

	public float get_Hunched() { }

	public float get_Raised() { }

	public Transform get_RightHandBone() { }

	public bool get_StandsInIdle() { }

	public Transform Grip(bool right) { }

	private Transform GripOf(Transform hand, Transform index1, Transform pinkie1, Vector3 palm) { }

	public bool Hand(bool right, out Vector3 wrist, out Vector3 palm, out Vector3 knuckles) { }

	private static bool Handless(Transform model, Transform hand) { }

	internal static void HingeReach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 alongUp, Vector3 hingeUp, Vector3 alongLo, Quaternion restRel, Vector3 pole, float w, Quaternion handTo = null, Quaternion handRest = null, bool handTurns = null, Swing swing = null) { }

	private void HingeRest() { }

	internal static bool HingeRestOf(Transform model, Transform body, Transform up, Transform lo, Transform end, out Vector3 alongUp, out Vector3 hingeUp, out Vector3 alongLo, out Quaternion restRel, out float straight, out Quaternion handRest) { }

	private float Hunch(float angle, bool only) { }

	private void LateUpdate() { }

	private void Look(float dt) { }

	private void Mirrored(float dt) { }

	internal void PinRight(Vector3 at, Quaternion turn) { }

	private static float PlantOf(Animator anim) { }

	private HandPoser Poser(string side, XRNode node, Vector3 palm, bool remote) { }

	private float Propped(float wanted, float floorY, float dt) { }

	internal static void Reach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 side, Vector3 back, float w) { }

	private static void Reach(Transform thigh, Transform shin, Transform foot, Vector3 target, Vector3 forward) { }

	private static Vector3 ScaleAlong(Vector3 scale, int axis, float s) { }

	private void set_Crouched(float value) { }

	private void set_CrouchMost(float value) { }

	private void set_EyeHeightNow(float value) { }

	private void set_HeadStands(string value) { }

	private void set_Hunched(float value) { }

	private void set_Raised(float value) { }

	private void Stance(float gap, float eyes, float dt) { }

	private void Steps(float walk, float run, float dt) { }

	private void Stomps(float dt) { }

	private static void Stretch(Transform up, Transform lo, Transform end, Vector3 target, Vector3 restUp, Vector3 restLo, int axisUp, int axisLo, float w, float straight = null, float most = null) { }

	private static Quaternion Turned(Transform hand, Transform index1, Transform pinkie1, Vector3 palmLocal, Quaternion aim, float palmSide) { }

	private static bool Turns(Transform index1, Transform pinkie1, Vector3 palmLocal) { }

	private static void Twist(Transform twist, Transform lo, Transform end, Quaternion twistRest, Quaternion handRest, Vector3 axis, ref float angle, bool known, float w, float share = null) { }

	private static bool TwistRest(Transform model, Transform lo, Transform twist, Transform end, out Quaternion twistRest, out Quaternion handRest, out Vector3 axis) { }

	private static Vector3 WristFor(Vector3 at, Transform hand, Transform index1, Transform pinkie1, Quaternion turned) { }

}

