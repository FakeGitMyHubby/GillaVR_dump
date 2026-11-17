//Type is in global namespace

[ExecuteAlways]
[RequireComponent(typeof(Renderer))]
public class PixelLabel : MonoBehaviour
{
	private static readonly int BaseMap; //Field offset: 0x0
	[TextArea(2, 12)]
	public string text; //Field offset: 0x20
	public int width; //Field offset: 0x28
	public int height; //Field offset: 0x2C
	[Tooltip("Texture pixels per font pixel.")]
	public int scale; //Field offset: 0x30
	public Color32 colour; //Field offset: 0x34
	public Color32 accent; //Field offset: 0x38
	public Color32 background; //Field offset: 0x3C
	[Tooltip("The texture repeats (a band of text round something, ShopScroll sliding it along): else it stops at its edges.")]
	public bool repeat; //Field offset: 0x40
	private Texture2D tex; //Field offset: 0x48
	private MaterialPropertyBlock block; //Field offset: 0x50

	private static PixelLabel() { }

	public PixelLabel() { }

	private static void Kill(Object o) { }

	private void OnDestroy() { }

	private void OnEnable() { }

	public void Redraw() { }

}

