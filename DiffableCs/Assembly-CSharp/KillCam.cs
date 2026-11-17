//Type is in global namespace

[DefaultExecutionOrder(90)]
public class KillCam : MonoBehaviour
{
	[CompilerGenerated]
	private struct <>c__DisplayClass32_0
	{
		public Vector3 sum; //Field offset: 0x0
		public int n; //Field offset: 0xC

	}

	public static KillCam Local; //Field offset: 0x0
	private const int Solid = null; //Field offset: 0x0
	private const float DownFriction = null; //Field offset: 0x0
	private const float EyesLying = null; //Field offset: 0x0
	private const float GoreWait = null; //Field offset: 0x0
	public const float NotHeldAfterBack = null; //Field offset: 0x0
	public const float ThrowLimit = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Action Died; //Field offset: 0x8
	[CompilerGenerated]
	private static Action Dying; //Field offset: 0x10
	public Transform head; //Field offset: 0x20
	public Player locomotion; //Field offset: 0x28
	public Rigidbody body; //Field offset: 0x30
	public DismemberGroup dismember; //Field offset: 0x38
	[Tooltip("How quickly the rig follows the monster's hands (higher = tighter).")]
	public float follow; //Field offset: 0x40
	[Tooltip("After the bite: seconds before the fade to black starts.")]
	public float holdAfterBite; //Field offset: 0x44
	public float fadeSeconds; //Field offset: 0x48
	[Tooltip("Black for this long before you respawn.")]
	public float blackSeconds; //Field offset: 0x4C
	[Tooltip("If the bite never comes (an interrupted clip), give up after this long.")]
	public float maxSeconds; //Field offset: 0x50
	[Tooltip("Turns you to face the monster for this long as it grabs you, then leaves your body's heading alone.")]
	public float faceTurnSeconds; //Field offset: 0x54
	[Tooltip("A monster player holds you by the middle of your body: your eyes this far over the grip (m).")]
	public float heldEyesOver; //Field offset: 0x58
	private Vector3 heldEyes; //Field offset: 0x5C
	[Tooltip("Thrown at least this fast (m/s), you fly: no hands till you land, or you'd catch yourself on what you're thrown at.")]
	public float thrownSpeed; //Field offset: 0x68
	[Tooltip("Going into anything this fast (m/s, the part of your speed that's straight at it), thrown, you die.")]
	public float slamSpeed; //Field offset: 0x6C
	[Tooltip("Thrown, you've landed by this long after at the latest (s).")]
	public float thrownSeconds; //Field offset: 0x70
	[Tooltip("Thrown and coming down, your hands are back this far (m) over the floor, to land on.")]
	public float handsBackOver; //Field offset: 0x74
	[Tooltip("A blast's throw: your hands catch on nothing for this long (s), so what they were on can't stop you dead; then they're yours again in the air.")]
	public float launchGrace; //Field offset: 0x78
	[Tooltip("Picked up by a monster player, how long it takes to bring you right into their hand (s).")]
	public float heldEase; //Field offset: 0x7C
	[Tooltip("How many punches from a monster player kill you (the user, 2026-11-02: \"punched a few times like in one in the head, torso, and something else\").")]
	public int punchesToKill; //Field offset: 0x80
	[Tooltip("Knocked flat by a monster player's punch, you're up again this long after the last one (s), if they haven't finished you or picked you up.")]
	public float downSeconds; //Field offset: 0x84
	[Tooltip("Pushed over by a PUNCH menu's punch, you're up again this long after it (s): sooner than after a monster player's, as it's only a shove (the user, 2026-11-11: \"if someone gets punched they stand back up faster\"). Getting up takes downRise on top.")]
	public float shoveDownSeconds; //Field offset: 0x88
	[Tooltip("Knocked flat, how far your view goes over the way you fall (degrees): looking down at the floor if you went on your face, at the ceiling if you went on your back.")]
	public float downTip; //Field offset: 0x8C
	[Tooltip("How long you take to go over (s).")]
	public float downFall; //Field offset: 0x90
	[Tooltip("How long you take to get up again (s).")]
	public float downRise; //Field offset: 0x94
	[CompilerGenerated]
	private int <Hits>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Vector3 <DeathVelocity>k__BackingField; //Field offset: 0x9C
	[CompilerGenerated]
	private bool <BlownApart>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <Busy>k__BackingField; //Field offset: 0xA9
	[CompilerGenerated]
	private bool <Knocked>k__BackingField; //Field offset: 0xAA
	public Transform respawnAt; //Field offset: 0xB0
	private Transform onceAt; //Field offset: 0xB8
	[CompilerGenerated]
	private MonsterBrain <Killer>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <FellInPit>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Transform <HeldBy>k__BackingField; //Field offset: 0xD0
	private Transform heldFace; //Field offset: 0xD8
	private bool heldBegun; //Field offset: 0xE0
	private bool heldFaced; //Field offset: 0xE1
	private bool dying; //Field offset: 0xE2
	private Vector3 spawnPos; //Field offset: 0xE4
	private Quaternion spawnRot; //Field offset: 0xF0
	private float t; //Field offset: 0x100
	private float biteAt; //Field offset: 0x104
	private float fadeBack; //Field offset: 0x108
	private float backAt; //Field offset: 0x10C
	private float blinkTill; //Field offset: 0x110
	private float twistLeft; //Field offset: 0x114
	private float twistRate; //Field offset: 0x118
	private Renderer fade; //Field offset: 0x120
	private Material fadeMat; //Field offset: 0x128
	private RigidbodyInterpolation interp; //Field offset: 0x130
	private bool restoreInterp; //Field offset: 0x134
	private float flying; //Field offset: 0x138
	private Vector3 flew; //Field offset: 0x13C
	private float downLeft; //Field offset: 0x148
	private float tipped; //Field offset: 0x14C
	private float eyesWere; //Field offset: 0x150
	private Vector3 downGoing; //Field offset: 0x154
	private Vector3 tipAxis; //Field offset: 0x160
	private bool doorCut; //Field offset: 0x16C
	private Vector3 doorCutNormal; //Field offset: 0x170
	private float doorCutOff; //Field offset: 0x17C
	private byte doorCutBy; //Field offset: 0x180
	private readonly List<Renderer> hiddenBody; //Field offset: 0x188

	public static event Action Died
	{
		[CompilerGenerated]
		 add { } //Length: 188
		[CompilerGenerated]
		 remove { } //Length: 188
	}

	public static event Action Dying
	{
		[CompilerGenerated]
		 add { } //Length: 188
		[CompilerGenerated]
		 remove { } //Length: 188
	}

	public bool BlownApart
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Busy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Vector3 DeathVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public bool FellInPit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Transform HeldBy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int Hits
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool IsDying
	{
		 get { } //Length: 8
	}

	public MonsterBrain Killer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Knocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public KillCam() { }

	[CompilerGenerated]
	public static void add_Died(Action value) { }

	[CompilerGenerated]
	public static void add_Dying(Action value) { }

	private void Awake() { }

	private Transform Back() { }

	public bool Begin(MonsterBrain killer, Transform backTo = null) { }

	public bool BeginHeld(Transform hand, Transform face, Nullable<Vector3> eyesFromHand = null) { }

	public void Bite() { }

	public void Blasted(Vector3 velocity, int hits, bool blownApart) { }

	public void Blink(float seconds) { }

	private void BuildFade() { }

	private static void Buzz(float amp, float seconds) { }

	public void CutByDoor(Vector3 normal, float off, byte door) { }

	public void Die(bool tearHead = null) { }

	public void DieInPit() { }

	public void EndHeld(Vector3 velocity) { }

	public void EndHeld(Vector3 eyesAt, Vector3 velocity) { }

	private float EyesOverFloor(Vector3 eyes) { }

	public void FadeIn() { }

	public bool Fell() { }

	public void Finished() { }

	private void FixedUpdate() { }

	private void Freeze() { }

	[CompilerGenerated]
	public bool get_BlownApart() { }

	[CompilerGenerated]
	public bool get_Busy() { }

	[CompilerGenerated]
	public Vector3 get_DeathVelocity() { }

	[CompilerGenerated]
	public bool get_FellInPit() { }

	[CompilerGenerated]
	public Transform get_HeldBy() { }

	[CompilerGenerated]
	public int get_Hits() { }

	public bool get_IsDying() { }

	[CompilerGenerated]
	public MonsterBrain get_Killer() { }

	[CompilerGenerated]
	public bool get_Knocked() { }

	private bool HandNearFloor(float reach) { }

	public void Heal() { }

	public void HideBody() { }

	private void Home(Transform back) { }

	public bool KnockDown(Vector3 going, float downFor = null) { }

	private void LateUpdate() { }

	private void LookUpAt(Vector3 face, float k) { }

	private void Lying(float dt) { }

	public static Transform ModeLobby() { }

	private void OnDestroy() { }

	public void Punched() { }

	private void Release(Vector3 pos, Quaternion rot, Vector3 velocity) { }

	[CompilerGenerated]
	public static void remove_Died(Action value) { }

	[CompilerGenerated]
	public static void remove_Dying(Action value) { }

	private void Respawn() { }

	public void SendHome() { }

	[CompilerGenerated]
	private void set_BlownApart(bool value) { }

	[CompilerGenerated]
	private void set_Busy(bool value) { }

	[CompilerGenerated]
	private void set_DeathVelocity(Vector3 value) { }

	[CompilerGenerated]
	private void set_FellInPit(bool value) { }

	[CompilerGenerated]
	private void set_HeldBy(Transform value) { }

	[CompilerGenerated]
	private void set_Hits(int value) { }

	[CompilerGenerated]
	private void set_Killer(MonsterBrain value) { }

	[CompilerGenerated]
	private void set_Knocked(bool value) { }

	private void SetFade(float a) { }

	public void Shoved(Vector3 velocity) { }

	public void Slammed(Vector3 going) { }

	public bool TakeDoorCut(out Vector3 normal, out float off, out byte door) { }

	public void TearArm(ApePart part) { }

	private void Tip(float to, Vector3 eyes) { }

	private void Tip(float to) { }

	public void Twist(float degrees, float seconds) { }

	private Vector3 Unblocked(Vector3 from, Vector3 target) { }

}

