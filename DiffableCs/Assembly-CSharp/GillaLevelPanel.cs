//Type is in global namespace

public class GillaLevelPanel : MonoBehaviour
{
	public static readonly int[] RowTops; //Field offset: 0x0
	public static readonly int[] RowXp; //Field offset: 0x8
	public static bool NoServerForTest; //Field offset: 0x10
	private static readonly int BaseMap; //Field offset: 0x14
	public Renderer screen; //Field offset: 0x20
	public PressKey[] tabKeys; //Field offset: 0x28
	public PressKey[] buyKeys; //Field offset: 0x30
	public GameObject buyGroup; //Field offset: 0x38
	public TextAsset titleFont; //Field offset: 0x40
	public TextAsset textFont; //Field offset: 0x48
	public AudioClip buySound; //Field offset: 0x50
	public AudioClip nopeSound; //Field offset: 0x58
	public AudioClip levelUpSound; //Field offset: 0x60
	public AudioClip tabSound; //Field offset: 0x68
	private Texture2D tex; //Field offset: 0x70
	private Color32[] px; //Field offset: 0x78
	private MaterialPropertyBlock block; //Field offset: 0x80
	private ScreenFont title; //Field offset: 0x88
	private ScreenFont text; //Field offset: 0x90
	private string shown; //Field offset: 0x98
	private string said; //Field offset: 0xA0
	private float sayUntil; //Field offset: 0xA8
	private bool sayBad; //Field offset: 0xAC
	private int tab; //Field offset: 0xB0

	public static int BoltsToNextLevel
	{
		 get { } //Length: 200
	}

	public int Tab
	{
		 get { } //Length: 8
	}

	public static int ToNextLevel
	{
		 get { } //Length: 68
	}

	private static GillaLevelPanel() { }

	public GillaLevelPanel() { }

	private void BoltIcon(int x, int y) { }

	public static int BuyXp(int xp) { }

	private void Fill(int x, int y, int w, int h, Color32 colour) { }

	private static void Fresh() { }

	public static int get_BoltsToNextLevel() { }

	public int get_Tab() { }

	public static int get_ToNextLevel() { }

	private static string Label(string monster) { }

	private void Line(ScreenFont font, int x, int y, string line, Style style, bool centred = null) { }

	private static int Measure(ScreenFont font, string s, int scale) { }

	private void OnBuy(PressKey key) { }

	private void OnChanged() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnTab(PressKey key) { }

	private void Redraw(bool force) { }

	public void Refresh() { }

	public static int RowBolts(int row) { }

	private void ShowKeys() { }

	public void ShowTab(int which) { }

	private void Update() { }

}

