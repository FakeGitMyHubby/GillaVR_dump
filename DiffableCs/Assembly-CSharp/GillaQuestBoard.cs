//Type is in global namespace

[ExecuteAlways]
public class GillaQuestBoard : MonoBehaviour
{
	private const int H = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	public Renderer screen; //Field offset: 0x20
	[Tooltip("The GET keys, one beside each quest, top to bottom.")]
	public PressKey[] claimKeys; //Field offset: 0x28
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x30
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x38
	public AudioClip claimSound; //Field offset: 0x40
	public AudioClip nopeSound; //Field offset: 0x48
	public AudioClip levelUpSound; //Field offset: 0x50
	private Texture2D tex; //Field offset: 0x58
	private Color32[] px; //Field offset: 0x60
	private MaterialPropertyBlock block; //Field offset: 0x68
	private ScreenFont title; //Field offset: 0x70
	private ScreenFont text; //Field offset: 0x78
	private string shown; //Field offset: 0x80
	private float nextRefresh; //Field offset: 0x88
	private float levelUpUntil; //Field offset: 0x8C

	private static GillaQuestBoard() { }

	public GillaQuestBoard() { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static int Measure(ScreenFont font, string s, int scale) { }

	private void OnChanged() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnKey(PressKey key) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	private void Update() { }

}

