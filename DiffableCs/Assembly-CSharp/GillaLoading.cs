//Type is in global namespace

public class GillaLoading : MonoBehaviour
{
	private struct <>c__DisplayClass83_0
	{
		public string nextDot; //Field offset: 0x0

	}

	private sealed class <PullPathGauge>d__60 : Func<JProperty, string>, T, Func<LabelScopeInfo, LabelScopeInfo>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaLoading <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <PullPathGauge>d__60(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private struct <WaitForPick>d__343 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GillaLivCamera <>4__this; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private ILckCore <c>5__2; //Field offset: 0x30
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40
		private TaskAwaiter<bool> <>u__3; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	public struct Words
	{
		public Verdict verdict; //Field offset: 0x0
		public string status; //Field offset: 0x8
		public string latest; //Field offset: 0x10
		public string message; //Field offset: 0x18
		public string codes; //Field offset: 0x20
		public float progress; //Field offset: 0x28
		public int build; //Field offset: 0x2C

	}

	private static readonly Color32 Clear; //Field offset: 0x0
	internal static readonly int GlitchId; //Field offset: 0x4
	internal static readonly int RevealId; //Field offset: 0x8
	public static readonly string[] ClockSteps; //Field offset: 0x10
	internal static int lobbyFrames; //Field offset: 0x18
	internal static readonly int BandId; //Field offset: 0x1C
	internal static readonly Color32[] Grey; //Field offset: 0x20
	private static readonly Color32[] padBeam; //Field offset: 0x28
	private static readonly Color32[] innerShadow; //Field offset: 0x30
	private static readonly int ringElbow; //Field offset: 0x38
	private static readonly int dustCorner; //Field offset: 0x3C
	private static readonly int batchRim; //Field offset: 0x40
	public static readonly string[] AttestSteps; //Field offset: 0x48
	private static readonly int stepPair; //Field offset: 0x50
	internal static readonly int GainId; //Field offset: 0x54
	public static readonly string[] outerSpot; //Field offset: 0x58
	public static readonly string[] ringPanel; //Field offset: 0x60
	private static readonly Color32 cueBlur; //Field offset: 0x68
	internal static readonly int CellsId; //Field offset: 0x6C
	private static readonly int fadePhase; //Field offset: 0x70
	private static readonly float[] nearSpark; //Field offset: 0x78
	private static readonly int loopCorner; //Field offset: 0x80
	internal static readonly Color32[] Red; //Field offset: 0x88
	public static readonly string[] driftMist; //Field offset: 0x90
	public static readonly string[] OtherHeadsetSteps; //Field offset: 0x98
	private static readonly Color32[] waveSlots; //Field offset: 0xA0
	private static readonly Color32 BarOff; //Field offset: 0xA8
	private static int labelGauge; //Field offset: 0xAC
	internal static readonly int[] Steps; //Field offset: 0xB0
	private static readonly int[] stripRipple; //Field offset: 0xB8
	private static readonly Color32 rowGlow; //Field offset: 0xC0
	public static readonly string[] lampExtent; //Field offset: 0xC8
	public static readonly string[] NotOwnedSteps; //Field offset: 0xD0
	internal static readonly int MainTexId; //Field offset: 0xD8
	internal static readonly Color32[] Blue; //Field offset: 0xE0
	private static readonly Color32[] upperTempo; //Field offset: 0xE8
	internal static readonly int TintId; //Field offset: 0xF0
	internal static readonly float[] StepAt; //Field offset: 0xF8
	internal static readonly Color32[] Milk; //Field offset: 0x100
	private static readonly int pulseExtent; //Field offset: 0x108
	internal static readonly int LodId; //Field offset: 0x10C
	private static readonly Color32[] leanRing; //Field offset: 0x110
	private static readonly int loopBones; //Field offset: 0x118
	internal static readonly Color32[] Gold; //Field offset: 0x120
	private static readonly int pageTotal; //Field offset: 0x128
	internal static readonly int LevelsId; //Field offset: 0x12C
	public Transform head; //Field offset: 0x20
	public Transform panel; //Field offset: 0x28
	public Renderer picture; //Field offset: 0x30
	public Renderer words; //Field offset: 0x38
	public TextAsset titleFont; //Field offset: 0x40
	public TextAsset textFont; //Field offset: 0x48
	public string next; //Field offset: 0x50
	public AudioSource intro; //Field offset: 0x58
	public GillaTerms terms; //Field offset: 0x60
	private AsyncOperation firstRows; //Field offset: 0x68
	private float batchRig; //Field offset: 0x70
	private float innerStyle; //Field offset: 0x74
	private float loopTimer; //Field offset: 0x78
	private float cueGroup; //Field offset: 0x7C
	private float firstPair; //Field offset: 0x80
	private float coolStrip; //Field offset: 0x84
	private float armOutline; //Field offset: 0x88
	private bool going; //Field offset: 0x8C
	private bool lowerCurve; //Field offset: 0x8D
	private bool flareLine; //Field offset: 0x8E
	private double frameBatch; //Field offset: 0x90
	private Material fadeStripe; //Field offset: 0x98
	private Material warmLamp; //Field offset: 0xA0
	private Texture2D farHalo; //Field offset: 0xA8
	private Color32[] hardArm; //Field offset: 0xB0
	private ScreenFont shadeGroup; //Field offset: 0xB8
	private ScreenFont outerStage; //Field offset: 0xC0
	private string gridBlur; //Field offset: 0xC8
	private float cuePalm; //Field offset: 0xD0
	private int ringPivot; //Field offset: 0xD4
	private AsyncOperation load; //Field offset: 0xD8
	private float started; //Field offset: 0xE0
	private float exitAt; //Field offset: 0xE4
	private float termsAt; //Field offset: 0xE8
	private float backAt; //Field offset: 0xEC
	private float shownProgress; //Field offset: 0xF0
	private float yaw; //Field offset: 0xF4
	private float height; //Field offset: 0xF8
	private bool placed; //Field offset: 0xFC
	private bool queued; //Field offset: 0xFD
	private double introAt; //Field offset: 0x100
	private Material pictureMat; //Field offset: 0x108
	private Material wordsMat; //Field offset: 0x110
	private Texture2D tex; //Field offset: 0x118
	private Color32[] px; //Field offset: 0x120
	private ScreenFont title; //Field offset: 0x128
	private ScreenFont text; //Field offset: 0x130
	private string drawn; //Field offset: 0x138
	private float askAgainAt; //Field offset: 0x140
	private int asked; //Field offset: 0x144

	private static GillaLoading() { }

	public GillaLoading() { }

	internal static bool <WidenPadSpark>g__ClampTempo|83_0(char weight, ref <>c__DisplayClass83_0 pace) { }

	private void AlignFog(Words ring) { }

	private void AskLobby() { }

	public static string BakePad() { }

	public static ValueTuple<string, string> BlendIcon(string ring, IReadOnlyList<string> count, string beat) { }

	private static Color32 BuildLens(byte index, byte line, byte weight) { }

	private static Color32 C(byte r, byte g, byte b) { }

	public static string CacheTimer(string range) { }

	public void ClampExtent(float weight, float layer, Words ratio) { }

	private void Draw(Words w) { }

	private static string DrawPulse(string rows) { }

	private static string Fit(string line) { }

	private static void FlipSway() { }

	private static float Hash(float n) { }

	private static Material HideFog(Renderer beat, ref Material weight) { }

	public static string HoldRows() { }

	public static string KeyFailWords(string problem) { }

	public static string KeyWords() { }

	private void LateUpdate() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style) { }

	private static void LobbyFrame() { }

	private static void LobbyIn(Scene scene, LoadSceneMode mode) { }

	private void LowerGap(ScreenFont size, int pad, int ratio, string pace, Style arc) { }

	private static Material Mat(Renderer r, ref Material own) { }

	private static void NoteBlur() { }

	private void OnDestroy() { }

	private IEnumerator OpenMapThenAsk() { }

	private static Material PackHalo(Renderer span, ref Material ratio) { }

	private void PickPage(Words size) { }

	public void PlaceSwing(float dot, float index, Words range) { }

	public void Preview(float t, float exitAt, Words w) { }

	private IEnumerator PullPathGauge() { }

	private static Color32 PushDialStack(byte gap, byte dot, byte beat) { }

	private void Show(float t, float exitAt, Words w) { }

	public static string SkipCellTotal(string offset) { }

	private void SkipReachPulse() { }

	private void SkipStyle(float dot, float arc, Words page) { }

	private static void SnapBadgeRipple(Scene dot, LoadSceneMode line) { }

	public static string[] SnapPanel(string line) { }

	private void SpaceWrist(float layer, float weight, Words edge) { }

	private static string SplitRig(string edge) { }

	private static float StampChainNoise(float tile) { }

	private IEnumerator Start() { }

	public static string[] StepsFor(string status) { }

	private void SwapBand() { }

	public static string[] SweepBuffer(string page) { }

	public static ValueTuple<string, string> TamperedWords(string codes, IReadOnlyList<string> found, string cheatApp) { }

	private static void ThinReach(Scene edge, LoadSceneMode cue) { }

	private IEnumerator TrackMeter() { }

	private static float TrimChainKnob(float gap) { }

	private void Update() { }

	public static ValueTuple<string, string> WidenPadSpark(string phase, IReadOnlyList<string> rows, string ring) { }

	private void WrapRatioMargin(ScreenFont rows, int phase, int cell, string line, Style layer) { }

}

