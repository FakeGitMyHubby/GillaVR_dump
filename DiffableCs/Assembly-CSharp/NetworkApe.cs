//Type is in global namespace

[DefaultExecutionOrder(200)]
[NetworkBehaviourWeaved(513)]
public class NetworkApe : NetworkBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<string> <>9__26_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <MayWear>b__26_0(string n) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__406_3; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RPC_SawThrough>b__406_3() { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass366_0
	{
		public Vector3 me; //Field offset: 0x0
		public float most; //Field offset: 0xC
		public NetworkApe by; //Field offset: 0x10
		public float armMost; //Field offset: 0x18

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass403_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte part; //Field offset: 0x18
		public NetworkBootstrap rig; //Field offset: 0x20

		public <>c__DisplayClass403_0() { }

		internal void <RPC_Tear>b__0() { }

		internal void <RPC_Tear>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass406_0
	{
		public ApePart part; //Field offset: 0x10
		public Along along; //Field offset: 0x14
		public NetworkApe <>4__this; //Field offset: 0x40
		public Action <>9__6; //Field offset: 0x48

		public <>c__DisplayClass406_0() { }

		internal void <RPC_SawThrough>b__5() { }

		internal void <RPC_SawThrough>b__6() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass406_1
	{
		public NetworkBootstrap rig; //Field offset: 0x10
		public <>c__DisplayClass406_0 CS$<>8__locals1; //Field offset: 0x18
		public Action <>9__2; //Field offset: 0x20

		public <>c__DisplayClass406_1() { }

		internal bool <RPC_SawThrough>b__0() { }

		internal void <RPC_SawThrough>b__1() { }

		internal void <RPC_SawThrough>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass406_2
	{
		public Dismemberment copy; //Field offset: 0x10
		public <>c__DisplayClass406_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass406_2() { }

		internal bool <RPC_SawThrough>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass407_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Along along; //Field offset: 0x1C

		public <>c__DisplayClass407_0() { }

		internal void <SawnDeadHere>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass448_0
	{
		public Vector3 at; //Field offset: 0x10
		public Vector3 way; //Field offset: 0x1C
		public Dismemberment body; //Field offset: 0x28

		public <>c__DisplayClass448_0() { }

		internal void <CrushGore>b__0() { }

		internal void <CrushGore>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass449_0
	{
		public ApePart part; //Field offset: 0x10
		public NetworkBootstrap rig; //Field offset: 0x18

		public <>c__DisplayClass449_0() { }

		internal void <TearYou>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass460_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Vector3 velocity; //Field offset: 0x1C

		public <>c__DisplayClass460_0() { }

		internal void <RPC_Corpse>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass462_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Vector3 velocity; //Field offset: 0x1C
		public byte seed; //Field offset: 0x28

		public <>c__DisplayClass462_0() { }

		internal void <RPC_BlownApart>b__0() { }

		internal void <RPC_BlownApart>b__1() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass463_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public byte seed; //Field offset: 0x19
		public Vector3 normal; //Field offset: 0x1C
		public float off; //Field offset: 0x28
		public byte door; //Field offset: 0x2C

		public <>c__DisplayClass463_0() { }

		internal void <RPC_DoorCut>b__0() { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass472_0
	{
		public Vector3 at; //Field offset: 0x0
		public float most; //Field offset: 0xC

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass547_0
	{
		public bool valid; //Field offset: 0x10

		public <>c__DisplayClass547_0() { }

		internal void <VerifyProof>b__0(bool ok) { }

	}

	private struct RigPose
	{
		public float t; //Field offset: 0x0
		public Vector3 head; //Field offset: 0x4
		public Vector3 left; //Field offset: 0x10
		public Vector3 right; //Field offset: 0x1C
		public Quaternion headRot; //Field offset: 0x28
		public Quaternion leftRot; //Field offset: 0x38
		public Quaternion rightRot; //Field offset: 0x48

	}

	private const float MostBodySpeed = null; //Field offset: 0x0
	private const float MostShove = null; //Field offset: 0x0
	private const float HeldRecently = null; //Field offset: 0x0
	private const float FistReach = null; //Field offset: 0x0
	private const float PickReach = null; //Field offset: 0x0
	private const float DoorReach = null; //Field offset: 0x0
	private const float HandReach = null; //Field offset: 0x0
	private const float HarmSlack = null; //Field offset: 0x0
	private const float MonsterEvery = null; //Field offset: 0x0
	[CompilerGenerated]
	private static NetworkApe <Local>k__BackingField; //Field offset: 0x0
	private const float WeighEvery = null; //Field offset: 0x0
	private const float HealEvery = null; //Field offset: 0x0
	private const float TitleEvery = null; //Field offset: 0x0
	private const float ProofDelay = null; //Field offset: 0x0
	private const float AccountSettle = null; //Field offset: 0x0
	private const float ProofChecksSpan = null; //Field offset: 0x0
	private const int ProofChecks = null; //Field offset: 0x0
	private const float YankEvery = null; //Field offset: 0x0
	private const float YankReach = null; //Field offset: 0x0
	private const float HiddenAtMost = null; //Field offset: 0x0
	private const float OwnedRecheck = null; //Field offset: 0x0
	private const int MostWounds = null; //Field offset: 0x0
	private const float RipEvery = null; //Field offset: 0x0
	private const float TornHereFor = null; //Field offset: 0x0
	private const int MostSplashes = null; //Field offset: 0x0
	private const int RefusalsToHide = null; //Field offset: 0x0
	private const float ProofAgain = null; //Field offset: 0x0
	public const string UidKey = null; //Field offset: 0x0
	private const float LeastSize = null; //Field offset: 0x0
	private const float ProofPoll = null; //Field offset: 0x0
	private const float TornEvery = null; //Field offset: 0x0
	private const float SliceReach = null; //Field offset: 0x0
	private const float SawReach = null; //Field offset: 0x0
	private const float ModeratedEvery = null; //Field offset: 0x0
	private const float BodyEvery = null; //Field offset: 0x0
	private const float OwnBurst = null; //Field offset: 0x0
	private const float OwnBudget = null; //Field offset: 0x0
	private const float HarmBurst = null; //Field offset: 0x0
	private const float HarmBudget = null; //Field offset: 0x0
	private const float MostSize = null; //Field offset: 0x0
	private const float MeshBudget = null; //Field offset: 0x0
	private const float BodyReach = null; //Field offset: 0x0
	private const float HoldLostAfter = null; //Field offset: 0x0
	private const float MeshBurst = null; //Field offset: 0x0
	private const float JumpFrame = null; //Field offset: 0x0
	private const float TeleportJump = null; //Field offset: 0x0
	private const bool SelfForTests = null; //Field offset: 0x0
	private const float JumpGrace = null; //Field offset: 0x0
	private const float JumpWindow = null; //Field offset: 0x0
	private const float JumpSpan = null; //Field offset: 0x0
	private const float ArmReach = null; //Field offset: 0x0
	private const float MostReachSize = null; //Field offset: 0x0
	public static readonly List<NetworkApe> All; //Field offset: 0x8
	private static readonly Dictionary<PlayerRef, Vector2> meshBudgets; //Field offset: 0x10
	private static readonly Dictionary<PlayerRef, Vector2> harmBudgets; //Field offset: 0x18
	private static readonly Dictionary<PlayerRef, Vector2> ownBudgets; //Field offset: 0x20
	private static GillaGoreAssets gore; //Field offset: 0x28
	private static byte tearsComing; //Field offset: 0x30
	public static bool PoseAtTickTime; //Field offset: 0x31
	public static Action<NetworkApe> AfterLocalTick; //Field offset: 0x38
	public static Action BeforeRigPose; //Field offset: 0x40
	private static readonly HashSet<string> proofsYes; //Field offset: 0x48
	private static readonly HashSet<string> proofsNo; //Field offset: 0x50
	[Header("Synced targets (NetworkTransform)")]
	public Transform head; //Field offset: 0x68
	public Transform leftHand; //Field offset: 0x70
	public Transform rightHand; //Field offset: 0x78
	[Header("The ape the others see")]
	public GameObject ape; //Field offset: 0x80
	public ApeColor color; //Field offset: 0x88
	public ApeFace face; //Field offset: 0x90
	[Tooltip("Its finger posers (remote: posed from the network), left then right.")]
	public HandPoser fingersL; //Field offset: 0x98
	[Tooltip("Its finger posers (remote: posed from the network), left then right.")]
	public HandPoser fingersR; //Field offset: 0xA0
	public Dismemberment tearing; //Field offset: 0xA8
	[Tooltip("What the name over their head is drawn with (NameTag).")]
	public Material tagMaterial; //Field offset: 0xB0
	[DefaultForProperty("Nick", 0, 33)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_32> _Nick; //Field offset: 0xB8
	[DefaultForProperty("FurRgb", 33, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _FurRgb; //Field offset: 0x13C
	[DefaultForProperty("Voice", 34, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Voice; //Field offset: 0x140
	[DefaultForProperty("FingersL", 35, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _FingersL; //Field offset: 0x144
	[DefaultForProperty("FingersR", 36, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _FingersR; //Field offset: 0x148
	[DefaultForProperty("Torn", 37, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _Torn; //Field offset: 0x14C
	[DefaultForProperty("SawnParts", 38, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _SawnParts; //Field offset: 0x14D
	[DefaultForProperty("SawHead", 39, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4 _SawHead; //Field offset: 0x150
	[DefaultForProperty("SawArmL", 43, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4 _SawArmL; //Field offset: 0x160
	[DefaultForProperty("SawArmR", 47, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4 _SawArmR; //Field offset: 0x170
	[DefaultForProperty("Doors", 51, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _Doors; //Field offset: 0x180
	[DefaultForProperty("DoorsVersion", 52, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _DoorsVersion; //Field offset: 0x184
	[DefaultForProperty("DoorsBy", 53, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _DoorsBy; //Field offset: 0x188
	[DefaultForProperty("ModeShut", 54, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _ModeShut; //Field offset: 0x18C
	[DefaultForProperty("ModeBroken", 55, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _ModeBroken; //Field offset: 0x190
	[DefaultForProperty("ModeDoorsVersion", 56, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _ModeDoorsVersion; //Field offset: 0x194
	[DefaultForProperty("ModeDoorsBy", 57, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _ModeDoorsBy; //Field offset: 0x198
	[DefaultForProperty("Monster", 58, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _Monster; //Field offset: 0x19C
	[DefaultForProperty("Caught", 59, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Caught; //Field offset: 0x19D
	[DefaultForProperty("Holder", 60, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _Holder; //Field offset: 0x1A1
	[DefaultForProperty("HolderRight", 61, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _HolderRight; //Field offset: 0x1A5
	[DefaultForProperty("HolderEyes", 62, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _HolderEyes; //Field offset: 0x1AC
	[DefaultForProperty("HoldsLeft", 65, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _HoldsLeft; //Field offset: 0x1B8
	[DefaultForProperty("HoldsRight", 66, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private PlayerRef _HoldsRight; //Field offset: 0x1BC
	[DefaultForProperty("Hits", 67, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _Hits; //Field offset: 0x1C0
	[DefaultForProperty("Down", 68, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _Down; //Field offset: 0x1C1
	[DefaultForProperty("CosHead", 69, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosHead; //Field offset: 0x1C5
	[DefaultForProperty("CosFace", 70, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosFace; //Field offset: 0x1C6
	[DefaultForProperty("CosEyes", 71, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosEyes; //Field offset: 0x1C7
	[DefaultForProperty("CosBody", 72, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosBody; //Field offset: 0x1C8
	[DefaultForProperty("CosHands", 73, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosHands; //Field offset: 0x1C9
	[DefaultForProperty("CosBack", 74, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosBack; //Field offset: 0x1CA
	[DefaultForProperty("CloudId", 75, 33)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_32> _CloudId; //Field offset: 0x1CC
	[DefaultForProperty("LevelNow", 108, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private ushort _LevelNow; //Field offset: 0x250
	[DefaultForProperty("CosSkin", 109, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosSkin; //Field offset: 0x252
	[DefaultForProperty("CosToy", 110, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _CosToy; //Field offset: 0x253
	[DefaultForProperty("Title", 111, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _Title; //Field offset: 0x254
	[DefaultForProperty("Size", 112, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private float _Size; //Field offset: 0x258
	[DefaultForProperty("ToyHeld", 113, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _ToyHeld; //Field offset: 0x25C
	[DefaultForProperty("AuthPlayer", 114, 33)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_32> _AuthPlayer; //Field offset: 0x260
	[DefaultForProperty("AuthSession", 147, 65)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_64> _AuthSession; //Field offset: 0x2E4
	[DefaultForProperty("AuthSig", 212, 129)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkString<_128> _AuthSig; //Field offset: 0x3E8
	[DefaultForProperty("WoundsMade", 341, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _WoundsMade; //Field offset: 0x5EC
	[DefaultForProperty("WoundsCleared", 342, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _WoundsCleared; //Field offset: 0x5F0
	[DefaultForProperty("Wounds", 343, 96)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4[] _Wounds; //Field offset: 0x5F8
	[DefaultForProperty("SplashesMade", 439, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private int _SplashesMade; //Field offset: 0x600
	[DefaultForProperty("Splashes", 440, 64)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector4[] _Splashes; //Field offset: 0x608
	[DefaultForProperty("NoPunches", 504, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private NetworkBool _NoPunches; //Field offset: 0x610
	[DefaultForProperty("LivCam", 505, 1)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private byte _LivCam; //Field offset: 0x614
	[DefaultForProperty("LivCamAt", 506, 3)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Vector3 _LivCamAt; //Field offset: 0x618
	[DefaultForProperty("LivCamTurn", 509, 4)]
	[DrawIf("IsEditorWritable", True, 0, 0)]
	[WeaverGenerated]
	private Quaternion _LivCamTurn; //Field offset: 0x624
	private float nextProofPoll; //Field offset: 0x634
	private float lastProofAt; //Field offset: 0x638
	private float askAgainAt; //Field offset: 0x63C
	private int refusals; //Field offset: 0x640
	private bool checkingProof; //Field offset: 0x644
	private string lastProof; //Field offset: 0x648
	private string verifiedProof; //Field offset: 0x650
	private string sentAuthSig; //Field offset: 0x658
	private int appliedRgb; //Field offset: 0x660
	private int appliedTorn; //Field offset: 0x664
	private byte tornHere; //Field offset: 0x668
	private float tornHereAt; //Field offset: 0x66C
	private GillaHeldApe drawn; //Field offset: 0x670
	private GillaLimp limp; //Field offset: 0x678
	private int appliedMonster; //Field offset: 0x680
	private long appliedCos; //Field offset: 0x688
	private CosmeticWearer wearer; //Field offset: 0x690
	private readonly byte[] cos; //Field offset: 0x698
	private readonly byte[] said; //Field offset: 0x6A0
	private long weighedCos; //Field offset: 0x6A8
	private int weighedOwned; //Field offset: 0x6B0
	private bool weighedTrusted; //Field offset: 0x6B4
	private bool someHidden; //Field offset: 0x6B5
	private float recheckAt; //Field offset: 0x6B8
	private string provenProof; //Field offset: 0x6C0
	private bool proofProven; //Field offset: 0x6C8
	private bool started; //Field offset: 0x6C9
	private bool extra; //Field offset: 0x6CA
	private int owner; //Field offset: 0x6CC
	private PlayerRef ownerRef; //Field offset: 0x6D0
	private MonsterAvatar monsterBody; //Field offset: 0x6D8
	private ApeAvatarDriver driver; //Field offset: 0x6E0
	private int punches; //Field offset: 0x6E8
	private int seenHits; //Field offset: 0x6EC
	private float hiddenTill; //Field offset: 0x6F0
	private float bodyLeftAt; //Field offset: 0x6F4
	private float rippedAt; //Field offset: 0x6F8
	private float bodyHereAt; //Field offset: 0x6FC
	private Dismemberment tornFrom; //Field offset: 0x700
	private VoicePitch pitch; //Field offset: 0x708
	private NameTag nameTag; //Field offset: 0x710
	private string sentName; //Field offset: 0x718
	private string sentId; //Field offset: 0x720
	private NetworkString<_32> shownNick; //Field offset: 0x728
	private NetworkString<_32> knownId; //Field offset: 0x7AC
	private string accountId; //Field offset: 0x830
	private AudioSource voiceOut; //Field offset: 0x838
	private bool mutedHere; //Field offset: 0x840
	private bool mutedByUs; //Field offset: 0x841
	private VoiceNetworkObject voiceIn; //Field offset: 0x848
	private PlayerRef lastHolder; //Field offset: 0x850
	private float lastHeldAt; //Field offset: 0x854
	private Vector3 lastHeadAt; //Field offset: 0x858
	private Vector3 spanFrom; //Field offset: 0x864
	private float spanAt; //Field offset: 0x870
	private float jumpedAt; //Field offset: 0x874
	private bool headSeen; //Field offset: 0x878
	private float moderatedAt; //Field offset: 0x87C
	private int splashesSeen; //Field offset: 0x880
	private float splashLookAt; //Field offset: 0x884
	private Dismemberment healedFrom; //Field offset: 0x888
	private Dismemberment[] oneCopy; //Field offset: 0x890
	private int woundsSeen; //Field offset: 0x898
	private int clearsSeen; //Field offset: 0x89C
	private float reconcileAt; //Field offset: 0x8A0
	private float squashedAt; //Field offset: 0x8A4
	private float bodySaidAt; //Field offset: 0x8A8
	private float holdLostFor; //Field offset: 0x8AC
	private readonly RigPose[] rigPoses; //Field offset: 0x8B0
	private int rigPoseCount; //Field offset: 0x8B8
	private int rigPoseLast; //Field offset: 0x8BC
	private int tickInFrame; //Field offset: 0x8C0
	private float anchorTime; //Field offset: 0x8C4
	private float anchorAlpha; //Field offset: 0x8C8
	private float lookBack; //Field offset: 0x8CC
	private bool anchorKnown; //Field offset: 0x8D0
	private float tornShownAt; //Field offset: 0x8D4
	private float monsterShownAt; //Field offset: 0x8D8
	private float nextWeigh; //Field offset: 0x8DC
	private float healedHereAt; //Field offset: 0x8E0
	private float clearedHereAt; //Field offset: 0x8E4
	private float nickShownAt; //Field offset: 0x8E8
	private float titleShownAt; //Field offset: 0x8EC
	private int shownTitle; //Field offset: 0x8F0
	private string photonUser; //Field offset: 0x8F8
	private bool proofFake; //Field offset: 0x900
	private float accountSince; //Field offset: 0x904
	private float proofChecksFrom; //Field offset: 0x908
	private int proofChecksMade; //Field offset: 0x90C
	private GillaLivCameraRemote livCam; //Field offset: 0x910
	private NetworkString<_32> livCamNick; //Field offset: 0x918
	private string livCamName; //Field offset: 0x9A0
	private float yankedAt; //Field offset: 0x9A8
	private readonly float[] sawnHereAt; //Field offset: 0x9B0

	public bool AccountBound
	{
		 get { } //Length: 236
	}

	public string AccountId
	{
		 get { } //Length: 368
	}

	[Networked]
	[NetworkedWeaved(114, 33)]
	private NetworkString<_32> AuthPlayer
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(147, 65)]
	private NetworkString<_64> AuthSession
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(212, 129)]
	private NetworkString<_128> AuthSig
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	public ApeAvatarDriver AvatarDriver
	{
		 get { } //Length: 4
	}

	public bool Busy
	{
		 get { } //Length: 252
	}

	[Networked]
	[NetworkedWeaved(59, 1)]
	private NetworkBool Caught
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(75, 33)]
	private NetworkString<_32> CloudId
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(74, 1)]
	private byte CosBack
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(72, 1)]
	private byte CosBody
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(71, 1)]
	private byte CosEyes
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(70, 1)]
	private byte CosFace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(73, 1)]
	private byte CosHands
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(69, 1)]
	private byte CosHead
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(109, 1)]
	private byte CosSkin
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(110, 1)]
	private byte CosToy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(51, 1)]
	private int Doors
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(53, 1)]
	private int DoorsBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(52, 1)]
	private int DoorsVersion
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(68, 1)]
	private NetworkBool Down
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool DownHere
	{
		 get { } //Length: 156
	}

	public bool DownSaid
	{
		 get { } //Length: 252
	}

	public GillaHeldApe Drawn
	{
		 get { } //Length: 8
	}

	private ApeAvatarDriver Driver
	{
		 get { } //Length: 232
	}

	public Vector3 EyesFromHolder
	{
		 get { } //Length: 588
	}

	[Networked]
	[NetworkedWeaved(35, 1)]
	private int FingersL
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(36, 1)]
	private int FingersR
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public Color32 FurColour
	{
		 get { } //Length: 248
	}

	[Networked]
	[NetworkedWeaved(33, 1)]
	private int FurRgb
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaGoreAssets Gore
	{
		 get { } //Length: 280
	}

	public bool HarmsInBase
	{
		 get { } //Length: 8
	}

	[Networked]
	[NetworkedWeaved(67, 1)]
	private byte Hits
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(60, 1)]
	private PlayerRef Holder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(62, 3)]
	private Vector3 HolderEyes
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	public Transform HolderHand
	{
		 get { } //Length: 504
	}

	[Networked]
	[NetworkedWeaved(61, 1)]
	private NetworkBool HolderRight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(65, 1)]
	private PlayerRef HoldsLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(66, 1)]
	private PlayerRef HoldsRight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool IdentityProven
	{
		 get { } //Length: 212
	}

	private static bool InGameMode
	{
		 get { } //Length: 296
	}

	public bool IsLocal
	{
		 get { } //Length: 256
	}

	public bool IsMonster
	{
		 get { } //Length: 240
	}

	public bool Jumped
	{
		 get { } //Length: 44
	}

	public bool LetGoHere
	{
		 get { } //Length: 136
	}

	[Networked]
	[NetworkedWeaved(108, 1)]
	private ushort LevelNow
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public GillaLimp Limp
	{
		 get { } //Length: 8
	}

	[Networked]
	[NetworkedWeaved(505, 1)]
	private byte LivCam
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(506, 3)]
	private Vector3 LivCamAt
	{
		 get { } //Length: 100
		 set { } //Length: 100
	}

	public byte LivCamSent
	{
		 get { } //Length: 240
	}

	[Networked]
	[NetworkedWeaved(509, 4)]
	private Quaternion LivCamTurn
	{
		 get { } //Length: 104
		 set { } //Length: 104
	}

	public static NetworkApe Local
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	public Vector3 MiddleFromEyes
	{
		 get { } //Length: 716
	}

	[Networked]
	[NetworkedWeaved(55, 1)]
	private int ModeBroken
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(57, 1)]
	private int ModeDoorsBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(56, 1)]
	private int ModeDoorsVersion
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public string ModerationId
	{
		 get { } //Length: 264
	}

	[Networked]
	[NetworkedWeaved(54, 1)]
	private int ModeShut
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(58, 1)]
	private byte Monster
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public MonsterAvatar MonsterBody
	{
		 get { } //Length: 8
	}

	public bool MutedByModerators
	{
		 get { } //Length: 8
	}

	public bool MutedHere
	{
		 get { } //Length: 8
	}

	[Networked]
	[NetworkedWeaved(0, 33)]
	private NetworkString<_32> Nick
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(504, 1)]
	private NetworkBool NoPunches
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public PlayerRef Owner
	{
		 get { } //Length: 8
	}

	public string PhotonUser
	{
		 get { } //Length: 340
	}

	public int PlayerId
	{
		 get { } //Length: 8
	}

	public int PlayerLevel
	{
		 get { } //Length: 236
	}

	public string PlayerName
	{
		 get { } //Length: 368
	}

	public bool ProofFake
	{
		 get { } //Length: 8
	}

	private static bool ProofsLookBroken
	{
		 get { } //Length: 180
	}

	public int Punches
	{
		 get { } //Length: 8
	}

	[Networked]
	[NetworkedWeaved(43, 4)]
	private Vector4 SawArmL
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(47, 4)]
	private Vector4 SawArmR
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(39, 4)]
	private Vector4 SawHead
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	[Networked]
	[NetworkedWeaved(38, 1)]
	private byte SawnParts
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool SaysNoToPunches
	{
		 get { } //Length: 252
	}

	[Networked]
	[NetworkedWeaved(112, 1)]
	private float Size
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float SizeNow
	{
		 get { } //Length: 352
	}

	[Capacity(16)]
	[Networked]
	[NetworkedWeavedArray(16, 4, typeof(Fusion.ElementReaderWriterUnmanaged`2<UnityEngine.Vector4, Fusion.MetaConstant4>))]
	[NetworkedWeaved(440, 64)]
	private NetworkArray<Vector4> Splashes
	{
		 get { } //Length: 204
	}

	[Networked]
	[NetworkedWeaved(439, 1)]
	private int SplashesMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(111, 1)]
	private byte Title
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int TitleShown
	{
		 get { } //Length: 368
	}

	public int TitleShownNow
	{
		 get { } //Length: 4
	}

	[Networked]
	[NetworkedWeaved(37, 1)]
	private byte Torn
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(113, 1)]
	private byte ToyHeld
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool Trusted
	{
		 get { } //Length: 260
	}

	[Networked]
	[NetworkedWeaved(34, 1)]
	private float Voice
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float VoiceLevel
	{
		 get { } //Length: 332
	}

	public AudioSource VoiceOut
	{
		 get { } //Length: 300
	}

	public CosmeticWearer Wearer
	{
		 get { } //Length: 8
	}

	[Capacity(24)]
	[Networked]
	[NetworkedWeavedArray(24, 4, typeof(Fusion.ElementReaderWriterUnmanaged`2<UnityEngine.Vector4, Fusion.MetaConstant4>))]
	[NetworkedWeaved(343, 96)]
	private NetworkArray<Vector4> Wounds
	{
		 get { } //Length: 204
	}

	[Networked]
	[NetworkedWeaved(342, 1)]
	private int WoundsCleared
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	[Networked]
	[NetworkedWeaved(341, 1)]
	private int WoundsMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static NetworkApe() { }

	public NetworkApe() { }

	[CompilerGenerated]
	internal static bool <MayHandleBody>g__Close|472_0(Transform t, ref <>c__DisplayClass472_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <NearEnough>g__Close|366_0(Transform t, ref <>c__DisplayClass366_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static bool <NearEnough>g__Hand|366_1(bool right, ref <>c__DisplayClass366_0 unnamed_param_1) { }

	[CompilerGenerated]
	internal static void <ShowFingers>g__Unpack|569_0(int packed, HandPoser p) { }

	[CompilerGenerated]
	private Transform <ShowLivCam>b__557_0(bool right) { }

	[CompilerGenerated]
	private bool <Spawned>b__331_0() { }

	private bool BaseHarm(NetworkApe by) { }

	private GillaCorpse BodyHere(byte torn, Vector3 velocity, bool quiet) { }

	private bool BodyNotTooSoon(RpcInfo info) { }

	private void BodyNow(byte torn, Vector3 velocity) { }

	private static byte Byte(float v) { }

	[WeaverGenerated]
	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	private void CopyLocalRig() { }

	[WeaverGenerated]
	public override void CopyStateToBackingFields() { }

	public static void Crushed(Vector3 at, Vector3 way) { }

	private static void CrushGore(Vector3 at, Vector3 way) { }

	private void DeadHere(Vector3 going) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public static NetworkApe Find(PlayerRef player) { }

	public override void FixedUpdateNetwork() { }

	private Vector3 Fling(ApePart part) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetBudgets() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ForgetProofs() { }

	private bool FromOwner(RpcInfo info, Vector3 a, Vector3 b) { }

	private bool FromOwner(RpcInfo info, Vector3 a) { }

	private bool FromOwner(RpcInfo info) { }

	public bool get_AccountBound() { }

	public string get_AccountId() { }

	private NetworkString<_32> get_AuthPlayer() { }

	private NetworkString<_64> get_AuthSession() { }

	private NetworkString<_128> get_AuthSig() { }

	public ApeAvatarDriver get_AvatarDriver() { }

	public bool get_Busy() { }

	private NetworkBool get_Caught() { }

	private NetworkString<_32> get_CloudId() { }

	private byte get_CosBack() { }

	private byte get_CosBody() { }

	private byte get_CosEyes() { }

	private byte get_CosFace() { }

	private byte get_CosHands() { }

	private byte get_CosHead() { }

	private byte get_CosSkin() { }

	private byte get_CosToy() { }

	private int get_Doors() { }

	private int get_DoorsBy() { }

	private int get_DoorsVersion() { }

	private NetworkBool get_Down() { }

	public bool get_DownHere() { }

	public bool get_DownSaid() { }

	public GillaHeldApe get_Drawn() { }

	private ApeAvatarDriver get_Driver() { }

	public Vector3 get_EyesFromHolder() { }

	private int get_FingersL() { }

	private int get_FingersR() { }

	public Color32 get_FurColour() { }

	private int get_FurRgb() { }

	private static GillaGoreAssets get_Gore() { }

	public bool get_HarmsInBase() { }

	private byte get_Hits() { }

	private PlayerRef get_Holder() { }

	private Vector3 get_HolderEyes() { }

	public Transform get_HolderHand() { }

	private NetworkBool get_HolderRight() { }

	private PlayerRef get_HoldsLeft() { }

	private PlayerRef get_HoldsRight() { }

	public bool get_IdentityProven() { }

	private static bool get_InGameMode() { }

	public bool get_IsLocal() { }

	public bool get_IsMonster() { }

	public bool get_Jumped() { }

	public bool get_LetGoHere() { }

	private ushort get_LevelNow() { }

	public GillaLimp get_Limp() { }

	private byte get_LivCam() { }

	private Vector3 get_LivCamAt() { }

	public byte get_LivCamSent() { }

	private Quaternion get_LivCamTurn() { }

	[CompilerGenerated]
	public static NetworkApe get_Local() { }

	public Vector3 get_MiddleFromEyes() { }

	private int get_ModeBroken() { }

	private int get_ModeDoorsBy() { }

	private int get_ModeDoorsVersion() { }

	public string get_ModerationId() { }

	private int get_ModeShut() { }

	private byte get_Monster() { }

	public MonsterAvatar get_MonsterBody() { }

	public bool get_MutedByModerators() { }

	public bool get_MutedHere() { }

	private NetworkString<_32> get_Nick() { }

	private NetworkBool get_NoPunches() { }

	public PlayerRef get_Owner() { }

	public string get_PhotonUser() { }

	public int get_PlayerId() { }

	public int get_PlayerLevel() { }

	public string get_PlayerName() { }

	public bool get_ProofFake() { }

	private static bool get_ProofsLookBroken() { }

	public int get_Punches() { }

	private Vector4 get_SawArmL() { }

	private Vector4 get_SawArmR() { }

	private Vector4 get_SawHead() { }

	private byte get_SawnParts() { }

	public bool get_SaysNoToPunches() { }

	private float get_Size() { }

	public float get_SizeNow() { }

	private NetworkArray<Vector4> get_Splashes() { }

	private int get_SplashesMade() { }

	private byte get_Title() { }

	private int get_TitleShown() { }

	public int get_TitleShownNow() { }

	private byte get_Torn() { }

	private byte get_ToyHeld() { }

	private bool get_Trusted() { }

	private float get_Voice() { }

	public float get_VoiceLevel() { }

	public AudioSource get_VoiceOut() { }

	public CosmeticWearer get_Wearer() { }

	private NetworkArray<Vector4> get_Wounds() { }

	private int get_WoundsCleared() { }

	private int get_WoundsMade() { }

	public Transform HandOf(bool right) { }

	private bool Harms(PlayerRef from, float reach) { }

	private void Healed() { }

	private void HeldWatch(float dt) { }

	private bool Holds(PlayerRef from) { }

	public static bool InBudget(PlayerRef from) { }

	private static bool IsPart(byte part) { }

	public bool IsTorn(ApePart part) { }

	private void LateUpdate() { }

	public void LeaveBody() { }

	public NameTag MakeNameTag() { }

	private bool MayHandleBody(int corpse) { }

	private static bool MeshWithin(PlayerRef from) { }

	private bool Near(PlayerRef from, float reach, out NetworkApe by) { }

	private bool Near(PlayerRef from, float reach) { }

	private bool NearEnough(NetworkApe by, float reach) { }

	private bool NoPunchesFrom(PlayerRef from) { }

	private void NoteHolder() { }

	private void OffHere(ApePart part) { }

	private static bool OnBody(byte section, Vector3 point) { }

	private void OnPartTorn(ApePart part, GameObject piece) { }

	public static int PackFingers(HandPoser p) { }

	public static void PartOff(Dismemberment tearing, ApePart part, bool sawn, Vector4 plane, Vector3 fling) { }

	private Dismemberment PartsThrownBy() { }

	private void PollProof() { }

	private static bool ProofsBound(NetworkRunner runner) { }

	public static bool ProofsBoundHere(NetworkRunner runner) { }

	private void PunchLanded(byte section, Vector3 point) { }

	private static bool Real(Quaternion q) { }

	private static bool Real(float f) { }

	private static bool Real(Vector3 v) { }

	private void Reconcile() { }

	private void Record(GoreSection s, Vector3 point, float radius) { }

	public override void Render() { }

	private bool RigAt(float t, out RigPose at) { }

	[Rpc(1, 7, Key = 2067100931)]
	public void RPC_BlackHoleOpen(Vector3 at, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2067100931)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_BlackHoleOpen@Invoker2067100931(in RpcInvokeContext context) { }

	[Rpc(1, 4, Key = 3164731185)]
	public void RPC_BlackHoleThrow(Vector3 from, Vector3 velocity, float size, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3164731185)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_BlackHoleThrow@Invoker3164731185(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 113523396)]
	public void RPC_BlownApart(byte torn, Vector3 velocity, byte seed, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(113523396)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_BlownApart@Invoker113523396(in RpcInvokeContext context) { }

	[Rpc(1, 4, Key = 2009087263)]
	public void RPC_BreakGlass(int pane, Vector3 at, Vector3 push, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2009087263)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_BreakGlass@Invoker2009087263(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 432844439)]
	public void RPC_Corpse(byte torn, Vector3 velocity, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(432844439)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Corpse@Invoker432844439(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 4183930993)]
	public void RPC_Crushed(Vector3 at, Vector3 way, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4183930993)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Crushed@Invoker4183930993(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 2943449636)]
	public void RPC_DoorCut(byte torn, byte seed, Vector3 normal, float off, byte door, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2943449636)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_DoorCut@Invoker2943449636(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 2682537105)]
	public void RPC_DoorPunch(byte door, byte hit, Vector3 at, Vector3 way, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2682537105)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_DoorPunch@Invoker2682537105(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 2798545005)]
	public void RPC_Finished(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2798545005)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Finished@Invoker2798545005(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 873923814)]
	public void RPC_Grab(PlayerRef holder, NetworkBool rightHand, Vector3 eyesFromHand, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(873923814)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Grab@Invoker873923814(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 955573880)]
	public void RPC_HoldCorpse(int corpse, byte part, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(955573880)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_HoldCorpse@Invoker955573880(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 1434383487)]
	public void RPC_HoldDoor(byte door, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1434383487)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_HoldDoor@Invoker1434383487(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 207817630)]
	public void RPC_HoldPiece(byte kind, int id, byte part, int path, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(207817630)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_HoldPiece@Invoker207817630(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 901276393)]
	public void RPC_Kill(RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(901276393)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Kill@Invoker901276393(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 2198320892)]
	public void RPC_LetGoCorpse(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2198320892)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_LetGoCorpse@Invoker2198320892(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 1151865083)]
	public void RPC_LetGoDoor(byte door, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1151865083)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_LetGoDoor@Invoker1151865083(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 3057776978)]
	public void RPC_LetGoPiece(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3057776978)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_LetGoPiece@Invoker3057776978(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 3517674563)]
	public void RPC_Moderated() { }

	[NetworkRpcWeavedInvoker(3517674563)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Moderated@Invoker3517674563(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 1054713328)]
	public void RPC_PlaceCorpse(int corpse, byte part, Vector3 at, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1054713328)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_PlaceCorpse@Invoker1054713328(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 2781664257)]
	public void RPC_PlaceDoor(byte door, Vector3 at, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2781664257)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_PlaceDoor@Invoker2781664257(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3329399439)]
	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3329399439)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Punch@Invoker3329399439(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 3110109832)]
	public void RPC_PunchCorpse(int corpse, byte section, Vector3 point, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3110109832)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_PunchCorpse@Invoker3110109832(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3379591832)]
	public void RPC_PunchDown(byte section, Vector3 point, Vector3 going, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3379591832)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_PunchDown@Invoker3379591832(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 1293602194)]
	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1293602194)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Release@Invoker1293602194(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2266979699)]
	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2266979699)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Rip@Invoker2266979699(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 3513595786)]
	public void RPC_RipCorpse(int corpse, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3513595786)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_RipCorpse@Invoker3513595786(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 4200720257)]
	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4200720257)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawBite@Invoker4200720257(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 1289134156)]
	public void RPC_SawCorpse(int corpse, byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, NetworkBool through, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1289134156)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawCorpse@Invoker1289134156(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 4096729179)]
	public void RPC_SawSlice(byte kind, int id, byte part, int path, byte frame, Vector3 point, Vector3 normal, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(4096729179)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawSlice@Invoker4096729179(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 3620776848)]
	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3620776848)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SawThrough@Invoker3620776848(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 1764216093)]
	public void RPC_Shove(Vector3 going, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1764216093)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Shove@Invoker1764216093(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2902877805)]
	public void RPC_Slam(Vector3 at, Vector3 normal, Vector3 going, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2902877805)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Slam@Invoker2902877805(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 1445121291)]
	public void RPC_SoulYank(PlayerRef target, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(1445121291)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_SoulYank@Invoker1445121291(in RpcInvokeContext context) { }

	[Rpc(7, 1, Key = 2088896971)]
	public void RPC_Squished(Vector3 at, Vector3 way, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2088896971)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Squished@Invoker2088896971(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 763878695)]
	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(763878695)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Stab@Invoker763878695(in RpcInvokeContext context) { }

	[Rpc(7, 7, Key = 2247373746)]
	public void RPC_Tear(byte part, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2247373746)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Tear@Invoker2247373746(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 3495895456)]
	public void RPC_TearCorpse(int corpse, byte part, NetworkBool right, Quaternion rot, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(3495895456)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_TearCorpse@Invoker3495895456(in RpcInvokeContext context) { }

	[Rpc(1, 7, Key = 2606995166)]
	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = null) { }

	[NetworkRpcWeavedInvoker(2606995166)]
	[Preserve]
	[WeaverGenerated]
	protected static void RPC_Wound@Invoker2606995166(in RpcInvokeContext context) { }

	public static bool Sane(Quaternion q) { }

	public static bool Sane(Vector3 v) { }

	private static float SaneSize(float s) { }

	public static bool SaneWound(byte section, Vector3 point) { }

	internal static void SawBogs(PlayerRef from) { }

	private static void SawBogs(NetworkApe robot) { }

	private bool SawnAlong(ApePart part, out Along along) { }

	private void SawnDeadHere(Along along) { }

	private void SawnHere() { }

	public static bool SawPlane(Vector4 p, out Along along) { }

	private Vector4 SawPlaneOf(ApePart part) { }

	private void SendSawn(Dismemberment[] copies) { }

	private static int SentFingers(HandPoser p) { }

	private void set_AuthPlayer(NetworkString<_32> value) { }

	private void set_AuthSession(NetworkString<_64> value) { }

	private void set_AuthSig(NetworkString<_128> value) { }

	private void set_Caught(NetworkBool value) { }

	private void set_CloudId(NetworkString<_32> value) { }

	private void set_CosBack(byte value) { }

	private void set_CosBody(byte value) { }

	private void set_CosEyes(byte value) { }

	private void set_CosFace(byte value) { }

	private void set_CosHands(byte value) { }

	private void set_CosHead(byte value) { }

	private void set_CosSkin(byte value) { }

	private void set_CosToy(byte value) { }

	private void set_Doors(int value) { }

	private void set_DoorsBy(int value) { }

	private void set_DoorsVersion(int value) { }

	private void set_Down(NetworkBool value) { }

	private void set_FingersL(int value) { }

	private void set_FingersR(int value) { }

	private void set_FurRgb(int value) { }

	private void set_Hits(byte value) { }

	private void set_Holder(PlayerRef value) { }

	private void set_HolderEyes(Vector3 value) { }

	private void set_HolderRight(NetworkBool value) { }

	private void set_HoldsLeft(PlayerRef value) { }

	private void set_HoldsRight(PlayerRef value) { }

	private void set_LevelNow(ushort value) { }

	private void set_LivCam(byte value) { }

	private void set_LivCamAt(Vector3 value) { }

	private void set_LivCamTurn(Quaternion value) { }

	[CompilerGenerated]
	private static void set_Local(NetworkApe value) { }

	private void set_ModeBroken(int value) { }

	private void set_ModeDoorsBy(int value) { }

	private void set_ModeDoorsVersion(int value) { }

	private void set_ModeShut(int value) { }

	private void set_Monster(byte value) { }

	private void set_Nick(NetworkString<_32> value) { }

	private void set_NoPunches(NetworkBool value) { }

	private void set_SawArmL(Vector4 value) { }

	private void set_SawArmR(Vector4 value) { }

	private void set_SawHead(Vector4 value) { }

	private void set_SawnParts(byte value) { }

	private void set_Size(float value) { }

	private void set_SplashesMade(int value) { }

	private void set_Title(byte value) { }

	private void set_Torn(byte value) { }

	private void set_ToyHeld(byte value) { }

	private void set_Voice(float value) { }

	private void set_WoundsCleared(int value) { }

	private void set_WoundsMade(int value) { }

	private static bool Shoves(NetworkApe by) { }

	public void ShowColour(int rgb) { }

	public void ShowFingers(int left, int right) { }

	private void ShowLivCam() { }

	private void ShowMonster(byte monster) { }

	public void ShowTorn(byte mask) { }

	public override void Spawned() { }

	private static bool Spend(Dictionary<PlayerRef, Vector2> budgets, PlayerRef from, float rate, float burst) { }

	private void Splashed() { }

	public static void SplashedYou(Vector4 v) { }

	private void Start() { }

	private void TearHere(ApePart part) { }

	public static void TearYou(ApePart part) { }

	public static byte TornBit(ApePart part) { }

	public static byte TornMask(Dismemberment d) { }

	[IteratorStateMachine(typeof(<VerifyProof>d__547))]
	private IEnumerator VerifyProof(string player, string session, string sig, string account, string nick, string room) { }

	private bool VoiceTheirs() { }

	private void WatchJumps() { }

	private static bool WithinBudget(PlayerRef from) { }

	private static void WoundHere(GoreSection s, Vector3 point) { }

	public static void WoundYou(GoreSection s, Vector3 point) { }

}

