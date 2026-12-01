//Type is in global namespace

public class GillaTerms : MonoBehaviour
{
	private struct <>c__DisplayClass60_0
	{
		public int n; //Field offset: 0x0
		public Vector3 p; //Field offset: 0x4
		public Vector2 r; //Field offset: 0x10
		public GillaTablet <>4__this; //Field offset: 0x18
		public Vector2 f; //Field offset: 0x20
		public float y; //Field offset: 0x28

	}

	private class Hand
	{
		public bool right; //Field offset: 0x10
		public LineRenderer line; //Field offset: 0x18
		public bool tracked; //Field offset: 0x20
		public bool aimed; //Field offset: 0x21
		public bool down; //Field offset: 0x22
		public Vector2 at; //Field offset: 0x24
		public bool dragging; //Field offset: 0x2C
		public float grabY; //Field offset: 0x30
		public float grabScroll; //Field offset: 0x34
		public float grabAt; //Field offset: 0x38
		public float moved; //Field offset: 0x3C
		public float lastY; //Field offset: 0x40
		public float velocity; //Field offset: 0x44
		public int over; //Field offset: 0x48

		public Hand() { }

	}

	private struct Row
	{
		public int y; //Field offset: 0x0
		public int x; //Field offset: 0x4
		public string text; //Field offset: 0x8
		public bool heading; //Field offset: 0x10

	}

	public static Nullable<Vector2> TestStick; //Field offset: 0x0
	public static Nullable<bool> TestButton; //Field offset: 0xC
	public static readonly Nullable<Pose>[] TestAim; //Field offset: 0x10
	public static readonly bool[] TestPress; //Field offset: 0x18
	public static Action TestQuit; //Field offset: 0x20
	private static readonly Color32[] Silver; //Field offset: 0x28
	private static readonly Color32[] Words; //Field offset: 0x30
	private static readonly Color32[] Orange; //Field offset: 0x38
	private static readonly Color32[] Help; //Field offset: 0x40
	private static readonly Color32[] Lime; //Field offset: 0x48
	private static readonly Color32[] Dim; //Field offset: 0x50
	private static readonly Color32[] Ink; //Field offset: 0x58
	private static readonly Color32 Shadow; //Field offset: 0x60
	private static readonly Color32 Frame; //Field offset: 0x64
	private static readonly Color32 Track; //Field offset: 0x68
	private static readonly Color32 Thumb; //Field offset: 0x6C
	private static readonly Color32 Black; //Field offset: 0x70
	private static readonly Color32 ArrowFill; //Field offset: 0x74
	private static readonly Color32 ArrowHeld; //Field offset: 0x78
	private static readonly Color32 ArrowEdge; //Field offset: 0x7C
	private static readonly Color RayColour; //Field offset: 0x80
	private static readonly string[] Arrow; //Field offset: 0x90
	private static readonly int CellsId; //Field offset: 0x98
	private static readonly int LodId; //Field offset: 0x9C
	private static readonly int LevelsId; //Field offset: 0xA0
	private static readonly int GainId; //Field offset: 0xA4
	private static readonly int RevealId; //Field offset: 0xA8
	private static readonly int GlitchId; //Field offset: 0xAC
	private static readonly int BandId; //Field offset: 0xB0
	private static readonly int TintId; //Field offset: 0xB4
	private static readonly int MainTexId; //Field offset: 0xB8
	private static readonly int BaseColorId; //Field offset: 0xBC
	private static readonly List<InputDevice> devices; //Field offset: 0xC0
	private static readonly InputFeatureUsage<bool>[] Usages; //Field offset: 0xC8
	private static readonly string[] Named; //Field offset: 0xD0
	private static readonly string[] PointerNamed; //Field offset: 0xD8
	public Renderer board; //Field offset: 0x20
	public TextAsset terms; //Field offset: 0x28
	public TextAsset titleFont; //Field offset: 0x30
	public TextAsset textFont; //Field offset: 0x38
	public Transform rig; //Field offset: 0x40
	public Material pointerMaterial; //Field offset: 0x48
	private readonly List<Row> rows; //Field offset: 0x50
	private readonly Hand[] hands; //Field offset: 0x58
	private float shownAt; //Field offset: 0x60
	private float acceptedAt; //Field offset: 0x64
	private float quitAt; //Field offset: 0x68
	private float endAt; //Field offset: 0x6C
	private float scroll; //Field offset: 0x70
	private float heldFor; //Field offset: 0x74
	private int heldWay; //Field offset: 0x78
	private float fling; //Field offset: 0x7C
	private bool tapped; //Field offset: 0x80
	private Vector2 tapAt; //Field offset: 0x84
	private int choice; //Field offset: 0x8C
	private bool sideHeld; //Field offset: 0x90
	private readonly RectInt[] buttons; //Field offset: 0x98
	private int maxScroll; //Field offset: 0xA0
	private int bodyH; //Field offset: 0xA4
	private bool atEnd; //Field offset: 0xA8
	private bool held; //Field offset: 0xA9
	private string prompt; //Field offset: 0xB0
	private string drawn; //Field offset: 0xB8
	private Texture2D tex; //Field offset: 0xC0
	private Color32[] px; //Field offset: 0xC8
	private Color32[] basePx; //Field offset: 0xD0
	private Color32[] bodyPx; //Field offset: 0xD8
	private ScreenFont title; //Field offset: 0xE0
	private ScreenFont text; //Field offset: 0xE8
	private Material mat; //Field offset: 0xF0
	private Material madePointer; //Field offset: 0xF8

	public static bool Accepted
	{
		 get { } //Length: 84
	}

	public bool AcceptedHere
	{
		 get { } //Length: 16
	}

	public bool AtEnd
	{
		 get { } //Length: 8
	}

	public int Choice
	{
		 get { } //Length: 8
	}

	public bool Done
	{
		 get { } //Length: 68
	}

	public bool Dragging
	{
		 get { } //Length: 88
	}

	public bool Flicking
	{
		 get { } //Length: 16
	}

	public int Lines
	{
		 get { } //Length: 72
	}

	public int MaxScroll
	{
		 get { } //Length: 8
	}

	public Texture2D Picture
	{
		 get { } //Length: 8
	}

	public string Prompt
	{
		 get { } //Length: 8
	}

	public bool Quitting
	{
		 get { } //Length: 16
	}

	public float Scroll
	{
		 get { } //Length: 8
	}

	public bool Showing
	{
		 get { } //Length: 16
	}

	private static GillaTerms() { }

	public GillaTerms() { }

	private void Accept(float now) { }

	private static bool Aim(bool right, Transform space, out Vector3 from, out Vector3 dir) { }

	public bool Aimed(int hand) { }

	public Vector2 AimedAt(int hand) { }

	private static bool AnyButton(bool pointsLeft, bool pointsRight) { }

	public RectInt Button(int i) { }

	private int ButtonAt(Vector2 at) { }

	private static Color32 C(byte r, byte g, byte b) { }

	private void Compose() { }

	private void DrawButton(int i, bool picked) { }

	private static Color32 G(byte v) { }

	public static bool get_Accepted() { }

	public bool get_AcceptedHere() { }

	public bool get_AtEnd() { }

	public int get_Choice() { }

	public bool get_Done() { }

	public bool get_Dragging() { }

	public bool get_Flicking() { }

	public int get_Lines() { }

	public int get_MaxScroll() { }

	public Texture2D get_Picture() { }

	public string get_Prompt() { }

	public bool get_Quitting() { }

	public float get_Scroll() { }

	public bool get_Showing() { }

	private static float Hash(float n) { }

	private void Lay() { }

	private void Look(float since, float sinceAccepted) { }

	private LineRenderer MakeRay(bool right) { }

	private Material Mat() { }

	private int Measure(string s) { }

	private bool OnBoard(Vector3 from, Vector3 dir, out Vector2 at, out Vector3 point, out bool inside) { }

	private void OnDestroy() { }

	private void Point(float now, float dt) { }

	private static bool PointerDown(bool right) { }

	private Material PointerMaterial() { }

	private static bool PointerPose(bool right, out Vector3 pos, out Quaternion rot) { }

	private bool Points(int i) { }

	private void Press(int which, float now) { }

	private static bool Pressed(XRController c, bool points) { }

	public void Preview(float since, float fraction, bool end) { }

	private static void Put(Color32[] buf, int h, int x, int y, Color32 c) { }

	private void Quit(float now) { }

	public LineRenderer Ray(int hand) { }

	private void Rays(bool on) { }

	public void Show(float after = null) { }

	private Transform Space() { }

	private void Steer(float now) { }

	private static bool Steers(Key k) { }

	private static Vector2 Stronger(Vector2 a, Vector2 b) { }

	private void Update() { }

	private IEnumerable<string> Wrap(string body, int width) { }

}

