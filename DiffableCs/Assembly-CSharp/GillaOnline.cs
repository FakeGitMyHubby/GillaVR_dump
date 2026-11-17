//Type is in global namespace

public class GillaOnline : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_0
	{
		public string refused; //Field offset: 0x10
		public int lobbies; //Field offset: 0x18
		public int lobbyCount; //Field offset: 0x1C
		public int appStats; //Field offset: 0x20
		public RealtimeClient c; //Field offset: 0x28

		public <>c__DisplayClass25_0() { }

		internal void <Look>b__0(OperationResponse response) { }

		internal void <Look>b__1(EventData e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass25_1
	{
		public string ticket; //Field offset: 0x10

		public <>c__DisplayClass25_1() { }

		internal void <Look>b__2(bool ok, string fresh) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public RealtimeClient client; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal void <Tell>g__Answer|0(OperationResponse r) { }

	}

	[CompilerGenerated]
	private sealed class <Send>d__16 : T, T, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Report r; //Field offset: 0x20
		private string <body>5__2; //Field offset: 0x28
		private UnityWebRequest <request>5__3; //Field offset: 0x30

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <Send>d__16(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public const string Property = null; //Field offset: 0x0
	public const float Every = null; //Field offset: 0x0
	public const float Soonest = null; //Field offset: 0x0
	private const float GiveUp = null; //Field offset: 0x0
	[CompilerGenerated]
	private static string <LastLook>k__BackingField; //Field offset: 0x0
	private const float Fresh = null; //Field offset: 0x0
	[CompilerGenerated]
	private static string <TellReply>k__BackingField; //Field offset: 0x8
	private static int lastCount; //Field offset: 0x10
	private static float lastCountAt; //Field offset: 0x14
	private static readonly FieldInfo CloudField; //Field offset: 0x18
	private float nextLook; //Field offset: 0x20
	private float lastLook; //Field offset: 0x24
	private bool looking; //Field offset: 0x28
	private NetworkRunner roomOf; //Field offset: 0x30
	private RealtimeClient client; //Field offset: 0x38

	public static string LastLook
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	public static string TellReply
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static int Total
	{
		 get { } //Length: 668
	}

	private static GillaOnline() { }

	public GillaOnline() { }

	private void Finish(string what) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static string get_LastLook() { }

	[CompilerGenerated]
	public static string get_TellReply() { }

	public static int get_Total() { }

	[IteratorStateMachine(typeof(<Look>d__25))]
	private IEnumerator Look(NetworkRunner runner) { }

	private void OnDestroy() { }

	private static RealtimeClient RoomClient(NetworkRunner runner) { }

	[CompilerGenerated]
	private static void set_LastLook(string value) { }

	[CompilerGenerated]
	private static void set_TellReply(string value) { }

	private static bool Tell(NetworkRunner runner, int count) { }

	public static int Told(NetworkRunner runner) { }

	private void Update() { }

}

