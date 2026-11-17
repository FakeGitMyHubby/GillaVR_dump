//Type is in global namespace

public class GillaBotReport : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <Sells>b__0(Item i) { }

	}

	private class Answer
	{
		public bool ok; //Field offset: 0x10
		public string refused; //Field offset: 0x18
		public long wait; //Field offset: 0x20

		public Answer() { }

	}

	private class Waiting
	{
		public string kind; //Field offset: 0x10
		public string what; //Field offset: 0x18
		public string how; //Field offset: 0x20
		public string caller; //Field offset: 0x28
		public string by; //Field offset: 0x30
		public int count; //Field offset: 0x38
		public int tries; //Field offset: 0x3C
		public float notBefore; //Field offset: 0x40

		public Waiting() { }

	}

	public const string Monster = null; //Field offset: 0x0
	private static readonly List<Waiting> waiting; //Field offset: 0x0
	private const float RetryAfter = null; //Field offset: 0x0
	private const int MostTries = null; //Field offset: 0x0
	private const int MostWaiting = null; //Field offset: 0x0
	public const float Gap = null; //Field offset: 0x0
	private const float KeepEvery = null; //Field offset: 0x0
	public const string LoadScene = null; //Field offset: 0x0
	public const string LobbyCode = null; //Field offset: 0x0
	public const string GameCode = null; //Field offset: 0x0
	public const string Anonymous = null; //Field offset: 0x0
	private const int MostCodes = null; //Field offset: 0x0
	private static readonly Dictionary<string, float> sentAt; //Field offset: 0x8
	private static GillaBotReport pump; //Field offset: 0x10
	private static bool sending; //Field offset: 0x18
	private static bool toldNoScript; //Field offset: 0x19
	[CompilerGenerated]
	private static string <LastSent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static int <Sent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static int <Dropped>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private static string <LastAnswer>k__BackingField; //Field offset: 0x30
	private float nextKeep; //Field offset: 0x20

	public static int Dropped
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static string LastAnswer
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string LastSent
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int Sent
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	public static int WaitingCount
	{
		 get { } //Length: 112
	}

	private static GillaBotReport() { }

	public GillaBotReport() { }

	private void Answered(Waiting w, string json) { }

	private static Dictionary<string, object> ArgsOf(Waiting w) { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	public static string Clean(string s, int most) { }

	private void Failed(Waiting w, string why) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static int get_Dropped() { }

	[CompilerGenerated]
	public static string get_LastAnswer() { }

	[CompilerGenerated]
	public static string get_LastSent() { }

	[CompilerGenerated]
	public static int get_Sent() { }

	public static int get_WaitingCount() { }

	private static void Handed(Dictionary<string, object> args) { }

	public static void LobbyCodeTyped(string code) { }

	private static void Requeue(Waiting w) { }

	private void Send(Waiting w) { }

	[CompilerGenerated]
	private static void set_Dropped(int value) { }

	[CompilerGenerated]
	private static void set_LastAnswer(string value) { }

	[CompilerGenerated]
	private static void set_LastSent(string value) { }

	[CompilerGenerated]
	private static void set_Sent(int value) { }

	public static void Tell(string kind, string what, string how = null, string caller = null, string by = null) { }

	private void Update() { }

}

