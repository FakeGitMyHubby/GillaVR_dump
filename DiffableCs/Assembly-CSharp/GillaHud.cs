//Type is in global namespace

public class GillaHud : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Message, bool> <>9__70_0; //Field offset: 0x8
		public static Func<Message, bool> <>9__70_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <LetGoOfHunt>b__70_0(Message m) { }

		internal bool <LetGoOfHunt>b__70_1(Message m) { }

	}

	private sealed class <>c__DisplayClass48_0
	{
		public List<Vector3> balls; //Field offset: 0x10
		public Vector3 at; //Field offset: 0x18
		public Quaternion toHand; //Field offset: 0x24
		public Vector3 from; //Field offset: 0x34
		public List<float> sizes; //Field offset: 0x40

		public <>c__DisplayClass48_0() { }

		internal void <ShapeOf>g__Ball|0(Vector3 world, float r) { }

	}

	private struct Clock
	{
		public int key; //Field offset: 0x0
		public int bucket; //Field offset: 0x4
		public bool on; //Field offset: 0x8

	}

	private class Message
	{
		public string top; //Field offset: 0x10
		public string bottom; //Field offset: 0x18
		public Color32[] topColours; //Field offset: 0x20
		public Color32[] bottomColours; //Field offset: 0x28
		public bool hunt; //Field offset: 0x30
		public float lasts; //Field offset: 0x34

		public Message() { }

	}

	private static GillaHud <Instance>k__BackingField; //Field offset: 0x0
	private static readonly Color32[] Gold; //Field offset: 0x8
	private static readonly Color32[] Lime; //Field offset: 0x10
	private static readonly Color32[] Milk; //Field offset: 0x18
	private static readonly Color32[] Red; //Field offset: 0x20
	private static readonly Color32[] Blue; //Field offset: 0x28
	private static readonly Color32[] Grey; //Field offset: 0x30
	private static readonly int BaseMap; //Field offset: 0x38
	private static readonly int Alpha; //Field offset: 0x3C
	public Material material; //Field offset: 0x20
	public TextAsset titleFont; //Field offset: 0x28
	public TextAsset textFont; //Field offset: 0x30
	private readonly Queue<Message> waiting; //Field offset: 0x38
	private Message current; //Field offset: 0x40
	private float shownAt; //Field offset: 0x48
	private Renderer picture; //Field offset: 0x50
	private Texture2D tex; //Field offset: 0x58
	private Color32[] px; //Field offset: 0x60
	private MaterialPropertyBlock block; //Field offset: 0x68
	private ScreenFont title; //Field offset: 0x70
	private ScreenFont text; //Field offset: 0x78
	private bool[] questDone; //Field offset: 0x80
	private float nextQuestLook; //Field offset: 0x88
	private Clock hunt; //Field offset: 0x8C
	private Clock race; //Field offset: 0x98
	private bool following; //Field offset: 0xA4
	private string <Last>k__BackingField; //Field offset: 0xA8
	private Action<string> Said; //Field offset: 0xB0
	private float <Shown>k__BackingField; //Field offset: 0xB8
	private int mimicRound; //Field offset: 0xBC
	private float mimicNext; //Field offset: 0xC0
	private bool mimicWasMonster; //Field offset: 0xC4

	public event Action<string> Said
	{
		 add { } //Length: 176
		 remove { } //Length: 176
	}

	public static GillaHud Instance
	{
		 get { } //Length: 88
		private set { } //Length: 104
	}

	public string Last
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static string MimicBack
	{
		 get { } //Length: 144
	}

	public static string MimicBottom
	{
		 get { } //Length: 144
	}

	public Renderer Picture
	{
		 get { } //Length: 8
	}

	public string Showing
	{
		 get { } //Length: 100
	}

	public float Shown
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static GillaHud() { }

	public GillaHud() { }

	public void add_Said(Action<string> value) { }

	public void Alert(string top, string bottom, float lasts = null) { }

	private bool Attach() { }

	private void Awake() { }

	private static Color32 C(byte r, byte g, byte b) { }

	public void Clear() { }

	private void Draw(Message m) { }

	public static GillaHud get_Instance() { }

	public string get_Last() { }

	public static string get_MimicBack() { }

	public static string get_MimicBottom() { }

	public Renderer get_Picture() { }

	public string get_Showing() { }

	public float get_Shown() { }

	private void LetGoOfHunt() { }

	private void Line(ScreenFont font, int x, int y, string line, Style style) { }

	private void LookAtClocks() { }

	private void LookAtQuests() { }

	private static int Measure(ScreenFont font, string s, int scale) { }

	private void Mimic(GillaModeRound round, bool noTime = null) { }

	private static string Minutes(int seconds) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnGained(int amount, int levelsUp) { }

	public void QuestClaimed(int coins, int xp, int levelsUp) { }

	public void remove_Said(Action<string> value) { }

	private static void set_Instance(GillaHud value) { }

	private void set_Last(string value) { }

	private void set_Shown(float value) { }

	public void Show(string top, string bottom) { }

	private void Show(string top, string bottom, Color32[] topColours, Color32[] bottomColours, bool hunt = null, float lasts = null) { }

	public void TimeLeft(bool isRace, int key, float left, int role = null, bool noTime = null) { }

	private void Update() { }

	private List<string> Wrap(string s, int wide, int most, int scale, out bool cut) { }

}

