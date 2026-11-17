//Type is in global namespace

public class GillaOfflineReport : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static MatchEvaluator <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <Scrub>b__15_0(Match m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public float now; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal bool <NoteDrop>b__0(float t) { }

	}

	private class Body
	{
		public string offline; //Field offset: 0x10
		public string step; //Field offset: 0x18
		public string build; //Field offset: 0x20
		public int secs; //Field offset: 0x28
		public bool back; //Field offset: 0x2C
		public string detail; //Field offset: 0x30

		public Body() { }

	}

	public class Decider
	{
		public const float Look = null; //Field offset: 0x0
		public const float FailAfter = null; //Field offset: 0x0
		public const float WaitAfter = null; //Field offset: 0x0
		public const float BlankAfter = null; //Field offset: 0x0
		public const float PutAway = null; //Field offset: 0x0
		public const int MostOut = null; //Field offset: 0x0
		public const int MostBack = null; //Field offset: 0x0
		public const string NoReason = null; //Field offset: 0x0
		private float outSince; //Field offset: 0x10
		private float lastLook; //Field offset: 0x14
		private string why; //Field offset: 0x18
		private string whyStep; //Field offset: 0x20
		private string told; //Field offset: 0x28
		private string toldStep; //Field offset: 0x30
		private int outSent; //Field offset: 0x38
		private int backSent; //Field offset: 0x3C
		private readonly HashSet<string> sent; //Field offset: 0x40

		public Decider() { }

		private static int Mathf0(float secs) { }

		private void Restart() { }

		public Report Step(bool inRoom, string shown, string step, bool skip, float now) { }

		public static bool Waiting(string reason) { }

	}

	public class Report
	{
		public string Offline; //Field offset: 0x10
		public string Step; //Field offset: 0x18
		public int Secs; //Field offset: 0x20
		public bool Back; //Field offset: 0x24

		public Report() { }

	}

	public const string Url = null; //Field offset: 0x0
	public static string TestUrl; //Field offset: 0x0
	[CompilerGenerated]
	private static string <LastSent>k__BackingField; //Field offset: 0x8
	private readonly Decider decider; //Field offset: 0x20
	private float nextLook; //Field offset: 0x28

	public static string LastSent
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private static GillaOfflineReport() { }

	public GillaOfflineReport() { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	private static string DetailNow(Report r) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static string get_LastSent() { }

	public static GillaOfflineReport Make() { }

	public static string Scrub(string s) { }

	[IteratorStateMachine(typeof(<Send>d__16))]
	private IEnumerator Send(Report r) { }

	[CompilerGenerated]
	private static void set_LastSent(string value) { }

	private static string StepNow(NetworkBootstrap boot) { }

	private void Update() { }

}

