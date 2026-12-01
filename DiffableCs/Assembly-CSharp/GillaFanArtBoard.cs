//Type is in global namespace

public class GillaFanArtBoard : MonoBehaviour
{
	private sealed class <>c__DisplayClass22_0
	{
		public Renderer r; //Field offset: 0x10

		public <>c__DisplayClass22_0() { }

		internal bool <Look>b__1(Part p) { }

	}

	public struct Print
	{
		public Rect paper; //Field offset: 0x0
		public Rect art; //Field offset: 0x10
		public Rect credit; //Field offset: 0x20

	}

	private static readonly Color32 Ink; //Field offset: 0x0
	public static readonly Color32 Paper; //Field offset: 0x4
	private static readonly int BaseMap; //Field offset: 0x8
	public Texture2D[] pieces; //Field offset: 0x20
	public Renderer[] arts; //Field offset: 0x28
	public string[] names; //Field offset: 0x30
	public Renderer[] credits; //Field offset: 0x38
	public Renderer label; //Field offset: 0x40
	public TextAsset font; //Field offset: 0x48
	private readonly List<Texture2D> made; //Field offset: 0x50
	private MaterialPropertyBlock block; //Field offset: 0x58
	private ScreenFont words; //Field offset: 0x60

	private static GillaFanArtBoard() { }

	public GillaFanArtBoard() { }

	internal static float <Layout>g__Fit|26_0(int from, int to, ref <>c__DisplayClass26_0 unnamed_param_2) { }

	public static string CreditOf(string fileName) { }

	private static void Gone(Object o) { }

	public static float LabelWidth(TextAsset font) { }

	public static Print[] Layout(Vector2[] sizes, Vector2 area, float caption = null) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void Refresh() { }

	private void Show(Renderer r, Texture tex) { }

	private Texture2D Words(Vector3 size, string line, Color32 ground, Color32[] colours, float perMetre = null, int scale = null, int tall = null) { }

}

