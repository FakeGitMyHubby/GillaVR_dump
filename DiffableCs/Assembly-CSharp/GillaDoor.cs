//Type is in global namespace

public class GillaDoor : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Renderer> <>9__218_0; //Field offset: 0x8
		public static Predicate<Collider> <>9__218_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <ShowSlab>b__218_0(Renderer r) { }

		internal bool <ShowSlab>b__218_1(Collider c) { }

	}

	private sealed class <>c__DisplayClass18_0
	{
		public string name; //Field offset: 0x10
		public string you; //Field offset: 0x18
		public Action<UpdateUserTitleDisplayNameResult> <>9__2; //Field offset: 0x20
		public Action<PlayFabError> <>9__3; //Field offset: 0x28

		public <>c__DisplayClass18_0() { }

		internal void <Tick>b__0(GetAccountInfoResult result) { }

		internal void <Tick>b__2(UpdateUserTitleDisplayNameResult _) { }

		internal void <Tick>b__3(PlayFabError error) { }

	}

	private struct Cut
	{
		public Vector3 normal; //Field offset: 0x0
		public float off; //Field offset: 0xC
		public bool torso; //Field offset: 0x10
		public bool head; //Field offset: 0x11

	}

	private static int <ModeShut>k__BackingField; //Field offset: 0x0
	private static int <ModeBroken>k__BackingField; //Field offset: 0x4
	private static int <ModeVersion>k__BackingField; //Field offset: 0x8
	private static int <ModeBy>k__BackingField; //Field offset: 0xC
	private static int modeRound; //Field offset: 0x10
	private static int roundSeenAt; //Field offset: 0x14
	private static bool modeHeard; //Field offset: 0x18
	private static readonly float[] KnockIn; //Field offset: 0x20
	private static readonly float[] KnockOver; //Field offset: 0x28
	private static float modeOffSince; //Field offset: 0x30
	private static int <Mask>k__BackingField; //Field offset: 0x34
	private static int <Version>k__BackingField; //Field offset: 0x38
	private static int <By>k__BackingField; //Field offset: 0x3C
	private static readonly List<GillaDoor> doors; //Field offset: 0x40
	private static readonly float[] PryT; //Field offset: 0x48
	private static readonly float[] PryH; //Field offset: 0x50
	private static Material sparkMaterial; //Field offset: 0x58
	private static float masterOffSince; //Field offset: 0x60
	private static readonly List<ValueTuple<GoreSection, Vector3, Vector3, float>> shapes; //Field offset: 0x68
	private static readonly List<ValueTuple<GoreSection, Vector3>> touching; //Field offset: 0x70
	private static readonly Dictionary<Mesh, Vector3[]> meshPoints; //Field offset: 0x78
	private Quaternion shutTurn; //Field offset: 0x20
	private int punches; //Field offset: 0x30
	private Vector3 knockWay; //Field offset: 0x34
	private float shakeFrom; //Field offset: 0x40
	private Collider slabBox; //Field offset: 0x48
	private int heldBy; //Field offset: 0x50
	private bool heldRight; //Field offset: 0x54
	private Vector3 heldPos; //Field offset: 0x58
	private Quaternion heldRot; //Field offset: 0x64
	private bool toldAtRest; //Field offset: 0x74
	private float stillSince; //Field offset: 0x78
	private Vector3 stillAt; //Field offset: 0x7C
	private Quaternion stillTurned; //Field offset: 0x88
	public int index; //Field offset: 0x98
	public Transform panel; //Field offset: 0xA0
	public bool keycardOnly; //Field offset: 0xA8
	public float rise; //Field offset: 0xAC
	public float seconds; //Field offset: 0xB0
	public AudioClip[] moveSounds; //Field offset: 0xB8
	public AudioClip[] stopSounds; //Field offset: 0xC0
	public AudioClip[] prySounds; //Field offset: 0xC8
	public AudioClip[] blowSounds; //Field offset: 0xD0
	public float blownResetSeconds; //Field offset: 0xD8
	public float prySparksPerSecond; //Field offset: 0xDC
	public float prySparksPerSpeed; //Field offset: 0xE0
	public bool modeMap; //Field offset: 0xE4
	public AudioClip[] punchSounds; //Field offset: 0xE8
	public bool madeOpen; //Field offset: 0xF0
	private Vector3 shut; //Field offset: 0xF4
	private float open; //Field offset: 0x100
	private bool moving; //Field offset: 0x104
	private bool prying; //Field offset: 0x105
	private float tall; //Field offset: 0x108
	private float seam; //Field offset: 0x10C
	private float top; //Field offset: 0x110
	private ParticleSystem prySparks; //Field offset: 0x118
	private bool blownShown; //Field offset: 0x120
	private float blownAt; //Field offset: 0x124
	private Vector3 blowAway; //Field offset: 0x128
	private GameObject flying; //Field offset: 0x138
	private float pryDue; //Field offset: 0x140
	private Vector3 <Through>k__BackingField; //Field offset: 0x144
	private float <Width>k__BackingField; //Field offset: 0x150
	private float <Thickness>k__BackingField; //Field offset: 0x154
	private Transform[] workers; //Field offset: 0x158
	private float workersAt; //Field offset: 0x160
	private float grazedAt; //Field offset: 0x164
	private Renderer[] slabRenderers; //Field offset: 0x168
	private Collider[] slabColliders; //Field offset: 0x170

	public static IReadOnlyList<GillaDoor> All
	{
		 get { } //Length: 88
	}

	public bool Blown
	{
		 get { } //Length: 268
	}

	public bool Busy
	{
		 get { } //Length: 108
	}

	public static int By
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public byte Code
	{
		 get { } //Length: 20
	}

	public Vector3 Foot
	{
		 get { } //Length: 176
	}

	public float Gap
	{
		 get { } //Length: 32
	}

	public bool HeldNow
	{
		 get { } //Length: 16
	}

	public bool IsMoving
	{
		 get { } //Length: 52
	}

	public bool IsOpen
	{
		 get { } //Length: 248
	}

	private float LeftToGo
	{
		 get { } //Length: 148
	}

	public Transform Loose
	{
		 get { } //Length: 156
	}

	public Collider LooseBox
	{
		 get { } //Length: 168
	}

	public static int Mask
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int ModeBroken
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int ModeBy
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int ModeShut
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int ModeVersion
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	private bool Pried
	{
		 get { } //Length: 176
	}

	public static float PrySeconds
	{
		 get { } //Length: 124
	}

	public bool Punchable
	{
		 get { } //Length: 120
	}

	public byte PunchCode
	{
		 get { } //Length: 24
	}

	public Collider SlabBox
	{
		 get { } //Length: 232
	}

	public float Thickness
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector3 Through
	{
		 get { } //Length: 16
		private set { } //Length: 16
	}

	public static int Version
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public float Width
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaDoor() { }

	public GillaDoor() { }

	private static Vector3 Abs(Vector3 v) { }

	private void Awake() { }

	private Vector3 AwayFromMonster() { }

	private void BackIn() { }

	private static GillaDoor BaseDoor(int index) { }

	private void BlastSparks(Vector3 away) { }

	public bool Blow(Vector3 away) { }

	private void BlowOff() { }

	private void Changed() { }

	private static bool Crosses(Dismemberment body, string part, Vector3 n, float off, float margin) { }

	private void CrushUnder() { }

	private Cut CutOf(GillaWounds w, Dismemberment body) { }

	private static void Extent(Mesh mesh, Vector3 n, out float lo, out float hi) { }

	private void Fling(Vector3 away) { }

	private static void FollowRound() { }

	private static bool FromThem(NetworkApe from, int have, int want) { }

	public static IReadOnlyList<GillaDoor> get_All() { }

	public bool get_Blown() { }

	public bool get_Busy() { }

	public static int get_By() { }

	public byte get_Code() { }

	public Vector3 get_Foot() { }

	public float get_Gap() { }

	public bool get_HeldNow() { }

	public bool get_IsMoving() { }

	public bool get_IsOpen() { }

	private float get_LeftToGo() { }

	public Transform get_Loose() { }

	public Collider get_LooseBox() { }

	public static int get_Mask() { }

	public static int get_ModeBroken() { }

	public static int get_ModeBy() { }

	public static int get_ModeShut() { }

	public static int get_ModeVersion() { }

	private bool get_Pried() { }

	public static float get_PrySeconds() { }

	public bool get_Punchable() { }

	public byte get_PunchCode() { }

	public Collider get_SlabBox() { }

	public float get_Thickness() { }

	public Vector3 get_Through() { }

	public static int get_Version() { }

	public float get_Width() { }

	private static Transform Hand(int by, bool right) { }

	private static Vector3 HeadOf() { }

	private float Height() { }

	private void HitSparks(Vector3 at, Vector3 way) { }

	public void Hold(int by, bool right, Vector3 pos, Quaternion rot) { }

	private bool InHeadOrTorso(out bool head, out bool torso, out Vector3 at) { }

	private Vector3 Knock() { }

	private Quaternion KnockTurn() { }

	private void LateUpdate() { }

	public void LetGo(Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin) { }

	private void LooseAtRest(bool told) { }

	private Rigidbody MakeLoose() { }

	private ParticleSystem MakeSparks(string name, int max, Color hot, Color warm, Color cool) { }

	private void MeetDummy(GillaWounds w, GillaDummy d) { }

	private bool Meets(GillaWounds w) { }

	private void MeetYou(GillaWounds w, Dismemberment you, KillCam kc) { }

	private static void ModeChanged() { }

	public static GillaDoor ModeDoor(int index) { }

	private static bool ModeFromThem(NetworkApe from, int shut, int broken) { }

	private bool MonsterInDoorway() { }

	private static bool NewerMode(int version, int by) { }

	public bool NewlyAtRest(out Vector3 at, out Quaternion rot) { }

	private static void NewModeRoom() { }

	public static void NewRoom() { }

	private void NewRound() { }

	public static GillaDoor Number(byte code) { }

	public static void Offer(int mask, int version, int by) { }

	public static void Offer(NetworkApe from, int mask, int version, int by) { }

	public static void OfferMode(int shut, int broken, int version, int by) { }

	public static void OfferMode(NetworkApe from, int shut, int broken, int version, int by) { }

	private void OnDisable() { }

	private static int OneDoor(int bits) { }

	private void OnEnable() { }

	public static bool OutOfSlabs(Transform thing, Bounds bounds, Rigidbody rb, out Vector3 away) { }

	public static bool OutOfSlabs(Transform thing, Bounds bounds, Rigidbody rb = null) { }

	private static bool Owner(NetworkApe a) { }

	private void Place() { }

	private void PlayBlow() { }

	private void PlayPry() { }

	public void Press() { }

	public bool Pry() { }

	public static float PryCurve(float t) { }

	private void PrySparks(float moved, float dt, bool atTop) { }

	public void Punch(Vector3 at, Vector3 way) { }

	public void Punched(int hit, Vector3 at, Vector3 way) { }

	public static GillaDoor PunchedDoor(byte code) { }

	public void Rest(Vector3 at, Quaternion rot) { }

	private static bool SaneDoorVersion(int version, int have) { }

	private void Seam(float c, float up, float kick, float lift, ref EmitParams ep) { }

	private static void set_By(int value) { }

	private static void set_Mask(int value) { }

	private static void set_ModeBroken(int value) { }

	private static void set_ModeBy(int value) { }

	private static void set_ModeShut(int value) { }

	private static void set_ModeVersion(int value) { }

	private void set_Thickness(float value) { }

	private void set_Through(Vector3 value) { }

	private static void set_Version(int value) { }

	private void set_Width(float value) { }

	private void ShowSlab(bool on) { }

	private void Shudder() { }

	private void Snap() { }

	private static bool Spent(NetworkApe from) { }

	private static void Take(int mask, int version, int by) { }

	private static void TakeMode(int shut, int broken, int version, int by) { }

	public bool Under(Vector3 head, float size, out Vector3 away) { }

	private IEnumerator Unignore(Collider box, Collider[] frame, float after) { }

	private void Update() { }

	private bool WorkedFrom(NetworkApe a) { }

	private Transform[] Workers() { }

	private static Dismemberment YourBody() { }

}

