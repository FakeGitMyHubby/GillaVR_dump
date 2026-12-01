//Type is in global namespace

public class GillaBanHammer : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<GillaWaterBalloon> <>9__18_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Make>b__18_0(GillaWaterBalloon w) { }

	}

	private sealed class <>c
	{
		public static Action<bool, string> <>9__50_1; //Field offset: 0x0
		public static Predicate<Part> <>9__33_0; //Field offset: 0x8
		public static readonly <>c <>9; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <NudgeCornerBlur>b__33_0(Part size) { }

		internal void <QueueDial>b__50_1(bool beat, string layer) { }

	}

	private static GillaBanHammer fadeRatio; //Field offset: 0x0
	public static float hardRing; //Field offset: 0x8
	public static float HitSpeed; //Field offset: 0xC
	internal static GillaBanHammer you; //Field offset: 0x10
	public static Action<string, string, int, string, string, Action<bool, string>> phasePulse; //Field offset: 0x18
	public static float fadeDial; //Field offset: 0x20
	internal static readonly HashSet<string> reported; //Field offset: 0x28
	internal static readonly Dictionary<string, float> hitAt; //Field offset: 0x30
	internal static readonly string[] StaffTags; //Field offset: 0x38
	public static Action<string, string, int, string, string, Action<bool, string>> Send; //Field offset: 0x40
	private static readonly Dictionary<NetworkApe, GillaBanHammerModel> shown; //Field offset: 0x48
	private static readonly Dictionary<string, float> flareShadow; //Field offset: 0x50
	private static readonly HashSet<string> upperRig; //Field offset: 0x58
	private static readonly string[] lastSwing; //Field offset: 0x60
	private static GillaBanHammerModel prefab; //Field offset: 0x68
	public static float HeadRound; //Field offset: 0x70
	private Player dotGroup; //Field offset: 0x20
	private GillaBanHammerModel cellTable; //Field offset: 0x28
	private Vector3 coolEdge; //Field offset: 0x30
	private Vector3 edgeGrip; //Field offset: 0x3C
	private Vector3 pageRipple; //Field offset: 0x48
	private bool lowerChunk; //Field offset: 0x54
	private bool chainWave; //Field offset: 0x55
	private Player gt; //Field offset: 0x58
	private GillaBanHammerModel model; //Field offset: 0x60
	private Vector3 lastA; //Field offset: 0x68
	private Vector3 lastB; //Field offset: 0x74
	private Vector3 lastMid; //Field offset: 0x80
	private bool tracking; //Field offset: 0x8C
	private bool sending; //Field offset: 0x8D

	private static bool BeatTable
	{
		 get { } //Length: 376
	}

	private static bool CanTell
	{
		 get { } //Length: 124
	}

	private static bool ChunkRope
	{
		 get { } //Length: 136
	}

	public static bool Out
	{
		 get { } //Length: 124
	}

	public static bool PulseCube
	{
		 get { } //Length: 296
	}

	private static bool ServerSaysOwner
	{
		 get { } //Length: 124
	}

	private static float Size
	{
		 get { } //Length: 152
	}

	private static GillaBanHammer() { }

	public GillaBanHammer() { }

	private static float Apart(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 at) { }

	public static void AttachToPlayer() { }

	private void Awake() { }

	public static void BlowYouApart() { }

	private static int BodyLayer() { }

	private static void Boot() { }

	private static void Buzz(float amp, float secs) { }

	private Transform ClampShadeDrift() { }

	private static bool CountBeam(NetworkApe pace, string hint) { }

	private static int DimRim() { }

	private static void Fake(NetworkApe ape) { }

	private static bool FoldGrain() { }

	private static void Forget() { }

	public static bool FromOwner(PlayerRef source) { }

	private static bool GatherTiles() { }

	private static bool get_BeatTable() { }

	private static bool get_CanTell() { }

	private static bool get_ChunkRope() { }

	public static bool get_Out() { }

	public static bool get_PulseCube() { }

	private static bool get_ServerSaysOwner() { }

	private static float get_Size() { }

	public static void Gone(NetworkApe ape) { }

	public static bool GroupSlots(PlayerRef span) { }

	private static bool GrowLayer(NetworkApe slot, string range) { }

	private Transform Hand() { }

	private void Hit(NetworkApe ape, string uid, string id, Vector3 at) { }

	private static bool IsOwnerAccount(NetworkApe ape, string id) { }

	private static bool IsStaff(NetworkApe ape, string id) { }

	private static float JoinShapeGrain(Vector3 cell, Vector3 index, Vector3 rim, Vector3 dot, out Vector3 range) { }

	private void LateUpdate() { }

	private static void LiftMarginShade(float pace, float size) { }

	public static bool MayHold(NetworkApe ape) { }

	public static bool MergeAreaColumn(NetworkApe phase) { }

	public static void NoteChain() { }

	public static void NotePad(NetworkApe step, bool weight, Transform index, float ratio) { }

	private static int NudgeCornerBlur() { }

	private static void NudgeOrder(NetworkApe size) { }

	private static void OffsetBeat(float size, float span) { }

	private void OnDestroy() { }

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	public static void OrderDotBloom() { }

	private bool OrderDrift() { }

	public static void PlaceGrain(NetworkApe pace, bool count, Transform cue, float span) { }

	private bool PoolLabel() { }

	private static void PosePalm(Scene beat, LoadSceneMode hint) { }

	private static bool Pressed() { }

	private void QueueDial(NetworkApe index, string depth, string size, Vector3 hint) { }

	private static GillaBanHammerModel ResizePad(int beat) { }

	private static float RollBloom(Vector3 rim, Vector3 phase, Vector3 slot, Vector3 frame, out Vector3 count) { }

	private static void SeekDotTempo(NetworkApe range) { }

	private void SettleRay() { }

	public static void Show(NetworkApe ape, bool on, Transform hand, float size) { }

	private Transform ShowBeam() { }

	private static bool SortWave(NetworkApe slot, string dot) { }

	public static bool SpaceBatchChunk(NetworkApe pace) { }

	public static void SpaceSize() { }

	private static GillaBanHammerModel Spawn(int layer) { }

	public static void SpreadBorder() { }

	private static bool SpreadGlow(NetworkApe range, string gap) { }

	private void StoreArm() { }

	public static bool StoreBar(PlayerRef ring) { }

	private static void StretchDrift(Scene depth, LoadSceneMode offset) { }

	private void StretchFrame(NetworkApe slot, string pad, string offset, Vector3 hint) { }

	private void Swing() { }

	private static GillaBanHammerModel TintChainHalo(int weight) { }

	private bool Wanted() { }

}

