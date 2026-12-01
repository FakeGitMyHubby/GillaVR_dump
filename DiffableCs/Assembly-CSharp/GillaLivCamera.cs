//Type is in global namespace

public class GillaLivCamera : MonoBehaviour, Func<int, ColorSubmissionModeGroup>
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static BaseRenderFunc<PassData, RasterGraphContext> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RecordRenderGraph>b__6_0(PassData p, RasterGraphContext ctx) { }

	}

	private sealed class <>c__DisplayClass270_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult r; //Field offset: 0x18

		public <>c__DisplayClass270_0() { }

		internal void <Started>b__0() { }

	}

	private sealed class <>c__DisplayClass271_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult r; //Field offset: 0x18

		public <>c__DisplayClass271_0() { }

		internal void <Stopped>b__0() { }

	}

	private sealed class <>c__DisplayClass272_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult<RecordingData> r; //Field offset: 0x18

		public <>c__DisplayClass272_0() { }

		internal void <Saved>b__0() { }

	}

	private sealed class <>c__DisplayClass280_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult r; //Field offset: 0x18

		public <>c__DisplayClass280_0() { }

		internal void <PhotoSaved>b__0() { }

	}

	private sealed class <>c__DisplayClass346_0
	{
		public LckResult r; //Field offset: 0x10
		public GillaLivCamera <>4__this; //Field offset: 0x18

		public <>c__DisplayClass346_0() { }

		internal void <StreamStarted>b__0() { }

	}

	private sealed class <>c__DisplayClass350_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult r; //Field offset: 0x18

		public <>c__DisplayClass350_0() { }

		internal void <StreamStopped>b__0() { }

	}

	private sealed class <>c__DisplayClass351_0
	{
		public ApplicationLifecycleEventType e; //Field offset: 0x10
		public GillaLivCamera <>4__this; //Field offset: 0x18

		public <>c__DisplayClass351_0() { }

		internal void <Lifecycle>b__0() { }

	}

	private struct <CheckStream>d__340 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GillaLivCamera <>4__this; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <GoLive>d__345 : Func<int, int>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GillaLivCamera <>4__this; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x30
		private TaskAwaiter <>u__2; //Field offset: 0x38

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <ShowCode>d__341 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GillaLivCamera <>4__this; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private ILckCore <c>5__2; //Field offset: 0x30
		private TaskAwaiter<Result<string>> <>u__1; //Field offset: 0x38
		private TaskAwaiter <>u__2; //Field offset: 0x40
		private TaskAwaiter<bool> <>u__3; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <StreamFailedFrom>d__356 : Func<int, int>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Nullable<CoreError> e; //Field offset: 0x20
		public GillaLivCamera <>4__this; //Field offset: 0x28
		public string message; //Field offset: 0x30
		private float <wait>5__2; //Field offset: 0x38
		private TaskAwaiter<Result<float>> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <Wait>d__339 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<bool> <>t__builder; //Field offset: 0x8
		public int ms; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private TaskAwaiter <>u__1; //Field offset: 0x30

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private struct <WaitForLogin>d__342 : Func<int, Vector4>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public GillaLivCamera <>4__this; //Field offset: 0x20
		public CancellationToken stop; //Field offset: 0x28
		private ILckCore <c>5__2; //Field offset: 0x30
		private float <since>5__3; //Field offset: 0x38
		private int <inside>5__4; //Field offset: 0x3C
		private TaskAwaiter<Result<bool>> <>u__1; //Field offset: 0x40
		private TaskAwaiter <>u__2; //Field offset: 0x48
		private TaskAwaiter<bool> <>u__3; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class LensHud : ScriptableRenderPass
	{
		private sealed class Draw
		{
			public Mesh mesh; //Field offset: 0x10
			public Material material; //Field offset: 0x18
			public Matrix4x4 at; //Field offset: 0x20
			public readonly MaterialPropertyBlock block; //Field offset: 0x60

			public Draw() { }

		}

		private sealed class PassData
		{
			public List<Draw> draws; //Field offset: 0x10
			public int count; //Field offset: 0x18

			public PassData() { }

		}

		private enum State : int
		{
			Bottom = null,
			Ride = null,
			Follow = null,
			Top = null,
			Back = null,
		}

		public static int Drawn; //Field offset: 0x0
		private readonly List<Draw> draws; //Field offset: 0x60
		private int count; //Field offset: 0x68

		public LensHud() { }

		public bool Gather(Transform lens, List<Renderer> from) { }

		public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData) { }

	}

	public enum Mode : int
	{
		Selfie = null,
		FirstPerson = null,
		ThirdPerson = null,
	}

	public enum StreamStep : int
	{
		Off = null,
		Checking = null,
		Code = null,
		Pick = null,
		Ready = null,
		Live = null,
		Trouble = null,
	}

	public static readonly RectInt Preview; //Field offset: 0x0
	public static readonly RectInt PortraitPreview; //Field offset: 0x10
	public static readonly ValueTuple<string, RectInt>[] Buttons; //Field offset: 0x20
	private static GillaLivCamera <Yours>k__BackingField; //Field offset: 0x28
	public static Func<bool> StartForTest; //Field offset: 0x30
	public static Func<bool> StopForTest; //Field offset: 0x38
	public static Nullable<bool> RecordingForTest; //Field offset: 0x40
	public static ILckCore CoreForTest; //Field offset: 0x48
	public static Nullable<bool> LiveForTest; //Field offset: 0x50
	private static readonly int BaseMap; //Field offset: 0x54
	private static readonly int PreviewTex; //Field offset: 0x58
	private static readonly int PreviewOn; //Field offset: 0x5C
	private static readonly int PreviewBox; //Field offset: 0x60
	private static readonly int BaseColor; //Field offset: 0x64
	private static ILckService service; //Field offset: 0x68
	private static string trouble; //Field offset: 0x70
	private static bool started; //Field offset: 0x78
	private static float savingSince; //Field offset: 0x7C
	private static float savingFor; //Field offset: 0x80
	private static float startingSince; //Field offset: 0x84
	private static float recordingSince; //Field offset: 0x88
	private static readonly List<InputDevice> lefts; //Field offset: 0x90
	private static int solidMask; //Field offset: 0x98
	private static int firstPersonLayer; //Field offset: 0x9C
	private static int mirrorOnlyLayer; //Field offset: 0xA0
	private static int rigLayer; //Field offset: 0xA4
	private static readonly Color32[] Silver; //Field offset: 0xA8
	private static readonly Color32[] Milk; //Field offset: 0xB0
	private static readonly Color32[] Orange; //Field offset: 0xB8
	private static readonly Color32[] Lime; //Field offset: 0xC0
	private static readonly Color32[] Grey; //Field offset: 0xC8
	private static readonly Color32[] Dim; //Field offset: 0xD0
	private static readonly Color32[] Red; //Field offset: 0xD8
	private static readonly Color32 Shadow; //Field offset: 0xE0
	private static readonly Color32 Clear; //Field offset: 0xE4
	private static readonly Color32 ButtonFill; //Field offset: 0xE8
	private static readonly Color32 ButtonLit; //Field offset: 0xEC
	private static readonly Color32 PickedFill; //Field offset: 0xF0
	private static readonly Color32 RecFill; //Field offset: 0xF4
	private static readonly Color32 Band; //Field offset: 0xF8
	private static readonly List<Renderer> pinned; //Field offset: 0x100
	public Renderer body; //Field offset: 0x20
	public int screenSlot; //Field offset: 0x28
	public int tallySlot; //Field offset: 0x2C
	public Transform selfieEye; //Field offset: 0x30
	public Transform selfieAim; //Field offset: 0x38
	public Transform lensEye; //Field offset: 0x40
	public Transform lensAim; //Field offset: 0x48
	public Transform upMark; //Field offset: 0x50
	public Transform seat; //Field offset: 0x58
	public Transform seatAim; //Field offset: 0x60
	public Transform seatUp; //Field offset: 0x68
	public PressKey[] keys; //Field offset: 0x70
	public TextAsset titleFont; //Field offset: 0x78
	public TextAsset textFont; //Field offset: 0x80
	public LckQualityConfig quality; //Field offset: 0x88
	public AudioClip startSound; //Field offset: 0x90
	public AudioClip saveSound; //Field offset: 0x98
	public AudioClip shutterSound; //Field offset: 0xA0
	private bool <MadeKeys>k__BackingField; //Field offset: 0xA8
	private string <LastSaved>k__BackingField; //Field offset: 0xB0
	private int <PhotosSaved>k__BackingField; //Field offset: 0xB8
	private int <VideosSaved>k__BackingField; //Field offset: 0xBC
	private int <PressesRefused>k__BackingField; //Field offset: 0xC0
	private string <LastRefusal>k__BackingField; //Field offset: 0xC8
	private GillaItem item; //Field offset: 0xD0
	private GillaLivLens lens; //Field offset: 0xD8
	private bool docked; //Field offset: 0xE0
	private bool awake; //Field offset: 0xE1
	private bool wasHeld; //Field offset: 0xE2
	private bool hooked; //Field offset: 0xE3
	private bool monitorOn; //Field offset: 0xE4
	private bool activeSet; //Field offset: 0xE5
	private bool presetDone; //Field offset: 0xE6
	private bool dirty; //Field offset: 0xE7
	private int startedIn; //Field offset: 0xE8
	private float farSince; //Field offset: 0xEC
	private float noticeUntil; //Field offset: 0xF0
	private float flashUntil; //Field offset: 0xF4
	private float pressedUntil; //Field offset: 0xF8
	private float nextDraw; //Field offset: 0xFC
	private string notice; //Field offset: 0x100
	private string pressedId; //Field offset: 0x108
	private Color32[] noticeColours; //Field offset: 0x110
	private Mode mode; //Field offset: 0x118
	private readonly int[] fov; //Field offset: 0x120
	private readonly int[] smooth; //Field offset: 0x128
	private float distance; //Field offset: 0x130
	private bool selfieBack; //Field offset: 0x134
	private bool thirdFront; //Field offset: 0x135
	private bool mic; //Field offset: 0x136
	private bool portrait; //Field offset: 0x137
	private List<QualityOption> options; //Field offset: 0x138
	private int qualityAt; //Field offset: 0x140
	private Vector3 deviceFront; //Field offset: 0x144
	private Vector3 deviceUp; //Field offset: 0x150
	private Vector3 lensPos; //Field offset: 0x15C
	private Quaternion lensRot; //Field offset: 0x168
	private bool lensPlaced; //Field offset: 0x178
	private RenderTexture seen; //Field offset: 0x180
	private Texture2D tex; //Field offset: 0x188
	private Color32[] px; //Field offset: 0x190
	private string shown; //Field offset: 0x198
	private ScreenFont title; //Field offset: 0x1A0
	private ScreenFont text; //Field offset: 0x1A8
	private MaterialPropertyBlock screenBlock; //Field offset: 0x1B0
	private MaterialPropertyBlock tallyBlock; //Field offset: 0x1B8
	private readonly Queue<Action> later; //Field offset: 0x1C0
	private readonly Vector3[,] tipTrail; //Field offset: 0x1C8
	private readonly float[] trailTime; //Field offset: 0x1D0
	private int trailHead; //Field offset: 0x1D8
	private int trailCount; //Field offset: 0x1DC
	private Transform[] tips; //Field offset: 0x1E0
	private Rigidbody you; //Field offset: 0x1E8
	private Transform[] apeTips; //Field offset: 0x1F0
	private Transform[] monsterTips; //Field offset: 0x1F8
	private bool onMonster; //Field offset: 0x200
	private bool testTips; //Field offset: 0x201
	private float flyT; //Field offset: 0x204
	private bool equipped; //Field offset: 0x208
	private bool hidden; //Field offset: 0x209
	private bool xWas; //Field offset: 0x20A
	private bool xSpoilt; //Field offset: 0x20B
	private bool recNow; //Field offset: 0x20C
	private bool streamNow; //Field offset: 0x20D
	private float xDownAt; //Field offset: 0x210
	private readonly List<Renderer> hiddenLooks; //Field offset: 0x218
	private Camera eyesCam; //Field offset: 0x220
	private UniversalAdditionalCameraData eyesData; //Field offset: 0x228
	private Vector3 thirdOffset; //Field offset: 0x230
	private Renderer[] ownLooks; //Field offset: 0x240
	private Vector3 flyFrom; //Field offset: 0x248
	private Vector3 flyTo; //Field offset: 0x254
	private Quaternion flyFromTurn; //Field offset: 0x260
	private Quaternion flyToTurn; //Field offset: 0x270
	private int dockedIn; //Field offset: 0x280
	private LensHud lensHud; //Field offset: 0x288
	private StreamStep streamStep; //Field offset: 0x290
	private string streamCode; //Field offset: 0x298
	private string streamTrouble; //Field offset: 0x2A0
	private string streamHint; //Field offset: 0x2A8
	private string streamDetail; //Field offset: 0x2B0
	private bool setupWanted; //Field offset: 0x2B8
	private CancellationTokenSource setupStop; //Field offset: 0x2C0
	private ILckCore core; //Field offset: 0x2C8
	private float liveSince; //Field offset: 0x2D0
	private string awayWords; //Field offset: 0x2D8

	public static bool CanRecordHere
	{
		 get { } //Length: 172
	}

	public float Distance
	{
		 get { } //Length: 8
	}

	public bool Docked
	{
		 get { } //Length: 8
	}

	public bool Equipped
	{
		 get { } //Length: 8
	}

	public Mode Filming
	{
		 get { } //Length: 8
	}

	public bool Flipped
	{
		 get { } //Length: 44
	}

	public int Fov
	{
		 get { } //Length: 52
	}

	public bool Hidden
	{
		 get { } //Length: 8
	}

	public bool IsAwake
	{
		 get { } //Length: 8
	}

	public string LastRefusal
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string LastSaved
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public GillaLivLens Lens
	{
		 get { } //Length: 8
	}

	public static int LensHudDrawn
	{
		 get { } //Length: 72
	}

	public bool MadeKeys
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Mic
	{
		 get { } //Length: 8
	}

	public string MonitorId
	{
		 get { } //Length: 64
	}

	public string Notice
	{
		 get { } //Length: 44
	}

	public Texture2D Page
	{
		 get { } //Length: 8
	}

	public int PhotosSaved
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RectInt Picture
	{
		 get { } //Length: 136
	}

	public bool Portrait
	{
		 get { } //Length: 8
	}

	public int PressesRefused
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RenderTexture PreviewTexture
	{
		 get { } //Length: 8
	}

	public string QualityName
	{
		 get { } //Length: 152
	}

	public bool Recording
	{
		 get { } //Length: 320
	}

	public static bool Saving
	{
		 get { } //Length: 164
	}

	public int Smoothing
	{
		 get { } //Length: 68
	}

	public static bool Starting
	{
		 get { } //Length: 168
	}

	public StreamStep Stream
	{
		 get { } //Length: 8
	}

	public string StreamCode
	{
		 get { } //Length: 8
	}

	public string StreamDetail
	{
		 get { } //Length: 8
	}

	public string StreamHint
	{
		 get { } //Length: 8
	}

	public bool Streaming
	{
		 get { } //Length: 320
	}

	public string StreamTrouble
	{
		 get { } //Length: 8
	}

	public string Trouble
	{
		 get { } //Length: 88
	}

	public int VideosSaved
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static GillaLivCamera Yours
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static GillaLivCamera() { }

	public GillaLivCamera() { }

	private void <LowStorage>b__281_0() { }

	private void AddMissingKeys() { }

	private void AfterCamera(ScriptableRenderContext context, Camera c) { }

	private bool AllowPress(PressKey key, int hand) { }

	private void Awake() { }

	private void BeforeCamera(ScriptableRenderContext context, Camera c) { }

	private void Button(RectInt box, Color32 fill, bool down) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private Task CheckStream(CancellationToken stop) { }

	public void ComeToYou(bool now = null) { }

	private ILckCore Core() { }

	public void Dock() { }

	private void DrawCamera(bool live, bool recording, string time, bool blink, string pressed, bool flash) { }

	private void DrawStandby() { }

	private void DrawStreamSteps() { }

	private void Expired() { }

	public static void EyesOnly(Renderer r) { }

	public void FingertipsForTest(Transform[] t) { }

	private void Fly() { }

	private void FollowMonsterTips() { }

	private void Foot(int i, string name, string value, Color32[] colours, string pressed) { }

	public ValueTuple<byte, Vector3, Quaternion> ForOthers() { }

	private CancellationToken Fresh(bool wanted) { }

	private static void Fresh() { }

	private static Color32 G(byte v) { }

	public static bool get_CanRecordHere() { }

	public float get_Distance() { }

	public bool get_Docked() { }

	public bool get_Equipped() { }

	public Mode get_Filming() { }

	public bool get_Flipped() { }

	public int get_Fov() { }

	public bool get_Hidden() { }

	public bool get_IsAwake() { }

	public string get_LastRefusal() { }

	public string get_LastSaved() { }

	public GillaLivLens get_Lens() { }

	public static int get_LensHudDrawn() { }

	public bool get_MadeKeys() { }

	public bool get_Mic() { }

	public string get_MonitorId() { }

	public string get_Notice() { }

	public Texture2D get_Page() { }

	public int get_PhotosSaved() { }

	public RectInt get_Picture() { }

	public bool get_Portrait() { }

	public int get_PressesRefused() { }

	public RenderTexture get_PreviewTexture() { }

	public string get_QualityName() { }

	public bool get_Recording() { }

	public static bool get_Saving() { }

	public int get_Smoothing() { }

	public static bool get_Starting() { }

	public StreamStep get_Stream() { }

	public string get_StreamCode() { }

	public string get_StreamDetail() { }

	public string get_StreamHint() { }

	public bool get_Streaming() { }

	public string get_StreamTrouble() { }

	public string get_Trouble() { }

	public int get_VideosSaved() { }

	public static GillaLivCamera get_Yours() { }

	public void GoHome() { }

	private Task GoLive(CancellationToken stop) { }

	private void Hide() { }

	private void Hook(bool on) { }

	private static int Index(string id) { }

	private void Later(Action a) { }

	private void LateUpdate() { }

	public float LensFov() { }

	private void LetGo() { }

	private void Lifecycle(ApplicationLifecycleEventType e) { }

	private int Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	public static string LivWords(string s) { }

	private void LowStorage(LckResult r) { }

	private bool Meant(int h, PressKey key) { }

	private static Vector2 Middle(string id) { }

	private void NextQuality() { }

	private static bool Ok(LckResult<bool> r) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey key) { }

	private void Orient(bool tall) { }

	private static CameraTrackDescriptor Oriented(CameraTrackDescriptor d, bool tall) { }

	private void Outline(int x, int y, int w, int h, Color32 colour) { }

	private void PauseSetup() { }

	private void Photo() { }

	private void PhotoSaved(LckResult r) { }

	public static void Pin(Renderer r) { }

	public void Press(string id) { }

	private static void ReadLeft(out bool x, out float grip) { }

	private void Ready() { }

	private void Record() { }

	private void Redraw() { }

	private bool Refuse(string why) { }

	private void ResumeSetup() { }

	private void Round(int x, int y, int size) { }

	private void Saved(LckResult<RecordingData> r) { }

	public void SavedForTest(bool ok) { }

	private static void SavingNow() { }

	private void Say(string words, Color32[] colours, float seconds) { }

	private ValueTuple<Transform, Transform, Transform> SeatHere() { }

	private string Seconds(TimeSpan t) { }

	private ILckService Service() { }

	private void set_LastRefusal(string value) { }

	private void set_LastSaved(string value) { }

	private void set_MadeKeys(bool value) { }

	private void set_PhotosSaved(int value) { }

	private void set_PressesRefused(int value) { }

	private void set_VideosSaved(int value) { }

	private static void set_Yours(GillaLivCamera value) { }

	private void SetAwake(bool on) { }

	public void SetRenderTexture(RenderTexture renderTexture) { }

	private void SetUp() { }

	private static string Short(LckResult r, string doing) { }

	private void Show() { }

	private Task ShowCode(CancellationToken stop) { }

	private void Showing(bool on) { }

	private static int Solid() { }

	private void Sound(AudioClip clip) { }

	private void Started(LckResult r) { }

	public void StartedForTest(bool ok) { }

	private void StartFailed(string message) { }

	public static ValueTuple<string, string> StartTrouble(string message) { }

	private void Step(StreamStep to) { }

	private void Stepper(int i, string value, string pressed) { }

	private bool StepsOpen() { }

	private void StopForAway(bool quitting) { }

	private void Stopped(LckResult r) { }

	public void StoppedForTest(bool ok) { }

	private void StopSetup(bool forget = null) { }

	private void StreamFailed(Nullable<CoreError> e, string message, float wait = null) { }

	private Task StreamFailedFrom(Nullable<CoreError> e, string message) { }

	private void StreamPressed() { }

	private void StreamStarted(LckResult r) { }

	private void StreamStopped(LckResult r) { }

	private string StreamTime() { }

	private void Switch(Mode to) { }

	private void Tally(bool recording) { }

	public void TapX() { }

	private void Trace() { }

	public static void Unpin(Renderer r) { }

	private void Update() { }

	private void UseTips(Transform[] t) { }

	private static Task<bool> Wait(int ms, CancellationToken stop) { }

	private Task WaitForLogin(CancellationToken stop) { }

	private Task WaitForPick(CancellationToken stop) { }

	private void WasSaved(bool ok, string where) { }

	private void WasStarted(bool ok, string why) { }

	private void WasStopped(bool ok, string why) { }

	private void XInput(bool down, float grip) { }

	public void XInputForTest(bool down, float grip) { }

}

