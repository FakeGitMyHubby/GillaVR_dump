//Type is in global namespace

[ExecuteAlways]
public class GillaFanArtBoard : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public int player; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal bool <RPC_Broke>b__0(NetworkApe a) { }

	}

	private const float InsetX = null; //Field offset: 0x0
	public static readonly Color32 Paper; //Field offset: 0x0
	private const int LabelScale = null; //Field offset: 0x0
	public const string Join = null; //Field offset: 0x0
	private const float Border = null; //Field offset: 0x0
	private const float Gap = null; //Field offset: 0x0
	private const float RowGap = null; //Field offset: 0x0
	private const float LabelPx = null; //Field offset: 0x0
	private const float InsetY = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x4
	[Tooltip("The pictures, in the order they're laid out (GillaSetup.FanArt fills it from Assets/Gilla/FanArt).")]
	public Texture2D[] pieces; //Field offset: 0x20
	[Tooltip("Each print's picture, in the same order.")]
	public Renderer[] arts; //Field offset: 0x28
	[Tooltip("What's written on the label plate on the board's foot.")]
	public Renderer label; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: the label plate's (PixelOperatorHB8).")]
	public TextAsset font; //Field offset: 0x38
	private readonly List<Texture2D> made; //Field offset: 0x40
	private MaterialPropertyBlock block; //Field offset: 0x48
	private ScreenFont words; //Field offset: 0x50

	private static GillaFanArtBoard() { }

	public GillaFanArtBoard() { }

	private static void Gone(Object o) { }

	public static float LabelWidth(TextAsset font) { }

	public static Print[] Layout(Vector2[] sizes, Vector2 area) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void Refresh() { }

	private void Show(Renderer r, Texture tex) { }

	private Texture2D Words(Vector3 size, string line, Color32 ground, Color32[] colours) { }

}

