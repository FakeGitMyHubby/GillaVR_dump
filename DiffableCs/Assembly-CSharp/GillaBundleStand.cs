//Type is in global namespace

[ExecuteAlways]
public class GillaBundleStand : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass47_0
	{
		public GillaBundleStand <>4__this; //Field offset: 0x10
		public int with; //Field offset: 0x18
		public string name; //Field offset: 0x20

		public <>c__DisplayClass47_0() { }

		internal void <PressMonster>b__0(Result result) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass48_0
	{
		public GillaAtm <>4__this; //Field offset: 0x10
		public int i; //Field offset: 0x18

		public <>c__DisplayClass48_0() { }

		internal void <Drop>b__0(Result result) { }

	}

	private const float OpenFor = null; //Field offset: 0x0
	private const float ShutFor = null; //Field offset: 0x0
	private const float AskEvery = null; //Field offset: 0x0
	public static readonly RectInt Button; //Field offset: 0x0
	public const int H = null; //Field offset: 0x0
	public const int W = null; //Field offset: 0x0
	private static readonly int BaseMap; //Field offset: 0x10
	private static readonly Color32[] Ink; //Field offset: 0x18
	[Tooltip("The bundle, by its catalog name. Empty: a stand waiting for one (or a monster's).")]
	public string bundleName; //Field offset: 0x20
	[Tooltip("A monster for BE THE MONSTER, by its name in the monster catalog, in place of a bundle (MonsterChoice).")]
	public string monsterName; //Field offset: 0x28
	public Renderer screen; //Field offset: 0x30
	[Tooltip("The button, over the place on the screen where it's drawn.")]
	public PressKey buyKey; //Field offset: 0x38
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset titleFont; //Field offset: 0x40
	[Tooltip("Assets/Gilla/Fonts: the title's (PixelOperatorHB8), and everything else's (GillaLCD).")]
	public TextAsset textFont; //Field offset: 0x48
	public AudioClip buySound; //Field offset: 0x50
	public AudioClip denySound; //Field offset: 0x58
	public AudioClip wearSound; //Field offset: 0x60
	[Tooltip("How near (m) you come for it to open.")]
	public float reach; //Field offset: 0x68
	[Tooltip("How long (s) after paying it says CHECKING, while the server asks Meta.")]
	public float checkingFor; //Field offset: 0x6C
	private Texture2D tex; //Field offset: 0x70
	private Color32[] px; //Field offset: 0x78
	private MaterialPropertyBlock block; //Field offset: 0x80
	private ScreenFont title; //Field offset: 0x88
	private ScreenFont text; //Field offset: 0x90
	private string shown; //Field offset: 0x98
	private float nextAsk; //Field offset: 0xA0
	private float checkingUntil; //Field offset: 0xA4
	private float popT; //Field offset: 0xA8
	private bool near; //Field offset: 0xAC
	private Vector3 fullSize; //Field offset: 0xB0
	[CompilerGenerated]
	private string <LabelShown>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private string <LinesShown>k__BackingField; //Field offset: 0xC8

	private Bundle Bundle
	{
		 get { } //Length: 52
	}

	public string LabelShown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string LinesShown
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GillaBundleStand() { }

	public GillaBundleStand() { }

	private void Begin() { }

	private void Draw(Bundle b, string label, bool down) { }

	private void DrawMonster(string label, bool down) { }

	private static float ElasticOut(float t) { }

	private void End() { }

	private Bundle get_Bundle() { }

	[CompilerGenerated]
	public string get_LabelShown() { }

	[CompilerGenerated]
	public string get_LinesShown() { }

	private void Key(string label, bool down) { }

	private void Line(ScreenFont font, int x, int y, string line, Style style) { }

	private string MonsterLabel() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnPress(PressKey key) { }

	private void Play(AudioClip clip) { }

	private void PressMonster(PressKey key) { }

	[CompilerGenerated]
	private void set_LabelShown(string value) { }

	[CompilerGenerated]
	private void set_LinesShown(string value) { }

	private void Show() { }

	private void ShowMonster() { }

	private void Update() { }

}

