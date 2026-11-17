//Type is in global namespace

[ExecuteAlways]
public class GillaSplashSpectate : MonoBehaviour
{
	public struct Footprint
	{
		public Vector2 at; //Field offset: 0x0
		public Vector2 half; //Field offset: 0x8
		public float yaw; //Field offset: 0x10
		[Tooltip("0: it never goes away (a pillar, an outlined platform); otherwise its platform's number in the layout, plus 1.")]
		public int which; //Field offset: 0x14

	}

	private static readonly int BaseMap; //Field offset: 0x0
	private const int LH = null; //Field offset: 0x0
	private const int LW = null; //Field offset: 0x0
	private static readonly Color32 Black; //Field offset: 0x4
	private static readonly Color32 Scan; //Field offset: 0x8
	private static readonly Color32 Lit; //Field offset: 0xC
	private static readonly Color32[] HeadText; //Field offset: 0x10
	private static readonly Color32[] DimText; //Field offset: 0x18
	[Tooltip("Where the picture goes (unlit quads: their _BaseMap), and the strips over them.")]
	public Renderer[] screens; //Field offset: 0x20
	public Renderer[] labels; //Field offset: 0x28
	[Tooltip("The place (SplashMap): the course runs up its +Z, so the furthest along is the furthest up it.")]
	public Transform place; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), the rest's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x38
	[Tooltip("Assets/Gilla/Fonts: the titles' (PixelOperatorHB8), the rest's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x40
	public int width; //Field offset: 0x48
	public int height; //Field offset: 0x4C
	public float fps; //Field offset: 0x50
	[Tooltip("Only drawn while you're this close to a screen (m).")]
	public float range; //Field offset: 0x54
	public float fov; //Field offset: 0x58
	[Tooltip("Seconds it stays on one racer before it may go to another.")]
	public float hold; //Field offset: 0x5C
	private Camera cam; //Field offset: 0x60
	private RenderTexture rt; //Field offset: 0x68
	private Texture2D standby; //Field offset: 0x70
	private Canvas[] strips; //Field offset: 0x78
	private ScreenFont title; //Field offset: 0x80
	private ScreenFont text; //Field offset: 0x88
	private MaterialPropertyBlock block; //Field offset: 0x90
	private NetworkApe watching; //Field offset: 0x98
	private float next; //Field offset: 0xA0
	private float heldUntil; //Field offset: 0xA4
	private string shown; //Field offset: 0xA8

	private static GillaSplashSpectate() { }

	public GillaSplashSpectate() { }

	[CompilerGenerated]
	internal static bool <Pick>g__Racing|34_0(NetworkApe a, ref <>c__DisplayClass34_0 unnamed_param_1) { }

	private static void Gone(Object o) { }

	private Texture2D NoSignal() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private NetworkApe Pick(GillaSplashGame game) { }

	private void Render(Transform head) { }

	private void Set(Renderer screen, Texture tex) { }

	private void Show(NetworkApe who) { }

	private void Update() { }

	private bool Watched(Transform eye) { }

}

