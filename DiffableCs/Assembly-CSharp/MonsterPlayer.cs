//Type is in global namespace

[DefaultExecutionOrder(-50)]
public class MonsterPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<MonsterNet> <>9__80_0; //Field offset: 0x8
		public static Func<MonsterNet, bool> <>9__82_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <.cctor>b__88_0(NetworkRunner runner, NetworkObject o) { }

		internal bool <Counted>b__82_0(MonsterNet m) { }

		internal bool <Spawned>b__80_0(MonsterNet m) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass20_0
	{
		public bool inHand; //Field offset: 0x0
		public Matrix4x4 back; //Field offset: 0x4
		public float dt; //Field offset: 0x44
		public Rigidbody rb; //Field offset: 0x48
		public Collider box; //Field offset: 0x50
		public MonsterPlayer <>4__this; //Field offset: 0x58

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass249_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public Vector3 velocity; //Field offset: 0x18

		public <>c__DisplayClass249_0() { }

		internal void <DropBoth>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass255_0
	{
		public MonsterPlayer <>4__this; //Field offset: 0x10
		public bool right; //Field offset: 0x18
		public float reach; //Field offset: 0x1C

		public <>c__DisplayClass255_0() { }

		internal void <TakeSecond>b__0() { }

	}

	public const float MenuShoveEvery = null; //Field offset: 0x0
	public const float MoveDeadzone = null; //Field offset: 0x0
	private const float PunchNear = null; //Field offset: 0x0
	private const int Floor = null; //Field offset: 0x0
	private const float SpawnRoomTellEvery = null; //Field offset: 0x0
	private const float SlamFastest = null; //Field offset: 0x0
	private const float OnSomeoneFrom = null; //Field offset: 0x0
	private const float FistTouch = null; //Field offset: 0x0
	private const float MostFistStep = null; //Field offset: 0x0
	[CompilerGenerated]
	private static MonsterPlayer <Local>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static int <Current>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static float <ApeSize>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private static Action RigChanging; //Field offset: 0x10
	[CompilerGenerated]
	private static Action RigChanged; //Field offset: 0x18
	public static bool OwnerPunches; //Field offset: 0x20
	public static bool MenuPunches; //Field offset: 0x21
	public static int TestGrips; //Field offset: 0x24
	public static Nullable<Vector2> TestStick; //Field offset: 0x28
	public static Action TestEachFrame; //Field offset: 0x38
	public static bool TestAnyHandPunches; //Field offset: 0x40
	[Header("BE THE MONSTER's doors")]
	[Tooltip("How fast the part of a door you've got that meets an ape must be going to squash them (m/s).")]
	public float squashSpeed; //Field offset: 0x20
	[Tooltip("How near a door you've got an ape's head or middle has to come for it to meet them (m).")]
	public float squashReach; //Field offset: 0x24
	[Tooltip("The fastest you can throw a door (m/s).")]
	public float maxDoorThrow; //Field offset: 0x28
	private GillaDoor slabDoor; //Field offset: 0x30
	private bool slabRight; //Field offset: 0x38
	private Matrix4x4 slabWas; //Field offset: 0x3C
	private bool slabWasSet; //Field offset: 0x7C
	private GillaDoor slabThrown; //Field offset: 0x80
	private float slabThrownTill; //Field offset: 0x88
	private readonly Dictionary<int, float> squashed; //Field offset: 0x90
	[Header("The rig (set by GillaSetup / Gilla > Monsters > Add Map Monsters To Open Scene)")]
	public Player locomotion; //Field offset: 0x98
	public Rigidbody body; //Field offset: 0xA0
	public Transform head; //Field offset: 0xA8
	public Transform leftTarget; //Field offset: 0xB0
	public Transform rightTarget; //Field offset: 0xB8
	public Transform leftFollower; //Field offset: 0xC0
	public Transform rightFollower; //Field offset: 0xC8
	[Tooltip("The ape avatars you wear (first-person and the mirror's): hidden while you're a monster.")]
	public GameObject[] apeBodies; //Field offset: 0xD0
	[Header("Monster play")]
	[Tooltip("The ape's eye height over the floor (m): a crawling monster's size is its eye height over this.")]
	public float apeEyeHeight; //Field offset: 0xD8
	[Tooltip("Your own arm's reach, shoulder to controller (m): a monster held up by its arms (MonsterCatalog's hangs) is sized by its reach over this, so its hands are where yours are.")]
	public float apeReach; //Field offset: 0xDC
	[Tooltip("How close a hand must be to a player's head to pick them up, or to a part to grab it (m, at Skull3's size).")]
	public float grabRadius; //Field offset: 0xE0
	[Tooltip("How close the hand you see must be to the skin you see of someone, to pick them up (m, at your size): on them (GillaSkin). A new name: grabTouch, 0.12 m off the body's shapes (GillaWounds' capsules), tested with a point a hand's length out from the palm, went 2026-11-09.")]
	public float skinTouch; //Field offset: 0xE4
	[Tooltip("How close a hand must be to a body's or a part's own shapes (GillaCorpse) to take it (m, at your size, more as you're bigger): on it. They went by grabRadius, so a part lying about was in a big monster's hand from a metre and a half off (the user, 2026-11-12: \"I can grab a body part from literally 10 feet away when I'm the monster\").")]
	public float bodyTouch; //Field offset: 0xE8
	[Tooltip("A grip that's just closed still takes hold of whoever the hand comes onto, this long after (s): it needn't close the very frame it gets there.")]
	public float graspFor; //Field offset: 0xEC
	[Tooltip("How much farther apart your hands must pull to tear a part off, or rip someone in two (m of your own arm: it's scaled with the rig). (A new name: Main and the sandboxes keep the old one's saved value.)")]
	public float pullApart; //Field offset: 0xF0
	[Tooltip("How many punches before you can rip someone in half: your other hand's grip on their middle, and a pull of your hands apart (a body you can rip whatever's happened to it).")]
	public int punchesBeforeRip; //Field offset: 0xF4
	[Tooltip("The fastest you can throw a player you let go of (m/s): thrown hard enough into a wall, they die (KillCam).")]
	public float hardestThrow; //Field offset: 0xF8
	[Tooltip("How fast the hand that has someone must be going into a wall, a floor or anything solid to kill them with it (m/s of your own arm: it's scaled with the rig).")]
	public float slamSwing; //Field offset: 0xFC
	[Tooltip("How far out from your hand the body you've got reaches, for what it hits (m, at an ape's own size).")]
	public float heldReach; //Field offset: 0x100
	[Tooltip("Someone in each hand: how fast your hands must be closing on each other to smash the two together and kill both (m/s of your own arm: it's scaled with the rig).")]
	public float smashSwing; //Field offset: 0x104
	[Tooltip("Someone in each hand: how close their middles must come, as you see them, for the two to meet (m, at Skull3's size).")]
	public float smashMeet; //Field offset: 0x108
	[Tooltip("How fast your free hand must have been going lately (punchSwingLasts), against the one that's holding them, to punch a player you hold (m/s of your own arm: it's scaled with the rig).")]
	public float punchSwing; //Field offset: 0x10C
	[Tooltip("How long a swing still counts after its fastest (s): a hand slows as it gets there, with nothing there to stop it.")]
	public float punchSwingLasts; //Field offset: 0x110
	[Tooltip("How far off their body your fist can be and still land (m of your own arm: it's scaled with the rig, their body isn't).")]
	public float punchReach; //Field offset: 0x114
	[Tooltip("How long after a punch the next can land (s), so one swing's one punch.")]
	public float punchEvery; //Field offset: 0x118
	[Tooltip("How fast your hand must have been going lately (punchSwingLasts), against the rest of you, to punch someone you aren't holding (m/s of your own arm: it's scaled with the rig). More than a punch at someone you hold: a hand reaching out to grab someone's going about that fast.")]
	public float freePunchSwing; //Field offset: 0x11C
	[Tooltip("How fast a punch at someone you aren't holding sends them, on top of how they were going (m/s): the speed of your arm, this much at least and at most.")]
	public float punchShoveLeast; //Field offset: 0x120
	[Tooltip("How fast a punch at someone you aren't holding sends them, on top of how they were going (m/s): the speed of your arm, this much at least and at most.")]
	public float punchShoveMost; //Field offset: 0x124
	[Tooltip("Knocked flat, the fastest they can go along the floor from it, however fast they were running (m/s).")]
	public float punchShoveLimit; //Field offset: 0x128
	[Tooltip("Having let go of someone, how long before a swing can land (s): the throw's swing is still going, and they're still right there.")]
	public float punchAfterThrow; //Field offset: 0x12C
	[Tooltip("Someone who's died in your hand stays in it this long at most, for their body to be made there (s).")]
	public float heldDeadFor; //Field offset: 0x130
	[Tooltip("With no word back from someone you've gripped that they're held after this long, they aren't (s).")]
	public float neverHeldAfter; //Field offset: 0x134
	[Tooltip("The fastest you can throw a body or a part of one (m/s).")]
	public float maxBodyThrow; //Field offset: 0x138
	[Tooltip("Hold the left X button this long to be the ape again (s).")]
	public float backHold; //Field offset: 0x13C
	[Tooltip("How much faster you are as a monster (the user, 2026-11-04: \"make the person who is the monster slightly faster than the other players\"): your launches on your arms, or your run on the stick.")]
	public float faster; //Field offset: 0x140
	private Entry entry; //Field offset: 0x148
	private bool locomotionWasOn; //Field offset: 0x150
	private MonsterAvatar worn; //Field offset: 0x158
	private CharacterController walker; //Field offset: 0x160
	private Vector3 planar; //Field offset: 0x168
	private float vy; //Field offset: 0x174
	private float backT; //Field offset: 0x178
	private float killCooldown; //Field offset: 0x17C
	private float standHeight; //Field offset: 0x180
	private float wornFor; //Field offset: 0x184
	private float standEyes; //Field offset: 0x188
	private float crawlSize; //Field offset: 0x18C
	private bool fitted; //Field offset: 0x190
	private Vector3 floatBy; //Field offset: 0x194
	private bool floatThrough; //Field offset: 0x1A0
	private int floatFrame; //Field offset: 0x1A4
	private RigidbodyInterpolation interp; //Field offset: 0x1A8
	private float maxArm; //Field offset: 0x1AC
	private float unstick; //Field offset: 0x1B0
	private float minCast; //Field offset: 0x1B4
	private float velLimit; //Field offset: 0x1B8
	private float maxJump; //Field offset: 0x1BC
	private float jumpBy; //Field offset: 0x1C0
	private Vector3 offL; //Field offset: 0x1C4
	private Vector3 offR; //Field offset: 0x1D0
	private bool crawling; //Field offset: 0x1DC
	private bool gripL; //Field offset: 0x1DD
	private bool gripR; //Field offset: 0x1DE
	private bool wasGripL; //Field offset: 0x1DF
	private bool wasGripR; //Field offset: 0x1E0
	private bool ripping; //Field offset: 0x1E1
	private bool ripWhole; //Field offset: 0x1E2
	private Vector3 lastL; //Field offset: 0x1E4
	private Vector3 lastR; //Field offset: 0x1F0
	private Vector3 velL; //Field offset: 0x1FC
	private Vector3 velR; //Field offset: 0x208
	private Vector3 throwL; //Field offset: 0x214
	private Vector3 throwR; //Field offset: 0x220
	private Vector3 lastRealL; //Field offset: 0x22C
	private Vector3 lastRealR; //Field offset: 0x238
	private Vector3 realVelL; //Field offset: 0x244
	private Vector3 realVelR; //Field offset: 0x250
	private float punchIn; //Field offset: 0x25C
	private float swungFor; //Field offset: 0x260
	private Vector3 swung; //Field offset: 0x264
	private readonly Vector3[] armWas; //Field offset: 0x270
	private readonly Vector3[] armSwung; //Field offset: 0x278
	private readonly float[] armSwungAt; //Field offset: 0x280
	private readonly float[] armLostAt; //Field offset: 0x288
	private readonly int[] deadBody; //Field offset: 0x290
	private readonly float[] deadSince; //Field offset: 0x298
	private NetworkApe held; //Field offset: 0x2A0
	private GillaDummy heldDummy; //Field offset: 0x2A8
	private bool heldRight; //Field offset: 0x2B0
	private float heldSince; //Field offset: 0x2B4
	private NetworkApe second; //Field offset: 0x2B8
	private GillaDummy secondDummy; //Field offset: 0x2C0
	private bool secondRight; //Field offset: 0x2C8
	private float secondSince; //Field offset: 0x2CC
	private ApePart ripPart; //Field offset: 0x2D0
	private float ripStart; //Field offset: 0x2D4
	private float ripStartReal; //Field offset: 0x2D8
	private readonly int[] bodyOf; //Field offset: 0x2E0
	private readonly int[] bodyPart; //Field offset: 0x2E8
	private readonly GillaPieceId[] pieceIn; //Field offset: 0x2F0
	private int ripBody; //Field offset: 0x2F8
	private int ripBodyPart; //Field offset: 0x2FC
	private bool ripBodyRight; //Field offset: 0x300
	private float ripBodyStart; //Field offset: 0x304
	private float ripBodyStartReal; //Field offset: 0x308
	private int awaitBody; //Field offset: 0x30C
	private int awaitPart; //Field offset: 0x310
	private bool awaitRight; //Field offset: 0x314
	private float awaitUntil; //Field offset: 0x318
	private float nextAtRest; //Field offset: 0x31C
	private float snaredTill; //Field offset: 0x320
	private float struggleBuzz; //Field offset: 0x324
	private Vector3 snaredAt; //Field offset: 0x328
	private Vector3 snaredHead; //Field offset: 0x334
	private bool wasSnared; //Field offset: 0x340
	private int fistsFrame; //Field offset: 0x344
	private bool spawnRoomTold; //Field offset: 0x348
	[CompilerGenerated]
	private float <SpawnRoomToldAt>k__BackingField; //Field offset: 0x34C
	private readonly List<Vector3> touching; //Field offset: 0x350
	private float closedL; //Field offset: 0x358
	private float closedR; //Field offset: 0x35C

	public static event Action RigChanged
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action RigChanging
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static bool ApePunchesOffHere
	{
		 get { } //Length: 296
	}

	public static float ApeSize
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 100
	}

	public float ArmSwungLately
	{
		 get { } //Length: 272
	}

	private float BodyTouch
	{
		 get { } //Length: 60
	}

	public static int Current
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static bool FistsOffInSpawn
	{
		 get { } //Length: 292
	}

	private bool HasSecond
	{
		 get { } //Length: 152
	}

	public static bool IsMonster
	{
		 get { } //Length: 144
	}

	public static MonsterPlayer Local
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private static bool MenuShoves
	{
		 get { } //Length: 128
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

	public bool Ripping
	{
		 get { } //Length: 8
	}

	public bool RippingWhole
	{
		 get { } //Length: 32
	}

	private bool SpawnRoomHolds
	{
		 get { } //Length: 268
	}

	public float SpawnRoomToldAt
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private bool WantsBack
	{
		 get { } //Length: 348
	}

	private static PlayerRef You
	{
		 get { } //Length: 332
	}

	private static MonsterPlayer() { }

	public MonsterPlayer() { }

	[CompilerGenerated]
	private Vector3 <Squashing>g__Going|20_0(Vector3 on, ref <>c__DisplayClass20_0 unnamed_param_1) { }

	[CompilerGenerated]
	private bool <Squashing>g__Meets|20_1(Vector3 p, out Vector3 way, ref <>c__DisplayClass20_0 unnamed_param_2) { }

	[CompilerGenerated]
	public static void add_RigChanged(Action value) { }

	[CompilerGenerated]
	public static void add_RigChanging(Action value) { }

	private void ApeLetGo() { }

	private void ApePunches() { }

	private void ArmSwing(int i, Vector3 real, float dt) { }

	private void AsSecond(Action act) { }

	public void Await(int body, int part, bool right) { }

	private void AwaitBody() { }

	private void AwaitTorn() { }

	private void Awake() { }

	private void BackToApe() { }

	public void Become(int monster) { }

	private void Bodies(float reach, bool grab) { }

	public ValueTuple<int, int> BodyIn(bool right) { }

	private void Both(float reach) { }

	private static bool Button(XRNode node, InputFeatureUsage<bool> usage) { }

	private static void Buzz(XRNode node, float amp, float seconds) { }

	private static bool CanTouch(NetworkApe a) { }

	public void CloseFingers(bool right, float k) { }

	private void Crawl(Entry e) { }

	private void Drop(Vector3 velocity) { }

	private void DropBoth(Vector3 velocity) { }

	private void DropDummy(Vector3 velocity) { }

	private void DummyDied(GillaDummy d) { }

	public void ExpectBody(int id, bool right) { }

	private bool Fist(bool right) { }

	public bool FistNow(bool right) { }

	public void Float(Vector3 velocity, bool through) { }

	private static Vector3 FloorUnder(Vector3 from) { }

	private void FollowHands(float dt) { }

	private void FreePunching() { }

	private void Freeze(bool on) { }

	public static bool get_ApePunchesOffHere() { }

	[CompilerGenerated]
	public static float get_ApeSize() { }

	public float get_ArmSwungLately() { }

	private float get_BodyTouch() { }

	[CompilerGenerated]
	public static int get_Current() { }

	public static bool get_FistsOffInSpawn() { }

	private bool get_HasSecond() { }

	public static bool get_IsMonster() { }

	[CompilerGenerated]
	public static MonsterPlayer get_Local() { }

	private static bool get_MenuShoves() { }

	public bool get_OnLegs() { }

	public float get_PunchReadyIn() { }

	private float get_ReallyApart() { }

	public bool get_Ripping() { }

	public bool get_RippingWhole() { }

	private bool get_SpawnRoomHolds() { }

	[CompilerGenerated]
	public float get_SpawnRoomToldAt() { }

	private bool get_WantsBack() { }

	private static PlayerRef get_You() { }

	private void Grabbing(float reach) { }

	private static bool Grip(XRNode node) { }

	private void HalvesInHands(int id, bool plusInRight) { }

	private void HandPoints(bool right, List<Vector3> into) { }

	private void Hands(float dt) { }

	private bool HandTaken(int i) { }

	private bool HeadAtSize(float k, out Vector3 at) { }

	private void HeldDied() { }

	public PlayerRef HeldIn(bool right) { }

	private void HoldBody(GillaCorpse c, int part, bool right, bool byMiddle = null) { }

	private Transform Holding(bool right) { }

	private void HoldingDummy(float reach) { }

	private void HoldPiece(GillaPieceId p, bool right) { }

	public Transform HoldPoint(bool right) { }

	private ValueTuple<Vector3, Quaternion> InHand(bool right, Transform thing, bool byMiddle = null) { }

	public static bool InSpawnRoom(Vector3 at) { }

	private void InThisHand() { }

	private void Killing(float reach, float dt) { }

	public static bool LandsOn(NetworkApe a) { }

	private void LateUpdate() { }

	private void LetGoBody(bool right, Vector3 velocity) { }

	private void LetGoPiece(bool right, Vector3 velocity) { }

	private void LetGoSlab(Vector3 velocity) { }

	private void MenuFists() { }

	public bool MenuShove(NetworkApe who, Vector3 going) { }

	private static Vector3 MiddleOf(NetworkApe who, GillaDummy d, Transform hand) { }

	private static NetworkApe Nearest(Vector3 at, float reach) { }

	private static NetworkApe NearestBody(Vector3 at, float reach) { }

	private static GillaDoor NearestLoose(Vector3 at, float reach) { }

	private static bool OnBody(Dismemberment body, Transform left, Transform right, List<Vector3> touching, float touch) { }

	private void OnDestroy() { }

	private static NetworkApe OnSomeone(List<Vector3> touching, float touch) { }

	public static bool Part(NetworkApe who, Vector3 hand, float reach, out ApePart part, out float away) { }

	private void PickUp(bool right, float reach) { }

	public GillaPieceId PieceIn(bool right) { }

	private static void PrepareRips() { }

	private bool PulledApart(float drawnFrom, float reallyFrom) { }

	private NetworkApe Punchable(Vector3 real, Vector3 drawn, float reach, Vector3 swing, out GoreSection section, out Vector3 point) { }

	private bool PunchCorpse(Vector3 fist, Vector3 swing, float size) { }

	private bool PunchDoor(Vector3 from, Vector3 fist, Vector3 swing, float size) { }

	private bool Punching() { }

	private bool PunchingDummy(GillaDummy d) { }

	private Vector3 RealHand(bool right) { }

	[CompilerGenerated]
	public static void remove_RigChanged(Action value) { }

	[CompilerGenerated]
	public static void remove_RigChanging(Action value) { }

	private bool Resize(float s, bool needsRoom) { }

	public static float RigOf(NetworkApe who) { }

	private void RipBody(GillaCorpse body) { }

	private void RipDummy(GillaDummy d) { }

	private void RipHeld() { }

	private void SaySpawnRoom(bool off) { }

	private void ScaleAboutHead(float s) { }

	[CompilerGenerated]
	private static void set_ApeSize(float value) { }

	[CompilerGenerated]
	private static void set_Current(int value) { }

	[CompilerGenerated]
	private static void set_Local(MonsterPlayer value) { }

	[CompilerGenerated]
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

	private bool Smashing() { }

	private void SmashOne(Vector3 at, Vector3 faces) { }

	public void Snared(float seconds) { }

	private bool SomeoneByFist(Vector3 fist, float size) { }

	private void Squashing(GillaDoor d, bool inHand) { }

	private void Start() { }

	private static Vector2 Stick(XRNode node) { }

	private void Swap() { }

	public Vector3 Swung(Vector3 swing, float dt) { }

	private void TakeDummy(bool right, List<Vector3> touching, float reach) { }

	private bool TakeSecond(bool right, float reach) { }

	private void TakeSlabs(float reach) { }

	private void TellAtRest() { }

	private void TellSlabsAtRest(NetworkApe you) { }

	private static bool Touches(Collider box, Vector3 from, Vector3 to, Vector3 swing, float touch, out Vector3 on) { }

	public float TouchFrom(Component body, bool right) { }

	private static bool Tracked(XRNode node) { }

	private void Turn(int monster) { }

	private void Update() { }

	private void Walk(Entry e) { }

	private void WalkOn(float dt) { }

	private static bool Walled(Vector3 from, Vector3 to) { }

	public bool WouldTakeHold(Dismemberment body, Transform left, Transform right, bool rightHand) { }

}

