//Type is in global namespace

public class GillaPoll : MonoBehaviour
{
	private sealed class <>c__DisplayClass43_0
	{
		public GetTimeRequest ask; //Field offset: 0x10
		public Action<bool> said; //Field offset: 0x18

		public <>c__DisplayClass43_0() { }

		internal void <Ask>b__0(GetTimeResult result) { }

		internal void <Ask>b__1(PlayFabError _) { }

	}

	private class State
	{
		public string refused; //Field offset: 0x10
		public string question; //Field offset: 0x18
		public string mine; //Field offset: 0x20
		public int poll; //Field offset: 0x28
		public int yes; //Field offset: 0x2C
		public int no; //Field offset: 0x30
		public long ends; //Field offset: 0x38
		public long next; //Field offset: 0x40
		public long now; //Field offset: 0x48
		public bool changed; //Field offset: 0x50

		public State() { }

	}

	public static readonly RectInt YesButton; //Field offset: 0x0
	public static readonly RectInt NoButton; //Field offset: 0x10
	private static readonly int BaseMap; //Field offset: 0x20
	private static readonly Color32[] Ink; //Field offset: 0x28
	public PressKey yesKey; //Field offset: 0x20
	public PressKey noKey; //Field offset: 0x28
	public Renderer screen; //Field offset: 0x30
	public TextAsset titleFont; //Field offset: 0x38
	public TextAsset textFont; //Field offset: 0x40
	public AudioClip voteSound; //Field offset: 0x48
	public AudioClip denySound; //Field offset: 0x50
	private State state; //Field offset: 0x58
	private float stateAt; //Field offset: 0x60
	private float endWait; //Field offset: 0x64
	private string problem; //Field offset: 0x68
	private string pending; //Field offset: 0x70
	private string notice; //Field offset: 0x78
	private bool busy; //Field offset: 0x80
	private float nextAsk; //Field offset: 0x84
	private float nextVote; //Field offset: 0x88
	private float noticeUntil; //Field offset: 0x8C
	private float downUntil; //Field offset: 0x90
	private string downOn; //Field offset: 0x98
	private string drawn; //Field offset: 0xA0
	private Texture2D tex; //Field offset: 0xA8
	private Color32[] px; //Field offset: 0xB0
	private ScreenFont title; //Field offset: 0xB8
	private ScreenFont text; //Field offset: 0xC0
	private MaterialPropertyBlock block; //Field offset: 0xC8
	private float drawAt; //Field offset: 0xD0

	private int Cap
	{
		 get { } //Length: 24
	}

	private bool Live
	{
		 get { } //Length: 40
	}

	public string Shown
	{
		 get { } //Length: 8
	}

	private static GillaPoll() { }

	public GillaPoll() { }

	private void <Ask>b__49_0(string json) { }

	private void <Ask>b__49_1(string why) { }

	private void Ask() { }

	private void Button(RectInt r, string label, bool lit, bool down) { }

	private static string Clean(string s) { }

	private static string Count(int n) { }

	private void Draw() { }

	private void Failed(string why) { }

	private int get_Cap() { }

	private bool get_Live() { }

	public string get_Shown() { }

	private static string Left(float seconds) { }

	private void Line(ScreenFont font, int x, int y, string line, int scale, Color32[] colours) { }

	private int LineH(int scale) { }

	private int Measure(string s, int scale) { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private static int Pct(int n, int total) { }

	private void Play(AudioClip clip) { }

	private void PressedNo(PressKey _) { }

	private void PressedYes(PressKey _) { }

	public void Redraw() { }

	private void Say(string line) { }

	private float SecondsLeft(long at) { }

	public void ShowForTest(string question, int yes, int no, string mine, float daysLeft = null) { }

	private bool Take(string json) { }

	private void Update() { }

	public void Vote(string choice) { }

	private List<string> Wrap(string s, int scale, int width) { }

}

