//Type is in global namespace

public class NetworkApe : NetworkBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<string> <>9__29_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <MayWear>b__29_0(string n) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action <>9__519_3; //Field offset: 0x8
		public static Action <>9__529_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Crushed>b__529_1() { }

		internal void <RPC_SawThrough>b__519_3() { }

	}

	private struct <>c__DisplayClass466_0
	{
		public Vector3 me; //Field offset: 0x0
		public float most; //Field offset: 0xC
		public NetworkApe by; //Field offset: 0x10
		public float armMost; //Field offset: 0x18

	}

	private sealed class <>c__DisplayClass512_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte part; //Field offset: 0x18
		public NetworkBootstrap rig; //Field offset: 0x20

		public <>c__DisplayClass512_0() { }

		internal void <RPC_Tear>b__0() { }

		internal void <RPC_Tear>b__1() { }

	}

	private sealed class <>c__DisplayClass514_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public NetworkBootstrap rig; //Field offset: 0x18

		public <>c__DisplayClass514_0() { }

		internal void <RPC_Bitten>b__0() { }

		internal void <RPC_Bitten>b__1() { }

	}

	private sealed class <>c__DisplayClass519_0
	{
		public ApePart part; //Field offset: 0x10
		public Along along; //Field offset: 0x14
		public NetworkApe <>4__this; //Field offset: 0x40
		public Action <>9__6; //Field offset: 0x48

		public <>c__DisplayClass519_0() { }

		internal void <RPC_SawThrough>b__5() { }

		internal void <RPC_SawThrough>b__6() { }

	}

	private sealed class <>c__DisplayClass519_1
	{
		public NetworkBootstrap rig; //Field offset: 0x10
		public <>c__DisplayClass519_0 CS$<>8__locals1; //Field offset: 0x18
		public Action <>9__2; //Field offset: 0x20

		public <>c__DisplayClass519_1() { }

		internal bool <RPC_SawThrough>b__0() { }

		internal void <RPC_SawThrough>b__1() { }

		internal void <RPC_SawThrough>b__2() { }

	}

	private sealed class <>c__DisplayClass519_2
	{
		public Dismemberment copy; //Field offset: 0x10
		public <>c__DisplayClass519_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass519_2() { }

		internal bool <RPC_SawThrough>b__4() { }

	}

	private sealed class <>c__DisplayClass520_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Along along; //Field offset: 0x1C

		public <>c__DisplayClass520_0() { }

		internal void <SawnDeadHere>b__0() { }

	}

	private sealed class <>c__DisplayClass573_0
	{
		public Vector3 at; //Field offset: 0x10
		public Vector3 way; //Field offset: 0x1C
		public Dismemberment body; //Field offset: 0x28

		public <>c__DisplayClass573_0() { }

		internal void <CrushGore>b__0() { }

		internal void <CrushGore>b__1() { }

	}

	private sealed class <>c__DisplayClass574_0
	{
		public ApePart part; //Field offset: 0x10
		public NetworkBootstrap rig; //Field offset: 0x18

		public <>c__DisplayClass574_0() { }

		internal void <TearYou>b__0() { }

	}

	private sealed class <>c__DisplayClass585_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Vector3 velocity; //Field offset: 0x1C

		public <>c__DisplayClass585_0() { }

		internal void <RPC_Corpse>b__0() { }

	}

	private sealed class <>c__DisplayClass587_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public Vector3 velocity; //Field offset: 0x1C
		public byte seed; //Field offset: 0x28

		public <>c__DisplayClass587_0() { }

		internal void <RPC_BlownApart>b__0() { }

		internal void <RPC_BlownApart>b__1() { }

	}

	private sealed class <>c__DisplayClass588_0
	{
		public NetworkApe <>4__this; //Field offset: 0x10
		public byte torn; //Field offset: 0x18
		public byte seed; //Field offset: 0x19
		public Vector3 normal; //Field offset: 0x1C
		public float off; //Field offset: 0x28
		public byte door; //Field offset: 0x2C

		public <>c__DisplayClass588_0() { }

		internal void <RPC_DoorCut>b__0() { }

	}

	private struct <>c__DisplayClass599_0
	{
		public int part; //Field offset: 0x0
		public GillaCorpse body; //Field offset: 0x8
		public float reach; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x14
		public float most; //Field offset: 0x20

	}

	private sealed class <>c__DisplayClass722_0
	{
		public bool valid; //Field offset: 0x10

		public <>c__DisplayClass722_0() { }

		internal void <VerifyProof>b__0(bool ok) { }

	}

	private struct ClaimClock
	{
		private float on; //Field offset: 0x0
		private float off; //Field offset: 0x4

		public float Held
		{
			 get { } //Length: 8
		}

		public float get_Held() { }

		public float Step(bool said, bool backed, float dt, float forgiveAfter) { }

	}

	private struct DrawGate
	{
		private float left; //Field offset: 0x0
		private float at; //Field offset: 0x4
		private bool begun; //Field offset: 0x8

		public bool Take(float now, float burst, float every) { }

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

	private static readonly ApePart[] AllParts; //Field offset: 0x0
	private static NetworkApe <Local>k__BackingField; //Field offset: 0x8
	public static readonly List<NetworkApe> All; //Field offset: 0x10
	private static readonly float SoldLeast; //Field offset: 0x18
	private static readonly float SoldMost; //Field offset: 0x1C
	public static bool InvisibleHere; //Field offset: 0x20
	private static int freezeFrame; //Field offset: 0x24
	private static bool othersFreeze; //Field offset: 0x28
	private static readonly Dictionary<PlayerRef, Vector2> meshBudgets; //Field offset: 0x30
	private static readonly Dictionary<PlayerRef, Vector2> harmBudgets; //Field offset: 0x38
	private static readonly Dictionary<PlayerRef, Vector2> ownBudgets; //Field offset: 0x40
	public static readonly Vector3 Dropped; //Field offset: 0x48
	private static GillaGoreAssets gore; //Field offset: 0x58
	private static byte tearsComing; //Field offset: 0x60
	public static bool PoseAtTickTime; //Field offset: 0x61
	public static Action<NetworkApe> AfterLocalTick; //Field offset: 0x68
	public static Action BeforeRigPose; //Field offset: 0x70
	private static readonly byte HeadBit; //Field offset: 0x78
	private static readonly string[] StaffTitles; //Field offset: 0x80
	private static readonly HashSet<string> proofsYes; //Field offset: 0x88
	private static readonly HashSet<string> proofsNo; //Field offset: 0x90
	private static byte grinnerNumber; //Field offset: 0x98
	public Transform head; //Field offset: 0x68
	public Transform leftHand; //Field offset: 0x70
	public Transform rightHand; //Field offset: 0x78
	public GameObject ape; //Field offset: 0x80
	public ApeColor color; //Field offset: 0x88
	public ApeFace face; //Field offset: 0x90
	public HandPoser fingersL; //Field offset: 0x98
	public HandPoser fingersR; //Field offset: 0xA0
	public Dismemberment tearing; //Field offset: 0xA8
	public Material tagMaterial; //Field offset: 0xB0
	private NetworkString<_32> _Nick; //Field offset: 0xB8
	private int _FurRgb; //Field offset: 0x13C
	private float _Voice; //Field offset: 0x140
	private int _FingersL; //Field offset: 0x144
	private int _FingersR; //Field offset: 0x148
	private byte _Torn; //Field offset: 0x14C
	private byte _Broken; //Field offset: 0x14D
	private byte _SawnParts; //Field offset: 0x14E
	private Vector4 _SawHead; //Field offset: 0x150
	private Vector4 _SawArmL; //Field offset: 0x160
	private Vector4 _SawArmR; //Field offset: 0x170
	private int _Doors; //Field offset: 0x180
	private int _DoorsVersion; //Field offset: 0x184
	private int _DoorsBy; //Field offset: 0x188
	private int _ModeShut; //Field offset: 0x18C
	private int _ModeBroken; //Field offset: 0x190
	private int _ModeDoorsVersion; //Field offset: 0x194
	private int _ModeDoorsBy; //Field offset: 0x198
	private byte _Monster; //Field offset: 0x19C
	private byte _MonsterSkin; //Field offset: 0x19D
	private NetworkBool _Caught; //Field offset: 0x19E
	private PlayerRef _Holder; //Field offset: 0x1A2
	private NetworkBool _HolderRight; //Field offset: 0x1A6
	private Vector3 _HolderEyes; //Field offset: 0x1AC
	private PlayerRef _HoldsLeft; //Field offset: 0x1B8
	private PlayerRef _HoldsRight; //Field offset: 0x1BC
	private byte _Hits; //Field offset: 0x1C0
	private NetworkBool _Down; //Field offset: 0x1C1
	private byte _CosHead; //Field offset: 0x1C5
	private byte _CosFace; //Field offset: 0x1C6
	private byte _CosEyes; //Field offset: 0x1C7
	private byte _CosBody; //Field offset: 0x1C8
	private byte _CosHands; //Field offset: 0x1C9
	private byte _CosBack; //Field offset: 0x1CA
	private NetworkString<_32> _CloudId; //Field offset: 0x1CC
	private ushort _LevelNow; //Field offset: 0x250
	private byte _CosSkin; //Field offset: 0x252
	private byte _CosToy; //Field offset: 0x253
	private byte _Title; //Field offset: 0x254
	private float _Size; //Field offset: 0x258
	private byte _ToyHeld; //Field offset: 0x25C
	private NetworkBool _HammerOut; //Field offset: 0x25D
	private NetworkString<_32> _AuthPlayer; //Field offset: 0x264
	private NetworkString<_64> _AuthSession; //Field offset: 0x2E8
	private NetworkString<_128> _AuthSig; //Field offset: 0x3EC
	private int _WoundsMade; //Field offset: 0x5F0
	private int _WoundsCleared; //Field offset: 0x5F4
	private Vector4[] _Wounds; //Field offset: 0x5F8
	private int _SplashesMade; //Field offset: 0x600
	private Vector4[] _Splashes; //Field offset: 0x608
	private NetworkBool _NoPunches; //Field offset: 0x610
	private byte _LivCam; //Field offset: 0x614
	private Vector3 _LivCamAt; //Field offset: 0x618
	private Quaternion _LivCamTurn; //Field offset: 0x624
	private int[] _PassWords; //Field offset: 0x638
	private short _PassLength; //Field offset: 0x640
	private ushort _Smashed; //Field offset: 0x642
	private int _GameBuild; //Field offset: 0x644
	private NetworkBool _FreezesMonsters; //Field offset: 0x648
	private NetworkBool _Invisible; //Field offset: 0x64C
	private byte _CosMouth; //Field offset: 0x650
	private float _WalkingAt; //Field offset: 0x654
	private float nextProofPoll; //Field offset: 0x658
	private float lastProofAt; //Field offset: 0x65C
	private float askAgainAt; //Field offset: 0x660
	private int refusals; //Field offset: 0x664
	private bool checkingProof; //Field offset: 0x668
	private string lastProof; //Field offset: 0x670
	private string verifiedProof; //Field offset: 0x678
	private string sentAuthSig; //Field offset: 0x680
	private int appliedRgb; //Field offset: 0x688
	private int appliedTorn; //Field offset: 0x68C
	private float tornOffSince; //Field offset: 0x690
	private byte tornHere; //Field offset: 0x694
	private float tornHereAt; //Field offset: 0x698
	private GillaHeldApe drawn; //Field offset: 0x6A0
	private GillaLimp limp; //Field offset: 0x6A8
	private int appliedMonster; //Field offset: 0x6B0
	private int appliedSkin; //Field offset: 0x6B4
	private long appliedCos; //Field offset: 0x6B8
	private int appliedMouth; //Field offset: 0x6C0
	private int weighedMouth; //Field offset: 0x6C4
	private CosmeticWearer wearer; //Field offset: 0x6C8
	private readonly byte[] cos; //Field offset: 0x6D0
	private readonly byte[] said; //Field offset: 0x6D8
	private long weighedCos; //Field offset: 0x6E0
	private int weighedOwned; //Field offset: 0x6E8
	private bool weighedTrusted; //Field offset: 0x6EC
	private bool someHidden; //Field offset: 0x6ED
	private float recheckAt; //Field offset: 0x6F0
	private string provenProof; //Field offset: 0x6F8
	private bool proofProven; //Field offset: 0x700
	private bool started; //Field offset: 0x701
	private bool extra; //Field offset: 0x702
	private int owner; //Field offset: 0x704
	private PlayerRef ownerRef; //Field offset: 0x708
	private MonsterAvatar monsterBody; //Field offset: 0x710
	private ApeAvatarDriver driver; //Field offset: 0x718
	private int punches; //Field offset: 0x720
	private int seenHits; //Field offset: 0x724
	private float hiddenTill; //Field offset: 0x728
	private float bodyLeftAt; //Field offset: 0x72C
	private float rippedAt; //Field offset: 0x730
	private float bodyHereAt; //Field offset: 0x734
	private Dismemberment tornFrom; //Field offset: 0x738
	private VoicePitch pitch; //Field offset: 0x740
	private NameTag nameTag; //Field offset: 0x748
	private string sentName; //Field offset: 0x750
	private string sentId; //Field offset: 0x758
	private NetworkString<_32> knownId; //Field offset: 0x760
	private string accountId; //Field offset: 0x7E8
	private AudioSource voiceOut; //Field offset: 0x7F0
	private bool mutedHere; //Field offset: 0x7F8
	private bool mutedByUs; //Field offset: 0x7F9
	private byte brokenHere; //Field offset: 0x7FA
	private float brokenHereAt; //Field offset: 0x7FC
	private NetworkString<_32> accountIdOf; //Field offset: 0x800
	private string accountIdText; //Field offset: 0x888
	private VoiceNetworkObject voiceIn; //Field offset: 0x890
	private PlayerRef lastHolder; //Field offset: 0x898
	private float lastHeldAt; //Field offset: 0x89C
	private readonly HashSet<Renderer> unseenOff; //Field offset: 0x8A0
	private readonly List<Renderer> unseenFound; //Field offset: 0x8A8
	private Vector3 lastHeadAt; //Field offset: 0x8B0
	private Vector3 spanFrom; //Field offset: 0x8BC
	private float spanAt; //Field offset: 0x8C8
	private float jumpedAt; //Field offset: 0x8CC
	private bool headSeen; //Field offset: 0x8D0
	private float moderatedAt; //Field offset: 0x8D4
	private float groupAt; //Field offset: 0x8D8
	private int splashesSeen; //Field offset: 0x8DC
	private float splashLookAt; //Field offset: 0x8E0
	private Dismemberment healedFrom; //Field offset: 0x8E8
	private Dismemberment[] oneCopy; //Field offset: 0x8F0
	private int woundsSeen; //Field offset: 0x8F8
	private int clearsSeen; //Field offset: 0x8FC
	private float reconcileAt; //Field offset: 0x900
	private float squashedAt; //Field offset: 0x904
	private float bodySaidAt; //Field offset: 0x908
	private float holdLostFor; //Field offset: 0x90C
	private readonly RigPose[] rigPoses; //Field offset: 0x910
	private int rigPoseCount; //Field offset: 0x918
	private int rigPoseLast; //Field offset: 0x91C
	private int tickInFrame; //Field offset: 0x920
	private float anchorTime; //Field offset: 0x924
	private float anchorAlpha; //Field offset: 0x928
	private float lookBack; //Field offset: 0x92C
	private bool anchorKnown; //Field offset: 0x930
	private float tornShownAt; //Field offset: 0x934
	private float monsterShownAt; //Field offset: 0x938
	private float nextWeigh; //Field offset: 0x93C
	private float healedHereAt; //Field offset: 0x940
	private float clearedHereAt; //Field offset: 0x944
	private DrawGate colourGate; //Field offset: 0x948
	private DrawGate nameGate; //Field offset: 0x954
	private DrawGate titleGate; //Field offset: 0x960
	private DrawGate levelGate; //Field offset: 0x96C
	private string nameShown; //Field offset: 0x978
	private NetworkString<_32> nameFrom; //Field offset: 0x980
	private string nameVouched; //Field offset: 0xA08
	private bool nameByPass; //Field offset: 0xA10
	private int titleShown; //Field offset: 0xA14
	private int levelShown; //Field offset: 0xA18
	private float knockedHereAt; //Field offset: 0xA1C
	private ClaimClock downClock; //Field offset: 0xA20
	private bool downShown; //Field offset: 0xA28
	private float downShownAt; //Field offset: 0xA2C
	private ClaimClock caughtClock; //Field offset: 0xA30
	private ClaimClock headClock; //Field offset: 0xA38
	private string photonUser; //Field offset: 0xA40
	private bool proofFake; //Field offset: 0xA48
	private float accountSince; //Field offset: 0xA4C
	private string uidKeyFor; //Field offset: 0xA50
	private string uidKeyText; //Field offset: 0xA58
	private float proofChecksFrom; //Field offset: 0xA60
	private int proofChecksMade; //Field offset: 0xA64
	private int sentPassVersion; //Field offset: 0xA68
	private float passSince; //Field offset: 0xA6C
	private float nextPassLook; //Field offset: 0xA70
	private int passSeen; //Field offset: 0xA74
	private Verdict passVerdict; //Field offset: 0xA78
	private uint passEnds; //Field offset: 0xA7C
	private string passPlayFabId; //Field offset: 0xA80
	private uint passIssued; //Field offset: 0xA88
	private string passName; //Field offset: 0xA90
	private readonly byte[] passBytes; //Field offset: 0xA98
	private float nextPassAsk; //Field offset: 0xAA0
	private float skinShownAt; //Field offset: 0xAA4
	private GillaLivCameraRemote livCam; //Field offset: 0xAA8
	private string livCamName; //Field offset: 0xAB0
	private float yankedAt; //Field offset: 0xAB8
	private readonly float[] sawnHereAt; //Field offset: 0xAC0

	public bool AccountBound
	{
		 get { } //Length: 236
	}

	public string AccountId
	{
		 get { } //Length: 488
	}

	private NetworkString<_32> AuthPlayer
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	private NetworkString<_64> AuthSession
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	private NetworkString<_128> AuthSig
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	public ApeAvatarDriver AvatarDriver
	{
		 get { } //Length: 4
	}

	private byte Broken
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool Busy
	{
		 get { } //Length: 300
	}

	private NetworkBool Caught
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool CaughtHonest
	{
		 get { } //Length: 100
	}

	private NetworkString<_32> CloudId
	{
		 get { } //Length: 100
		 set { } //Length: 96
	}

	private byte CosBack
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosBody
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosEyes
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosFace
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosHands
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosHead
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosMouth
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosSkin
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte CosToy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int Doors
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int DoorsBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int DoorsVersion
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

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
		 get { } //Length: 296
	}

	public GillaHeldApe Drawn
	{
		 get { } //Length: 8
	}

	private ApeAvatarDriver Driver
	{
		 get { } //Length: 232
	}

	public int DummiesSmashed
	{
		 get { } //Length: 236
	}

	public Vector3 EyesFromHolder
	{
		 get { } //Length: 588
	}

	private int FingersL
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int FingersR
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkBool FreezesMonsters
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public Color32 FurColour
	{
		 get { } //Length: 284
	}

	private int FurRgb
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int GameBuild
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static GillaGoreAssets Gore
	{
		 get { } //Length: 316
	}

	private static byte GrinnerNumber
	{
		 get { } //Length: 232
	}

	private NetworkBool HammerOut
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool HarmsInBase
	{
		 get { } //Length: 8
	}

	private bool HeldByTheirWord
	{
		 get { } //Length: 540
	}

	private byte Hits
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private PlayerRef Holder
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 HolderEyes
	{
		 get { } //Length: 100
		 set { } //Length: 100
	}

	public Transform HolderHand
	{
		 get { } //Length: 504
	}

	public PlayerRef HolderNow
	{
		 get { } //Length: 276
	}

	private NetworkBool HolderRight
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private PlayerRef HoldsLeft
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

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

	public static bool InMonsterLobby
	{
		 get { } //Length: 296
	}

	private NetworkBool Invisible
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool IsLocal
	{
		 get { } //Length: 256
	}

	public bool IsMonster
	{
		 get { } //Length: 320
	}

	public bool Jumped
	{
		 get { } //Length: 44
	}

	public bool LetGoHere
	{
		 get { } //Length: 136
	}

	private ushort LevelNow
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public GillaLimp Limp
	{
		 get { } //Length: 8
	}

	private byte LivCam
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private Vector3 LivCamAt
	{
		 get { } //Length: 100
		 set { } //Length: 100
	}

	public byte LivCamSent
	{
		 get { } //Length: 240
	}

	private Quaternion LivCamTurn
	{
		 get { } //Length: 104
		 set { } //Length: 104
	}

	public static NetworkApe Local
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public Vector3 MiddleFromEyes
	{
		 get { } //Length: 716
	}

	private int ModeBroken
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int ModeDoorsBy
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int ModeDoorsVersion
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public string ModerationId
	{
		 get { } //Length: 188
	}

	private int ModeShut
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte Monster
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public MonsterAvatar MonsterBody
	{
		 get { } //Length: 8
	}

	private bool MonsterHere
	{
		 get { } //Length: 512
	}

	private byte MonsterShown
	{
		 get { } //Length: 52
	}

	private byte MonsterSkin
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private string MuteAccount
	{
		 get { } //Length: 200
	}

	public bool MutedByModerators
	{
		 get { } //Length: 8
	}

	public bool MutedHere
	{
		 get { } //Length: 8
	}

	private NetworkString<_32> Nick
	{
		 get { } //Length: 96
		 set { } //Length: 92
	}

	private NetworkBool NoPunches
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public static bool OthersFreezeMonsters
	{
		 get { } //Length: 952
	}

	public PlayerRef Owner
	{
		 get { } //Length: 8
	}

	public Nullable<bool> OwnerOnServer
	{
		 get { } //Length: 424
	}

	public Nullable<bool> OwnNameOnServer
	{
		 get { } //Length: 248
	}

	private short PassLength
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public Verdict PassVerdict
	{
		 get { } //Length: 8
	}

	private NetworkArray<int> PassWords
	{
		 get { } //Length: 204
	}

	public string PhotonUser
	{
		 get { } //Length: 340
	}

	public int PlayerBuild
	{
		 get { } //Length: 240
	}

	public int PlayerId
	{
		 get { } //Length: 8
	}

	public int PlayerLevel
	{
		 get { } //Length: 272
	}

	public string PlayerName
	{
		 get { } //Length: 464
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

	private Vector4 SawArmL
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private Vector4 SawArmR
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private Vector4 SawHead
	{
		 get { } //Length: 96
		 set { } //Length: 96
	}

	private byte Sawn
	{
		 get { } //Length: 240
	}

	private byte SawnParts
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public bool SaysNoToPunches
	{
		 get { } //Length: 252
	}

	private float Size
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public float SizeNow
	{
		 get { } //Length: 376
	}

	private ushort Smashed
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private NetworkArray<Vector4> Splashes
	{
		 get { } //Length: 204
	}

	private int SplashesMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte Title
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int TitleShown
	{
		 get { } //Length: 476
	}

	public int TitleShownNow
	{
		 get { } //Length: 4
	}

	private byte Torn
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private byte TornSaid
	{
		 get { } //Length: 192
	}

	private byte ToyHeld
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private bool Trusted
	{
		 get { } //Length: 208
	}

	private static bool TrustsEveryone
	{
		 get { } //Length: 80
	}

	private string UidKeyed
	{
		 get { } //Length: 184
	}

	public bool Unseen
	{
		 get { } //Length: 312
	}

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

	public string VouchedName
	{
		 get { } //Length: 28
	}

	private float WalkingAt
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	public CosmeticWearer Wearer
	{
		 get { } //Length: 8
	}

	private NetworkArray<Vector4> Wounds
	{
		 get { } //Length: 204
	}

	private int WoundsCleared
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private int WoundsMade
	{
		 get { } //Length: 92
		 set { } //Length: 92
	}

	private static NetworkApe() { }

	public NetworkApe() { }

	private void <Crushed>b__529_0() { }

	internal static bool <NearBody>g__Close|599_0(Transform t, ref <>c__DisplayClass599_0 unnamed_param_1) { }

	internal static bool <NearEnough>g__Close|466_0(Transform t, ref <>c__DisplayClass466_0 unnamed_param_1) { }

	internal static bool <NearEnough>g__Hand|466_1(bool right, ref <>c__DisplayClass466_0 unnamed_param_1) { }

	internal static void <ShowFingers>g__Unpack|769_0(int packed, HandPoser p) { }

	private Transform <ShowLivCam>b__757_0(bool right) { }

	private bool <Spawned>b__401_0(bool right) { }

	private bool <Spawned>b__401_1() { }

	private bool BaseHarm(NetworkApe by) { }

	public static void BiteRipSound(Vector3 at) { }

	private GillaCorpse BodyHere(byte torn, Vector3 velocity, bool quiet) { }

	private bool BodyNotTooSoon(RpcInfo info) { }

	private void BodyNow(byte torn, Vector3 velocity) { }

	private static byte Byte(float v) { }

	public override void CopyBackingFieldsToState(bool unnamed_param_0) { }

	private void CopyLocalRig() { }

	public override void CopyStateToBackingFields() { }

	public static void Crushed(Vector3 at, Vector3 way) { }

	private void Crushed(GoreSection section, Vector3 point, Vector3 way) { }

	private static void CrushGore(Vector3 at, Vector3 way) { }

	private void DeadHere(Vector3 going) { }

	public override void Despawned(NetworkRunner runner, bool hasState) { }

	public static NetworkApe Find(PlayerRef player) { }

	public override void FixedUpdateNetwork() { }

	private Vector3 Fling(ApePart part) { }

	private static void ForgetBudgets() { }

	private static void ForgetProofs() { }

	public static void FreezeMonsters(bool on) { }

	private bool FromOwner(RpcInfo info, Vector3 a, Vector3 b) { }

	private bool FromOwner(RpcInfo info, Vector3 a) { }

	private bool FromOwner(RpcInfo info) { }

	public bool get_AccountBound() { }

	public string get_AccountId() { }

	private NetworkString<_32> get_AuthPlayer() { }

	private NetworkString<_64> get_AuthSession() { }

	private NetworkString<_128> get_AuthSig() { }

	public ApeAvatarDriver get_AvatarDriver() { }

	private byte get_Broken() { }

	public bool get_Busy() { }

	private NetworkBool get_Caught() { }

	private bool get_CaughtHonest() { }

	private NetworkString<_32> get_CloudId() { }

	private byte get_CosBack() { }

	private byte get_CosBody() { }

	private byte get_CosEyes() { }

	private byte get_CosFace() { }

	private byte get_CosHands() { }

	private byte get_CosHead() { }

	private byte get_CosMouth() { }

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

	public int get_DummiesSmashed() { }

	public Vector3 get_EyesFromHolder() { }

	private int get_FingersL() { }

	private int get_FingersR() { }

	private NetworkBool get_FreezesMonsters() { }

	public Color32 get_FurColour() { }

	private int get_FurRgb() { }

	private int get_GameBuild() { }

	private static GillaGoreAssets get_Gore() { }

	private static byte get_GrinnerNumber() { }

	private NetworkBool get_HammerOut() { }

	public bool get_HarmsInBase() { }

	private bool get_HeldByTheirWord() { }

	private byte get_Hits() { }

	private PlayerRef get_Holder() { }

	private Vector3 get_HolderEyes() { }

	public Transform get_HolderHand() { }

	public PlayerRef get_HolderNow() { }

	private NetworkBool get_HolderRight() { }

	private PlayerRef get_HoldsLeft() { }

	private PlayerRef get_HoldsRight() { }

	public bool get_IdentityProven() { }

	private static bool get_InGameMode() { }

	public static bool get_InMonsterLobby() { }

	private NetworkBool get_Invisible() { }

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

	public static NetworkApe get_Local() { }

	public Vector3 get_MiddleFromEyes() { }

	private int get_ModeBroken() { }

	private int get_ModeDoorsBy() { }

	private int get_ModeDoorsVersion() { }

	public string get_ModerationId() { }

	private int get_ModeShut() { }

	private byte get_Monster() { }

	public MonsterAvatar get_MonsterBody() { }

	private bool get_MonsterHere() { }

	private byte get_MonsterShown() { }

	private byte get_MonsterSkin() { }

	private string get_MuteAccount() { }

	public bool get_MutedByModerators() { }

	public bool get_MutedHere() { }

	private NetworkString<_32> get_Nick() { }

	private NetworkBool get_NoPunches() { }

	public static bool get_OthersFreezeMonsters() { }

	public PlayerRef get_Owner() { }

	public Nullable<bool> get_OwnerOnServer() { }

	public Nullable<bool> get_OwnNameOnServer() { }

	private short get_PassLength() { }

	public Verdict get_PassVerdict() { }

	private NetworkArray<int> get_PassWords() { }

	public string get_PhotonUser() { }

	public int get_PlayerBuild() { }

	public int get_PlayerId() { }

	public int get_PlayerLevel() { }

	public string get_PlayerName() { }

	public bool get_ProofFake() { }

	private static bool get_ProofsLookBroken() { }

	public int get_Punches() { }

	private Vector4 get_SawArmL() { }

	private Vector4 get_SawArmR() { }

	private Vector4 get_SawHead() { }

	private byte get_Sawn() { }

	private byte get_SawnParts() { }

	public bool get_SaysNoToPunches() { }

	private float get_Size() { }

	public float get_SizeNow() { }

	private ushort get_Smashed() { }

	private NetworkArray<Vector4> get_Splashes() { }

	private int get_SplashesMade() { }

	private byte get_Title() { }

	private int get_TitleShown() { }

	public int get_TitleShownNow() { }

	private byte get_Torn() { }

	private byte get_TornSaid() { }

	private byte get_ToyHeld() { }

	private bool get_Trusted() { }

	private static bool get_TrustsEveryone() { }

	private string get_UidKeyed() { }

	public bool get_Unseen() { }

	private float get_Voice() { }

	public float get_VoiceLevel() { }

	public AudioSource get_VoiceOut() { }

	public string get_VouchedName() { }

	private float get_WalkingAt() { }

	public CosmeticWearer get_Wearer() { }

	private NetworkArray<Vector4> get_Wounds() { }

	private int get_WoundsCleared() { }

	private int get_WoundsMade() { }

	public Transform HandOf(bool right) { }

	internal bool HarmableBy(PlayerRef from, bool pick = null) { }

	private bool Harms(PlayerRef from, float reach) { }

	private void Healed() { }

	private void HeldWatch(float dt) { }

	private bool Holds(PlayerRef from) { }

	public static bool InBudget(PlayerRef from) { }

	public bool IsBroken(ApePart part) { }

	public bool IsDrawnAs(string monsterName) { }

	private static bool IsPart(byte part) { }

	public bool IsTorn(ApePart part) { }

	private void KeepTornTrue(byte torn) { }

	private static bool KillMove(PlayerRef from, string moveMonster) { }

	private void LateUpdate() { }

	public void LeaveBody() { }

	public void LookAtPassNow() { }

	private static bool LooksLikePlayFabId(string id) { }

	public NameTag MakeNameTag() { }

	private bool MayHandleBody(int corpse) { }

	private bool MayHoldBody(int corpse, int part = null) { }

	private static bool MeshWithin(PlayerRef from) { }

	private byte MonsterAllowed(byte monster) { }

	private Vouch MonsterVouch(string monsterName) { }

	private string NameFrom(string said) { }

	private string NameToShow(string said) { }

	private bool Near(PlayerRef from, float reach, out NetworkApe by) { }

	private bool Near(PlayerRef from, float reach) { }

	private bool NearBody(int corpse, int part = null) { }

	private bool NearEnough(NetworkApe by, float reach) { }

	private bool NoPunchesFrom(PlayerRef from) { }

	private void NoteHolder() { }

	private void OffHere(ApePart part) { }

	private static bool OnBody(byte section, Vector3 point) { }

	private void OnPartTorn(ApePart part, GameObject piece) { }

	private static bool OwnerProven(NetworkApe by) { }

	public static Nullable<bool> OwnerSays(PlayerRef player) { }

	public static Nullable<bool> OwnNameFrom(Nullable<bool> owner, bool moderator) { }

	public static int PackFingers(HandPoser p) { }

	public static void PartOff(Dismemberment tearing, ApePart part, bool sawn, Vector4 plane, Vector3 fling) { }

	private Dismemberment PartsThrownBy() { }

	private void PollPass() { }

	private void PollProof() { }

	private static bool ProofsBound(NetworkRunner runner) { }

	public static bool ProofsBoundHere(NetworkRunner runner) { }

	private void PunchLanded(byte section, Vector3 point) { }

	private static bool Real(Vector3 v) { }

	private static bool Real(Quaternion q) { }

	private static bool Real(float f) { }

	private void Reconcile() { }

	private void Record(GoreSection s, Vector3 point, float radius) { }

	public override void Render() { }

	private bool RigAt(float t, out RigPose at) { }

	public void RPC_AskMonster(byte monster, Vector3 feet, Quaternion facing, RpcInfo info = null) { }

	protected static void RPC_AskMonster@Invoker225704053(in RpcInvokeContext context) { }

	public void RPC_Bitten(RpcInfo info = null) { }

	protected static void RPC_Bitten@Invoker329603227(in RpcInvokeContext context) { }

	public void RPC_BlackHoleOpen(Vector3 at, RpcInfo info = null) { }

	protected static void RPC_BlackHoleOpen@Invoker2067100931(in RpcInvokeContext context) { }

	public void RPC_BlackHoleThrow(Vector3 from, Vector3 velocity, float size, RpcInfo info = null) { }

	protected static void RPC_BlackHoleThrow@Invoker3164731185(in RpcInvokeContext context) { }

	public void RPC_BlownApart(byte torn, Vector3 velocity, byte seed, RpcInfo info = null) { }

	protected static void RPC_BlownApart@Invoker113523396(in RpcInvokeContext context) { }

	public void RPC_Break(byte part, RpcInfo info = null) { }

	protected static void RPC_Break@Invoker2178800641(in RpcInvokeContext context) { }

	public void RPC_BreakGlass(int pane, Vector3 at, Vector3 push, RpcInfo info = null) { }

	protected static void RPC_BreakGlass@Invoker2009087263(in RpcInvokeContext context) { }

	public void RPC_Corpse(byte torn, Vector3 velocity, RpcInfo info = null) { }

	protected static void RPC_Corpse@Invoker432844439(in RpcInvokeContext context) { }

	public void RPC_CrushCorpse(int corpse, byte section, Vector3 point, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_CrushCorpse@Invoker271224648(in RpcInvokeContext context) { }

	public void RPC_Crushed(byte section, Vector3 point, Vector3 way, RpcInfo info = null) { }

	public void RPC_Crushed(Vector3 at, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_Crushed@Invoker4183930993(in RpcInvokeContext context) { }

	protected static void RPC_Crushed@Invoker913215050(in RpcInvokeContext context) { }

	public void RPC_DoorCut(byte torn, byte seed, Vector3 normal, float off, byte door, RpcInfo info = null) { }

	protected static void RPC_DoorCut@Invoker2943449636(in RpcInvokeContext context) { }

	public void RPC_DoorPunch(byte door, byte hit, Vector3 at, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_DoorPunch@Invoker2682537105(in RpcInvokeContext context) { }

	public void RPC_Finished(RpcInfo info = null) { }

	protected static void RPC_Finished@Invoker2798545005(in RpcInvokeContext context) { }

	public void RPC_Grab(PlayerRef holder, NetworkBool rightHand, Vector3 eyesFromHand, RpcInfo info = null) { }

	protected static void RPC_Grab@Invoker873923814(in RpcInvokeContext context) { }

	public void RPC_GroupGo(byte kind, NetworkString<_16> code, RpcInfo info = null) { }

	protected static void RPC_GroupGo@Invoker2065588725(in RpcInvokeContext context) { }

	public void RPC_Hammered(RpcInfo info = null) { }

	protected static void RPC_Hammered@Invoker979552622(in RpcInvokeContext context) { }

	public void RPC_HoldCorpse(int corpse, byte part, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_HoldCorpse@Invoker955573880(in RpcInvokeContext context) { }

	public void RPC_HoldDoor(byte door, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_HoldDoor@Invoker1434383487(in RpcInvokeContext context) { }

	public void RPC_HoldPiece(byte kind, int id, byte part, int path, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_HoldPiece@Invoker207817630(in RpcInvokeContext context) { }

	public void RPC_Kill(RpcInfo info = null) { }

	protected static void RPC_Kill@Invoker901276393(in RpcInvokeContext context) { }

	public void RPC_LetGoCorpse(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	protected static void RPC_LetGoCorpse@Invoker2198320892(in RpcInvokeContext context) { }

	public void RPC_LetGoDoor(byte door, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	protected static void RPC_LetGoDoor@Invoker1151865083(in RpcInvokeContext context) { }

	public void RPC_LetGoPiece(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = null) { }

	protected static void RPC_LetGoPiece@Invoker3057776978(in RpcInvokeContext context) { }

	public void RPC_Moderated(RpcInfo info = null) { }

	protected static void RPC_Moderated@Invoker2526339252(in RpcInvokeContext context) { }

	public void RPC_PickBurst(byte section, Vector3 point, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_PickBurst@Invoker2427106717(in RpcInvokeContext context) { }

	public void RPC_PickStab(byte section, Vector3 point, float radius, byte does, byte how, Vector3 going, RpcInfo info = null) { }

	protected static void RPC_PickStab@Invoker2625096670(in RpcInvokeContext context) { }

	public void RPC_PlaceCorpse(int corpse, byte part, Vector3 at, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_PlaceCorpse@Invoker1054713328(in RpcInvokeContext context) { }

	public void RPC_PlaceDoor(byte door, Vector3 at, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_PlaceDoor@Invoker2781664257(in RpcInvokeContext context) { }

	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = null) { }

	protected static void RPC_Punch@Invoker3329399439(in RpcInvokeContext context) { }

	public void RPC_PunchCorpse(int corpse, byte section, Vector3 point, RpcInfo info = null) { }

	protected static void RPC_PunchCorpse@Invoker3110109832(in RpcInvokeContext context) { }

	public void RPC_PunchDown(byte section, Vector3 point, Vector3 going, RpcInfo info = null) { }

	protected static void RPC_PunchDown@Invoker3379591832(in RpcInvokeContext context) { }

	public void RPC_RecycleCorpse(int corpse, byte part, byte recycler, RpcInfo info = null) { }

	protected static void RPC_RecycleCorpse@Invoker2645108449(in RpcInvokeContext context) { }

	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = null) { }

	protected static void RPC_Release@Invoker1293602194(in RpcInvokeContext context) { }

	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	protected static void RPC_Rip@Invoker2266979699(in RpcInvokeContext context) { }

	public void RPC_RipCorpse(int corpse, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = null) { }

	protected static void RPC_RipCorpse@Invoker3513595786(in RpcInvokeContext context) { }

	private void RPC_SandboxUse(byte what, RpcInfo info = null) { }

	protected static void RPC_SandboxUse@Invoker1282617336(in RpcInvokeContext context) { }

	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = null) { }

	protected static void RPC_SawBite@Invoker4200720257(in RpcInvokeContext context) { }

	public void RPC_SawCorpse(int corpse, byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, NetworkBool through, RpcInfo info = null) { }

	protected static void RPC_SawCorpse@Invoker1289134156(in RpcInvokeContext context) { }

	public void RPC_SawSlice(byte kind, int id, byte part, int path, byte frame, Vector3 point, Vector3 normal, RpcInfo info = null) { }

	protected static void RPC_SawSlice@Invoker4096729179(in RpcInvokeContext context) { }

	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = null) { }

	protected static void RPC_SawThrough@Invoker3620776848(in RpcInvokeContext context) { }

	public void RPC_Shove(Vector3 going, RpcInfo info = null) { }

	protected static void RPC_Shove@Invoker1764216093(in RpcInvokeContext context) { }

	public void RPC_Slam(Vector3 at, Vector3 normal, Vector3 going, RpcInfo info = null) { }

	protected static void RPC_Slam@Invoker2902877805(in RpcInvokeContext context) { }

	public void RPC_SoulYank(PlayerRef target, RpcInfo info = null) { }

	protected static void RPC_SoulYank@Invoker1445121291(in RpcInvokeContext context) { }

	public void RPC_Squished(Vector3 at, Vector3 way, RpcInfo info = null) { }

	protected static void RPC_Squished@Invoker2088896971(in RpcInvokeContext context) { }

	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = null) { }

	protected static void RPC_Stab@Invoker763878695(in RpcInvokeContext context) { }

	public void RPC_Tear(byte part, RpcInfo info = null) { }

	protected static void RPC_Tear@Invoker2247373746(in RpcInvokeContext context) { }

	public void RPC_TearCorpse(int corpse, byte part, NetworkBool right, Quaternion rot, RpcInfo info = null) { }

	protected static void RPC_TearCorpse@Invoker3495895456(in RpcInvokeContext context) { }

	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = null) { }

	protected static void RPC_Wound@Invoker2606995166(in RpcInvokeContext context) { }

	public void SandboxUse(byte what) { }

	public static bool Sane(Vector3 v) { }

	public static bool Sane(Quaternion q) { }

	private static float SaneSize(float s) { }

	public static bool SaneWound(byte section, Vector3 point) { }

	private static void SawBogs(NetworkApe robot) { }

	internal static void SawBogs(PlayerRef from) { }

	private bool SawnAlong(ApePart part, out Along along) { }

	private void SawnDeadHere(Along along) { }

	private void SawnHere() { }

	public static bool SawPlane(Vector4 p, out Along along) { }

	private Vector4 SawPlaneOf(ApePart part) { }

	private void SendPass(byte[] pass) { }

	private void SendSawn(Dismemberment[] copies) { }

	private static int SentFingers(HandPoser p) { }

	private void set_AuthPlayer(NetworkString<_32> value) { }

	private void set_AuthSession(NetworkString<_64> value) { }

	private void set_AuthSig(NetworkString<_128> value) { }

	private void set_Broken(byte value) { }

	private void set_Caught(NetworkBool value) { }

	private void set_CloudId(NetworkString<_32> value) { }

	private void set_CosBack(byte value) { }

	private void set_CosBody(byte value) { }

	private void set_CosEyes(byte value) { }

	private void set_CosFace(byte value) { }

	private void set_CosHands(byte value) { }

	private void set_CosHead(byte value) { }

	private void set_CosMouth(byte value) { }

	private void set_CosSkin(byte value) { }

	private void set_CosToy(byte value) { }

	private void set_Doors(int value) { }

	private void set_DoorsBy(int value) { }

	private void set_DoorsVersion(int value) { }

	private void set_Down(NetworkBool value) { }

	private void set_FingersL(int value) { }

	private void set_FingersR(int value) { }

	private void set_FreezesMonsters(NetworkBool value) { }

	private void set_FurRgb(int value) { }

	private void set_GameBuild(int value) { }

	private void set_HammerOut(NetworkBool value) { }

	private void set_Hits(byte value) { }

	private void set_Holder(PlayerRef value) { }

	private void set_HolderEyes(Vector3 value) { }

	private void set_HolderRight(NetworkBool value) { }

	private void set_HoldsLeft(PlayerRef value) { }

	private void set_HoldsRight(PlayerRef value) { }

	private void set_Invisible(NetworkBool value) { }

	private void set_LevelNow(ushort value) { }

	private void set_LivCam(byte value) { }

	private void set_LivCamAt(Vector3 value) { }

	private void set_LivCamTurn(Quaternion value) { }

	private static void set_Local(NetworkApe value) { }

	private void set_ModeBroken(int value) { }

	private void set_ModeDoorsBy(int value) { }

	private void set_ModeDoorsVersion(int value) { }

	private void set_ModeShut(int value) { }

	private void set_Monster(byte value) { }

	private void set_MonsterSkin(byte value) { }

	private void set_Nick(NetworkString<_32> value) { }

	private void set_NoPunches(NetworkBool value) { }

	private void set_PassLength(short value) { }

	private void set_SawArmL(Vector4 value) { }

	private void set_SawArmR(Vector4 value) { }

	private void set_SawHead(Vector4 value) { }

	private void set_SawnParts(byte value) { }

	private void set_Size(float value) { }

	private void set_Smashed(ushort value) { }

	private void set_SplashesMade(int value) { }

	private void set_Title(byte value) { }

	private void set_Torn(byte value) { }

	private void set_ToyHeld(byte value) { }

	private void set_Voice(float value) { }

	private void set_WalkingAt(float value) { }

	private void set_WoundsCleared(int value) { }

	private void set_WoundsMade(int value) { }

	public static void SetInvisible(bool on) { }

	private bool ShoveInShop(NetworkApe by) { }

	private bool ShoveInSpawnRoom(NetworkApe by) { }

	private static bool Shoves(NetworkApe by) { }

	public void ShowColour(int rgb) { }

	private void ShowDown(float dt) { }

	public void ShowFingers(int left, int right) { }

	private void ShowLivCam() { }

	private void ShowMonster(byte monster) { }

	private void ShowName() { }

	public void ShowTorn(byte mask) { }

	private void ShowUnseen(bool unseen) { }

	private float SizeAllowed(float s) { }

	private int SkinFor(byte monster) { }

	public static void SmashedOne() { }

	public override void Spawned() { }

	private static bool Spend(Dictionary<PlayerRef, Vector2> budgets, PlayerRef from, float rate, float burst) { }

	private void Splashed() { }

	public static void SplashedYou(Vector4 v) { }

	public static bool StaffTitleHeldBack(int title, bool editor) { }

	private void Start() { }

	private void StepClaims(float dt) { }

	private void TearHere(ApePart part, bool dropped = null) { }

	public static void TearYou(ApePart part) { }

	public static byte TornBit(ApePart part) { }

	public static byte TornMask(Dismemberment d) { }

	private IEnumerator VerifyProof(string player, string session, string sig, string account, string nick, string room) { }

	private bool VoiceTheirs() { }

	public static void WashedYou() { }

	private void WatchJumps() { }

	private static bool WithinBudget(PlayerRef from) { }

	private static void WoundHere(GoreSection s, Vector3 point) { }

	public static void WoundYou(GoreSection s, Vector3 point) { }

}

