//Type is in global namespace

public class GillaOnline : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<string> <>9__27_0; //Field offset: 0x8
		public static Action<string> <>9__27_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal void <ReportModes>b__27_0(string _) { }

		internal void <ReportModes>b__27_1(string said) { }

	}

	private sealed class <>c__DisplayClass25_0
	{
		public string refused; //Field offset: 0x10
		public int lobbies; //Field offset: 0x18
		public int lobbyCount; //Field offset: 0x1C
		public ByMode modes; //Field offset: 0x20
		public int appStats; //Field offset: 0x28
		public RealtimeClient c; //Field offset: 0x30

		public <>c__DisplayClass25_0() { }

		internal void <Look>b__0(OperationResponse response) { }

		internal void <Look>b__1(EventData e) { }

	}

	private sealed class <>c__DisplayClass25_1
	{
		public string ticket; //Field offset: 0x10

		public <>c__DisplayClass25_1() { }

		internal void <Look>b__2(bool ok, string fresh) { }

	}

	private sealed class <>c__DisplayClass28_0
	{
		public RealtimeClient client; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <Tell>g__Answer|0(OperationResponse r) { }

	}

	private sealed class <TakeBoundsColumn>d__18 : Func<object, Type>, T, Func<OpenReadCompletedEventArgs, Stream>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Report r; //Field offset: 0x20
		private string <arcStripe>5__2; //Field offset: 0x28
		private string[] <rimArc>5__3; //Field offset: 0x30
		private int <panelTrail>5__4; //Field offset: 0x38
		private UnityWebRequest <panelDial>5__5; //Field offset: 0x40

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <TakeBoundsColumn>d__18(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class ByMode
	{
		private static readonly Regex Version; //Field offset: 0x0
		public int regular; //Field offset: 0x10
		public int monster; //Field offset: 0x14
		public int splash; //Field offset: 0x18
		public int sandbox; //Field offset: 0x1C
		public int other; //Field offset: 0x20
		public int older; //Field offset: 0x24
		public int rooms; //Field offset: 0x28

		private static ByMode() { }

		public ByMode() { }

		public static ByMode Of(string[] names, int[] peers, int[] games) { }

	}

	private static string <LastLook>k__BackingField; //Field offset: 0x0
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
		 get { } //Length: 88
		private set { } //Length: 104
	}

	public static string TellReply
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int Total
	{
		 get { } //Length: 668
	}

	private static GillaOnline() { }

	public GillaOnline() { }

	private void Finish(string what) { }

	private static void Forget() { }

	public static string get_LastLook() { }

	public static string get_TellReply() { }

	public static int get_Total() { }

	private IEnumerator Look(NetworkRunner runner) { }

	private void OnDestroy() { }

	private static void ReportModes(ByMode m) { }

	private static RealtimeClient RoomClient(NetworkRunner runner) { }

	private static void set_LastLook(string value) { }

	private static void set_TellReply(string value) { }

	private static bool Tell(NetworkRunner runner, int count) { }

	public static int Told(NetworkRunner runner) { }

	private void Update() { }

}

