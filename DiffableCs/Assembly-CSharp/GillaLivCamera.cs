//Type is in global namespace

[DefaultExecutionOrder(200)]
public class GillaLivCamera : MonoBehaviour, TKey
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<Row> <>9__87_0; //Field offset: 0x8
		public static Comparison<Friend> <>9__87_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal int <Gather>b__87_0(Row p, Row q) { }

		internal int <Gather>b__87_1(Friend a, Friend b) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass236_0
	{
		public LckResult r; //Field offset: 0x10
		public GillaLivCamera <>4__this; //Field offset: 0x18

		public <>c__DisplayClass236_0() { }

		internal void <Started>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass237_0
	{
		public LckResult r; //Field offset: 0x10
		public GillaLivCamera <>4__this; //Field offset: 0x18

		public <>c__DisplayClass237_0() { }

		internal void <Stopped>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass238_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult<RecordingData> r; //Field offset: 0x18

		public <>c__DisplayClass238_0() { }

		internal void <Saved>b__0() { }

	}

	public enum Mode : int
	{
		Selfie = null,
		FirstPerson = null,
		ThirdPerson = null,
	}

	private const float RecallAhead = null; //Field offset: 0x0
	private const float FollowAfter = null; //Field offset: 0x0
	private const float DockSnap = null; //Field offset: 0x0
	private const float HomeAfter = null; //Field offset: 0x0
	private const float HomeFar = null; //Field offset: 0x0
	private const float WakeNear = null; //Field offset: 0x0
	private const string MonitorName = null; //Field offset: 0x0
	private const int FovStep = null; //Field offset: 0x0
	private const int SmoothMost = null; //Field offset: 0x0
	private const float DistMin = null; //Field offset: 0x0
	private const float DistMax = null; //Field offset: 0x0
	private const float DistStep = null; //Field offset: 0x0
	private const float ThirdHeight = null; //Field offset: 0x0
	public static readonly RectInt Preview; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	private const int FovMin = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	private const float ThirdTurnTime = null; //Field offset: 0x0
	private const float RecallTime = null; //Field offset: 0x0
	private const float LookBack = null; //Field offset: 0x0
	private const float RunningFrom = null; //Field offset: 0x0
	private const float InFrontBefore = null; //Field offset: 0x0
	private const float PokeFastest = null; //Field offset: 0x0
	private const int Trail = null; //Field offset: 0x0
	private const float TapLongest = null; //Field offset: 0x0
	private const float GripOpenUnder = null; //Field offset: 0x0
	private const int FovMax = null; //Field offset: 0x0
	private const float RecallBelow = null; //Field offset: 0x0
	public static readonly RectInt PortraitPreview; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "box"})]
	public static readonly ValueTuple<string, RectInt>[] Buttons; //Field offset: 0x20
	[CompilerGenerated]
	private static GillaLivCamera <Yours>k__BackingField; //Field offset: 0x28
	private static readonly int BaseMap; //Field offset: 0x30
	private static readonly int PreviewTex; //Field offset: 0x34
	private static readonly int PreviewOn; //Field offset: 0x38
	private static readonly int PreviewBox; //Field offset: 0x3C
	private static readonly int BaseColor; //Field offset: 0x40
	private static ILckService service; //Field offset: 0x48
	private static string trouble; //Field offset: 0x50
	private static bool started; //Field offset: 0x58
	private static readonly List<InputDevice> lefts; //Field offset: 0x60
	private static int solidMask; //Field offset: 0x68
	private static int firstPersonLayer; //Field offset: 0x6C
	private static int mirrorOnlyLayer; //Field offset: 0x70
	private static int rigLayer; //Field offset: 0x74
	private static readonly Color32[] Silver; //Field offset: 0x78
	private static readonly Color32[] Milk; //Field offset: 0x80
	private static readonly Color32[] Orange; //Field offset: 0x88
	private static readonly Color32[] Lime; //Field offset: 0x90
	private static readonly Color32[] Grey; //Field offset: 0x98
	private static readonly Color32[] Dim; //Field offset: 0xA0
	private static readonly Color32[] Red; //Field offset: 0xA8
	private static readonly Color32 Shadow; //Field offset: 0xB0
	private static readonly Color32 Clear; //Field offset: 0xB4
	private static readonly Color32 ButtonFill; //Field offset: 0xB8
	private static readonly Color32 ButtonLit; //Field offset: 0xBC
	private static readonly Color32 PickedFill; //Field offset: 0xC0
	private static readonly Color32 RecFill; //Field offset: 0xC4
	private static readonly Color32 Band; //Field offset: 0xC8
	[Tooltip("Its mesh: the screen and the tally lamps are among its materials (screenSlot, tallySlot).")]
	public Renderer body; //Field offset: 0x20
	public int screenSlot; //Field offset: 0x28
	public int tallySlot; //Field offset: 0x2C
	[Tooltip("Where its two lenses are and where each looks (the model's empties), and which way is its up.")]
	public Transform selfieEye; //Field offset: 0x30
	[Tooltip("Where its two lenses are and where each looks (the model's empties), and which way is its up.")]
	public Transform selfieAim; //Field offset: 0x38
	[Tooltip("Where its two lenses are and where each looks (the model's empties), and which way is its up.")]
	public Transform lensEye; //Field offset: 0x40
	[Tooltip("Where its two lenses are and where each looks (the model's empties), and which way is its up.")]
	public Transform lensAim; //Field offset: 0x48
	[Tooltip("Where its two lenses are and where each looks (the model's empties), and which way is its up.")]
	public Transform upMark; //Field offset: 0x50
	[Tooltip("Where it rests in its dock, and how it's turned there (the dock's empties: its front toward SeatAim, its top toward SeatUp). The base desk's: a mode's lobby has its own (GillaLivDock).")]
	public Transform seat; //Field offset: 0x58
	[Tooltip("Where it rests in its dock, and how it's turned there (the dock's empties: its front toward SeatAim, its top toward SeatUp). The base desk's: a mode's lobby has its own (GillaLivDock).")]
	public Transform seatAim; //Field offset: 0x60
	[Tooltip("Where it rests in its dock, and how it's turned there (the dock's empties: its front toward SeatAim, its top toward SeatUp). The base desk's: a mode's lobby has its own (GillaLivDock).")]
	public Transform seatUp; //Field offset: 0x68
	[Tooltip("The touch screen's buttons, by id (Buttons).")]
	public PressKey[] keys; //Field offset: 0x70
	[Tooltip("Assets/Gilla/Fonts: GillaOS's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x78
	[Tooltip("Assets/Gilla/Fonts: GillaOS's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x80
	[Tooltip("The video's sizes on each headset (Assets/Gilla/LIV/GillaLckQuality.asset).")]
	public LckQualityConfig quality; //Field offset: 0x88
	[Tooltip("LIV's own sounds (its package's Art/Audio).")]
	public AudioClip startSound; //Field offset: 0x90
	[Tooltip("LIV's own sounds (its package's Art/Audio).")]
	public AudioClip saveSound; //Field offset: 0x98
	[Tooltip("LIV's own sounds (its package's Art/Audio).")]
	public AudioClip shutterSound; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <MadeKeys>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private string <LastSaved>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private int <PhotosSaved>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private int <VideosSaved>k__BackingField; //Field offset: 0xBC
	[CompilerGenerated]
	private int <PressesRefused>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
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
	private float flyT; //Field offset: 0x1F0
	private bool equipped; //Field offset: 0x1F4
	private bool hidden; //Field offset: 0x1F5
	private bool xWas; //Field offset: 0x1F6
	private bool xSpoilt; //Field offset: 0x1F7
	private bool recNow; //Field offset: 0x1F8
	private float xDownAt; //Field offset: 0x1FC
	private readonly List<Renderer> hiddenLooks; //Field offset: 0x200
	private Camera eyesCam; //Field offset: 0x208
	private UniversalAdditionalCameraData eyesData; //Field offset: 0x210
	private Vector3 thirdOffset; //Field offset: 0x218
	private Renderer[] ownLooks; //Field offset: 0x228
	private Vector3 flyFrom; //Field offset: 0x230
	private Vector3 flyTo; //Field offset: 0x23C
	private Quaternion flyFromTurn; //Field offset: 0x248
	private Quaternion flyToTurn; //Field offset: 0x258
	private int dockedIn; //Field offset: 0x268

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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string LastSaved
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GillaLivLens Lens
	{
		 get { } //Length: 8
	}

	public bool MadeKeys
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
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
		 get { } //Length: 252
	}

	public int Smoothing
	{
		 get { } //Length: 68
	}

	public string Trouble
	{
		 get { } //Length: 88
	}

	public int VideosSaved
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static GillaLivCamera Yours
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static GillaLivCamera() { }

	public GillaLivCamera() { }

	[CompilerGenerated]
	private void <LowStorage>b__240_0() { }

	private void AddMissingKeys() { }

	private void AfterCamera(ScriptableRenderContext context, Camera c) { }

	private bool AllowPress(PressKey key, int hand) { }

	private void Awake() { }

	private void BeforeCamera(ScriptableRenderContext context, Camera c) { }

	private void Button(RectInt box, Color32 fill, bool down) { }

	private static Color32 C(byte r, byte g, byte b) { }

	public void ComeToYou(bool now = null) { }

	public void Dock() { }

	private void DrawCamera(bool live, bool recording, string time, bool blink, string pressed, bool flash) { }

	private void DrawStandby() { }

	public void FingertipsForTest(Transform[] t) { }

	private void Fly() { }

	private void Foot(int i, string name, string value, Color32[] colours, string pressed) { }

	public ValueTuple<byte, Vector3, Quaternion> ForOthers() { }

	[RuntimeInitializeOnLoadMethod(4)]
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

	[CompilerGenerated]
	public string get_LastRefusal() { }

	[CompilerGenerated]
	public string get_LastSaved() { }

	public GillaLivLens get_Lens() { }

	[CompilerGenerated]
	public bool get_MadeKeys() { }

	public bool get_Mic() { }

	public string get_MonitorId() { }

	public string get_Notice() { }

	public Texture2D get_Page() { }

	[CompilerGenerated]
	public int get_PhotosSaved() { }

	public RectInt get_Picture() { }

	public bool get_Portrait() { }

	[CompilerGenerated]
	public int get_PressesRefused() { }

	public RenderTexture get_PreviewTexture() { }

	public string get_QualityName() { }

	public bool get_Recording() { }

	public int get_Smoothing() { }

	public string get_Trouble() { }

	[CompilerGenerated]
	public int get_VideosSaved() { }

	[CompilerGenerated]
	public static GillaLivCamera get_Yours() { }

	public void GoHome() { }

	private void Hide() { }

	private void Hook(bool on) { }

	private static int Index(string id) { }

	private void Later(Action a) { }

	private void LateUpdate() { }

	public float LensFov() { }

	private void LetGo() { }

	private int Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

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

	private void Photo() { }

	private void PhotoSaved(LckResult r) { }

	public void Press(string id) { }

	private static void ReadLeft(out bool x, out float grip) { }

	private void Ready() { }

	private void Record() { }

	private void Redraw() { }

	private bool Refuse(string why) { }

	private void Round(int x, int y, int size) { }

	private void Saved(LckResult<RecordingData> r) { }

	private void Say(string words, Color32[] colours, float seconds) { }

	private ValueTuple<Transform, Transform, Transform> SeatHere() { }

	private string Seconds(TimeSpan t) { }

	private ILckService Service() { }

	[CompilerGenerated]
	private void set_LastRefusal(string value) { }

	[CompilerGenerated]
	private void set_LastSaved(string value) { }

	[CompilerGenerated]
	private void set_MadeKeys(bool value) { }

	[CompilerGenerated]
	private void set_PhotosSaved(int value) { }

	[CompilerGenerated]
	private void set_PressesRefused(int value) { }

	[CompilerGenerated]
	private void set_VideosSaved(int value) { }

	[CompilerGenerated]
	private static void set_Yours(GillaLivCamera value) { }

	private void SetAwake(bool on) { }

	public void SetRenderTexture(RenderTexture renderTexture) { }

	private static string Short(LckResult r, string doing) { }

	private void Show() { }

	private void Showing(bool on) { }

	private static int Solid() { }

	private void Sound(AudioClip clip) { }

	private void Started(LckResult r) { }

	private void Stepper(int i, string value, string pressed) { }

	private void Stopped(LckResult r) { }

	private void Switch(Mode to) { }

	private void Tally(bool recording) { }

	public void TapX() { }

	private void Trace() { }

	private void Update() { }

	private void XInput(bool down, float grip) { }

	public void XInputForTest(bool down, float grip) { }

}

