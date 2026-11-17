//Type is in global namespace

public class GillaMeta : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<Action<string>> <>9__15_3; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <Start>b__15_3(Action<string> done) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass118_0
	{
		public bool open; //Field offset: 0x0

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public Answer a; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal void <Start>b__0(Message<PlatformInitialize> m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_1
	{
		public Answer a; //Field offset: 0x10

		public <>c__DisplayClass15_1() { }

		internal void <Start>b__1(Message m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_2
	{
		public Answer a; //Field offset: 0x10

		public <>c__DisplayClass15_2() { }

		internal void <Start>b__2(Message<User> m) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_3
	{
		public Action<string> done; //Field offset: 0x10

		public <>c__DisplayClass15_3() { }

		internal void <Start>b__4(Message<UserProof> proof) { }

	}

	[CompilerGenerated]
	private sealed class <Await>d__17 : T, ActionType, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public Answer a; //Field offset: 0x20
		private float <until>5__2; //Field offset: 0x28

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
		public <Await>d__17(int <>1__state) { }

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

	private class Answer
	{
		public bool done; //Field offset: 0x10
		public bool ok; //Field offset: 0x11
		public string why; //Field offset: 0x18
		public User user; //Field offset: 0x20

		public Answer() { }

	}

	public const string AppId = null; //Field offset: 0x0
	[CompilerGenerated]
	private static string <Problem>k__BackingField; //Field offset: 0x0
	public const float StepTimeout = null; //Field offset: 0x0
	public const float RetryFirst = null; //Field offset: 0x0
	public const float RetryMost = null; //Field offset: 0x0
	private const float AskAgainAfter = null; //Field offset: 0x0
	[CompilerGenerated]
	private static bool <Passed>k__BackingField; //Field offset: 0x8

	public static bool Passed
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static string Problem
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 104
	}

	private static GillaMeta() { }

	public GillaMeta() { }

	[IteratorStateMachine(typeof(<Await>d__17))]
	private static IEnumerator Await(Answer a) { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static bool get_Passed() { }

	[CompilerGenerated]
	public static string get_Problem() { }

	[CompilerGenerated]
	private static void set_Passed(bool value) { }

	[CompilerGenerated]
	private static void set_Problem(string value) { }

	[IteratorStateMachine(typeof(<Start>d__15))]
	private IEnumerator Start() { }

	private void Update() { }

	private static string Why(Message m) { }

}

