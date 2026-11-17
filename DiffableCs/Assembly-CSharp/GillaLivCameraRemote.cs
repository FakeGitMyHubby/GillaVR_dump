//Type is in global namespace

public class GillaLivCameraRemote : MonoBehaviour
{
	private static readonly Dictionary<int, GillaLivCameraRemote> byPlayer; //Field offset: 0x0
	private const int W = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const float FarthestInHand = null; //Field offset: 0x0
	private const float FarthestOut = null; //Field offset: 0x0
	private const int LongestName = null; //Field offset: 0x0
	private static ScreenFont titleFont; //Field offset: 0x8
	private static ScreenFont textFont; //Field offset: 0x10
	private static TextAsset titleFrom; //Field offset: 0x18
	private static TextAsset textFrom; //Field offset: 0x20
	private static readonly int BaseMap; //Field offset: 0x28
	private static readonly int PreviewOn; //Field offset: 0x2C
	private static readonly int BaseColor; //Field offset: 0x30
	private static readonly Color32[] Silver; //Field offset: 0x38
	private static readonly Color32[] Orange; //Field offset: 0x40
	private static readonly Color32[] Lime; //Field offset: 0x48
	private static readonly Color32[] Red; //Field offset: 0x50
	private static readonly Color32 Shadow; //Field offset: 0x58
	private int player; //Field offset: 0x20
	private Func<bool, Transform> handOf; //Field offset: 0x28
	private readonly List<Renderer> looks; //Field offset: 0x30
	private Renderer body; //Field offset: 0x38
	private int screenSlot; //Field offset: 0x40
	private int tallySlot; //Field offset: 0x44
	private byte state; //Field offset: 0x48
	private Vector3 at; //Field offset: 0x4C
	private Quaternion turn; //Field offset: 0x58
	private string whose; //Field offset: 0x68
	private bool shown; //Field offset: 0x70
	private Texture2D page; //Field offset: 0x78
	private Color32[] px; //Field offset: 0x80
	private string pageSays; //Field offset: 0x88
	private MaterialPropertyBlock screenBlock; //Field offset: 0x90
	private MaterialPropertyBlock tallyBlock; //Field offset: 0x98

	public static IReadOnlyCollection<GillaLivCameraRemote> All
	{
		 get { } //Length: 120
	}

	public Texture2D Page
	{
		 get { } //Length: 8
	}

	public string PageSays
	{
		 get { } //Length: 8
	}

	public int Player
	{
		 get { } //Length: 8
	}

	public bool Shown
	{
		 get { } //Length: 8
	}

	public byte State
	{
		 get { } //Length: 8
	}

	private static GillaLivCameraRemote() { }

	public GillaLivCameraRemote() { }

	private static Color32 C(byte r, byte g, byte b) { }

	private static string Clean(string name) { }

	private void CopyLooks(GillaLivCamera source) { }

	public static void Drop(int player) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	private static Color32 G(byte v) { }

	public static IReadOnlyCollection<GillaLivCameraRemote> get_All() { }

	public Texture2D get_Page() { }

	public string get_PageSays() { }

	public int get_Player() { }

	public bool get_Shown() { }

	public byte get_State() { }

	private void Line(ScreenFont font, int y, string text, Style style) { }

	private static float Nonzero(float f) { }

	public static GillaLivCameraRemote Of(int player, Func<bool, Transform> handOf) { }

	public bool On(Transform target, float mm, float degrees, out float offBy, out float turnedBy) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Place() { }

	private static bool Real(Vector3 v) { }

	private static bool Real(Quaternion q) { }

	private void Screen() { }

	public void Set(byte said, Vector3 where, Quaternion how, string name) { }

	private void Show(bool on) { }

	private void Tally() { }

}

