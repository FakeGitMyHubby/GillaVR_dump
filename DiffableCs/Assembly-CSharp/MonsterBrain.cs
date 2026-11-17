//Type is in global namespace

[RequireComponent(typeof(CharacterController))]
public class MonsterBrain : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass125_0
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

	private const int Solid = null; //Field offset: 0x0
	private const float ClaimSlack = null; //Field offset: 0x0
	public static readonly List<MonsterBrain> All; //Field offset: 0x0
	private const float EasiestBy = null; //Field offset: 0x0
	private const float EasiestEvery = null; //Field offset: 0x0
	private const float StoodMost = null; //Field offset: 0x0
	private const float OnTopOf = null; //Field offset: 0x0
	private const float ListenMost = null; //Field offset: 0x0
	private const float ListenAgain = null; //Field offset: 0x0
	private const float FreeAfter = null; //Field offset: 0x0
	private const float StumblesPast = null; //Field offset: 0x0
	private const float WaitForClaim = null; //Field offset: 0x0
	public static bool Frozen; //Field offset: 0x8
	public static bool IgnoreLocal; //Field offset: 0x9
	public static float TestVoice; //Field offset: 0xC
	private static readonly int SpeedId; //Field offset: 0x10
	private static readonly int PaceId; //Field offset: 0x14
	private static readonly int KillId; //Field offset: 0x18
	private static readonly int PryId; //Field offset: 0x1C
	private static AudioListener ears; //Field offset: 0x20
	private static float earsLookedAt; //Field offset: 0x28
	private static MicLevel localMic; //Field offset: 0x30
	[Header("Parts (set by Gilla > Monsters > Build Monster Prefabs)")]
	public Animator animator; //Field offset: 0x20
	[Tooltip("Where the victim's head is held during the Kill clip (the rig's 'grab' bone).")]
	public Transform grabSocket; //Field offset: 0x28
	[Tooltip("A point on the monster's face, for the victim to look at (on its head bone: the head turns to look).")]
	public Transform face; //Field offset: 0x30
	[Tooltip("Ground speed the Walk / Run clips were animated at, at this size (m/s).")]
	public float clipWalkSpeed; //Field offset: 0x38
	[Tooltip("Ground speed the Walk / Run clips were animated at, at this size (m/s).")]
	public float clipRunSpeed; //Field offset: 0x3C
	[Tooltip("How long its Kill clip runs (s): a kill on another player's headset is over after this.")]
	public float killSeconds; //Field offset: 0x40
	public MonsterNet net; //Field offset: 0x48
	[Header("Movement")]
	public float walkSpeed; //Field offset: 0x50
	public float runSpeed; //Field offset: 0x54
	[Tooltip("Top turning speed (degrees per second); turns ease in and out.")]
	public float turnSpeed; //Field offset: 0x58
	public float gravity; //Field offset: 0x5C
	[Header("Senses")]
	public float sightRange; //Field offset: 0x60
	[Tooltip("How wide it sees (degrees, all told): it doesn't see you behind it...")]
	public float sightAngle; //Field offset: 0x64
	[Tooltip("...unless you're this close (m): it hears / smells you.")]
	public float senseRange; //Field offset: 0x68
	[Tooltip("Gives up the chase past this distance (user 10-30: \"if you get far enough away they will stop chasing, like pretty far though\").")]
	public float loseRange; //Field offset: 0x6C
	[Tooltip("Hears you talk (user 10-31: \"make it so the monsters can hear you talk... if you're hiding around a wall and you say something... or if you're behind them\"): out to this far (m) at full voice. It goes by your mic level - NetworkApe's Voice, which every player's game gets - so it hears everyone, on whichever game runs it.")]
	public float hearRange; //Field offset: 0x70
	[Tooltip("The mic level (0-1) that counts as talking: under it is breathing and the room. Just over it carries a third of hearRange.")]
	public float hearThreshold; //Field offset: 0x74
	[Tooltip("Through a wall, floor or door your voice carries this much as far.")]
	public float hearThroughWalls; //Field offset: 0x78
	[Tooltip("Out of sight it follows your trail: a point every this many metres of where you went.")]
	public float trailSpacing; //Field offset: 0x7C
	[Tooltip("Grabs the player when their head is this close to its hands.")]
	public float grabRange; //Field offset: 0x80
	private float reachedFor; //Field offset: 0x84
	[Tooltip("...and only when their head is between this far below its feet and this far above them: not from the floor above, a tunnel below, or up on a ledge (user 10-30: \"monsters can kill you when above and below you\").")]
	public float reachBelow; //Field offset: 0x88
	[Tooltip("...and only when their head is between this far below its feet and this far above them: not from the floor above, a tunnel below, or up on a ledge (user 10-30: \"monsters can kill you when above and below you\").")]
	public float reachAbove; //Field offset: 0x8C
	[Tooltip("Wanders to random spots up to this far away: anywhere it can walk to, on a NavMesh (the map's monsters roam 25 m at a time); round where it was placed without one.")]
	public float wanderRadius; //Field offset: 0x90
	[Tooltip("With you up somewhere it can't get to, it waits below this long, then gives up and walks away (user 10-30: \"if you get to a high spot that they cant get they will walk away\").")]
	public float giveUpSeconds; //Field offset: 0x94
	[Tooltip("...and leaves you be for this long after walking away.")]
	public float walkAwaySeconds; //Field offset: 0x98
	[Tooltip("After a kill it ignores players for this long.")]
	public float recoverSeconds; //Field offset: 0x9C
	[Tooltip("Seconds the kill cam holds after the killing blow before fading (0 = straight to black, below 0 = KillCam's own).")]
	public float killHoldAfterBite; //Field offset: 0xA0
	[Tooltip("Testing only (the spawn stand sets it): gone once its kill is over, so you can spawn it and test again.")]
	public bool despawnAfterKill; //Field offset: 0xA4
	[Tooltip("Its kill knocks you flat: the kill cam tips your view up to watch it come down on your face (the ankle biter).")]
	public bool killLooksUp; //Field offset: 0xA5
	[Tooltip("Its voice all through a chase (user 10-31: \"we need to have like a repeating good sounding monster sounds as it chases you, not those\" - the one-off screams it had): a seamless loop of its snarls and growls, up as it comes for you and dying away when it gives up.")]
	public AudioClip chaseLoop; //Field offset: 0xA8
	public float chaseLoopVolume; //Field offset: 0xB0
	[Header("Hurt (dynamite)")]
	[Tooltip("How much harm kills it (the user, 2026-11-04: the monsters \"have a lot more health, so they won't take as much damage\"): a stick of dynamite does GillaBlast.monsterDamage at its heart, less further off.")]
	public float health; //Field offset: 0xB4
	[Tooltip("Seconds it reels after a blast: stopped where it is, shoved back.")]
	public float staggerSeconds; //Field offset: 0xB8
	[Tooltip("Seconds it lies dead before it's gone (MonsterDirector brings one back a while later).")]
	public float deadSeconds; //Field offset: 0xBC
	[Header("Doors")]
	[Tooltip("Pries shut hazard doors open when one's in its way (Skull3; user 10-31: \"every time he runs up to a door, he'll just open it, that's closed. If it's open, then he just runs through it\"). Without it a shut door is a wall.")]
	public bool pries; //Field offset: 0xC0
	[Tooltip("Breaks shut hazard doors down: at one in its way it squares up to it and after Break Seconds the door blows off its frame (the ankle biter; user 10-31: \"after 2 seconds of him at the door it just explodes off\").")]
	public bool breaksDoors; //Field offset: 0xC1
	public float breakSeconds; //Field offset: 0xC4
	[Tooltip("Where it stands to break a door down: its feet this far from the door's face (m).")]
	public float breakStand; //Field offset: 0xC8
	[Tooltip("Where it stands to pry: its feet this far from the door's face (m; Blender lethal_anim PRY_D x 1.8).")]
	public float pryStand; //Field offset: 0xCC
	[Tooltip("Its Pry clip, from where it plays from (its first blow on the door; s): when the door gives (GillaDoor.Pry starts it up its slow pried way: lethal_anim PRY_LIFT), and when it lets go of it at the top and runs on through (PRY_LET_GO).")]
	public float pryLiftSeconds; //Field offset: 0xD0
	[Tooltip("Its Pry clip, from where it plays from (its first blow on the door; s): when the door gives (GillaDoor.Pry starts it up its slow pried way: lethal_anim PRY_LIFT), and when it lets go of it at the top and runs on through (PRY_LET_GO).")]
	public float pryDoneSeconds; //Field offset: 0xD4
	[Header("Climbing")]
	[Tooltip("How fast it goes up a climbable wall (m/s).")]
	public float climbSpeed; //Field offset: 0xD8
	[Tooltip("How far it tips nose-up on the wall (degrees): its feet on the wall, its body out from it.")]
	public float climbPitch; //Field offset: 0xDC
	[Header("Wall crawling (Weaver)")]
	[Tooltip("It climbs the walls as it wanders (user 10-31: \"make it so the spider walks on the walls\"): up a wall to hang there, flat to it, watching - and drops off it onto whoever it spots.")]
	public bool wallCrawler; //Field offset: 0xE0
	[Tooltip("About how often it goes up a wall while wandering (s).")]
	public float lurkEvery; //Field offset: 0xE4
	[Tooltip("How high up the wall it hangs (m, its feet).")]
	public float lurkHeight; //Field offset: 0xE8
	[Header("Weeping (the Angel)")]
	[Tooltip("A weeping angel (the user, 2026-11-06: \"whenever someone looks at him, he cannot move, and when you look away, he is extremely fast and runs towards you, the only way to get away from him is to be looking at him until you're out of his line of sight ... he can walk around if no one is looking at him but he shouldn't target a player until they look at him first\"): stone still, just as it was, while anyone has it in view; the moment no one does, after whoever's looked at it and is still in its sight, at a rush. Out of its sight, they're free of it till they look at it again. It neither spots nor hears anyone.")]
	public bool weeping; //Field offset: 0xEC
	[Tooltip("How far off the middle of your view it can be and still be seen (degrees): about half a headset's view across.")]
	public float gazeAngle; //Field offset: 0xF0
	[Tooltip("Seen out to this far (m).")]
	public float gazeRange; //Field offset: 0xF4
	[CompilerGenerated]
	private State <state>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private float <Health>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	private bool <Dead>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private MonsterWounds <Hurt>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private float <SnareLeft>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private float <ClimbPitch>k__BackingField; //Field offset: 0x114
	[CompilerGenerated]
	private GillaDoor <PryDoor>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private bool <Prying>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private bool <Puppet>k__BackingField; //Field offset: 0x121
	[CompilerGenerated]
	private float <AnimSpeed>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private float <AnimPace>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private Vector3 <LookPoint>k__BackingField; //Field offset: 0x12C
	[CompilerGenerated]
	private float <LookWeight>k__BackingField; //Field offset: 0x138
	private CharacterController cc; //Field offset: 0x140
	private Transform headBone; //Field offset: 0x148
	private Vector3 home; //Field offset: 0x150
	private Vector3 wanderTarget; //Field offset: 0x15C
	private Vector3 stuckAt; //Field offset: 0x168
	private Vector3 pathGoal; //Field offset: 0x174
	private Vector3 lookWant; //Field offset: 0x180
	private Vector3 lastSeen; //Field offset: 0x18C
	private readonly List<Vector3> trail; //Field offset: 0x198
	private readonly List<Target> targets; //Field offset: 0x1A0
	private readonly Dictionary<PlayerRef, float> killedAt; //Field offset: 0x1A8
	private Target prey; //Field offset: 0x1B0
	private bool hasPrey; //Field offset: 0x1D0
	private bool killLocal; //Field offset: 0x1D1
	private bool pathOk; //Field offset: 0x1D2
	private bool pathEnds; //Field offset: 0x1D3
	private float wait; //Field offset: 0x1D4
	private float vy; //Field offset: 0x1D8
	private float speed; //Field offset: 0x1DC
	private float stateT; //Field offset: 0x1E0
	private float unreachT; //Field offset: 0x1E4
	private float ignoreT; //Field offset: 0x1E8
	private float stuckT; //Field offset: 0x1EC
	private float repathAt; //Field offset: 0x1F0
	private float yawVel; //Field offset: 0x1F4
	private float gait; //Field offset: 0x1F8
	private float nextGlance; //Field offset: 0x1FC
	private float lookWeightWant; //Field offset: 0x200
	private NavMeshPath path; //Field offset: 0x208
	private NavMeshPath scratch; //Field offset: 0x210
	private int corner; //Field offset: 0x218
	private bool hasPry; //Field offset: 0x21C
	private State pryFrom; //Field offset: 0x220
	private float pryT; //Field offset: 0x224
	private float doorCheckAt; //Field offset: 0x228
	private bool pryLifted; //Field offset: 0x22C
	private Vector3 prySpot; //Field offset: 0x230
	private Vector3 pryToward; //Field offset: 0x23C
	private MonsterClimb climb; //Field offset: 0x248
	private bool lurking; //Field offset: 0x250
	private int lurkPhase; //Field offset: 0x254
	private float lurkT; //Field offset: 0x258
	private float lurkHold; //Field offset: 0x25C
	private float nextLurk; //Field offset: 0x260
	private Vector3 lurkFoot; //Field offset: 0x264
	private Vector3 lurkInto; //Field offset: 0x270
	private Vector3 lurkFrom; //Field offset: 0x27C
	private Vector3 lurkLand; //Field offset: 0x288
	private int climbPhase; //Field offset: 0x294
	private float climbT; //Field offset: 0x298
	private Vector3 climbFoot; //Field offset: 0x29C
	private Vector3 climbFrom; //Field offset: 0x2A8
	private Transform model; //Field offset: 0x2B8
	private Quaternion modelRest; //Field offset: 0x2C0
	private AudioSource voice; //Field offset: 0x2D0
	[CompilerGenerated]
	private bool <Chasing>k__BackingField; //Field offset: 0x2D8
	[Tooltip("Lives in the backrooms (the Mannequin): asleep whenever they're not all switched on here.")]
	public bool livesBelow; //Field offset: 0x2D9
	private bool asleep; //Field offset: 0x2DA
	private Renderer[] drawn; //Field offset: 0x2E0
	private readonly List<Renderer> drawnOn; //Field offset: 0x2E8
	private Vector3 shove; //Field offset: 0x2F0
	private Vector3 fallAxis; //Field offset: 0x2FC
	private float staggerT; //Field offset: 0x308
	private float deadT; //Field offset: 0x30C
	private float snareT; //Field offset: 0x310
	private float stumbleAt; //Field offset: 0x314
	private Quaternion deadFrom; //Field offset: 0x318
	private Vector3 deadAt; //Field offset: 0x328
	private float noticeFor; //Field offset: 0x334
	private readonly Dictionary<ValueTuple<int, int>, float> marked; //Field offset: 0x338
	private readonly List<ValueTuple<int, int>> unmark; //Field offset: 0x340
	private readonly Vector3[] parts; //Field offset: 0x348
	private bool listening; //Field offset: 0x350
	private float listeningSince; //Field offset: 0x354
	private float stoodT; //Field offset: 0x358
	private Vector3 stoodAt; //Field offset: 0x35C
	private float hearAt; //Field offset: 0x368
	private float searchFor; //Field offset: 0x36C
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"until", "ok", "length"})]
	private readonly Dictionary<Transform, ValueTuple<float, bool, float>> ways; //Field offset: 0x370
	private float easiestAt; //Field offset: 0x378
	private float breakT; //Field offset: 0x37C

	public float AnimPace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float AnimSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Chasing
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Climbing
	{
		 get { } //Length: 96
	}

	public float ClimbPitch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Dead
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float Health
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public MonsterWounds Hurt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public Vector3 LookPoint
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public float LookWeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public bool Prying
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Puppet
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float SnareLeft
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public State state
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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

	private void ChaseVoice(float dt) { }

	public void Claimed(PlayerRef who) { }

	private static bool Clear(Vector3 a, Vector3 b) { }

	private void Climb(float dt) { }

	private static bool Crosses(GillaDoor d, Vector3 a, Vector3 b, out float t) { }

	private void Die() { }

	private GillaDoor DoorInWay(Vector3 goal, float ahead) { }

	private void Drop() { }

	private void EndLurk(bool chase) { }

	private void EndPry() { }

	private bool Find(Target was, out Target t) { }

	private static Vector3 Flat(Vector3 v) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void FreshEars() { }

	private void GatherTargets() { }

	[CompilerGenerated]
	public float get_AnimPace() { }

	[CompilerGenerated]
	public float get_AnimSpeed() { }

	[CompilerGenerated]
	public bool get_Chasing() { }

	public bool get_Climbing() { }

	[CompilerGenerated]
	public float get_ClimbPitch() { }

	[CompilerGenerated]
	public bool get_Dead() { }

	[CompilerGenerated]
	public float get_Health() { }

	[CompilerGenerated]
	public MonsterWounds get_Hurt() { }

	[CompilerGenerated]
	public Vector3 get_LookPoint() { }

	[CompilerGenerated]
	public float get_LookWeight() { }

	public bool get_MarkedYou() { }

	public Vector3 get_Middle() { }

	private float get_NeedGap() { }

	public Transform get_PreyHead() { }

	public PlayerRef get_PreyPlayer() { }

	[CompilerGenerated]
	public GillaDoor get_PryDoor() { }

	[CompilerGenerated]
	public bool get_Prying() { }

	[CompilerGenerated]
	public bool get_Puppet() { }

	[CompilerGenerated]
	public float get_SnareLeft() { }

	[CompilerGenerated]
	public State get_state() { }

	private bool get_ThroughDoors() { }

	private void Glance(float dt, float weight = null) { }

	private bool GoForEasiest(bool haveOne) { }

	private bool Grabbable(Transform head) { }

	public bool HasYouHere() { }

	private bool Hear(out Target heard) { }

	public void HeardHealth(float left) { }

	private void Hold(float dt) { }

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

	public void OnTear() { }

	private void PickWander(Nullable<Vector3> from) { }

	private void PickWander() { }

	public void PlayKill() { }

	private void PoseClimb() { }

	private Vector3 PryStep(float dt, ref float want) { }

	private bool Reachable(Transform head) { }

	[CompilerGenerated]
	private void set_AnimPace(float value) { }

	[CompilerGenerated]
	private void set_AnimSpeed(float value) { }

	[CompilerGenerated]
	private void set_Chasing(bool value) { }

	[CompilerGenerated]
	private void set_ClimbPitch(float value) { }

	[CompilerGenerated]
	private void set_Dead(bool value) { }

	[CompilerGenerated]
	private void set_Health(float value) { }

	[CompilerGenerated]
	private void set_Hurt(MonsterWounds value) { }

	[CompilerGenerated]
	private void set_LookPoint(Vector3 value) { }

	[CompilerGenerated]
	private void set_LookWeight(float value) { }

	[CompilerGenerated]
	private void set_PryDoor(GillaDoor value) { }

	[CompilerGenerated]
	private void set_Prying(bool value) { }

	[CompilerGenerated]
	public void set_Puppet(bool value) { }

	[CompilerGenerated]
	private void set_SnareLeft(float value) { }

	[CompilerGenerated]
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

}

