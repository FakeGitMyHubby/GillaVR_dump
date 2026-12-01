//Type is in global namespace

public class MonsterPlayer : MonoBehaviour
{
	private struct <>c__DisplayClass177_0
	{
		public Vector3 from; //Field offset: 0x0
		public Vector3 middle; //Field offset: 0xC
		public bool inHand; //Field offset: 0x18
		public Matrix4x4 back; //Field offset: 0x1C
		public float dt; //Field offset: 0x5C
		public Rigidbody rb; //Field offset: 0x60
		public Collider box; //Field offset: 0x68
		public MonsterPlayer <>4__this; //Field offset: 0x70

	}

	private sealed class <>c__DisplayClass490_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public Vector3 velocity; //Field offset: 0x18

		public <>c__DisplayClass490_0() { }

		internal void <DropBoth>b__0() { }

	}

	private sealed class <>c__DisplayClass496_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public bool right; //Field offset: 0x18
		public float reach; //Field offset: 0x1C

		public <>c__DisplayClass496_0() { }

		internal void <TakeSecond>b__0() { }

	}

	private sealed class <>c__DisplayClass498_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18
		public Vector3 way; //Field offset: 0x24

		public <>c__DisplayClass498_0() { }

		internal void <Smashing>b__0() { }

	}

	public enum Held : int
	{
		Waiting = null,
		Down = null,
		OnPick = null,
	}

	private static readonly Vector3[] PickPoints; //Field offset: 0x0
	private static readonly float[] PickRadii; //Field offset: 0x8
	private static readonly RaycastHit[] reachHits; //Field offset: 0x10
	private static readonly Collider[] barrierIn; //Field offset: 0x18
	private static MonsterPlayer <Local>k__BackingField; //Field offset: 0x20
	private static int <Current>k__BackingField; //Field offset: 0x28
	private static float <ApeSize>k__BackingField; //Field offset: 0x2C
	private static Action RigChanging; //Field offset: 0x30
	private static Action RigChanged; //Field offset: 0x38
	public static bool OwnerPunches; //Field offset: 0x40
	public static bool MenuPunches; //Field offset: 0x41
	public static Nullable<Vector2> TestRightStick; //Field offset: 0x44
	public static bool EyeLevelForTest; //Field offset: 0x50
	public static int TestGrips; //Field offset: 0x54
	public static float TestBite; //Field offset: 0x58
	public static Nullable<Vector2> TestStick; //Field offset: 0x5C
	public static Action TestEachFrame; //Field offset: 0x68
	public static bool TestAnyHandPunches; //Field offset: 0x70
	private static readonly Vector3 MouthFromEyes; //Field offset: 0x74
	private readonly Vector3[] reachAt; //Field offset: 0x20
	private readonly Vector3[] reachHead; //Field offset: 0x28
	private readonly Quaternion[] reachRig; //Field offset: 0x30
	private readonly int[] reachFrame; //Field offset: 0x38
	private Quaternion pickTurnWas; //Field offset: 0x40
	private bool pickTurnKnown; //Field offset: 0x50
	private bool pickKnocking; //Field offset: 0x51
	private bool pickWasIn; //Field offset: 0x52
	private bool spikeAimKnown; //Field offset: 0x53
	private Vector3 spikeSwing; //Field offset: 0x54
	private Vector3 spikeAimWas; //Field offset: 0x60
	private float spikeSwungAt; //Field offset: 0x6C
	private readonly Vector3[] ballFrom; //Field offset: 0x70
	private readonly Vector3[] ballOff; //Field offset: 0x78
	private readonly float[] ballR; //Field offset: 0x80
	private bool wallIn; //Field offset: 0x88
	private bool flicking; //Field offset: 0x89
	private bool flung; //Field offset: 0x8A
	private bool floorKnown; //Field offset: 0x8B
	private bool handIn; //Field offset: 0x8C
	private bool leftGripWas; //Field offset: 0x8D
	private Vector3 handAt; //Field offset: 0x90
	private Vector3 handPoint; //Field offset: 0x9C
	private Vector3 handLocal; //Field offset: 0xA8
	private Vector3 leftTouchNormal; //Field offset: 0xB4
	private Vector3 flickWas; //Field offset: 0xC0
	private Collider handOn; //Field offset: 0xD0
	private float handSince; //Field offset: 0xD8
	private float handLeftAt; //Field offset: 0xDC
	private float leftGripAt; //Field offset: 0xE0
	private float flickEndedAt; //Field offset: 0xE4
	private int handFrame; //Field offset: 0xE8
	private int leftGripFrame; //Field offset: 0xEC
	private int leftTouchFrame; //Field offset: 0xF0
	private Vector3 wallHand; //Field offset: 0xF4
	private Vector3 wallTip; //Field offset: 0x100
	private Vector3 wallPoint; //Field offset: 0x10C
	private Vector3 wallAxis; //Field offset: 0x118
	private Vector3 wallFaces; //Field offset: 0x124
	private Vector3 wallLocal; //Field offset: 0x130
	private Vector3 wallRel; //Field offset: 0x13C
	private Vector3 wallFix; //Field offset: 0x148
	private Vector3 climbVel; //Field offset: 0x154
	private Vector3 flickPeak; //Field offset: 0x160
	private Vector3 flungPlanar; //Field offset: 0x16C
	private Quaternion wallTurn; //Field offset: 0x178
	private Quaternion wallRig; //Field offset: 0x188
	private Collider wallOn; //Field offset: 0x198
	private FollowRotation wallTurnKeeper; //Field offset: 0x1A0
	private float wallSince; //Field offset: 0x1A8
	private float wallLeftAt; //Field offset: 0x1AC
	private float floorY; //Field offset: 0x1B0
	private float flungAt; //Field offset: 0x1B4
	private int wallFrame; //Field offset: 0x1B8
	private int embedsOffFloor; //Field offset: 0x1BC
	public float squashSpeed; //Field offset: 0x1C0
	public float squashReach; //Field offset: 0x1C4
	public float maxDoorThrow; //Field offset: 0x1C8
	private GillaDoor slabDoor; //Field offset: 0x1D0
	private bool slabRight; //Field offset: 0x1D8
	private Matrix4x4 slabWas; //Field offset: 0x1DC
	private bool slabWasSet; //Field offset: 0x21C
	private GillaDoor slabThrown; //Field offset: 0x220
	private float slabThrownTill; //Field offset: 0x228
	private Vector3 slabThrownFrom; //Field offset: 0x22C
	private readonly Dictionary<int, float> squashed; //Field offset: 0x238
	public Player locomotion; //Field offset: 0x240
	public Rigidbody body; //Field offset: 0x248
	public Transform head; //Field offset: 0x250
	public Transform leftTarget; //Field offset: 0x258
	public Transform rightTarget; //Field offset: 0x260
	public Transform leftFollower; //Field offset: 0x268
	public Transform rightFollower; //Field offset: 0x270
	public GameObject[] apeBodies; //Field offset: 0x278
	public float apeEyeHeight; //Field offset: 0x280
	public float apeReach; //Field offset: 0x284
	public float grabRadius; //Field offset: 0x288
	public float skinTouch; //Field offset: 0x28C
	public float bodyTouch; //Field offset: 0x290
	public float graspFor; //Field offset: 0x294
	public float pullApart; //Field offset: 0x298
	public float snapsAt; //Field offset: 0x29C
	private bool snapped; //Field offset: 0x2A0
	public float mouthReach; //Field offset: 0x2A4
	public float mouthPull; //Field offset: 0x2A8
	public int punchesBeforeRip; //Field offset: 0x2AC
	public float hardestThrow; //Field offset: 0x2B0
	public float slamSwing; //Field offset: 0x2B4
	public float heldReach; //Field offset: 0x2B8
	public float smashSwing; //Field offset: 0x2BC
	public float smashMeet; //Field offset: 0x2C0
	public float punchSwing; //Field offset: 0x2C4
	public float punchSwingLasts; //Field offset: 0x2C8
	public float punchReach; //Field offset: 0x2CC
	public float punchEvery; //Field offset: 0x2D0
	public float freePunchSwing; //Field offset: 0x2D4
	public float punchShoveLeast; //Field offset: 0x2D8
	public float punchShoveMost; //Field offset: 0x2DC
	public float punchShoveLimit; //Field offset: 0x2E0
	public float punchAfterThrow; //Field offset: 0x2E4
	public float heldDeadFor; //Field offset: 0x2E8
	public float neverHeldAfter; //Field offset: 0x2EC
	public float maxBodyThrow; //Field offset: 0x2F0
	public float backHold; //Field offset: 0x2F4
	public float faster; //Field offset: 0x2F8
	private Entry entry; //Field offset: 0x300
	private bool locomotionWasOn; //Field offset: 0x308
	private MonsterAvatar worn; //Field offset: 0x310
	private int wornSkins; //Field offset: 0x318
	private CharacterController walker; //Field offset: 0x320
	private Vector3 planar; //Field offset: 0x328
	private float vy; //Field offset: 0x334
	private float backT; //Field offset: 0x338
	private float killCooldown; //Field offset: 0x33C
	private float standHeight; //Field offset: 0x340
	private float wornFor; //Field offset: 0x344
	private float standEyes; //Field offset: 0x348
	private float crawlSize; //Field offset: 0x34C
	private bool fitted; //Field offset: 0x350
	private float lift; //Field offset: 0x354
	private float standHeadY; //Field offset: 0x358
	private float tallerFor; //Field offset: 0x35C
	private float crouchK; //Field offset: 0x360
	private float crouchDrop; //Field offset: 0x364
	private float standCapsule; //Field offset: 0x368
	private float jumpReadyAt; //Field offset: 0x36C
	private float groundedAt; //Field offset: 0x370
	private float jumpAskedAt; //Field offset: 0x374
	private float crouchClickAt; //Field offset: 0x378
	private bool jumpArmed; //Field offset: 0x37C
	private bool crouchOn; //Field offset: 0x37D
	private bool eyeLevel; //Field offset: 0x37E
	private Transform feetMark; //Field offset: 0x380
	private Vector3 floatBy; //Field offset: 0x388
	private bool floatThrough; //Field offset: 0x394
	private int floatFrame; //Field offset: 0x398
	private RigidbodyInterpolation interp; //Field offset: 0x39C
	private float maxArm; //Field offset: 0x3A0
	private float unstick; //Field offset: 0x3A4
	private float minCast; //Field offset: 0x3A8
	private float velLimit; //Field offset: 0x3AC
	private float maxJump; //Field offset: 0x3B0
	private float jumpBy; //Field offset: 0x3B4
	private Vector3 offL; //Field offset: 0x3B8
	private Vector3 offR; //Field offset: 0x3C4
	private bool crawling; //Field offset: 0x3D0
	private bool gripL; //Field offset: 0x3D1
	private bool gripR; //Field offset: 0x3D2
	private bool wasGripL; //Field offset: 0x3D3
	private bool wasGripR; //Field offset: 0x3D4
	private bool ripping; //Field offset: 0x3D5
	private bool ripWhole; //Field offset: 0x3D6
	private Vector3 lastL; //Field offset: 0x3D8
	private Vector3 lastR; //Field offset: 0x3E4
	private Vector3 velL; //Field offset: 0x3F0
	private Vector3 velR; //Field offset: 0x3FC
	private Vector3 throwL; //Field offset: 0x408
	private Vector3 throwR; //Field offset: 0x414
	private Vector3 lastRealL; //Field offset: 0x420
	private Vector3 lastRealR; //Field offset: 0x42C
	private Vector3 realVelL; //Field offset: 0x438
	private Vector3 realVelR; //Field offset: 0x444
	private float punchIn; //Field offset: 0x450
	private float swungFor; //Field offset: 0x454
	private Vector3 swung; //Field offset: 0x458
	private readonly Vector3[] armWas; //Field offset: 0x468
	private readonly Vector3[] armSwung; //Field offset: 0x470
	private readonly float[] armSwungAt; //Field offset: 0x478
	private readonly float[] armLostAt; //Field offset: 0x480
	private readonly int[] deadBody; //Field offset: 0x488
	private readonly float[] deadSince; //Field offset: 0x490
	private NetworkApe held; //Field offset: 0x498
	private GillaDummy heldDummy; //Field offset: 0x4A0
	private bool heldRight; //Field offset: 0x4A8
	private float heldSince; //Field offset: 0x4AC
	private NetworkApe second; //Field offset: 0x4B0
	private GillaDummy secondDummy; //Field offset: 0x4B8
	private bool secondRight; //Field offset: 0x4C0
	private float secondSince; //Field offset: 0x4C4
	private ApePart ripPart; //Field offset: 0x4C8
	private float ripStart; //Field offset: 0x4CC
	private float ripStartReal; //Field offset: 0x4D0
	private readonly int[] bodyOf; //Field offset: 0x4D8
	private readonly int[] bodyPart; //Field offset: 0x4E0
	private readonly GillaPieceId[] pieceIn; //Field offset: 0x4E8
	private int ripBody; //Field offset: 0x4F0
	private int ripBodyPart; //Field offset: 0x4F4
	private bool ripBodyRight; //Field offset: 0x4F8
	private float ripBodyStart; //Field offset: 0x4FC
	private float ripBodyStartReal; //Field offset: 0x500
	private int awaitBody; //Field offset: 0x504
	private int awaitPart; //Field offset: 0x508
	private bool awaitRight; //Field offset: 0x50C
	private float awaitUntil; //Field offset: 0x510
	private float nextAtRest; //Field offset: 0x514
	private float snaredTill; //Field offset: 0x518
	private float struggleBuzz; //Field offset: 0x51C
	private Vector3 snaredAt; //Field offset: 0x520
	private Vector3 snaredHead; //Field offset: 0x52C
	private bool wasSnared; //Field offset: 0x538
	private float walkingAt; //Field offset: 0x53C
	private Vector3 roomVel; //Field offset: 0x540
	private Vector3 roomWas; //Field offset: 0x54C
	private int fistsFrame; //Field offset: 0x558
	private bool spawnRoomTold; //Field offset: 0x55C
	private float <SpawnRoomToldAt>k__BackingField; //Field offset: 0x560
	private bool shopTold; //Field offset: 0x564
	private float <ShopToldAt>k__BackingField; //Field offset: 0x568
	private readonly List<Vector3> touching; //Field offset: 0x570
	private float closedL; //Field offset: 0x578
	private float closedR; //Field offset: 0x57C
	private bool biteHeld; //Field offset: 0x580
	private float biteFrom; //Field offset: 0x584
	private float bitFor; //Field offset: 0x588
	private int biteFrame; //Field offset: 0x58C
	private NetworkApe bitten; //Field offset: 0x590
	private GillaDummy bittenDummy; //Field offset: 0x598
	private int <HeadsBitten>k__BackingField; //Field offset: 0x5A0
	private float chewAt; //Field offset: 0x5A4
	private float gnawAt; //Field offset: 0x5A8
	private bool chewed; //Field offset: 0x5AC
	private bool spurted; //Field offset: 0x5AD

	public static event Action RigChanged
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static event Action RigChanging
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static bool ApePunchesOffHere
	{
		 get { } //Length: 296
	}

	public static float ApeSize
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public float ArmSwungLately
	{
		 get { } //Length: 272
	}

	private bool Bites
	{
		 get { } //Length: 100
	}

	public bool BitingNow
	{
		 get { } //Length: 152
	}

	private float BodyTouch
	{
		 get { } //Length: 60
	}

	private static bool Carries
	{
		 get { } //Length: 296
	}

	public float ClimbFloor
	{
		 get { } //Length: 8
	}

	public bool Climbing
	{
		 get { } //Length: 8
	}

	public bool CrouchClicked
	{
		 get { } //Length: 8
	}

	public float CrouchDropNow
	{
		 get { } //Length: 8
	}

	public float CrouchedNow
	{
		 get { } //Length: 8
	}

	public static int Current
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public int EmbedsSinceFloor
	{
		 get { } //Length: 8
	}

	private float FeetDown
	{
		 get { } //Length: 16
	}

	public float FeetNow
	{
		 get { } //Length: 56
	}

	public static bool FistsOffInShop
	{
		 get { } //Length: 292
	}

	public static bool FistsOffInSpawn
	{
		 get { } //Length: 292
	}

	public bool HandOnWall
	{
		 get { } //Length: 8
	}

	private bool HasSecond
	{
		 get { } //Length: 152
	}

	public int HeadsBitten
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private bool Hung
	{
		 get { } //Length: 32
	}

	public static bool IsMonster
	{
		 get { } //Length: 144
	}

	public float JumpOfEyes
	{
		 get { } //Length: 128
	}

	private static bool LeftGrip
	{
		 get { } //Length: 144
	}

	private bool LeftHandFree
	{
		 get { } //Length: 376
	}

	public static MonsterPlayer Local
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static bool MenuShoves
	{
		 get { } //Length: 128
	}

	public Vector3 MouthNow
	{
		 get { } //Length: 444
	}

	public bool OnLegs
	{
		 get { } //Length: 96
	}

	public float PunchReadyIn
	{
		 get { } //Length: 16
	}

	private float ReallyApart
	{
		 get { } //Length: 184
	}

	private bool RightHandFree
	{
		 get { } //Length: 364
	}

	public bool Ripping
	{
		 get { } //Length: 8
	}

	public bool RippingWhole
	{
		 get { } //Length: 32
	}

	private bool ShopHolds
	{
		 get { } //Length: 268
	}

	public float ShopToldAt
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private bool SpawnRoomHolds
	{
		 get { } //Length: 268
	}

	public float SpawnRoomToldAt
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool ThrownOffWall
	{
		 get { } //Length: 8
	}

	public float WalkingAt
	{
		 get { } //Length: 8
	}

	public Vector3 WallPoint
	{
		 get { } //Length: 16
	}

	private bool WantsBack
	{
		 get { } //Length: 348
	}

	public MonsterAvatar WornBody
	{
		 get { } //Length: 8
	}

	private static PlayerRef You
	{
		 get { } //Length: 332
	}

	private static MonsterPlayer() { }

	public MonsterPlayer() { }

	private bool <CarriedOut>g__Out|488_0(NetworkApe a) { }

	private Vector3 <Squashing>g__Going|177_1(Vector3 on, ref <>c__DisplayClass177_0 unnamed_param_1) { }

	private bool <Squashing>g__Meets|177_2(Vector3 p, out Vector3 way, ref <>c__DisplayClass177_0 unnamed_param_2) { }

	private bool <Squashing>g__OnYourSide|177_0(Vector3 p, ref <>c__DisplayClass177_0 unnamed_param_1) { }

	public static void add_RigChanged(Action value) { }

	public static void add_RigChanging(Action value) { }

	private void ApeHands(bool fists, bool carries) { }

	private void ApeLetGo(bool keepCarried = null) { }

	private void ApePunches() { }

	private void ArmSwing(int i, Vector3 real, float dt) { }

	private void AsSecond(Action act) { }

	public void Await(int body, int part, bool right) { }

	private void AwaitBody() { }

	private void AwaitTorn() { }

	private void Awake() { }

	private void BackToApe() { }

	private Vector3 BarrierFree(Vector3 top, Vector3 bottom, float r, Vector3 move, out bool met, out Vector3 normal) { }

	public void Become(int monster) { }

	private void BiteBlood(Vector3 head, Vector3 mouth, bool first) { }

	private void BiteOff(Vector3 at) { }

	private static float BiteTrigger() { }

	private void Biting() { }

	private bool Blocked(Vector3 from, Vector3 to, bool pick, out RaycastHit hit) { }

	private void Bodies(float reach, bool grab, bool tears = null) { }

	public ValueTuple<int, int> BodyIn(bool right) { }

	public static void BodyRekeyed(int from, int to) { }

	private void Both(float reach) { }

	private static bool Button(XRNode node, InputFeatureUsage<bool> usage) { }

	private static void Buzz(XRNode node, float amp, float seconds) { }

	internal static bool CanTouch(NetworkApe a, bool inAnothersHand = null) { }

	private bool CarriedOut() { }

	public static bool Carrying(int hand) { }

	private static bool Climbable(Collider c, Vector3 normal) { }

	private void ClimbOn(float dt) { }

	public void CloseFingers(bool right, float k) { }

	private void Crawl(Entry e) { }

	private void Crouch(bool held, float dt) { }

	private void CrouchCapsule() { }

	private void Drop(Vector3 velocity) { }

	private void DropBoth(Vector3 velocity) { }

	private void DropDummy(Vector3 velocity) { }

	private void DummyDied(GillaDummy d) { }

	private bool Embed(Vector3 handAt, RaycastHit hit, Vector3 axis, Vector3 tip, Vector3 aim, float k) { }

	public void ExpectBody(int id, bool right) { }

	private static bool EyeLevelTracking(float headY) { }

	private void Fall() { }

	private Transform FeetMark() { }

	public static bool Fingertip(bool right, out Vector3 tip) { }

	private bool Fist(bool right) { }

	public bool FistNow(bool right) { }

	public void Float(Vector3 velocity, bool through) { }

	private static Vector3 FloorUnder(Vector3 from) { }

	private void Flying(float dt) { }

	private void FollowHands(float dt) { }

	private void FollowHead() { }

	private void ForgetReach() { }

	private void FreePunching() { }

	private void Freeze(bool on) { }

	public static bool get_ApePunchesOffHere() { }

	public static float get_ApeSize() { }

	public float get_ArmSwungLately() { }

	private bool get_Bites() { }

	public bool get_BitingNow() { }

	private float get_BodyTouch() { }

	private static bool get_Carries() { }

	public float get_ClimbFloor() { }

	public bool get_Climbing() { }

	public bool get_CrouchClicked() { }

	public float get_CrouchDropNow() { }

	public float get_CrouchedNow() { }

	public static int get_Current() { }

	public int get_EmbedsSinceFloor() { }

	private float get_FeetDown() { }

	public float get_FeetNow() { }

	public static bool get_FistsOffInShop() { }

	public static bool get_FistsOffInSpawn() { }

	public bool get_HandOnWall() { }

	private bool get_HasSecond() { }

	public int get_HeadsBitten() { }

	private bool get_Hung() { }

	public static bool get_IsMonster() { }

	public float get_JumpOfEyes() { }

	private static bool get_LeftGrip() { }

	private bool get_LeftHandFree() { }

	public static MonsterPlayer get_Local() { }

	private static bool get_MenuShoves() { }

	public Vector3 get_MouthNow() { }

	public bool get_OnLegs() { }

	public float get_PunchReadyIn() { }

	private float get_ReallyApart() { }

	private bool get_RightHandFree() { }

	public bool get_Ripping() { }

	public bool get_RippingWhole() { }

	private bool get_ShopHolds() { }

	public float get_ShopToldAt() { }

	private bool get_SpawnRoomHolds() { }

	public float get_SpawnRoomToldAt() { }

	public bool get_ThrownOffWall() { }

	public float get_WalkingAt() { }

	public Vector3 get_WallPoint() { }

	private bool get_WantsBack() { }

	public MonsterAvatar get_WornBody() { }

	private static PlayerRef get_You() { }

	private bool Grabbable(Collider c, Vector3 normal, Vector3 point, float k) { }

	private void Grabbing(float reach) { }

	private void GrabWall(float k) { }

	private static bool Grip(XRNode node) { }

	private void HalvesInHands(int id, bool plusInRight) { }

	private bool HandHolds(float k, Quaternion turned, float size, out Vector3 gap, out Vector3 swing) { }

	private Vector3 HandOnYourSide(Vector3 at, float r) { }

	private void HandPoints(bool right, List<Vector3> into) { }

	private void Hands(float dt) { }

	private bool HandTaken(int i) { }

	private void Hanging(float dt, float k) { }

	private void HangStill() { }

	private bool HeadAtSize(float k, out Vector3 at) { }

	private bool Headroom() { }

	private void HeldDied() { }

	public PlayerRef HeldIn(bool right) { }

	private void HoldBody(GillaCorpse c, int part, bool right, bool byMiddle = null) { }

	private Transform Holding(bool right) { }

	private void HoldingDummy(float reach) { }

	private void HoldPiece(GillaPieceId p, bool right) { }

	public Transform HoldPoint(bool right) { }

	private static bool InAnothersHand(NetworkApe a) { }

	private ValueTuple<Vector3, Quaternion> InHand(bool right, Transform thing, bool byMiddle = null) { }

	public static bool InShop(Vector3 at) { }

	public static bool InSpawnRoom(Vector3 at) { }

	private void InThisHand() { }

	private static bool IsBarrier(Collider c) { }

	private bool KilledInHand() { }

	private void Killing(float reach, float dt) { }

	public static bool LandsOn(NetworkApe a) { }

	private void LateUpdate() { }

	private void LetGoAll() { }

	private void LetGoBody(bool right, Vector3 velocity) { }

	private void LetGoHand(bool thrown = null) { }

	private void LetGoHandMoving(float k) { }

	private void LetGoPiece(bool right, Vector3 velocity) { }

	private void LetGoSlab(Vector3 velocity) { }

	private void LetGoWall(bool popped = null) { }

	private Vector3 Levered(Vector3 end, int balls, Quaternion spin) { }

	private void Lift(float eyeHeight) { }

	public bool MenuShove(NetworkApe who, Vector3 going) { }

	private static Vector3 MiddleOf(NetworkApe who, GillaDummy d, Transform hand) { }

	private static NetworkApe Nearest(Vector3 at, float reach) { }

	private static NetworkApe NearestBody(Vector3 at, float reach) { }

	private float NearestGrab(Vector3 from, Vector3 dir, float r, float far, float k, ref RaycastHit hit) { }

	private static GillaDoor NearestLoose(Vector3 at, float reach) { }

	public static bool NoPunchingAt(Vector3 at) { }

	private static bool NotWalker(Collider c) { }

	private static bool OnBody(Dismemberment body, Transform left, Transform right, List<Vector3> touching, float touch) { }

	private void OnDestroy() { }

	private static NetworkApe OnSomeone(List<Vector3> touching, float touch) { }

	public static bool Part(NetworkApe who, Vector3 hand, float reach, out ApePart part, out float away) { }

	private Vector3 PastBarriers(Vector3 move) { }

	private bool PickHolds(float dt, float k, Quaternion turned, float size, out Vector3 gap, out Vector3 swing) { }

	private void PickUp(bool right, float reach) { }

	public GillaPieceId PieceIn(bool right) { }

	private void PlaceFeet() { }

	private static void PrepareRips() { }

	private float Pulled(float drawnFrom, float reallyFrom) { }

	private bool PulledApart(float drawnFrom, float reallyFrom) { }

	private NetworkApe Punchable(Vector3 real, Vector3 drawn, float reach, Vector3 swing, out GoreSection section, out Vector3 point) { }

	private bool PunchCorpse(Vector3 fist, Vector3 swing, float size) { }

	private bool PunchDoor(Vector3 from, Vector3 fist, Vector3 swing, float size) { }

	private bool Punching() { }

	private bool PunchingDummy(GillaDummy d) { }

	private Vector3 Reach(bool right, Vector3 target) { }

	private Vector3 RealHand(bool right) { }

	private void Remember(int i, Vector3 at, Transform hand) { }

	public static void remove_RigChanged(Action value) { }

	public static void remove_RigChanging(Action value) { }

	private bool Resize(float s, bool needsRoom) { }

	public static float RigOf(NetworkApe who) { }

	private void RipBody(GillaCorpse body) { }

	private void RipDummy(GillaDummy d) { }

	private void RipHeld() { }

	private static bool SandboxLets(NetworkApe a) { }

	private void SayShop(bool off) { }

	private void SaySpawnRoom(bool off) { }

	private void ScaleAboutHead(float s) { }

	private static void set_ApeSize(float value) { }

	private static void set_Current(int value) { }

	private void set_HeadsBitten(int value) { }

	private static void set_Local(MonsterPlayer value) { }

	private void set_ShopToldAt(float value) { }

	private void set_SpawnRoomToldAt(float value) { }

	public bool SetApeSize(float s, bool needsRoom = null) { }

	private void Settle(float eyeY) { }

	private Vector3 Shove(NetworkApe who, Vector3 swing, float size) { }

	private void ShowPull() { }

	private void Size(float eyeHeight) { }

	private bool SlabIn(bool right) { }

	private void SlabInHand() { }

	private bool SlamHit(Vector3 middle, Vector3 eyes, out RaycastHit hit, out Vector3 swing) { }

	private bool Slamming() { }

	private bool SlammingDummy(GillaDummy d) { }

	private Vector3 Slide(Vector3 end, Vector3 to, Vector3 normal, int balls, Quaternion spin) { }

	private bool Smashing() { }

	private void SmashOne(Vector3 at, Vector3 faces) { }

	public void Snared(float seconds) { }

	private bool SomeoneByFist(Vector3 fist, float size) { }

	private void SpikeSwing(Vector3 aim, float dt) { }

	private void Squashing(GillaDoor d, bool inHand) { }

	private void StandStill() { }

	private void Start() { }

	private static Vector2 Stick(XRNode node) { }

	private bool Stops(Collider c) { }

	private void Swap() { }

	private bool Swept(Vector3 a, Vector3 b, float r, bool pick, out RaycastHit hit, out float went, out bool wentIn, out RaycastHit inHit) { }

	public Vector3 Swung(Vector3 swing, float dt) { }

	private void TakeBite(Vector3 mouth, float reach) { }

	private void TakeDummy(bool right, List<Vector3> touching, float reach) { }

	private bool TakeSecond(bool right, float reach) { }

	private void TakeSlabs(float reach) { }

	private void TellAtRest(bool mine = null) { }

	private void TellSlabsAtRest(NetworkApe you) { }

	private void Throw(Vector3 v, float k) { }

	private static bool Touches(Collider box, Vector3 from, Vector3 to, Vector3 swing, float touch, out Vector3 on) { }

	public float TouchFrom(Component body, bool right) { }

	private static bool Tracked(XRNode node) { }

	private static float TriggerOf(XRNode node) { }

	private void Turn(int monster) { }

	private void Update() { }

	private void Walk(Entry e) { }

	private void Walking(Vector3 moved, float dt) { }

	private void WalkOn(float dt) { }

	private static bool Walled(Vector3 from, Vector3 to) { }

	private Vector3 WallHand(Transform hand, float k) { }

	private bool WallUnderHand(Vector3 hand, Vector3 want, float r, float k, out RaycastHit hit) { }

	public bool WouldTakeHold(Dismemberment body, Transform left, Transform right, bool rightHand) { }

}

