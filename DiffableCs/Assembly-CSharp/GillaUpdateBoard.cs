//Type is in global namespace

public class GillaUpdateBoard : MonoBehaviour
{
	private static readonly int BaseMap; //Field offset: 0x0
	public Renderer screen; //Field offset: 0x20
	public TextAsset notes; //Field offset: 0x28
	public PressKey upKey; //Field offset: 0x30
	public PressKey downKey; //Field offset: 0x38
	public TextAsset titleFont; //Field offset: 0x40
	public TextAsset textFont; //Field offset: 0x48
	private Texture2D tex; //Field offset: 0x50
	private Color32[] px; //Field offset: 0x58
	private MaterialPropertyBlock block; //Field offset: 0x60
	private ScreenFont title; //Field offset: 0x68
	private ScreenFont text; //Field offset: 0x70
	private string heading; //Field offset: 0x78
	private readonly List<ValueTuple<string, bool>> lines; //Field offset: 0x80
	private int page; //Field offset: 0x88
	private int read; //Field offset: 0x8C

	private int Pages
	{
		 get { } //Length: 108
	}

	private static GillaUpdateBoard() { }

	public GillaUpdateBoard() { }

	private int get_Pages() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey key) { }

	private void Read() { }

	private void Redraw() { }

	public void Refresh() { }

}

