//Type is in global namespace

public static class GillaVoiceReports
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<GetTitleDataResult> <>9__12_0; //Field offset: 0x8
		public static Action<PlayFabError> <>9__12_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <Refresh>b__12_0(GetTitleDataResult r) { }

		internal void <Refresh>b__12_1(PlayFabError e) { }

	}

	private struct <>c__DisplayClass23_0
	{
		public byte[] wav; //Field offset: 0x0

	}

	private sealed class <Post>d__17 : Func<SimulationMessagePacketData, string>, T, Func<float, float>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string path; //Field offset: 0x20
		public Action<bool, long, string> done; //Field offset: 0x28
		public byte[] body; //Field offset: 0x30
		public Dictionary<string, string> headers; //Field offset: 0x38
		private UnityWebRequest <req>5__2; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Post>d__17(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Meta
	{
		public int v; //Field offset: 0x10
		public string reported; //Field offset: 0x18
		public string uid; //Field offset: 0x20
		public string name; //Field offset: 0x28
		public string reason; //Field offset: 0x30
		public string room; //Field offset: 0x38
		public string label; //Field offset: 0x40
		public int build; //Field offset: 0x48
		public float seconds; //Field offset: 0x4C
		public float ago; //Field offset: 0x50

		public Meta() { }

	}

	private static string url; //Field offset: 0x0
	private static bool asking; //Field offset: 0x8
	private static float readAt; //Field offset: 0xC
	public static string Address; //Field offset: 0x10

	public static bool On
	{
		 get { } //Length: 208
	}

	public static string Ticket
	{
		 get { } //Length: 168
	}

	private static GillaVoiceReports() { }

	public static string At(string path) { }

	private static void Forget() { }

	public static bool get_On() { }

	public static string get_Ticket() { }

	public static IEnumerator Post(string path, byte[] body, Dictionary<string, string> headers, Action<bool, long, string> done) { }

	public static void Refresh() { }

	public static IEnumerator Send(byte[] wav, Meta meta, Action<bool, string> done) { }

	public static string Usable(string address) { }

	private static string Where() { }

}

