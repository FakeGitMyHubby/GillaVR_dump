//Type is in global namespace

public class GillaVoiceChecks : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<HandPoser> <>9__38_0; //Field offset: 0x8
		public static Predicate<HandPoser> <>9__38_1; //Field offset: 0x10
		public static Predicate<Part> <>9__56_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <FindBody>b__56_0(Part p) { }

		internal bool <Hands>b__38_0(HandPoser p) { }

		internal bool <Hands>b__38_1(HandPoser p) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<float> <>9__22_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <.cctor>b__38_0() { }

		internal float <Forget>b__22_0() { }

	}

	private sealed class <>c__DisplayClass32_0
	{
		public bool ok; //Field offset: 0x10
		public long code; //Field offset: 0x18
		public string said; //Field offset: 0x20

		public <>c__DisplayClass32_0() { }

		internal void <Hello>b__0(bool o, long c, string s) { }

	}

	private sealed class <>c__DisplayClass33_0
	{
		public bool ok; //Field offset: 0x10
		public long code; //Field offset: 0x18
		public string said; //Field offset: 0x20

		public <>c__DisplayClass33_0() { }

		internal void <Send>b__0(bool o, long c, string s) { }

	}

	private sealed class <Hello>d__32 : T, Func<PlayerRef, bool>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public GillaVoiceChecks <>4__this; //Field offset: 0x20
		private <>c__DisplayClass32_0 <>8__1; //Field offset: 0x28

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Hello>d__32(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private class Answer
	{
		public bool ok; //Field offset: 0x10
		public bool watch; //Field offset: 0x11
		public bool heard; //Field offset: 0x12
		public bool muted; //Field offset: 0x13
		public bool busy; //Field offset: 0x14
		public long watchUntil; //Field offset: 0x18
		public long until; //Field offset: 0x20
		public long tokenUntil; //Field offset: 0x28
		public float rate; //Field offset: 0x30
		public float chunk; //Field offset: 0x34
		public float every; //Field offset: 0x38
		public int minutes; //Field offset: 0x3C
		public string token; //Field offset: 0x40
		public string reason; //Field offset: 0x48

		public Answer() { }

	}

	private class Meta
	{
		public string kind; //Field offset: 0x10
		public string room; //Field offset: 0x18
		public string label; //Field offset: 0x20
		public int build; //Field offset: 0x28

		public Meta() { }

	}

	private static GillaVoiceChecks instance; //Field offset: 0x0
	private static int <Sent>k__BackingField; //Field offset: 0x8
	private static int <Caught>k__BackingField; //Field offset: 0xC
	public static Func<float> Roll; //Field offset: 0x10
	private string token; //Field offset: 0x20
	private long tokenUntil; //Field offset: 0x28
	private bool watched; //Field offset: 0x30
	private long watchUntil; //Field offset: 0x38
	private float rate; //Field offset: 0x40
	private float chunk; //Field offset: 0x44
	private float every; //Field offset: 0x48
	private float nextHello; //Field offset: 0x4C
	private bool asking; //Field offset: 0x50
	private bool sending; //Field offset: 0x51
	private long decidedAt; //Field offset: 0x58

	public static int Caught
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	private static long NowMs
	{
		 get { } //Length: 112
	}

	public static float Rate
	{
		 get { } //Length: 192
	}

	public static int Sent
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static bool Watched
	{
		 get { } //Length: 244
	}

	private static GillaVoiceChecks() { }

	public GillaVoiceChecks() { }

	private static void Boot() { }

	private static void Forget() { }

	public static int get_Caught() { }

	private static long get_NowMs() { }

	public static float get_Rate() { }

	public static int get_Sent() { }

	public static bool get_Watched() { }

	private IEnumerator Hello() { }

	private IEnumerator Send(byte[] wav, string kind) { }

	private static void set_Caught(int value) { }

	private static void set_Sent(int value) { }

	public static bool ShouldSend(bool watchedNow, float rateNow, float roll) { }

	private Answer Take(string json) { }

	private void Update() { }

}

