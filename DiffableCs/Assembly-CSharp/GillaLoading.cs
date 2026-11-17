//Type is in global namespace

public class GillaLoading : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass239_0
	{
		public GillaLivCamera <>4__this; //Field offset: 0x10
		public LckResult r; //Field offset: 0x18

		public <>c__DisplayClass239_0() { }

		internal void <PhotoSaved>b__0() { }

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

	private const float MinShown = null; //Field offset: 0x0
	private const double Lead = null; //Field offset: 0x0
	private static readonly float[] StepAt; //Field offset: 0x0
	private const float ExitTime = null; //Field offset: 0x0
	private const int FramesBeforeLoad = null; //Field offset: 0x0
	private const float PlaceFor = null; //Field offset: 0x0
	private const float Settle = null; //Field offset: 0x0
	private const float TurnAfter = null; //Field offset: 0x0
	private const float Distance = null; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int SourceSize = null; //Field offset: 0x0
	private static readonly int[] Steps; //Field offset: 0x8
	private static readonly Color32[] Blue; //Field offset: 0x10
	private static readonly Color32[] Milk; //Field offset: 0x18
	private static readonly Color32[] Gold; //Field offset: 0x20
	private static readonly Color32[] Red; //Field offset: 0x28
	private static readonly Color32[] Grey; //Field offset: 0x30
	private static readonly Color32 BarOff; //Field offset: 0x38
	private static readonly Color32 Clear; //Field offset: 0x3C
	private static readonly int CellsId; //Field offset: 0x40
	private static readonly int LodId; //Field offset: 0x44
	private static readonly int LevelsId; //Field offset: 0x48
	private static readonly int GainId; //Field offset: 0x4C
	private static readonly int RevealId; //Field offset: 0x50
	private static readonly int GlitchId; //Field offset: 0x54
	private static readonly int BandId; //Field offset: 0x58
	private static readonly int TintId; //Field offset: 0x5C
	private static readonly int MainTexId; //Field offset: 0x60
	private static int lobbyFrames; //Field offset: 0x64
	[Tooltip("The camera (TrackedPose on the headset).")]
	public Transform head; //Field offset: 0x20
	[Tooltip("What's hung in front of you: the picture and the words under it.")]
	public Transform panel; //Field offset: 0x28
	[Tooltip("The head's picture, and the words under it (both Gilla/Dither).")]
	public Renderer picture; //Field offset: 0x30
	[Tooltip("The head's picture, and the words under it (both Gilla/Dither).")]
	public Renderer words; //Field offset: 0x38
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x40
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x48
	[Tooltip("The scene to go on to: the lobby.")]
	public string next; //Field offset: 0x50
	[Tooltip("The intro (Assets/Audio/Gilla_LoadingIntro.mp3), played as the head comes up.")]
	public AudioSource intro; //Field offset: 0x58
	[Tooltip("The terms of service (GillaTerms): on a first launch they come up in the head's place, and the lobby waits till they're accepted.")]
	public GillaTerms terms; //Field offset: 0x60
	private AsyncOperation load; //Field offset: 0x68
	private float started; //Field offset: 0x70
	private float exitAt; //Field offset: 0x74
	private float termsAt; //Field offset: 0x78
	private float shownProgress; //Field offset: 0x7C
	private float yaw; //Field offset: 0x80
	private float height; //Field offset: 0x84
	private bool going; //Field offset: 0x88
	private bool placed; //Field offset: 0x89
	private bool queued; //Field offset: 0x8A
	private double introAt; //Field offset: 0x90
	private Material pictureMat; //Field offset: 0x98
	private Material wordsMat; //Field offset: 0xA0
	private Texture2D tex; //Field offset: 0xA8
	private Color32[] px; //Field offset: 0xB0
	private ScreenFont title; //Field offset: 0xB8
	private ScreenFont text; //Field offset: 0xC0
	private string drawn; //Field offset: 0xC8

	private static GillaLoading() { }

	public GillaLoading() { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Draw(Words w) { }

	private static string Fit(string line) { }

	private static float Hash(float n) { }

	private void LateUpdate() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style) { }

	private static void LobbyFrame() { }

	private static void LobbyIn(Scene scene, LoadSceneMode mode) { }

	private static Material Mat(Renderer r, ref Material own) { }

	private void OnDestroy() { }

	public void Preview(float t, float exitAt, Words w) { }

	private void Show(float t, float exitAt, Words w) { }

	[IteratorStateMachine(typeof(<Start>d__58))]
	private IEnumerator Start() { }

	private void Update() { }

}

