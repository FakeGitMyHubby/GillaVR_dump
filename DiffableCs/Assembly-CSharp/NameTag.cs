//Type is in global namespace

[DefaultExecutionOrder(90)]
public class NameTag : MonoBehaviour
{
	private const int W = null; //Field offset: 0x0
	private const int H = null; //Field offset: 0x0
	private const int Line = null; //Field offset: 0x0
	private const float TitleEvery = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x0
	private const float OverWorn = null; //Field offset: 0x0
	private static readonly int TagColour; //Field offset: 0x4
	private static readonly int TagLight; //Field offset: 0x8
	private static readonly List<NameTag> live; //Field offset: 0x10
	private static bool nameChanged; //Field offset: 0x18
	[CompilerGenerated]
	private static NameTag <Yours>k__BackingField; //Field offset: 0x20
	private static NetworkBootstrap yoursFor; //Field offset: 0x28
	[Tooltip("The head it floats over.")]
	public Transform head; //Field offset: 0x20
	[Tooltip("How far over the head's middle (m).")]
	public float above; //Field offset: 0x28
	[Tooltip("How wide the tag is (m); its height follows.")]
	public float width; //Field offset: 0x2C
	[Tooltip("What they're wearing: the tag floats over anything on their head that's taller than where it would be (a chef's hat).")]
	public CosmeticWearer wearer; //Field offset: 0x30
	private Texture2D tex; //Field offset: 0x38
	private Color32[] px; //Field offset: 0x40
	private Renderer quad; //Field offset: 0x48
	private MaterialPropertyBlock block; //Field offset: 0x50
	private string shown; //Field offset: 0x58
	private int title; //Field offset: 0x60
	private bool visible; //Field offset: 0x64
	private bool backwards; //Field offset: 0x65
	private bool mine; //Field offset: 0x66
	private GameObject body; //Field offset: 0x68
	private Dismemberment parts; //Field offset: 0x70
	private string nameFor; //Field offset: 0x78
	private float titleAt; //Field offset: 0x80

	public Color32[] Pixels
	{
		 get { } //Length: 8
	}

	public bool Showing
	{
		 get { } //Length: 136
	}

	public string Text
	{
		 get { } //Length: 8
	}

	public int TitleId
	{
		 get { } //Length: 8
	}

	public static NameTag Yours
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static NameTag() { }

	public NameTag() { }

	public static NameTag Create(Transform parent, Transform head, Material material, int layer = null) { }

	private void Draw(string name, int titleId) { }

	private void Edged(string s, int y, Color32 colour, bool edged = null) { }

	private void Face(Vector3 eye, bool mirror) { }

	public static void FaceMirror(Vector3 reflectedEye) { }

	public static void FaceViewer(Vector3 eye) { }

	private void Flip(bool reversed) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public Color32[] get_Pixels() { }

	public bool get_Showing() { }

	public string get_Text() { }

	public int get_TitleId() { }

	[CompilerGenerated]
	public static NameTag get_Yours() { }

	private static CosmeticWearer HatsOn(NetworkBootstrap rig) { }

	private void KeepYours() { }

	private void LateUpdate() { }

	public static void MakeYours() { }

	private static void NameChanged() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private static void set_Yours(NameTag value) { }

	public void SetName(string name) { }

	public void SetTitle(int id) { }

	public void SetVisible(bool show) { }

}

