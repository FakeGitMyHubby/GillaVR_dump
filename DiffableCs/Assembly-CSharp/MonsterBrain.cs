//Type is in global namespace

public class MonsterBrain : MonoBehaviour
{
	private struct <>c__DisplayClass188_0
	{
		public MonsterAvatar <>4__this; //Field offset: 0x0
		public string side; //Field offset: 0x8

	}

	public enum State : int
	{
		Wander = null,
		Notice = null,
		Chase = null,
		Search = null,
		Kill = null,
		Recover = null,
		Pry = null,
		Break = null,
	}

	public static readonly List<MonsterBrain> All; //Field offset: 0x0
	public static bool FrozenHere; //Field offset: 0x8
	public static bool IgnoreLocal; //Field offset: 0x9
	public static float TestVoice; //Field offset: 0xC
	private static readonly int SpeedId; //Field offset: 0x10
	private static readonly int PaceId; //Field offset: 0x14
	private static readonly int KillId; //Field offset: 0x18
	private static readonly int PryId; //Field offset: 0x1C
	private static AudioListener ears; //Field offset: 0x20
	private static float earsLookedAt; //Field offset: 0x28
	private static int <OutOfWaterCount>k__BackingField; //Field offset: 0x2C
	private static MicLevel localMic; //Field offset: 0x30
	public Animator animator; //Field offset: 0x20
	public Transform grabSocket; //Field offset: 0x28
	public Transform face; //Field offset: 0x30
	public float clipWalkSpeed; //Field offset: 0x38
	public float clipRunSpeed; //Field offset: 0x3C
	public float killSeconds; //Field offset: 0x40
	public MonsterNet net; //Field offset: 0x48
	public float walkSpeed; //Field offset: 0x50
	public float runSpeed; //Field offset: 0x54
	public float turnSpeed; //Field offset: 0x58
	public float gravity; //Field offset: 0x5C
	public float sightRange; //Field offset: 0x60
	public float sightAngle; //Field offset: 0x64
	public float senseRange; //Field offset: 0x68
	public float loseRange; //Field offset: 0x6C
	public float hearRange; //Field offset: 0x70
	public float hearThreshold; //Field offset: 0x74
	public float hearThroughWalls; //Field offset: 0x78
	public float trailSpacing; //Field offset: 0x7C
	public float grabRange; //Field offset: 0x80
	private float reachedFor; //Field offset: 0x84
	public float reachBelow; //Field offset: 0x88
	public float reachAbove; //Field offset: 0x8C
	public float wanderRadius; //Field offset: 0x90
	public float giveUpSeconds; //Field offset: 0x94
	public float walkAwaySeconds; //Field offset: 0x98
	public float recoverSeconds; //Field offset: 0x9C
	public float killHoldAfterBite; //Field offset: 0xA0
	public bool despawnAfterKill; //Field offset: 0xA4
	public bool killMovesIt; //Field offset: 0xA5
	public float headTurnMost; //Field offset: 0xA8
	public float slowsInto; //Field offset: 0xAC
	public bool gazeByEyes; //Field offset: 0xB0
	public float faceUpMost; //Field offset: 0xB4
	public GillaDummy onlyPrey; //Field offset: 0xB8
	public bool testCalm; //Field offset: 0xC0
	public bool testing; //Field offset: 0xC1
	public bool killLooksUp; //Field offset: 0xC2
	public AudioClip chaseLoop; //Field offset: 0xC8
	public float chaseLoopVolume; //Field offset: 0xD0
	public float health; //Field offset: 0xD4
	public float staggerSeconds; //Field offset: 0xD8
	public float deadSeconds; //Field offset: 0xDC
	public bool pries; //Field offset: 0xE0
	public bool breaksDoors; //Field offset: 0xE1
	public float breakSeconds; //Field offset: 0xE4
	public float breakStand; //Field offset: 0xE8
	public float pryStand; //Field offset: 0xEC
	public float pryLiftSeconds; //Field offset: 0xF0
	public float pryDoneSeconds; //Field offset: 0xF4
	public float climbSpeed; //Field offset: 0xF8
	public float climbPitch; //Field offset: 0xFC
	public bool wallCrawler; //Field offset: 0x100
	public float lurkEvery; //Field offset: 0x104
	public float lurkHeight; //Field offset: 0x108
	public bool weeping; //Field offset: 0x10C
	public float gazeAngle; //Field offset: 0x110
	public float gazeRange; //Field offset: 0x114
	private State <state>k__BackingField; //Field offset: 0x118
	private float <Health>k__BackingField; //Field offset: 0x11C
	private bool <Dead>k__BackingField; //Field offset: 0x120
	private MonsterWounds <Hurt>k__BackingField; //Field offset: 0x128
	private float <SnareLeft>k__BackingField; //Field offset: 0x130
	private float <ClimbPitch>k__BackingField; //Field offset: 0x134
	private GillaDoor <PryDoor>k__BackingField; //Field offset: 0x138
	private bool <Prying>k__BackingField; //Field offset: 0x140
	private bool <Puppet>k__BackingField; //Field offset: 0x141
	private float <AnimSpeed>k__BackingField; //Field offset: 0x144
	private float <AnimPace>k__BackingField; //Field offset: 0x148
	private Vector3 <LookPoint>k__BackingField; //Field offset: 0x14C
	private float <LookWeight>k__BackingField; //Field offset: 0x158
	private float heldSpeed; //Field offset: 0x15C
	private CharacterController cc; //Field offset: 0x160
	private Transform headBone; //Field offset: 0x168
	private Vector3 home; //Field offset: 0x170
	private Vector3 wanderTarget; //Field offset: 0x17C
	private Vector3 stuckAt; //Field offset: 0x188
	private Vector3 pathGoal; //Field offset: 0x194
	private Vector3 lookWant; //Field offset: 0x1A0
	private Vector3 lastSeen; //Field offset: 0x1AC
	private readonly List<Vector3> trail; //Field offset: 0x1B8
	private readonly List<Target> targets; //Field offset: 0x1C0
	private readonly Dictionary<PlayerRef, float> killedAt; //Field offset: 0x1C8
	private Target prey; //Field offset: 0x1D0
	private bool hasPrey; //Field offset: 0x1F0
	private bool killLocal; //Field offset: 0x1F1
	private bool pathOk; //Field offset: 0x1F2
	private bool pathEnds; //Field offset: 0x1F3
	private float wait; //Field offset: 0x1F4
	private float vy; //Field offset: 0x1F8
	private float speed; //Field offset: 0x1FC
	private float stateT; //Field offset: 0x200
	private float unreachT; //Field offset: 0x204
	private float ignoreT; //Field offset: 0x208
	private float stuckT; //Field offset: 0x20C
	private float repathAt; //Field offset: 0x210
	private float yawVel; //Field offset: 0x214
	private float gait; //Field offset: 0x218
	private float nextGlance; //Field offset: 0x21C
	private float lookWeightWant; //Field offset: 0x220
	private NavMeshPath path; //Field offset: 0x228
	private NavMeshPath scratch; //Field offset: 0x230
	private int corner; //Field offset: 0x238
	private bool hasPry; //Field offset: 0x23C
	private State pryFrom; //Field offset: 0x240
	private float pryT; //Field offset: 0x244
	private float doorCheckAt; //Field offset: 0x248
	private bool pryLifted; //Field offset: 0x24C
	private Vector3 prySpot; //Field offset: 0x250
	private Vector3 pryToward; //Field offset: 0x25C
	private MonsterClimb climb; //Field offset: 0x268
	private bool lurking; //Field offset: 0x270
	private int lurkPhase; //Field offset: 0x274
	private float lurkT; //Field offset: 0x278
	private float lurkHold; //Field offset: 0x27C
	private float nextLurk; //Field offset: 0x280
	private Vector3 lurkFoot; //Field offset: 0x284
	private Vector3 lurkInto; //Field offset: 0x290
	private Vector3 lurkFrom; //Field offset: 0x29C
	private Vector3 lurkLand; //Field offset: 0x2A8
	private int climbPhase; //Field offset: 0x2B4
	private float climbT; //Field offset: 0x2B8
	private Vector3 climbFoot; //Field offset: 0x2BC
	private Vector3 climbFrom; //Field offset: 0x2C8
	private Transform model; //Field offset: 0x2D8
	private Quaternion modelRest; //Field offset: 0x2E0
	private AudioSource voice; //Field offset: 0x2F0
	private bool <Chasing>k__BackingField; //Field offset: 0x2F8
	public bool livesBelow; //Field offset: 0x2F9
	private bool asleep; //Field offset: 0x2FA
	private Renderer[] drawn; //Field offset: 0x300
	private readonly List<Renderer> drawnOn; //Field offset: 0x308
	private Transform eyeL; //Field offset: 0x310
	private Transform eyeR; //Field offset: 0x318
	private Vector3 shove; //Field offset: 0x320
	private Vector3 fallAxis; //Field offset: 0x32C
	private float staggerT; //Field offset: 0x338
	private float deadT; //Field offset: 0x33C
	private float snareT; //Field offset: 0x340
	private float stumbleAt; //Field offset: 0x344
	private Quaternion deadFrom; //Field offset: 0x348
	private Vector3 deadAt; //Field offset: 0x358
	private int residentKnown; //Field offset: 0x364
	private float wetT; //Field offset: 0x368
	private Transform rootBone; //Field offset: 0x370
	private Vector3 killFrom; //Field offset: 0x378
	private Vector3 killRest; //Field offset: 0x384
	private float killYaw; //Field offset: 0x390
	private float killRestYaw; //Field offset: 0x394
	private float killTurn; //Field offset: 0x398
	private bool carrying; //Field offset: 0x39C
	private bool turned; //Field offset: 0x39D
	private MonsterPickKill pickKill; //Field offset: 0x3A0
	private float noticeFor; //Field offset: 0x3A8
	private readonly Dictionary<ValueTuple<int, int>, float> marked; //Field offset: 0x3B0
	private readonly List<ValueTuple<int, int>> unmark; //Field offset: 0x3B8
	private readonly Vector3[] parts; //Field offset: 0x3C0
	private bool listening; //Field offset: 0x3C8
	private float listeningSince; //Field offset: 0x3CC
	private float stoodT; //Field offset: 0x3D0
	private Vector3 stoodAt; //Field offset: 0x3D4
	private float hearAt; //Field offset: 0x3E0
	private float searchFor; //Field offset: 0x3E4
	private readonly Dictionary<Transform, ValueTuple<float, bool, float>> ways; //Field offset: 0x3E8
	private float easiestAt; //Field offset: 0x3F0
	private float breakT; //Field offset: 0x3F4

	public float AnimPace
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float AnimSpeed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Chasing
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Climbing
	{
		 get { } //Length: 96
	}

	public float ClimbPitch
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Dead
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static bool Frozen
	{
		 get { } //Length: 148
		 set { } //Length: 96
	}

	public float Health
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MonsterWounds Hurt
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public float KillClock
	{
		 get { } //Length: 336
	}

	public Vector3 LookPoint
	{
		 get { } //Length: 16
		private set { } //Length: 16
	}

	public float LookWeight
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool MarkedYou
	{
		 get { } //Length: 148
	}

	public Vector3 Middle
	{
		 get { } //Length: 288
	}

	private float NeedGap
	{
		 get { } //Length: 148
	}

	public static int OutOfWaterCount
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public MonsterPickKill PickKill
	{
		 get { } //Length: 8
	}

	public Transform PreyHead
	{
		 get { } //Length: 24
	}

	public PlayerRef PreyPlayer
	{
		 get { } //Length: 180
	}

	public GillaDoor PryDoor
	{
		 get { } //Length: 8
		private set { } //Length: 16
	}

	public bool Prying
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Puppet
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float SnareLeft
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public State state
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private bool ThroughDoors
	{
		 get { } //Length: 32
	}

	private static MonsterBrain() { }

	public MonsterBrain() { }

	private bool Asleep() { }

	private void Awake() { }

	private void Begin(State s, float notice = null) { }

	private void BeginBreak(GillaDoor door) { }

	private void BeginPry(GillaDoor door) { }

	public void Blasted(float damage, Vector3 push, Vector3 at, float near) { }

	private Vector3 BreakStep(float dt, ref float want) { }

	private bool CanSee(Transform head) { }

	private void CarryKill() { }

	private void ChaseVoice(float dt) { }

	public void Claimed(PlayerRef who) { }

	private static bool Clear(Vector3 a, Vector3 b) { }

	private void Climb(float dt) { }

	private static bool Crosses(GillaDoor d, Vector3 a, Vector3 b, out float t) { }

	private bool CrossesBarrier(Vector3 to) { }

	private void Die() { }

	private GillaDoor DoorInWay(Vector3 goal, float ahead) { }

	private void Drop() { }

	private void EndLurk(bool chase) { }

	private void EndPry() { }

	private bool Find(Target was, out Target t) { }

	private static Vector3 Flat(Vector3 v) { }

	private static void FreshEars() { }

	private void GatherTargets() { }

	public float get_AnimPace() { }

	public float get_AnimSpeed() { }

	public bool get_Chasing() { }

	public bool get_Climbing() { }

	public float get_ClimbPitch() { }

	public bool get_Dead() { }

	public static bool get_Frozen() { }

	public float get_Health() { }

	public MonsterWounds get_Hurt() { }

	public float get_KillClock() { }

	public Vector3 get_LookPoint() { }

	public float get_LookWeight() { }

	public bool get_MarkedYou() { }

	public Vector3 get_Middle() { }

	private float get_NeedGap() { }

	public static int get_OutOfWaterCount() { }

	public MonsterPickKill get_PickKill() { }

	public Transform get_PreyHead() { }

	public PlayerRef get_PreyPlayer() { }

	public GillaDoor get_PryDoor() { }

	public bool get_Prying() { }

	public bool get_Puppet() { }

	public float get_SnareLeft() { }

	public State get_state() { }

	private bool get_ThroughDoors() { }

	private void Glance(float dt, float weight = null) { }

	private bool GoForEasiest(bool haveOne) { }

	private bool Grabbable(Transform head) { }

	public bool HasYouHere() { }

	private float Heading(Transform bone) { }

	private bool Hear(out Target heard) { }

	public void HeardHealth(float left) { }

	private void Hold(float dt) { }

	private void HoldStill(bool still) { }

	private Vector3 Hunt(Transform head, bool sees) { }

	private bool InReach(Transform head) { }

	private static bool InSpawnFromPast(Vector3 at) { }

	private void Investigate(Target t) { }

	private static ValueTuple<int, int> Key(Target t) { }

	private void LateUpdate() { }

	private void Lie(float dt) { }

	private void Look(Vector3 at, float weight) { }

	private bool LooksAtMe(Transform head) { }

	private void Lurk(float dt) { }

	private bool NearestMarked(out Target best) { }

	public void OnBite() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void OnStab() { }

	public void OnTear() { }

	public void OnThrow() { }

	private bool OutOfWater(float dt) { }

	private void PickWander() { }

	private void PickWander(Nullable<Vector3> from) { }

	public void PlayKill() { }

	private void PoseClimb() { }

	private Vector3 PryStep(float dt, ref float want) { }

	private bool Reachable(Transform head) { }

	private void set_AnimPace(float value) { }

	private void set_AnimSpeed(float value) { }

	private void set_Chasing(bool value) { }

	private void set_ClimbPitch(float value) { }

	private void set_Dead(bool value) { }

	public static void set_Frozen(bool value) { }

	private void set_Health(float value) { }

	private void set_Hurt(MonsterWounds value) { }

	private void set_LookPoint(Vector3 value) { }

	private void set_LookWeight(float value) { }

	private static void set_OutOfWaterCount(int value) { }

	private void set_PryDoor(GillaDoor value) { }

	private void set_Prying(bool value) { }

	public void set_Puppet(bool value) { }

	private void set_SnareLeft(float value) { }

	private void set_state(State value) { }

	public void ShowChasing(bool on) { }

	public void ShowClimb(float pitch) { }

	public void ShowDeath() { }

	public void ShowPry(bool on) { }

	public void ShowPuppet(float animSpeed, float pace, Vector3 look, float lookWeight) { }

	public void ShowSnare(float left) { }

	private bool ShutDoorOn(Vector3[] corners) { }

	private void Snare(float dt) { }

	public void Snared(float seconds, Vector3 at) { }

	private bool Spot(out Target seen) { }

	public void Stabbed(float damage, GoreSection section, Vector3 point) { }

	private void Stagger(float dt) { }

	private void Start() { }

	private void StartClimb(MonsterClimb wall) { }

	private void StartKill(Target t) { }

	private bool StartLurk() { }

	private Vector3 Steer(Vector3 goal) { }

	private bool StoodTooLong(float dt) { }

	private bool Stuck(float dt) { }

	private bool Unblocked(Vector3 a, Vector3 b) { }

	private void Update() { }

	private bool WaitsForClaim(Target t) { }

	private void WalkAway(Vector3 you) { }

	private bool Watched() { }

	private bool Way(Transform head, out float length) { }

	private Vector3 Weep(float dt, bool preyOk, ref float want) { }

	private bool WetAhead(Vector3 to) { }

}

