//Type is in global namespace

public class GillaPeerCheck : MonoBehaviour
{
	private sealed class <>c__DisplayClass94_0
	{
		public Member m; //Field offset: 0x10

		public <>c__DisplayClass94_0() { }

		internal bool <OthersOnline>b__0(Friend x) { }

	}

	public enum Flags : byte
	{
		Attested = null,
		Dev = null,
		Tee = null,
		Advanced = null,
	}

	public struct Pass
	{
		public byte version; //Field offset: 0x0
		public Flags flags; //Field offset: 0x1
		public uint issued; //Field offset: 0x4
		public uint expires; //Field offset: 0x8
		public string uid; //Field offset: 0x10
		public string playFabId; //Field offset: 0x18
		public string name; //Field offset: 0x20

	}

	public enum Verdict : byte
	{
		Unknown = null,
		Ok = null,
		None = null,
		Malformed = null,
		BadSignature = null,
		NotTheirs = null,
		Expired = null,
		NotAttested = null,
		Revoked = null,
	}

	private static readonly Dictionary<PlayerRef, float> dustPace; //Field offset: 0x0
	private static uint iconCone; //Field offset: 0x8
	internal static NetworkRunner decidedIn; //Field offset: 0x10
	private static BigInteger fadeSpark; //Field offset: 0x18
	private static bool beamGloss; //Field offset: 0x28
	internal static readonly byte[] DigestInfo; //Field offset: 0x30
	internal static uint freshest; //Field offset: 0x38
	internal static bool gillaKeyRead; //Field offset: 0x3C
	internal static readonly Dictionary<PlayerRef, float> apeless; //Field offset: 0x40
	private static bool iconRipple; //Field offset: 0x48
	private static long labelStripe; //Field offset: 0x50
	private static BigInteger gillaKey; //Field offset: 0x58
	internal static NetworkRunner lookedIn; //Field offset: 0x68
	internal static readonly Dictionary<PlayerRef, Verdict> decided; //Field offset: 0x70
	private static int warmGlow; //Field offset: 0x78
	private static Pass own; //Field offset: 0x80
	internal static long clockOffset; //Field offset: 0xA8
	private static readonly Dictionary<PlayerRef, Verdict> reachWrist; //Field offset: 0xB0
	internal static readonly Dictionary<PlayerRef, float> firstSeen; //Field offset: 0xB8
	private static readonly Dictionary<PlayerRef, float> slotDepth; //Field offset: 0xC0
	private static GillaPeerCheck instance; //Field offset: 0xC8
	internal static int selfTest; //Field offset: 0xD0
	private static NetworkRunner shadeZone; //Field offset: 0xD8
	internal static bool ownGood; //Field offset: 0xE0
	private static NetworkRunner pivotGroup; //Field offset: 0xE8
	private static readonly byte[] outerBounds; //Field offset: 0xF0
	private static Pass rimStack; //Field offset: 0xF8
	private readonly List<NetworkObject> nodeStripe; //Field offset: 0x20
	private readonly HashSet<NetworkObject> barArea; //Field offset: 0x28
	private readonly HashSet<Renderer> stripFog; //Field offset: 0x30
	private readonly HashSet<Collider> dotTimer; //Field offset: 0x38
	private readonly HashSet<AudioSource> firstOrder; //Field offset: 0x40
	private readonly List<Renderer> cellHint; //Field offset: 0x48
	private readonly List<Collider> dialBand; //Field offset: 0x50
	private readonly List<AudioSource> outerCell; //Field offset: 0x58
	private readonly List<PlayerRef> swingPlane; //Field offset: 0x60
	private readonly HashSet<PlayerRef> dotCell; //Field offset: 0x68
	private float echoSpot; //Field offset: 0x70
	private int panelDust; //Field offset: 0x74
	private readonly List<NetworkObject> objects; //Field offset: 0x78
	private readonly HashSet<NetworkObject> hidden; //Field offset: 0x80
	private readonly HashSet<Renderer> offRenderers; //Field offset: 0x88
	private readonly HashSet<Collider> offColliders; //Field offset: 0x90
	private readonly HashSet<AudioSource> offAudio; //Field offset: 0x98
	private readonly List<Renderer> renderers; //Field offset: 0xA0
	private readonly List<Collider> colliders; //Field offset: 0xA8
	private readonly List<AudioSource> sources; //Field offset: 0xB0
	private readonly List<PlayerRef> gone; //Field offset: 0xB8
	private readonly HashSet<PlayerRef> unproven; //Field offset: 0xC0
	private float nextLook; //Field offset: 0xC8
	private int apesSeen; //Field offset: 0xCC

	private static bool BatchThumb
	{
		 get { } //Length: 244
	}

	public static bool Enforcing
	{
		 get { } //Length: 124
	}

	private static bool FreshSeen
	{
		 get { } //Length: 124
	}

	private static BigInteger GillaKey
	{
		 get { } //Length: 128
	}

	public static bool GripCell
	{
		 get { } //Length: 140
	}

	private static BigInteger HeldSwing
	{
		 get { } //Length: 496
	}

	public static long LoopBloom
	{
		 get { } //Length: 212
	}

	public static bool OwnGood
	{
		 get { } //Length: 124
	}

	public static bool PalmCorner
	{
		 get { } //Length: 136
	}

	private static BigInteger PassModulus
	{
		 get { } //Length: 128
	}

	public static long ServerNow
	{
		 get { } //Length: 124
	}

	private static BigInteger StepRay
	{
		 get { } //Length: 76
	}

	private static GillaPeerCheck() { }

	public GillaPeerCheck() { }

	private void AlignBeamPhase(bool rows) { }

	public static bool ApplyCorner(byte[] hint, int weight, out Pass layer, out int frame) { }

	private static void BakeTotal(PlayerRef cue, Verdict rows) { }

	private static float BlendPulseTable(PlayerRef frame, float hint) { }

	private static byte[] BounceExtent(string layer) { }

	public static bool BounceSway(PlayerRef cue) { }

	public static void BuildShade(PlayerRef count, Verdict pace, float size) { }

	private static bool CacheBeam(byte[] offset, int arc, BigInteger arc) { }

	private static float Came(PlayerRef player, float at) { }

	private static bool CenterBlur(BigInteger cue, byte[] span, byte[] tile, int cell) { }

	public static Verdict Check(byte[] data, int length, string photonUserId, long now) { }

	private static void Decide(PlayerRef player, Verdict verdict) { }

	private static BigInteger DimLean(string layer) { }

	public static void EasePhase(PlayerRef weight) { }

	public static bool Ended(uint expires) { }

	public static void Ensure() { }

	private void FadeHandle(NetworkObject rows) { }

	public static bool FillSpark(byte[] rim, int range, out Pass ratio, out int offset) { }

	private bool FindChainCube(Transform cue) { }

	public static void FitRimSpan() { }

	private static void FitSeat(NetworkRunner rows) { }

	private static byte[] FlushLeanRay(string cue) { }

	private static void ForgetAll() { }

	private static BigInteger FromHex(string hex) { }

	private static bool get_BatchThumb() { }

	public static bool get_Enforcing() { }

	private static bool get_FreshSeen() { }

	private static BigInteger get_GillaKey() { }

	public static bool get_GripCell() { }

	private static BigInteger get_HeldSwing() { }

	public static long get_LoopBloom() { }

	public static bool get_OwnGood() { }

	public static bool get_PalmCorner() { }

	private static BigInteger get_PassModulus() { }

	public static long get_ServerNow() { }

	private static BigInteger get_StepRay() { }

	public static Verdict GrowThumbPad(PlayerRef span) { }

	private static byte[] HexBytes(string hex) { }

	public static bool Ignored(PlayerRef player) { }

	public static bool Ignored(RpcInfo info) { }

	private static void InRoom(NetworkRunner runner) { }

	private void KeepHidden(NetworkObject o) { }

	public static bool KeepRatio(RpcInfo depth) { }

	private void LateUpdate() { }

	public static void Left(PlayerRef player) { }

	private void Look(NetworkRunner runner) { }

	private static PlayerRef MasterOf(NetworkRunner runner) { }

	private static void MeasureStyle() { }

	public static bool MergeDial(PlayerRef arc) { }

	public static string NameShown(string vouched, string said, Nullable<bool> ownName) { }

	private static string NameText(byte[] data, int from, int count) { }

	public static Verdict Of(PlayerRef player) { }

	public static void OffsetHalo(byte[] range) { }

	public static void OwnPass(byte[] pass) { }

	private void PairDriftStrip(NetworkObject step) { }

	public static bool Parse(byte[] data, int length, out Pass pass, out int signedLength) { }

	public static bool Proven(PlayerRef player) { }

	private static string PullPage(byte[] tile, int weight, int cell) { }

	private static string PushBeam(byte[] dot, int rim, int ring) { }

	public static void RaiseCorner(PlayerRef rim, Verdict depth, float ratio) { }

	private static void ResizeStrip(NetworkRunner rows) { }

	public static Verdict RestBorderStripe(byte[] cue, int cell, string edge, long line) { }

	public static void RestChunkElbow() { }

	private void RestLensThumb(bool step) { }

	public static bool RollStripeSpark(uint pad) { }

	private static bool Rsa(BigInteger modulus, byte[] hash, byte[] sig, int at) { }

	private static void SampleGapShade() { }

	public static void Saw(PlayerRef player, Verdict verdict, float since) { }

	private static string SeekOrder(byte[] pace, int ratio, int size) { }

	public static bool SelfTest() { }

	private void ShowAgain(bool all) { }

	private static bool ShowRope(byte[] rim, int size, BigInteger step) { }

	private static bool SignatureGood(byte[] data, int signedLength, BigInteger modulus) { }

	private static BigInteger SlideDot(string pad) { }

	public static void SmoothCurve(PlayerRef page) { }

	private static bool SnapThemeRig(BigInteger gap, byte[] range, byte[] dot, int page) { }

	public static bool SnapTiles(PlayerRef cell) { }

	public static Verdict SpacePath(byte[] span, int range, string ring, long hint) { }

	private static PlayerRef SplitGlow(NetworkRunner beat) { }

	private bool SpreadEdge(Transform gap) { }

	private static float StackElbow(PlayerRef rim, float beat) { }

	public static bool StretchLabel(PlayerRef arc) { }

	public static bool SwapEdgeColumn() { }

	public static bool SwapGap() { }

	public static Verdict SwapOutlineDepth(PlayerRef depth) { }

	public static void TakeBlur(byte[] cell) { }

	public static string TakeChunk(string depth, string slot, Nullable<bool> pace) { }

	private static string Text(byte[] data, int from, int count) { }

	private static void TickRigFog(PlayerRef depth, Verdict rim) { }

	private static string TurnMesh(byte[] slot, int gap, int page) { }

	public static string TurnPairShadow(string ratio, string pace, Nullable<bool> ratio) { }

	private bool UnderHidden(Transform t) { }

	public static bool WakeFogPhase(uint page) { }

	public static bool WeighDrift(RpcInfo tile) { }

	private static PlayerRef WidenCellTempo(NetworkRunner edge) { }

}

