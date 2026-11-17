//Type is in global namespace

[ExecuteAlways]
public class GillaMonsterCam : MonoBehaviour
{
	private const int LH = null; //Field offset: 0x0
	private const int LW = null; //Field offset: 0x0
	public static bool ShowYours; //Field offset: 0x0
	private static float drawnAt; //Field offset: 0x4
	private static readonly int BaseMap; //Field offset: 0x8
	private static readonly Color32 Black; //Field offset: 0xC
	private static readonly Color32 Scan; //Field offset: 0x10
	private static readonly Color32 Lit; //Field offset: 0x14
	private static readonly Color32[] HeadText; //Field offset: 0x18
	private static readonly Color32[] DimText; //Field offset: 0x20
	[Tooltip("Where the picture goes (an unlit quad: its _BaseMap).")]
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The strip over it (MONSTER CAM, LIVE).")]
	public Renderer label; //Field offset: 0x28
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), the rest's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), the rest's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x38
	public int width; //Field offset: 0x40
	public int height; //Field offset: 0x44
	public float fps; //Field offset: 0x48
	[Tooltip("Only drawn while you're this close to the screen (m).")]
	public float range; //Field offset: 0x4C
	public float fov; //Field offset: 0x50
	private Camera cam; //Field offset: 0x58
	private RenderTexture rt; //Field offset: 0x60
	private Texture2D standby; //Field offset: 0x68
	private Canvas strip; //Field offset: 0x70
	private ScreenFont title; //Field offset: 0x78
	private ScreenFont text; //Field offset: 0x80
	private MaterialPropertyBlock block; //Field offset: 0x88
	private float next; //Field offset: 0x90
	private int shown; //Field offset: 0x94

	public static bool Watched
	{
		 get { } //Length: 124
	}

	private static GillaMonsterCam() { }

	public GillaMonsterCam() { }

	public static bool get_Watched() { }

	private static void Gone(Object o) { }

	private static NetworkApe Hunter(GillaModeRound round) { }

	private Texture2D NoSignal() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void Render(Transform head) { }

	private void Show(bool live) { }

	private void Update() { }

}

