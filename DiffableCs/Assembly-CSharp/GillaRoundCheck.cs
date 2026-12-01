//Type is in global namespace

public static class GillaRoundCheck
{
	private sealed class <>c
	{
		public static Func<PlayerRef, int> <>9__50_0; //Field offset: 0x0
		public static Func<KeyValuePair<PlayerRef, byte>, PlayerRef> <>9__58_0; //Field offset: 0x8
		public static Func<int, bool> <>9__79_0; //Field offset: 0x10
		public static Func<int, int> <>9__81_0; //Field offset: 0x18
		public static readonly <>c <>9; //Field offset: 0x20
		public static Func<int, bool> <>9__80_1; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <CurveDialLamp>b__80_1(int rows) { }

		internal int <LayoutSpark>b__50_0(PlayerRef dot) { }

		internal PlayerRef <PushRim>b__58_0(KeyValuePair<PlayerRef, byte> cell) { }

		internal int <RaiseThumb>b__81_0(int gap) { }

		internal bool <ThinGrip>b__79_0(int line) { }

	}

	private sealed class <>c__DisplayClass44_0
	{
		public ulong tileBloom; //Field offset: 0x10

		public <>c__DisplayClass44_0() { }

		internal double <ClampDrift>b__0() { }

	}

	private sealed class <>c__DisplayClass45_0
	{
		public Func<double> lensSlots; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		internal float <HideBand>b__0() { }

	}

	private struct <>c__DisplayClass61_0
	{
		public List<Vector3> verts; //Field offset: 0x0
		public List<Vector3> faces; //Field offset: 0x8
		public List<Vector2> uv; //Field offset: 0x10
		public List<Vector4> opening; //Field offset: 0x18
		public Vector4 open; //Field offset: 0x20
		public List<Vector2> depth; //Field offset: 0x30
		public Along along; //Field offset: 0x38
		public int sign; //Field offset: 0x60
		public int seed; //Field offset: 0x64
		public float visible; //Field offset: 0x68
		public List<Vector3> wayOut; //Field offset: 0x70
		public Vector3 way; //Field offset: 0x78

	}

	private struct <>c__DisplayClass65_0
	{
		public int rooms; //Field offset: 0x0
		public IList<PlayerRef> trailCube; //Field offset: 0x8
		public Func<PlayerRef, bool> armGloss; //Field offset: 0x10
		public int lastWrist; //Field offset: 0x18
		public IList<PlayerRef> rimGloss; //Field offset: 0x20
		public Func<PlayerRef, bool> haloStack; //Field offset: 0x28

	}

	private struct <>c__DisplayClass65_1
	{
		public int nextCube; //Field offset: 0x0

	}

	private sealed class <>c__DisplayClass78_0
	{
		public Watch firstCone; //Field offset: 0x10

		public <>c__DisplayClass78_0() { }

		internal bool <CacheFinger>b__0(PlayerRef phase) { }

	}

	private sealed class <>c__DisplayClass79_0
	{
		public int palmBones; //Field offset: 0x10
		public Watch upperSpan; //Field offset: 0x18

		public <>c__DisplayClass79_0() { }

		internal bool <ThinGrip>b__1(int rim) { }

		internal bool <ThinGrip>b__2(PlayerRef frame) { }

		internal bool <ThinGrip>b__3(PlayerRef pad) { }

	}

	private sealed class <>c__DisplayClass80_0
	{
		public int[] frameColumn; //Field offset: 0x10
		public Watch waveFinger; //Field offset: 0x18

		public <>c__DisplayClass80_0() { }

		internal bool <CurveDialLamp>b__0(int page) { }

		internal bool <CurveDialLamp>b__2(PlayerRef hint) { }

	}

	private sealed class <>c__DisplayClass81_0
	{
		public int[] farReach; //Field offset: 0x10

		public <>c__DisplayClass81_0() { }

		internal bool <RaiseThumb>b__1(int hint) { }

	}

	private sealed class <>c__DisplayClass82_0
	{
		public int haloCycle; //Field offset: 0x10

		public <>c__DisplayClass82_0() { }

		internal bool <PruneTable>b__0(int step) { }

	}

	private sealed class <>c__DisplayClass85_0
	{
		public Watch pivotGlow; //Field offset: 0x10
		public float cellBar; //Field offset: 0x18

		public <>c__DisplayClass85_0() { }

		internal bool <PlaceGloss>b__0(PlayerRef weight) { }

		internal bool <PlaceGloss>b__1(PlayerRef ratio) { }

	}

	public enum DrawVerdict : int
	{
		Match = null,
		Wait = null,
		Rigged = null,
	}

	public struct Heard
	{
		public byte value; //Field offset: 0x0
		public float at; //Field offset: 0x4
		public bool doubt; //Field offset: 0x8

		public Heard(byte value, float at, bool doubt) { }

	}

	private sealed class Kill
	{
		public float at; //Field offset: 0x10
		public int round; //Field offset: 0x14
		public int tick; //Field offset: 0x18
		public string how; //Field offset: 0x20

		public Kill() { }

	}

	public enum KillVerdict : int
	{
		None = null,
		Waiting = null,
		Fine = null,
		Dodged = null,
		Unknown = null,
	}

	public enum TurnsVerdict : int
	{
		Same = null,
		Draw = null,
		Wait = null,
		Rigged = null,
	}

	private sealed class Watch
	{
		public GillaModeRound round; //Field offset: 0x10
		public string room; //Field offset: 0x18
		public int lastRound; //Field offset: 0x20
		public byte lastPhase; //Field offset: 0x24
		public PlayerRef master; //Field offset: 0x25
		public readonly Dictionary<PlayerRef, byte> turns; //Field offset: 0x30
		public readonly Dictionary<PlayerRef, byte> parts; //Field offset: 0x38
		public readonly Dictionary<PlayerRef, float> saidOut; //Field offset: 0x40
		public readonly Dictionary<PlayerRef, float> unheard; //Field offset: 0x48
		public readonly Dictionary<PlayerRef, float> since; //Field offset: 0x50
		public readonly Dictionary<PlayerRef, float> leftOut; //Field offset: 0x58
		public float drawAt; //Field offset: 0x60
		public float winnerAt; //Field offset: 0x64
		public float settleUntil; //Field offset: 0x68
		public byte winner; //Field offset: 0x6C
		public bool caught; //Field offset: 0x6D
		public float turnsOffSince; //Field offset: 0x70
		public int killsRound; //Field offset: 0x74
		public readonly Dictionary<PlayerRef, Kill> kills; //Field offset: 0x78
		public readonly Dictionary<PlayerRef, int> dodges; //Field offset: 0x80
		public readonly Dictionary<PlayerRef, float> killSeenAt; //Field offset: 0x88
		public readonly HashSet<PlayerRef> told; //Field offset: 0x90
		public readonly HashSet<PlayerRef> here; //Field offset: 0x98
		public readonly Dictionary<PlayerRef, float> gone; //Field offset: 0xA0
		public readonly Dictionary<PlayerRef, float> saidOutAny; //Field offset: 0xA8
		public readonly Dictionary<PlayerRef, List<Heard>> mapHeard; //Field offset: 0xB0
		public readonly Dictionary<PlayerRef, List<Heard>> modeHeard; //Field offset: 0xB8
		public bool voteWhole; //Field offset: 0xC0
		public bool pickWhole; //Field offset: 0xC1
		public float turnsUnsureUntil; //Field offset: 0xC4
		public Dictionary<PlayerRef, byte> drawBefore; //Field offset: 0xC8
		public float drawFirst; //Field offset: 0xD0
		public int drawRound; //Field offset: 0xD4
		public float mapAt; //Field offset: 0xD8
		public float modeAt; //Field offset: 0xDC
		public int[] mapOffered; //Field offset: 0xE0
		public Nullable<ValueTuple<int[], int[]>> mapTally; //Field offset: 0xE8
		public Nullable<ValueTuple<int[], int[]>> modeTally; //Field offset: 0x100
		public int modeN; //Field offset: 0x118
		public int modeRound; //Field offset: 0x11C
		public float endSeen; //Field offset: 0x120
		public float winnerUntil; //Field offset: 0x124
		public int endRound; //Field offset: 0x128
		public readonly Dictionary<PlayerRef, byte> endParts; //Field offset: 0x130
		public byte endMode; //Field offset: 0x138
		public byte endStartApes; //Field offset: 0x139
		public byte endStartMonsters; //Field offset: 0x13A
		public PlayerRef endMonster; //Field offset: 0x13B
		public bool endTimeUp; //Field offset: 0x13F

		public Watch() { }

	}

	private static string slotBuffer; //Field offset: 0x0
	private static string <LastCaught>k__BackingField; //Field offset: 0x8
	private static int <DodgesTold>k__BackingField; //Field offset: 0x10
	internal static NetworkRunner namedRunner; //Field offset: 0x18
	private static string <LastDodge>k__BackingField; //Field offset: 0x20
	private static int <Caughts>k__BackingField; //Field offset: 0x28
	private static int <WarmGauge>k__BackingField; //Field offset: 0x2C
	private static NetworkRunner nodeReach; //Field offset: 0x30
	private static Watch farSpark; //Field offset: 0x38
	private static string <CornerPace>k__BackingField; //Field offset: 0x40
	private static Watch w; //Field offset: 0x48
	private static string <CornerCycle>k__BackingField; //Field offset: 0x50
	internal static string namedRoom; //Field offset: 0x58
	private static int <ChainGlow>k__BackingField; //Field offset: 0x60

	public static int Caughts
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static int ChainGlow
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static string CornerCycle
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static string CornerPace
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int DodgesTold
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static string LastCaught
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static string LastDodge
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static int WarmGauge
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	private static GillaRoundCheck() { }

	internal static bool <MergeChain>g__ResizeBadgeStripe|65_1(PlayerRef frame, ref <>c__DisplayClass65_0 weight, ref <>c__DisplayClass65_1 index) { }

	internal static bool <MergeChain>g__SmoothShade|65_0(PlayerRef frame, ref <>c__DisplayClass65_0 layer, ref <>c__DisplayClass65_1 hint) { }

	private static void AimEdge(Watch cell, int range) { }

	public static bool AimTrailMist(int rows, int count, int line, byte slot, bool pace) { }

	public static bool ArrangeLabel(float layer, float ratio) { }

	public static DrawVerdict ArrangeTheme(bool ring, bool frame, float pad) { }

	public static Func<float> AsFloat(Func<double> roll) { }

	public static int Behind(int[] sure, int[] maybe, int chosen, Func<int, bool> eligible) { }

	public static int BlendRange(int arc, Func<double> dot) { }

	public static TurnsVerdict BounceChain(IDictionary<PlayerRef, byte> dot, IEnumerable<KeyValuePair<PlayerRef, byte>> line, bool dot, bool rim, float cue) { }

	private static string BounceSlots(NetworkRunner beat, List<PlayerRef> phase) { }

	private static void CacheFinger(GillaModeRound dot, Watch range, NetworkRunner ratio, byte cue, int offset, float size) { }

	private static bool Caught(GillaModeRound r, string what) { }

	private static void Check(GillaModeRound r, Watch watch, NetworkRunner runner, byte phase, int round, float now) { }

	public static Func<double> ClampDrift(string page, int layer, string weight) { }

	public static bool CouldHaveWon(byte winner, byte mode, int startApes, int startMonsters, PlayerRef monster, IEnumerable<KeyValuePair<PlayerRef, byte>> parts, Func<PlayerRef, bool> inRoom, Func<PlayerRef, bool> outSaid, IList<PlayerRef> roomDoubt, IList<PlayerRef> outDoubt, bool timeUp) { }

	private static void CountBadge(Dictionary<PlayerRef, float> pad, float range, Dictionary<PlayerRef, float> layer) { }

	private static void CountEcho(GillaModeRound frame, Watch pace, NetworkRunner offset, float frame) { }

	private static void CurveDialLamp(GillaModeRound pad, Watch line, float beat) { }

	private static void DimBounds(GillaModeRound pad, Watch hint, float frame) { }

	private static List<PlayerRef> DimGrip(GillaModeRound dot) { }

	private static void Dodged(GillaModeRound r, Watch watch, NetworkRunner runner, PlayerRef p, string how, int n) { }

	public static bool DodgerOut(byte from, byte to, bool killSeen) { }

	private static void Dodges(GillaModeRound r, Watch watch, NetworkRunner runner, float now) { }

	private static bool DrawDrift(Watch dot, PlayerRef frame, float size) { }

	public static bool DrawEchoIcon(IDictionary<PlayerRef, byte> span, IEnumerable<KeyValuePair<PlayerRef, byte>> page) { }

	public static bool DrawLens(byte rows, byte step, bool step) { }

	public static ValueTuple<bool, List<PlayerRef>> DrawLook(IEnumerable<KeyValuePair<PlayerRef, byte>> players, IEnumerable<KeyValuePair<PlayerRef, byte>> before, byte mode, PlayerRef monster, IEnumerable<KeyValuePair<PlayerRef, byte>> turns, string room, int round, Func<PlayerRef, bool> saidOut) { }

	public static bool DrawMatches(List<PlayerRef> picked, IDictionary<PlayerRef, byte> after, IEnumerable<KeyValuePair<PlayerRef, byte>> players, PlayerRef monster, byte mode, IEnumerable<KeyValuePair<PlayerRef, byte>> turns, Func<PlayerRef, bool> saidOut) { }

	public static DrawVerdict DrawVerdictOf(bool matches, bool complete, float since) { }

	private static void EaseSeatLabel(GillaModeRound pad, Watch count, float gap) { }

	private static void EndOuts(Watch watch, IEnumerable<KeyValuePair<PlayerRef, byte>> players) { }

	private static void EndSeen(GillaModeRound r, Watch watch, float now) { }

	public static ValueTuple<List<PlayerRef>, Dictionary<PlayerRef, byte>> Expected(IEnumerable<PlayerRef> everyone, IEnumerable<KeyValuePair<PlayerRef, byte>> turnsBefore, int monsters, Func<double> roll) { }

	private static void FadeFog(GillaModeRound pad, Watch weight, float span) { }

	public static ValueTuple<List<PlayerRef>, Dictionary<PlayerRef, byte>> FillRippleTempo(IEnumerable<PlayerRef> pace, IEnumerable<KeyValuePair<PlayerRef, byte>> count, int rows, Func<double> ring) { }

	public static Func<double> FitBand(string gap, int gap, string page) { }

	public static void FitDepthShadow(PlayerRef edge) { }

	private static void FlushCorner(GillaModeRound count, Watch tile, NetworkRunner index, PlayerRef frame, string phase, int rim) { }

	public static void FoldLeanFrame(GillaModeRound hint, PlayerRef slot, byte range, bool span, bool offset) { }

	private static Watch For(GillaModeRound r) { }

	private static void Forget() { }

	private static void Fresh(Watch watch, int round) { }

	private static float GatherKnobTiles(PlayerRef phase, int edge, NetworkRunner rim) { }

	public static int get_Caughts() { }

	public static int get_ChainGlow() { }

	public static string get_CornerCycle() { }

	public static string get_CornerPace() { }

	public static int get_DodgesTold() { }

	public static string get_LastCaught() { }

	public static string get_LastDodge() { }

	public static int get_WarmGauge() { }

	private static float HeadLive(PlayerRef p, int since, NetworkRunner runner) { }

	private static int HeadTick(NetworkApe ape) { }

	public static Func<float> HideBand(Func<double> tile) { }

	public static void HitYou(PlayerRef by) { }

	public static bool HuntComplete(int players, int startApes, int startMonsters, byte mode, bool monsterIn) { }

	private static List<PlayerRef> Hunters(GillaModeRound r) { }

	private static void HuntStarted(GillaModeRound r, Watch watch, float now) { }

	public static int Index(int count, Func<double> roll) { }

	public static List<PlayerRef> InOrder(IEnumerable<PlayerRef> players) { }

	public static KillVerdict Judge(float killAt, float now, float outAt, bool stillAlive, bool inRoom, float liveFor) { }

	public static void KeepBorder(NetworkApe index, PlayerRef hint, string slot) { }

	private static bool KillVouches(Watch watch, PlayerRef p, float now) { }

	private static void LayoutPulse(Watch cue, IEnumerable<KeyValuePair<PlayerRef, byte>> index) { }

	public static List<PlayerRef> LayoutSpark(IEnumerable<PlayerRef> offset) { }

	public static bool LevelPage(int[] pace, int frame) { }

	private static void LiftArea(GillaModeRound frame, Watch range, float step) { }

	private static float LiftStackHandle(PlayerRef beat, int line, NetworkRunner pad) { }

	private static void LinkShape(Watch page, IEnumerable<KeyValuePair<PlayerRef, byte>> ring) { }

	private static void MapChecks(GillaModeRound r, Watch watch, float now) { }

	private static string MapVerdict(GillaModeRound r, int[] offered, Nullable<ValueTuple<int[], int[]>> votes) { }

	private static bool MeasureFogIcon(Watch layer, PlayerRef offset, float cue) { }

	private static void MeasureTimer(GillaModeRound frame, Watch layer, NetworkRunner line, byte cue, int weight, float rows) { }

	public static bool MergeChain(byte range, byte pad, int pace, int index, PlayerRef index, IEnumerable<KeyValuePair<PlayerRef, byte>> page, Func<PlayerRef, bool> tile, Func<PlayerRef, bool> gap, IList<PlayerRef> range, IList<PlayerRef> hint, bool phase) { }

	public static KillVerdict MergePair(float slot, float ring, float hint, bool tile, bool range, float arc) { }

	private static string MirrorBatch(GillaModeRound hint, int edge, Nullable<ValueTuple<int[], int[]>> slot) { }

	private static string ModeVerdict(GillaModeRound r, int n, Nullable<ValueTuple<int[], int[]>> picks) { }

	private static void MoveArc(Watch ratio, int ratio) { }

	private static void Moved(Watch watch, byte to) { }

	private static string Names(NetworkRunner runner, List<PlayerRef> players) { }

	public static bool NudgeChunk(float tile, float edge) { }

	public static string NudgeGrip(NetworkRunner edge) { }

	public static void Observe(GillaModeRound r) { }

	public static bool OffsetBand(byte edge, byte ratio, int ring, int cue, PlayerRef layer, IEnumerable<KeyValuePair<PlayerRef, byte>> tile, Func<PlayerRef, bool> depth, Func<PlayerRef, bool> pace, IList<PlayerRef> dot, IList<PlayerRef> weight, bool pad) { }

	public static bool OffsetPivot(List<PlayerRef> beat, IDictionary<PlayerRef, byte> count, IEnumerable<KeyValuePair<PlayerRef, byte>> beat, PlayerRef size, byte index, IEnumerable<KeyValuePair<PlayerRef, byte>> beat, Func<PlayerRef, bool> ratio) { }

	private static bool OffsetPulse(Watch cue, PlayerRef ratio, float gap) { }

	private static void Older(Dictionary<PlayerRef, float> heard, float before, Dictionary<PlayerRef, float> also) { }

	public static void OrderArm(GillaModeRound arc) { }

	public static bool OrderNoise(byte rows, byte gap, bool layer) { }

	public static bool OutChange(byte mode, byte from, byte to) { }

	private static bool OutSure(Watch watch, PlayerRef p, float end) { }

	private static Watch PackReach(GillaModeRound step) { }

	public static string PairDrift(NetworkRunner line) { }

	private static List<PlayerRef> PairFingerLamp(GillaModeRound dot) { }

	private static void PairWrist(GillaModeRound index, Watch pad, NetworkRunner offset, float hint) { }

	private static void PickStyle(Watch range, byte frame) { }

	private static bool PlaceGloss(Watch index) { }

	public static void PlaceGrid(PlayerRef line) { }

	public static bool PlacePage(int[] pace, int step) { }

	private static string PoolGrid(NetworkRunner cue, PlayerRef line) { }

	public static DrawVerdict PruneSheen(bool beat, bool phase, float rows) { }

	private static string PruneTable(GillaModeRound tile, int slot, Nullable<ValueTuple<int[], int[]>> step) { }

	public static TurnsVerdict PullBar(IDictionary<PlayerRef, byte> dot, IEnumerable<KeyValuePair<PlayerRef, byte>> pad, bool hint, bool dot, float depth) { }

	public static ValueTuple<bool, List<PlayerRef>> PushRim(IEnumerable<KeyValuePair<PlayerRef, byte>> span, IEnumerable<KeyValuePair<PlayerRef, byte>> layer, byte line, PlayerRef offset, IEnumerable<KeyValuePair<PlayerRef, byte>> depth, string slot, int tile, Func<PlayerRef, bool> page) { }

	private static string QueueDial(NetworkRunner count, PlayerRef beat) { }

	private static string RaiseThumb(GillaModeRound pace, int[] pace, Nullable<ValueTuple<int[], int[]>> index) { }

	private static string RefreshBar(GillaModeRound beat, int[] slot, Nullable<ValueTuple<int[], int[]>> pace) { }

	public static int ResizeOutline(int[] offset, int[] pace, int dot, Func<int, bool> gap) { }

	public static List<PlayerRef> RestChunk(IEnumerable<PlayerRef> page) { }

	public static Func<double> Roll(string room, int round, string what) { }

	public static string RoomOf(NetworkRunner runner) { }

	public static bool SameTurns(IDictionary<PlayerRef, byte> a, IEnumerable<KeyValuePair<PlayerRef, byte>> b) { }

	public static void SawKill(NetworkApe victim, PlayerRef by, string how) { }

	public static void SawOut(GillaModeRound r, PlayerRef who, bool listened) { }

	public static void SawVote(GillaModeRound r, PlayerRef who, byte value, bool mode, bool doubt) { }

	private static void set_Caughts(int value) { }

	private static void set_ChainGlow(int size) { }

	private static void set_CornerCycle(string edge) { }

	private static void set_CornerPace(string offset) { }

	private static void set_DodgesTold(int value) { }

	private static void set_LastCaught(string value) { }

	private static void set_LastDodge(string value) { }

	private static void set_WarmGauge(int offset) { }

	public static int ShowBloom(int rows, Func<double> beat) { }

	public static ValueTuple<bool, List<PlayerRef>> ShowOffset(IEnumerable<KeyValuePair<PlayerRef, byte>> weight, IEnumerable<KeyValuePair<PlayerRef, byte>> dot, byte gap, PlayerRef edge, IEnumerable<KeyValuePair<PlayerRef, byte>> page, string range, int span, Func<PlayerRef, bool> ratio) { }

	private static void SlideBar(GillaModeRound offset, Watch size, NetworkRunner layer, PlayerRef pad, string gap, int edge) { }

	public static void SnapArea(NetworkApe arc, PlayerRef ratio, string weight) { }

	public static bool SortChunk(List<PlayerRef> hint, IDictionary<PlayerRef, byte> slot, IEnumerable<KeyValuePair<PlayerRef, byte>> range, PlayerRef ring, byte ratio, IEnumerable<KeyValuePair<PlayerRef, byte>> edge, Func<PlayerRef, bool> pace) { }

	public static bool SortShape(byte depth, byte rows, byte phase) { }

	public static Func<float> SortTotal(Func<double> gap) { }

	public static void SplitBloom(GillaModeRound size, PlayerRef range, bool weight = null) { }

	public static bool SpreadBand(int weight, int size, int step, byte pace, bool size) { }

	private static void SpreadBatch(Dictionary<PlayerRef, float> pace, float dot, Dictionary<PlayerRef, float> line = null) { }

	public static ValueTuple<int[], int[]> SpreadPage(IEnumerable<KeyValuePair<PlayerRef, List<Heard>>> slot, int hint, float page, Func<int, bool> frame, Func<int, bool> step, Func<PlayerRef, bool> line) { }

	public static ValueTuple<List<PlayerRef>, Dictionary<PlayerRef, byte>> SpreadStrip(IEnumerable<PlayerRef> rows, IEnumerable<KeyValuePair<PlayerRef, byte>> span, int phase, Func<double> depth) { }

	public static void StackExtent(GillaModeRound size) { }

	private static int SwapShape(NetworkApe depth) { }

	private static string SweepPair(NetworkRunner step, List<PlayerRef> page) { }

	private static bool SweepSway(Watch ratio, PlayerRef frame, float ratio) { }

	public static ValueTuple<int[], int[]> Tally(IEnumerable<KeyValuePair<PlayerRef, List<Heard>>> heard, int options, float end, Func<int, bool> takes, Func<int, bool> counts, Func<PlayerRef, bool> here) { }

	private static void ThinGrip(GillaModeRound cell, Watch gap, float page) { }

	public static void ThinPage(GillaModeRound pad, PlayerRef ratio, bool layer) { }

	public static ValueTuple<int[], int[]> TickBadgeStack(IEnumerable<KeyValuePair<PlayerRef, List<Heard>>> index, int span, float line, Func<int, bool> rows, Func<int, bool> ring, Func<PlayerRef, bool> offset) { }

	public static void TintKnob(GillaModeRound line, PlayerRef slot, byte span, bool hint, bool rows = null) { }

	public static bool TintTempoBones(byte pace, byte pad, byte depth) { }

	public static bool Trails(int[] counts, int chosen) { }

	private static bool TrimGroup(Watch ring) { }

	public static int TrimLampPalm(int[] layer, int[] tile, int tile, Func<int, bool> count) { }

	public static TurnsVerdict TurnsChange(IDictionary<PlayerRef, byte> seen, IEnumerable<KeyValuePair<PlayerRef, byte>> now, bool newHunt, bool drawPending, float offFor) { }

	public static bool Vouches(float seenAt, float now) { }

	private static int WakeArcBlur(NetworkApe edge) { }

	private static Watch WakeCornerCube(GillaModeRound cue) { }

	private static void WakeFinger(Watch index, byte cell) { }

	public static KillVerdict WarmSwingMeter(float rim, float size, float offset, bool step, bool pace, float beat) { }

	public static bool WeighCell(IDictionary<PlayerRef, byte> count, IEnumerable<KeyValuePair<PlayerRef, byte>> gap) { }

	private static string Who(NetworkRunner runner, PlayerRef p) { }

	private static bool WinnerFits(Watch watch) { }

}

