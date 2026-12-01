//Type is in global namespace

public class GillaToast : MonoBehaviour
{
	private static readonly int BaseMap; //Field offset: 0x0
	private static readonly Color32 Panel; //Field offset: 0x4
	private static readonly Color32 Good; //Field offset: 0x8
	private static readonly Color32 Bad; //Field offset: 0xC
	private static readonly Color32 Line; //Field offset: 0x10
	private static GillaToast here; //Field offset: 0x18
	private static string <LastTitle>k__BackingField; //Field offset: 0x20
	public Material material; //Field offset: 0x20
	public TextAsset titleFont; //Field offset: 0x28
	public TextAsset textFont; //Field offset: 0x30
	private ScreenFont title; //Field offset: 0x38
	private ScreenFont text; //Field offset: 0x40
	private Transform quad; //Field offset: 0x48
	private MeshRenderer shown; //Field offset: 0x50
	private MaterialPropertyBlock block; //Field offset: 0x58
	private Texture2D tex; //Field offset: 0x60
	private Color32[] px; //Field offset: 0x68
	private int hand; //Field offset: 0x70
	private float age; //Field offset: 0x74
	private float wide; //Field offset: 0x78
	private float high; //Field offset: 0x7C
	private Vector3 at; //Field offset: 0x80
	private Vector3 moving; //Field offset: 0x8C

	public static string LastTitle
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static GillaToast() { }

	public GillaToast() { }

	private void Begin(int onHand, string titleLine, string line, bool error) { }

	public static void Bought(int hand, string what, int coins) { }

	private void Draw(string titleLine, string line, bool error) { }

	public static string get_LastTitle() { }

	private static Transform Hand(int h) { }

	private void LateUpdate() { }

	private void MakeQuad() { }

	public static int NearerHand(Vector3 to) { }

	public static void NotEnough(int hand, int coins) { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Place(float dt) { }

	private static void set_LastTitle(string value) { }

	public static void Show(int hand, string title, string line, bool error) { }

	private Vector3 Target() { }

}

